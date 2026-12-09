using cod.application.Features.Base;
using cod.application.Features.Exception;
using cod.application.Interfaces;
using cod.application.Invoice.Commands.UpdateDocumentId;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using ApplicationException = cod.application.Features.Exception.ApplicationException;

namespace cod.application.InvoiceSale.Commands.UpdateSaleInvoiceDocument
{
    public class UpdateSaleInvoiceDocumentCommand : BaseCommand, IUpdateSaleInvoiceDocumentCommand
    {
        public UpdateSaleInvoiceDocumentCommand(IRepository repository, IExceptionFactory exceptionFactory) : base(repository, exceptionFactory)
        {
        }

        public async Task Execute(UpdateDocumentIdModel model)
        {
            var invoice = await _repository.WhereAsync<domain.Finance.SaleInvoice>(item => item.Id == model.Id).FirstOrDefaultAsync();

            if (invoice == null)
                throw new ApplicationException("La factura no existe", "FACTURA");

            invoice.DocumentId = model.DocumentId;

            _repository.UpdateSync(invoice);
            await _repository.CommitAsync();
        }
    }
}
