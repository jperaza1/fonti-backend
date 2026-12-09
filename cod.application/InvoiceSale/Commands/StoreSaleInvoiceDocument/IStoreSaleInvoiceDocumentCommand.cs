using System.Threading.Tasks;

namespace cod.application.InvoiceSale.Commands.StoreSaleInvoiceDocument
{
    public interface IStoreSaleInvoiceDocumentCommand
    {
        Task<string> Execute(int invoiceId, bool requireElectronic);
    }
}
