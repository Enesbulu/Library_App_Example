
using Entity.Modals;

namespace Repositories.Contracts
{
    public interface ITransactionRepositoryy : IRepositoryBase<Transaction>
    {
        IQueryable<Transaction> GetAllTransactions(bool trackChanges);
        IQueryable<Transaction> GetOneTransactionById(int id, bool trackChanges);
        void CreateOneTransaction(Transaction transaction);
        void UpdateOneTransaction(Transaction transaction);
        void DeleteOneTransaction(Transaction transaction);
    }
}
