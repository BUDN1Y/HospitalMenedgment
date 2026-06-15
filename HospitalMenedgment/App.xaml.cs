using HospitalMenedgment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace HospitalMenedgment
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static  Frame mainFrame { get; set; }

        public static IConfiguration Configuration { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            Configuration = builder.Build();
        }

        public static DemoHospitalContext CreateDbContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<DemoHospitalContext>();
            string connectionString = Configuration.GetConnectionString("DemoHospitalDb");
            optionsBuilder.UseSqlServer(connectionString);

            return new DemoHospitalContext(optionsBuilder.Options);
        }
    }

}
