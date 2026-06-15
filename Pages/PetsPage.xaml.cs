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
using GroomingSalon.Controls;
using System.Windows.Shapes;

namespace GroomingSalon.Pages
{
    /// <summary>
    /// Логика взаимодействия для PetsPage.xaml
    /// </summary>
    public partial class PetsPage : Page
    {
        private string _role;
        private List<Pets> allPets;
        private List<Clients> clients;

        public PetsPage(string role, int? masterId, int? clientId, int userId)
        {
            InitializeComponent();
            _role = role;

            bool isAdmin = (_role == "Администратор");
            btnAdd.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            btnEdit.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            btnDelete.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;

            LoadClients();
            LoadPets();
        }

        private void LoadClients()
        {
            clients = DBClass.connect.Clients.OrderBy(c => c.FullName).ToList();

            var clientList = new List<dynamic>();
            clientList.Add(new { Id = -1, FullName = "Все клиенты" });
            foreach (var c in clients)
                clientList.Add(new { c.Id, c.FullName });

            cmbClientFilter.ItemsSource = clientList;
            cmbClientFilter.DisplayMemberPath = "FullName";
            cmbClientFilter.SelectedValuePath = "Id";
            cmbClientFilter.SelectedIndex = 0; 
        }

        private void LoadPets()
        {
            if (cmbClientFilter.ItemsSource == null) return;

            var query = DBClass.connect.Pets.AsQueryable();

            object selectedValue = cmbClientFilter.SelectedValue;
            if (selectedValue != null && selectedValue is int selectedClientId && selectedClientId != -1)
            {
                query = query.Where(p => p.ClientId == selectedClientId);
            }

            if (cmbAnimalTypeFilter.SelectedItem is ComboBoxItem selectedType &&
                selectedType.Content.ToString() != "Все типы")
            {
                string animalType = selectedType.Content.ToString();
                query = query.Where(p => p.AnimalType == animalType);
            }

            allPets = query.ToList();

            var petsWithOwner = allPets.Select(p => new
            {
                p.Id,
                p.Name,
                p.AnimalType,
                p.Breed,
                p.SpecialMarks,
                OwnerName = DBClass.connect.Clients.FirstOrDefault(c => c.Id == p.ClientId)?.FullName ?? "Не указан"
            }).ToList();

            dgPets.ItemsSource = petsWithOwner;
        }

        private void CmbClientFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadPets();
            tbSearch.Text = "";
        }

        private void CmbAnimalTypeFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadPets();
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string text = tbSearch.Text.Trim();
            var currentSource = dgPets.ItemsSource as IEnumerable<dynamic>;
            if (currentSource == null) return;

            if (text.Length > 0)
            {
                var filtered = currentSource.Where(p => p.Name.ToLower().Contains(text.ToLower())).ToList();
                dgPets.ItemsSource = filtered;
            }
            else
            {
                var restored = allPets.Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.AnimalType,
                    p.Breed,
                    p.SpecialMarks,
                    OwnerName = DBClass.connect.Clients.FirstOrDefault(c => c.Id == p.ClientId)?.FullName ?? "Не указан"
                }).ToList();
                dgPets.ItemsSource = restored;
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var win = new Window { Title = "Новый питомец", Width = 450, Height = 400 };
            win.Content = new PetsEditControl(null);
            win.ShowDialog();
            LoadPets();
            LoadClients();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgPets.SelectedItem != null)
            {
                int selectedId = (int)dgPets.SelectedValue;
                var pet = DBClass.connect.Pets.Find(selectedId);
                if (pet != null)
                {
                    var win = new Window { Title = "Редактирование питомца", Width = 450, Height = 400 };
                    win.Content = new PetsEditControl(pet);
                    win.ShowDialog();
                    LoadPets();
                }
                else
                    MessageBox.Show("Питомец не найден");
            }
            else
                MessageBox.Show("Выберите питомца для редактирования");
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgPets.SelectedItem != null)
            {
                int selectedId = (int)dgPets.SelectedValue;
                var pet = DBClass.connect.Pets.Find(selectedId);
                if (pet != null)
                {
                    bool hasAppointments = DBClass.connect.Appointments.Any(a => a.PetId == pet.Id);
                    if (hasAppointments)
                    {
                        MessageBox.Show("Нельзя удалить питомца, у которого есть записи. Сначала удалите или перенесите записи.",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (MessageBox.Show($"Удалить питомца '{pet.Name}'?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        DBClass.connect.Pets.Remove(pet);
                        DBClass.connect.SaveChanges();
                        LoadPets();
                    }
                }
            }
            else
                MessageBox.Show("Выберите питомца для удаления");
        }
    }
}
