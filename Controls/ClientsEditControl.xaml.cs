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
    /// Логика взаимодействия для ClientsEditControl.xaml
    /// </summary>
    public partial class ClientsEditControl : UserControl
    {
        private Clients _editingClient;

        public ClientsEditControl(Clients client = null)
        {
            InitializeComponent();
            _editingClient = client ?? new Clients();

            if (client != null)
            {
                tbFullName.Text = client.FullName;
                tbPhone.Text = client.Phone;
                tbEmail.Text = client.Email;
                tbAddress.Text = client.Address;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbFullName.Text))
            {
                MessageBox.Show("Введите ФИО клиента");
                return;
            }
            if (string.IsNullOrWhiteSpace(tbPhone.Text))
            {
                MessageBox.Show("Введите телефон клиента");
                return;
            }

            bool phoneExists = DBClass.connect.Clients.Any(c => c.Phone == tbPhone.Text.Trim() && c.Id != _editingClient.Id);
            if (phoneExists)
            {
                MessageBox.Show("Клиент с таким телефоном уже существует");
                return;
            }

            _editingClient.FullName = tbFullName.Text.Trim();
            _editingClient.Phone = tbPhone.Text.Trim();
            _editingClient.Email = string.IsNullOrWhiteSpace(tbEmail.Text) ? null : tbEmail.Text.Trim();
            _editingClient.Address = string.IsNullOrWhiteSpace(tbAddress.Text) ? null : tbAddress.Text.Trim();
            _editingClient.RegistrationDate = DateTime.Now;

            if (_editingClient.Id == 0)
            {
                DBClass.connect.Clients.Add(_editingClient);
            }
            DBClass.connect.SaveChanges();

            MessageBox.Show("Клиент сохранён");
            ((Window)this.Parent).Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            ((Window)this.Parent).Close();
        }
    }
}
