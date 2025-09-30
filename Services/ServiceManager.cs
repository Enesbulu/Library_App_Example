using Repositories.Contracts;
using Services.Concrats;

namespace Services
{
    public class ServiceManager : IServiceManager
    {
        private readonly Lazy<IBookService> _bookService;
        private readonly Lazy<IAuthorService> _authorService;
        private readonly Lazy<IMemberService> _memberService;
        public ServiceManager(IRepositoryManager repositoryManager)
        {
            _bookService = new Lazy<IBookService>(() => new BookManager(repositoryManager));
            _authorService = new Lazy<IAuthorService>(() => new AuthorManager(repositoryManager));
            _memberService = new Lazy<IMemberService>(() => new MemberManager(repositoryManager));
        }

        /// <summary>
        ///  Gets the book service instance for managing book-related operations.
        /// </summary>
        public IBookService BookService => _bookService.Value;

        /// <summary>
        ///  Gets the author service instance for managing author-related operations.
        /// </summary>
        public IAuthorService AuthorService => _authorService.Value;
        public IMemberService MemberService => _memberService.Value;

    }
}
