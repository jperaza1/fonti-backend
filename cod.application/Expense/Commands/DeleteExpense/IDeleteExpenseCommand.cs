using System.Threading.Tasks;

namespace cod.application.Expense.Commands.DeleteExpense
{
    public interface IDeleteExpenseCommand
    {
        Task Execute(int id);
    }
}
