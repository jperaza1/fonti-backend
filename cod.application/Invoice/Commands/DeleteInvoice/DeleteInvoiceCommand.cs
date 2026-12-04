using cod.application.Features.Base;
using cod.application.Features.Exception;
using cod.application.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using static cod.domain.Features.Enums.DomainEnums;
using ApplicationException = cod.application.Features.Exception.ApplicationException;

namespace cod.application.Invoice.Commands.DeleteInvoice
{
    public class DeleteInvoiceCommand : BaseCommand, IDeleteInvoiceCommand
    {
        public DeleteInvoiceCommand(IRepository repository, IExceptionFactory exceptionFactory) : base(repository, exceptionFactory)
        {
        }

        public async Task Execute(int id)
        {
            var invoice = await _repository.Query<domain.Operation.ExpenseInvoice>()
                .Where(item => item.Id == id)
                .FirstOrDefaultAsync();

            if (invoice == null)
                throw new ApplicationException("La factura no existe", "FACTURA");

            var hasPayment = invoice.Paid
                || invoice.PaymentId.HasValue
                || invoice.PaymentStatus == PaymentStatus.Paid
                || invoice.PaymentStatus == PaymentStatus.PartiallyPaid
                || await _repository.AnyAsync<domain.Operation.InvoicePayment>(item => item.InvoiceId == id && item.Amount != 0)
                || await _repository.AnyAsync<domain.Finance.PaymentDetail>(item => item.InvoiceId == id);

            if (hasPayment)
                throw new ApplicationException("No se puede eliminar porque la factura ya está pagada o parcialmente pagada.", "FACTURA");

            var expense = await _repository.Query<domain.Operation.Expense>()
                .Where(item => item.InvoiceId == id)
                .FirstOrDefaultAsync();

            if (expense != null)
                _repository.DeleteSync(expense);

            var payments = await _repository.Query<domain.Operation.InvoicePayment>()
                .Where(item => item.InvoiceId == id)
                .ToListAsync();

            foreach (var payment in payments)
                _repository.DeleteSync(payment);

            _repository.DeleteSync(invoice);
            await _repository.CommitAsync();
        }
    }
}
