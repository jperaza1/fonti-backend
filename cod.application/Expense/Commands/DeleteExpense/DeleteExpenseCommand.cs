using cod.application.Features.Base;
using cod.application.Features.Exception;
using cod.application.Interfaces;
using cod.application.Invoice.Commands.DeleteInvoice;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using ApplicationException = cod.application.Features.Exception.ApplicationException;

namespace cod.application.Expense.Commands.DeleteExpense
{
    public class DeleteExpenseCommand : BaseCommand, IDeleteExpenseCommand
    {
        private readonly IDeleteInvoiceCommand _deleteInvoiceCommand;

        public DeleteExpenseCommand(
            IRepository repository,
            IExceptionFactory exceptionFactory,
            IDeleteInvoiceCommand deleteInvoiceCommand) : base(repository, exceptionFactory)
        {
            _deleteInvoiceCommand = deleteInvoiceCommand;
        }

        public async Task Execute(int id)
        {
            var expense = await _repository.Query<domain.Operation.Expense>()
                .Where(item => item.Id == id)
                .Select(item => new { item.Id, item.InvoiceId })
                .FirstOrDefaultAsync();

            if (expense == null)
                throw new ApplicationException("El gasto no existe", "GASTO");

            if (expense.InvoiceId.HasValue)
            {
                await _deleteInvoiceCommand.Execute(expense.InvoiceId.Value);
                return;
            }

            var entity = await _repository.Query<domain.Operation.Expense>()
                .FirstOrDefaultAsync(item => item.Id == id);

            _repository.DeleteSync(entity);
            await _repository.CommitAsync();
        }
    }
}
