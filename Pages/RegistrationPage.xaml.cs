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
    /// Логика взаимодействия для RegistrationPage.xaml
    /// </summary>
    public partial class RegistrationPage : Page
    {
        public RegistrationPage()
        {
            InitializeComponent();
        }
        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbFullName.Text))
            {
                tbError.Text = "Введите ФИО";
                return;
            }
            if (string.IsNullOrWhiteSpace(tbPhone.Text))
            {
                tbError.Text = "Введите телефон";
                return;
            }
            if (string.IsNullOrWhiteSpace(tbLogin.Text))
            {
                tbError.Text = "Введите логин";
                return;
            }
            if (string.IsNullOrWhiteSpace(pbPassword.Password))
            {
                tbError.Text = "Введите пароль";
                return;
            }
            if (pbPassword.Password != pbPasswordConfirm.Password)
            {
                tbError.Text = "Пароли не совпадают";
                return;
            }
            if (!IsValidLoginFormat(tbLogin.Text.Trim()))
            {
                tbError.Text = "Логин должен быть номером телефона или адресом электронной почты";
                return;
            }
            try
            {
                if (DBClass.connect.Users.Any(u => u.Login == tbLogin.Text.Trim()))
                {
                    tbError.Text = "Логин уже занят";
                    return;
                }
                if (DBClass.connect.Clients.Any(c => c.Phone == tbPhone.Text.Trim()))
                {
                    tbError.Text = "Клиент с таким телефоном уже зарегистрирован";
                    return;
                }

                var user = new Users
                {
                    Login = tbLogin.Text.Trim(),
                    PasswordHash = pbPassword.Password, 
                    MasterId = null 
                };
                DBClass.connect.Users.Add(user);
                DBClass.connect.SaveChanges();

                var client = new Clients
                {
                    FullName = tbFullName.Text.Trim(),
                    Phone = tbPhone.Text.Trim(),
                    Email = string.IsNullOrWhiteSpace(tbEmail.Text) ? null : tbEmail.Text.Trim(),
                    Address = string.IsNullOrWhiteSpace(tbAddress.Text) ? null : tbAddress.Text.Trim(),
                    RegistrationDate = DateTime.Now,
                    UserId = user.Id  
                };
                DBClass.connect.Clients.Add(client);
                DBClass.connect.SaveChanges();

                MessageBox.Show("Регистрация успешна! Теперь вы можете войти.",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService?.Navigate(new LoginPage());
            }
            catch (Exception ex)
            {
                tbError.Text = $"Ошибка: {ex.Message}";
            }
        }
        private bool IsValidLoginFormat(string login)
        {
            if (string.IsNullOrWhiteSpace(login))
                return false;
            if (login.Contains("@"))
                return true;
            return Regex.IsMatch(login, @"^[\+\d\s\-\(\)]+$") && login.Length >= 5;
        }
        private void GoToLogin_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new LoginPage());
        }
    }
}
