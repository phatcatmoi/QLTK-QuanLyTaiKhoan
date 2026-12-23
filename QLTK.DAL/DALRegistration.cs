
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QLTK.DAL.Repositories;

namespace QLTK.DAL
{
    public static class DALRegistration
    {
        public static IServiceCollection AddDAL(
            this IServiceCollection services,
            string connectionString)
        {
            services.AddDbContext<QLTKContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<TaiKhoanRepository>();
            services.AddScoped<GiaoDichRepository>();

            return services;
        }
    }
}
    