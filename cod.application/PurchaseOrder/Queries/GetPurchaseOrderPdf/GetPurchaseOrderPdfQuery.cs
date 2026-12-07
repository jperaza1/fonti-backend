using cod.application.Features.Base;
using cod.application.Features.Extensions;
using cod.application.Interfaces;
using DinkToPdf;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using ApplicationException = cod.application.Features.Exception.ApplicationException;

namespace cod.application.PurchaseOrder.Queries.GetPurchaseOrderPdf
{
    public class GetPurchaseOrderPdfQuery : BaseQuery, IGetPurchaseOrderPdfQuery
    {
        private readonly IPdfCreatorService _pdfCreatorService;

        public GetPurchaseOrderPdfQuery(IRepository repository, IPdfCreatorService pdfCreatorService) : base(repository)
        {
            _pdfCreatorService = pdfCreatorService;
        }

        public async Task<string> Execute(int id, bool hideCost)
        {
            var order = await _repository.Query<domain.Operation.PurchaseOrder>()
                .Where(item => item.Id == id)
                .Select(item => new
                {
                    item.Reference,
                    item.Date,
                    item.Total,
                    Vendor = item.Vendor.Name,
                    Route = item.Route.Name,
                    item.TypeInoice,
                    Lines = item.PurchaseOrderDetails.Select(line => new
                    {
                        Product = line.ProductVendorId.HasValue ? line.ProductVendor.Product.Name : line.Product.Name,
                        line.Quantity,
                        line.Cost,
                        line.SubTotal,
                        line.Tax,
                        line.Discount,
                        line.Total
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (order == null)
                throw new ApplicationException("Orden no existe", "ORDEN COMPRA");

            var tenant = await _repository.QueryActive<domain.Authorization.ApplicationTenant>()
                .Select(item => new
                {
                    item.Logo,
                    item.CompanyName,
                    item.Address,
                    item.PhoneNumber,
                    item.Email,
                    item.Rtn
                })
                .FirstOrDefaultAsync();

            var html = PurchaseOrderHtml.Build(new PurchaseOrderPdfModel
            {
                Logo = tenant?.Logo?.ConvertToPictureString(),
                CompanyName = tenant?.CompanyName,
                Address = tenant?.Address,
                PhoneNumber = tenant?.PhoneNumber,
                Email = tenant?.Email,
                CompanyRtn = tenant?.Rtn,
                Reference = order.Reference,
                Date = order.Date.ToString("dd/MM/yyyy"),
                Vendor = order.Vendor,
                Route = order.Route,
                InvoiceType = order.TypeInoice,
                Total = order.Total,
                HideCost = hideCost,
                Lines = order.Lines.Select(line => new PurchaseOrderPdfLine
                {
                    Product = line.Product,
                    Quantity = line.Quantity,
                    Cost = line.Cost,
                    SubTotal = line.SubTotal,
                    Tax = line.Tax,
                    Discount = line.Discount,
                    Total = line.Total
                }).ToList()
            });

            var pdf = _pdfCreatorService.GetPdf(html, order.Reference, Orientation.Portrait);
            return Convert.ToBase64String(pdf);
        }
    }
}
