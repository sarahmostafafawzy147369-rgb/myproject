using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp15.Data;

namespace WpfApp15
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrEmpty(txt_name.Text) || string.IsNullOrEmpty(txt_pass.Password))
            {
                MessageBox.Show("Please enter both username and password.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            using (var db = new MyDbcontext())
            {
                var checkuser = db.User.FirstOrDefault(t => t.Name == txt_name.Text && t.Password == txt_pass.Password);
                if (checkuser == null)
                {
                    MessageBox.Show("User Not found");
                    return;
                }
                if (checkuser.Role == "Admin")
                {
                    AdminWindow adminWindow = new AdminWindow();
                    adminWindow.Show();

                }
                if (checkuser.Role == "Employee")
                {
                    CustomerWindow customerWindow = new CustomerWindow(checkuser);
                    customerWindow.Show();
                    this.Close();

                }
            }
        }
    }
}