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
    /// Логика взаимодействия для ServiceEditControl.xaml
    /// </summary>
    public partial class ServiceEditControl : UserControl
    {
        private Services _editingService;

        public ServiceEditControl(Services service = null)
        {
            InitializeComponent();
            _editingService = service ?? new Services();

            if (service != null)
            {
                tbName.Text = service.Name;
                tbDuration.Text = service.DurationMin.ToString();
                tbPrice.Text = service.Price.ToString("F2");
                tbDescription.Text = service.Description;
                chkIsActive.IsChecked = service.IsActive;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Введите название услуги");
                return;
            }
            if (!int.TryParse(tbDuration.Text, out int duration) || duration <= 0)
            {
                MessageBox.Show("Длительность должна быть положительным целым числом");
                return;
            }
            if (!decimal.TryParse(tbPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Цена должна быть неотрицательным числом");
                return;
            }

            _editingService.Name = tbName.Text.Trim();
            _editingService.DurationMin = duration;
            _editingService.Price = price;
            _editingService.Description = tbDescription.Text?.Trim();
            _editingService.IsActive = chkIsActive.IsChecked == true;

            if (_editingService.Id == 0)
            {
                DBClass.connect.Services.Add(_editingService);
            }
            DBClass.connect.SaveChanges();

            MessageBox.Show("Услуга сохранена");
            ((Window)this.Parent).Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            ((Window)this.Parent).Close();
        }
    }
}
