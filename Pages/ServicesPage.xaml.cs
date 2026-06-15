using GroomingSalon.DataBase;
using System;
using System.Collections.Generic;
using System.Linq;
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
using GroomingSalon.Controls;


namespace GroomingSalon.Pages
{
    /// <summary>
    /// Логика взаимодействия для ServicesPage.xaml
    /// </summary>
    public partial class ServicesPage : Page
    {
        private List<Services> allServices;

        public ServicesPage(string role, int? masterId, int? clientId, int userId)
        {
            InitializeComponent();
            if (role != "Администратор")
            {
                MessageBox.Show("Доступ запрещён");
                return;
            }
            LoadServices();
        }

        private void LoadServices()
        {
            allServices = DBClass.connect.Services.OrderBy(s => s.Name).ToList();
            dgServices.ItemsSource = allServices;
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string text = tbSearch.Text.Trim();
            if (text.Length > 0)
                dgServices.ItemsSource = allServices.Where(s => s.Name.ToLower().Contains(text.ToLower())).ToList();
            else
                dgServices.ItemsSource = allServices;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var win = new Window { Title = "Новая услуга", Width = 500, Height = 450 };
            win.Content = new ServiceEditControl(null);
            win.ShowDialog();
            LoadServices();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgServices.SelectedItem is Services service)
            {
                var win = new Window { Title = "Редактирование услуги", Width = 500, Height = 450 };
                win.Content = new ServiceEditControl(service);
                win.ShowDialog();
                LoadServices();
            }
            else
                MessageBox.Show("Выберите услугу");
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgServices.SelectedItem is Services service) 
            {
                bool hasAppointments = DBClass.connect.Appointments.Any(a => a.ServiceId == service.Id);
                if (hasAppointments)
                {
                    var result = MessageBox.Show(
                        "Услуга использовалась в записях. Сделать её неактивной (скрыть из списка)?\n" +
                        "Физическое удаление невозможно из-за связанных записей.",
                        "Подтверждение", MessageBoxButton.YesNo);
                    if (result == MessageBoxResult.Yes)
                    {
                        service.IsActive = false;
                        DBClass.connect.SaveChanges();
                        LoadServices();
                        MessageBox.Show("Услуга деактивирована");
                    }
                }
                else
                {
                    if (MessageBox.Show($"Удалить услугу '{service.Name}'?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        DBClass.connect.Services.Remove(service);
                        DBClass.connect.SaveChanges();
                        LoadServices();
                    }
                }
            }
            else
                MessageBox.Show("Выберите услугу");
        }
    }
}
