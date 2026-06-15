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

namespace GroomingSalon.Controls
{
    /// <summary>
    /// Логика взаимодействия для PetsEditControl.xaml
    /// </summary>
    public partial class PetsEditControl : UserControl
    {
        private Pets _editingPet;
        private int? _forcedClientId;

        public PetsEditControl(Pets pet = null)
        {
            InitializeComponent();
            _editingPet = pet ?? new Pets();
            LoadClients();
            LoadData();
        }

        public PetsEditControl(int clientId) : this(null)
        {
            _forcedClientId = clientId;
            if (_forcedClientId.HasValue)
                cmbClient.SelectedValue = _forcedClientId.Value;
        }

        private void LoadClients()
        {
            var clients = DBClass.connect.Clients.OrderBy(c => c.FullName).ToList();
            cmbClient.ItemsSource = clients;
            cmbClient.DisplayMemberPath = "FullName";
            cmbClient.SelectedValuePath = "Id";
        }

        private void LoadData()
        {
            if (_editingPet.Id != 0)
            {
                cmbClient.SelectedValue = _editingPet.ClientId;
                tbName.Text = _editingPet.Name;
                cmbAnimalType.Text = _editingPet.AnimalType;
                tbBreed.Text = _editingPet.Breed;
                tbSpecialMarks.Text = _editingPet.SpecialMarks;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbClient.SelectedValue == null || string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Выберите владельца и укажите кличку");
                return;
            }

            _editingPet.ClientId = (int)cmbClient.SelectedValue;
            _editingPet.Name = tbName.Text.Trim();
            _editingPet.AnimalType = (cmbAnimalType.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Другое";
            _editingPet.Breed = tbBreed.Text.Trim();
            _editingPet.SpecialMarks = tbSpecialMarks.Text.Trim();

            if (_editingPet.Id == 0)
                DBClass.connect.Pets.Add(_editingPet);
            DBClass.connect.SaveChanges();

            MessageBox.Show("Питомец сохранён");
            ((Window)this.Parent).Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            ((Window)this.Parent).Close();
        }
    }
}
