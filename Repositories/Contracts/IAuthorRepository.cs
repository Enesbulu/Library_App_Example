using Entity.Modals;

namespace Repositories.Contracts
{
    public interface IAuthorRepository: IRepositoryBase<Author>
    {
        IQueryable<Author> GetAllAuthors(bool trackChanges);
        Author GetOneAuthorById(int id, bool trackChanges);
        void CreateOneAuthor(Author author);
        void UpdateOneAuthor(Author author);
        void DeleteOneAuthor(Author author);
    }
}
