using GroomingSalon.DataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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

namespace GroomingSalon.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
            tbLogin.Text = "";
            pbPassword.Password = "";
            tbError.Text = "";
        }
        private bool IsValidLoginFormat(string login)
        {
            if (string.IsNullOrWhiteSpace(login))
                return false;
            if (login.Contains("@"))
                return true;
            return Regex.IsMatch(login, @"^[\+\d\s\-\(\)]+$") && login.Length >= 5;
        }
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = tbLogin.Text.Trim();
            string password = pbPassword.Password;
            if (!IsValidLoginFormat(login))
            {
                tbError.Text = "Логин должен быть номером телефона или адресом электронной почты";
                return;
            }
            var user = DBClass.connect.Users.FirstOrDefault(u => u.Login == login && u.PasswordHash == password);
            if (user == null)
            {
                tbError.Text = "Неверный логин или пароль";
                return;
            }

            string roleName;
            int? masterId = null;
            int? clientId = null;

            var master = DBClass.connect.Masters.FirstOrDefault(m => m.UserId == user.Id);
            if (user.MasterId != null)
            {
                roleName = "Мастер";
                masterId = user.MasterId;
            }
            else
            {
                var client = DBClass.connect.Clients.FirstOrDefault(c => c.UserId == user.Id);
                if (client != null)
                {
                    roleName = "Клиент";
                    clientId = client.Id;
                }
                else
                {
                    roleName = "Администратор";
                }
            }

            int userId = user.Id;

            var mainWindow = Application.Current.MainWindow as MainWindow;
            mainWindow?.SetUser(roleName, masterId, clientId, userId);
            mainWindow?.NavigateToPage(new AppointmentPage(roleName, masterId, clientId, userId));
        }

        private void GoToRegistration_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new RegistrationPage());
        }
    }
}
