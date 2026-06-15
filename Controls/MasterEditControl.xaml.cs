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
    /// Логика взаимодействия для MasterEditControl.xaml
    /// </summary>
    public partial class MasterEditControl : UserControl
    {
        private Masters _editingMaster;

        public MasterEditControl(Masters master = null)
        {
            InitializeComponent();
            _editingMaster = master ?? new Masters();

            if (master != null)
            {
                tbFullName.Text = master.FullName;
                tbSpecialization.Text = master.Specialization;
                tbPhone.Text = master.Phone;
                chkIsActive.IsChecked = master.IsActive;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbFullName.Text))
            {
                MessageBox.Show("Введите ФИО");
                return;
            }
            if (string.IsNullOrWhiteSpace(tbPhone.Text))
            {
                MessageBox.Show("Введите телефон");
                return;
            }

            _editingMaster.FullName = tbFullName.Text.Trim();
            _editingMaster.Specialization = tbSpecialization.Text?.Trim();
            _editingMaster.Phone = tbPhone.Text.Trim();
            _editingMaster.IsActive = chkIsActive.IsChecked == true;

            if (_editingMaster.Id == 0)
                DBClass.connect.Masters.Add(_editingMaster);
            DBClass.connect.SaveChanges();

            MessageBox.Show("Мастер сохранён");
            ((Window)this.Parent).Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            ((Window)this.Parent).Close();
        }
    }
}
