using cod.application.Features.Base;
using cod.application.Features.Exception;
using cod.application.Interfaces;
using cod.application.InvoiceSale.Queries.GetInvoiceReceiptPdf;
using cod.domain.Features;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace cod.application.InvoiceSale.Commands.StoreSaleInvoiceDocument
{
    public class StoreSaleInvoiceDocumentCommand : BaseCommand, IStoreSaleInvoiceDocumentCommand
    {
        private readonly AuthService _authService;
        private readonly IConfigurationService _configurationService;
        private readonly IGetInvoiceReceiptPdfQuery _getInvoiceReceiptPdfQuery;

        public StoreSaleInvoiceDocumentCommand(
            IRepository repository,
            IExceptionFactory exceptionFactory,
            AuthService authService,
            IConfigurationService configurationService,
            IGetInvoiceReceiptPdfQuery getInvoiceReceiptPdfQuery) : base(repository, exceptionFactory)
        {
            _authService = authService;
            _configurationService = configurationService;
            _getInvoiceReceiptPdfQuery = getInvoiceReceiptPdfQuery;
        }

        public async Task<string> Execute(int invoiceId, bool requireElectronic)
        {
            var invoice = await _repository.Query<domain.Finance.SaleInvoice>()
                .Where(item => item.Id == invoiceId)
                .Select(item => new
                {
                    item.Id,
                    item.InvoiceNumber,
                    item.DocumentId,
                    UsesElectronic = item.Correlative.Cafeteria != null && item.Correlative.Cafeteria.UsesElectronicInvoice
                })
                .FirstOrDefaultAsync();

            if (invoice == null)
                return "La factura no existe.";

            if (!invoice.UsesElectronic)
                return requireElectronic ? "Esta cafetería no usa factura electrónica." : null;

            if (invoice.DocumentId.HasValue && invoice.DocumentId > 0)
                return null;

            try
            {
                var pdf = await _getInvoiceReceiptPdfQuery.Execute(invoice.Id);
                var bytes = Convert.FromBase64String(pdf ?? string.Empty);
                if (bytes.Length == 0)
                    return "No se pudo armar el archivo.";

                var documentBaseUrl = await _configurationService.Get<string>("BASE_URL_DOCUMENT");
                if (string.IsNullOrWhiteSpace(documentBaseUrl))
                    return "No se pudo subir el archivo.";

                var url = $"{documentBaseUrl}Attachment/Upload" +
                          $"?attachmentType=SALE_INVOICE" +
                          $"&tenantId={_authService.TenantId}" +
                          $"&key={invoice.Id}" +
                          $"&entity=SALE_INVOICE" +
                          $"&user={Uri.EscapeDataString(_authService.User ?? string.Empty)}";

                using var httpClient = new HttpClient();
                using var content = new MultipartFormDataContent();
                var fileContent = new ByteArrayContent(bytes);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                content.Add(fileContent, "file", $"Factura-{invoice.InvoiceNumber}.pdf");

                var response = await httpClient.PostAsync(url, content);
                if (!response.IsSuccessStatusCode)
                    return "No se pudo subir el archivo.";
            }
            catch
            {
                return "No se pudo subir el archivo.";
            }

            return null;
        }
    }
}
