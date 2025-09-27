using Repositories.Contracts;
using Entity.Modals;

namespace Repositories.EFCore
{
    public class TransactionRepository : RepositoryBase<Transaction>, ITransactionRepositoryy
    {
        public TransactionRepository(RepositoryContext context) : base(context)
        {
        }

        public void CreateOneTransaction(Transaction transaction)=> Creat(transaction);

        public void DeleteOneTransaction(Transaction transaction)=> Delete(transaction);

        public IQueryable<Transaction> GetAllTransactions(bool trackChanges)=> FindAll(trackChanges);

        public IQueryable<Transaction> GetOneTransactionById(int id, bool trackChanges)=> FindByCondition(t=> t.Id.Equals(id), trackChanges);

        public void UpdateOneTransaction(Transaction transaction) => Update(transaction);
    }
}
