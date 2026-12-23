using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QLTK.BLL;
using QLTK.BLL.Services;

namespace QLTK.GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            string connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new Exception("Không tìm thấy chuỗi kết nối database.");

            var services = new ServiceCollection();

            services.AddBLL(connectionString);

            // Đăng ký Form1 để DI tự truyền các Service vào Form
            services.AddTransient<Form1>();

            using ServiceProvider serviceProvider =
                services.BuildServiceProvider();

            Application.Run(serviceProvider.GetRequiredService<Form1>());
        }
    }
}