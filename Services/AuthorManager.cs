using Entity.Modals;
using Repositories.Contracts;
using Services.Concrats;

namespace Services
{
    public class AuthorManager : IAuthorService
    {
        private readonly IRepositoryManager _repositoryManager;

        public AuthorManager(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }

        /// <summary>
        /// Creates a new book record in the data store.
        /// </summary>
        /// <param name="author">The book entity to create. Cannot be null.</param>
        /// <returns>The created book entity.</returns>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="author"/> is null.</exception>
        public Author CreateOneAuthor(Author author)
        {
            if(author == null)
                throw new ArgumentNullException(nameof(author));
            _repositoryManager.Author.CreateOneAuthor(author);
            _repositoryManager.Save();
            return author;
        }

        /// <summary>
        /// Deletes the author with the specified identifier from the data store.
        /// </summary>
        /// <param name="id">The unique identifier of the author to delete.</param>
        /// <param name="trackChanges">true to track changes to the retrieved entity for update scenarios; otherwise, false for read-only
        /// operations.</param>
        /// <exception cref="ArgumentNullException">Thrown if no author with the specified id exists.</exception>
        public void DeleteOneAuthor(int id, bool trackChanges)
        {
            var entity = _repositoryManager.Author.GetOneAuthorById(id, trackChanges);
            if(entity is null)
                throw new ArgumentNullException(nameof(entity));
            _repositoryManager.Author.DeleteOneAuthor(entity);
            _repositoryManager .Save();
        }

        /// <summary>
        /// Retrieves all authors from the data store.
        /// </summary>
        /// <param name="TrackChanges">true to enable change tracking for the returned entities; otherwise, false. Change tracking should be
        /// enabled if you intend to update the entities.</param>
        /// <returns>An enumerable collection of all authors. The collection is empty if no authors are found.</returns>
        public IEnumerable<Author> GetAllAuthors(bool TrackChanges)
        {
            return _repositoryManager.Author.GetAllAuthors(TrackChanges);
        }

        /// <summary>
        /// Retrieves a single author by the specified identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the author to retrieve.</param>
        /// <param name="trackChanges">true to enable change tracking for the retrieved entity; otherwise, false.</param>
        /// <returns>The <see cref="Author"/> with the specified identifier, or null if no matching author is found.</returns>
        public Author GetOneAuthorById(int id, bool trackChanges)
        {
            return _repositoryManager.Author.GetOneAuthorById(id, trackChanges);
        }

        /// <summary>
        /// Updates the author with the specified identifier using the provided author data.
        /// </summary>
        /// <param name="id"></param>  /// The unique identifier of the author to update.
        /// <param name="author"></param>    The updated author data. Cannot be null.
        /// <param name="trackChanges"></param> /// true to track changes to the retrieved entity for update scenarios; otherwise, false for read-only
        /// <exception cref="ArgumentNullException"></exception>
        public void UpdateOneAuthor(int id, Author author, bool trackChanges)
        {
            var entity =_repositoryManager.Author.GetOneAuthorById(id,trackChanges);
            if(entity is null)
                throw new ArgumentNullException(nameof(entity));
            if(author is null)
                throw new ArgumentNullException(nameof(author));
            if (id != author.Id)
                throw new ArgumentException("ID mismatch between route and body");

            entity.FirstName = author.FirstName;
            entity.LastName = author.LastName;
            entity.Books = author.Books;
            entity.BirthDate = author.BirthDate;
            entity.Biography =author.Biography;
            
            _repositoryManager.Author.UpdateOneAuthor(entity);
            _repositoryManager.Save();
        }
    }
}
