using Entity.Modals;

namespace Services.Concrats
{
    public interface IBookService
    {
        IEnumerable<Book> GetAllBooks(bool trackChanges);
        Book GetOneBookById(int id, bool trackChanges);
        Book CreateOneBook(Book book);
        void UpdateOneBook(int id, bool trackChanges, Book book); 
        void DeleteOneBook(int id,bool trackChanges);  
    }
}
