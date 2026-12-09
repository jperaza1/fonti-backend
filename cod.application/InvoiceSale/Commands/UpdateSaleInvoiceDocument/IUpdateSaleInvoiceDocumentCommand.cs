using cod.application.Invoice.Commands.UpdateDocumentId;
using System.Threading.Tasks;

namespace cod.application.InvoiceSale.Commands.UpdateSaleInvoiceDocument
{
    public interface IUpdateSaleInvoiceDocumentCommand
    {
        Task Execute(UpdateDocumentIdModel model);
    }
}
