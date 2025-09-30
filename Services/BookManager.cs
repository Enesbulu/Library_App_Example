using Entity.Modals;
using Repositories.Contracts;
using Services.Concrats;

namespace Services
{
    public class BookManager : IBookService
    {
        private readonly IRepositoryManager _manager;

        public BookManager(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public Book CreateOneBook(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));
            _manager.Book.CreateOneBook(book);
            _manager.Save();
            return book;
        }

        public void DeleteOneBook(int id, bool trackChanges)
        {
            var entity = _manager.Book.GetOneBookById(id, trackChanges);
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));
            _manager.Book.DeleteOneBook(entity);
            _manager.Save();
        }

        public IEnumerable<Book> GetAllBooks(bool trackChanges)
        {
            return _manager.Book.GetAllBooks(trackChanges);
        }

        public Book GetOneBookById(int id, bool trackChanges)
        {
            return _manager.Book.GetAllBooks(trackChanges).FirstOrDefault(b => b.Id == id);
        }

        public void UpdateOneBook(int id, bool trackChanges, Book book)
        {
            var entity = _manager.Book.GetOneBookById(id, true);
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            entity.Title = book.Title;
            entity.Stok = book.Stok;
            entity.AvabilableStock = book.AvabilableStock;
            entity.AuthorId = book.AuthorId;
            entity.Author = book.Author;
            entity.Transactions = book.Transactions;
            _manager.Book.UpdateOneBook(entity);
            _manager.Save();
        }
    }
}
