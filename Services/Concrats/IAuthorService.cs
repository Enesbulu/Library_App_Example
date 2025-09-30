using Entity.Modals;

namespace Services.Concrats
{
    public interface IAuthorService
    {
        IEnumerable<Author> GetAllAuthors(bool trackChanges);
        Author GetOneAuthorById(int id, bool trackChanges);
        Author CreateOneAuthor(Author author);
        void UpdateOneAuthor(int id, Author author, bool trackChanges);
        void DeleteOneAuthor(int id, bool trackChanges);
    }
}
