using Microsoft.EntityFrameworkCore;
using Repositories.EFCore;

namespace WebApi.ContextFactory
{
    public class RepositoryContextFactory : IDesingerTimeDbContextFactory
    {
        /// <summary>
        /// Creates and configures a new instance of the <see cref="RepositoryContext"/> for use with a SQL Server
        /// database.
        /// </summary>
        /// <remarks>The method reads connection information from the 'appsettings.json' file in the
        /// application's base directory. The returned context is configured to use the SQL Server provider and the
        /// specified migrations assembly.</remarks>
        /// <param name="args">An array of command-line arguments. This parameter is not used in the context of this method.</param>
        /// <returns>A new <see cref="RepositoryContext"/> instance configured with connection settings from the application's
        /// configuration file.</returns>
        public RepositoryContext CreateDbContext(string[] args)
        {
            //configurationBuilder kullanılarak appsettings.json dosyasını okuyoruz
            var configurationBuilder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            //dbContextOptionsBuilder kullanılarak DbContext için gerekli ayarları yapıyoruz
            var builder = new DbContextOptionsBuilder<RepositoryContext>()
                .UseSqlServer(configurationBuilder.GetConnectionString("sqlConnection"), b => b.MigrationsAssembly("WebApi"));

            return new RepositoryContext(builder.Options);
        }
    }
}
