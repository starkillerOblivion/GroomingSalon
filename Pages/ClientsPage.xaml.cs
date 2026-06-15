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
    /// Логика взаимодействия для ClientsPage.xaml
    /// </summary>
    public partial class ClientsPage : Page
    {
        private List<Clients> allClients;
        private string _role;

        public ClientsPage(string role, int? masterId, int? clientId, int userId)
        {
            InitializeComponent();
            _role = role;

            bool isAdmin = (_role == "Администратор");
            btnAdd.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            btnEdit.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            btnDelete.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;

            LoadClients();
        }

        private void LoadClients()
        {
            allClients = DBClass.connect.Clients.OrderBy(c => c.FullName).ToList();
            dgClients.ItemsSource = allClients;
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string text = tbSearch.Text.Trim();
            if (text.Length > 0)
            {
                var searched = allClients.Where(c => c.FullName.ToLower().Contains(text) || c.Phone.ToLower().Contains(text)).ToList();
                dgClients.ItemsSource = searched;
            }
            else dgClients.ItemsSource = allClients;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var win = new Window { Title = "Новый клиент", Width = 400, Height = 420, Content = new ClientsEditControl() };
            win.ShowDialog();
            LoadClients();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgClients.SelectedItem is Clients c)
            {
                var win = new Window { Title = "Редактирование", Width = 400, Height = 420, Content = new ClientsEditControl(c) };
                win.ShowDialog();
                LoadClients();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgClients.SelectedItem is Clients c)
            {
                if (c.UserId.HasValue)
                {
                    MessageBox.Show("Нельзя удалить клиента, который зарегистрирован в системе. Только деактивировать.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (MessageBox.Show("Удалить клиента? Это удалит всех его питомцев и все их записи.",
                                    "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    var pets = DBClass.connect.Pets.Where(p => p.ClientId == c.Id).ToList();
                    foreach (var pet in pets)
                    {
                        var appointments = DBClass.connect.Appointments.Where(a => a.PetId == pet.Id).ToList();
                        foreach (var app in appointments)
                        {
                            DBClass.connect.Appointments.Remove(app);
                        }
                        DBClass.connect.Pets.Remove(pet);
                    }
                    DBClass.connect.Clients.Remove(c);
                    DBClass.connect.SaveChanges();
                    LoadClients();
                }
            }
            else
            {
                MessageBox.Show("Выберите клиента для удаления");
            }
        }

        private void dgClients_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgClients.SelectedItem is Clients selectedClient)
            {
                var pets = DBClass.connect.Pets.Where(p => p.ClientId == selectedClient.Id).ToList();
                dgPets.ItemsSource = pets;
            }
            else
            {
                dgPets.ItemsSource = null;
            }
        }
    }
}
