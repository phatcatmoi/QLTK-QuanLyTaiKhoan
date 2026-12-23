
using Microsoft.Extensions.DependencyInjection;
using QLTK.DAL;
using QLTK.BLL.Services;

namespace QLTK.BLL
{
    public static class BLLRegistration
    {
        public static IServiceCollection AddBLL(
            this IServiceCollection services,
            string connectionString)
        {
            services.AddDAL(connectionString);

            services.AddScoped<TaiKhoanService>();
            services.AddScoped<GiaoDichService>();

            return services;
        }
    }
}
