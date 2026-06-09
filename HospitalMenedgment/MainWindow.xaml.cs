using HospitalMenedgment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HospitalMenedgment
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
       private readonly DemoHospitalContext _context;
        public MainWindow()
        {
            InitializeComponent();
            App.mainFrame = MainFrame;
            //App.mainFrame.Navigate(new MainPage());

            var optionsBuilder = new DbContextOptionsBuilder<DemoHospitalContext>();
            string connectionString = App.Configuration.GetConnectionString("DemoHospitalDb");
            optionsBuilder.UseSqlServer(connectionString);

            _context = new DemoHospitalContext(optionsBuilder.Options);
           
        }
    
        private async Task CheckPassLog()
        {
            string pass = Pass.Password;
            string login = Login.Text;
            bool isDoctorAcc = await _context.DoctorsAccounts.AnyAsync(x => x.Password == pass && x.Login == login);
            if(isDoctorAcc)
            {
                App.mainFrame.Navigate(new MainPage());
            }
        }
        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            await CheckPassLog();
        }
    }
}