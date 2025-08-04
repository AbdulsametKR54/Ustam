using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Ustam.Infrastructure.Data
{
    public class UstamDbContextFactory : IDesignTimeDbContextFactory<UstamDbContext>
    {
        public UstamDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<UstamDbContext>();

            // BURAYI KENDİ CONNECTION STRING'İNE GÖRE DÜZENLE
            optionsBuilder.UseSqlServer("Server=DESKTOP-8BNMHPL\\SQLEXPRESS;Database=UstamDb;Trusted_Connection=True;TrustServerCertificate=True;");

            return new UstamDbContext(optionsBuilder.Options);
        }
    }
}
