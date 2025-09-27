using Entity.Modals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Repositories.Config
{
    public class AuthorConfig : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            builder.HasData(
               new Author("Namık", "Kemal", "Hakkında pek bir şey bilmem ama kaliteli adam.", DateTime.Today)
               {
                   Id = 1
                   // Books navigation property set edilmemeli!
               }
            );

        }
    }
}
