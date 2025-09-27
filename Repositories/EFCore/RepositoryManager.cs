using Repositories.Contracts;

namespace Repositories.EFCore
{
    public class RepositoryManager : IRepositoryManager
    {
        private readonly RepositoryContext _context;
        private readonly Lazy<IBookRepository> _bookRepository;
        private readonly Lazy<IAuthorRepository> _authorRepository;
        private readonly Lazy<IMemberRepository> _memberRepository;
        private readonly Lazy<ITransactionRepositoryy> _transactionRepositoryy;

        public RepositoryManager(RepositoryContext context)
        {
            _context = context;
            _bookRepository = new Lazy<IBookRepository>(() => new BookRepository(_context));
            _authorRepository = new Lazy<IAuthorRepository>(() => new AuthorRepository(_context));
            _memberRepository = new Lazy<IMemberRepository>(() => new MemberRepository(_context));
            _transactionRepositoryy = new Lazy<ITransactionRepositoryy>(() => new TransactionRepository(_context));
        }

        public IBookRepository Book => _bookRepository.Value;
        public IMemberRepository Member => _memberRepository.Value;
        public ITransactionRepositoryy Transaction => _transactionRepositoryy.Value;
        public IAuthorRepository Author => _authorRepository.Value;

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
