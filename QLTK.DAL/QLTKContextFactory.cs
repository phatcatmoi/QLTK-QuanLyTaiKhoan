
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace QLTK.DAL
{
    public class QLTKContextFactory
        : IDesignTimeDbContextFactory<QLTKContext>
    {
        public QLTKContext CreateDbContext(string[] args)
        {
            var optionsBuilder =
                new DbContextOptionsBuilder<QLTKContext>();

            string connectionString =
                "Server=localhost\\SQLEXPRESS;" +
                "Database=TestQLTK;" +
                "Trusted_Connection=True;" +
                "TrustServerCertificate=True;";

            optionsBuilder.UseSqlServer(connectionString);

            return new QLTKContext(optionsBuilder.Options);
        }
    }
}
