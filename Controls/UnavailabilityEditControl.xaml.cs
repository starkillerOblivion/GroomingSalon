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
    /// Логика взаимодействия для UnavailabilityEditControl.xaml
    /// </summary>
    public partial class UnavailabilityEditControl : UserControl
    {
        private int _masterId;

        public UnavailabilityEditControl(int masterId, MasterUnavailability existing = null)
        {
            InitializeComponent();
            _masterId = masterId;

            if (existing != null)
            {
                dpDate.SelectedDate = existing.UnavailableDate;
                if (existing.StartTime.HasValue)
                {
                    chkWholeDay.IsChecked = false;
                    tbStartTime.Text = existing.StartTime.Value.ToString(@"hh\:mm");
                    tbEndTime.Text = existing.EndTime.Value.ToString(@"hh\:mm");
                }
                else
                {
                    chkWholeDay.IsChecked = true;
                }
            }
        }

        private void ChkWholeDay_CheckedChanged(object sender, RoutedEventArgs e)
        {
            if (spTimeRange != null)
                spTimeRange.IsEnabled = (chkWholeDay.IsChecked != true);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (dpDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату");
                return;
            }

            var unavail = new MasterUnavailability
            {
                MasterId = _masterId,
                UnavailableDate = dpDate.SelectedDate.Value
            };

            if (chkWholeDay.IsChecked == true)
            {
                unavail.StartTime = null;
                unavail.EndTime = null;
            }
            else
            {
                if (!TimeSpan.TryParse(tbStartTime.Text, out TimeSpan start) ||
                    !TimeSpan.TryParse(tbEndTime.Text, out TimeSpan end))
                {
                    MessageBox.Show("Введите корректное время (ЧЧ:ММ)");
                    return;
                }
                unavail.StartTime = start;
                unavail.EndTime = end;
            }

            DBClass.connect.MasterUnavailability.Add(unavail);
            DBClass.connect.SaveChanges();
            MessageBox.Show("Нерабочий период добавлен");
            ((Window)this.Parent).Close();
        }
    }
}
