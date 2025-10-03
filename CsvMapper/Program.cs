using CsvMapper.Data;
using CsvMapper.Forms;
using CsvMapper.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CsvMapper
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            var services = new ServiceCollection();

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlite("Data Source=CsvMapper.db");
            });

            services.AddTransient<MapService>();

            services.AddTransient<DestinationDbService>();

            services.AddTransient<FormMain>();

            var serviceProvider = services.BuildServiceProvider();

            var mainForm = serviceProvider.GetRequiredService<FormMain>();
            Application.Run(mainForm);
        }
    }
}