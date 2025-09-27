using Entity.Modals;
using Repositories.Contracts;

namespace Repositories.EFCore
{
    public class AuthorRepository : RepositoryBase<Author>, IAuthorRepository
    {
        public AuthorRepository(RepositoryContext context) : base(context)
        {
        }

        public void CreateOneAuthor(Author author) => Creat(author);

        public void DeleteOneAuthor(Author author) => Delete(author);

        public IQueryable<Author> GetAllAuthors(bool trackChanges) =>FindAll(trackChanges);

        public Author GetOneAuthorById(int id, bool trackChanges) => FindByCondition(a=> a.Id.Equals(id), trackChanges).FirstOrDefault();

        public void UpdateOneAuthor(Author author) => Update(author);
    }
}
