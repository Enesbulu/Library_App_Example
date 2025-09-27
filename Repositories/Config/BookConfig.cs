using Entity.Modals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Repositories.Config
{
    public class BookConfig<T> : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasData(
                   new Book
                   {
                       Id = 1,
                       Title = "Karagöz",
                       Isbn = "1-2-3-4-5-SSS",
                       PublicationYear = Convert.ToInt16(DateTime.Now.Year),
                       Stok = 4,
                       AvabilableStock = 3,
                       AuthorId = 1
                   }
                   );

        }
    }
}