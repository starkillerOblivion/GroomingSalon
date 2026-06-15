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
    /// Логика взаимодействия для MastersPage.xaml
    /// </summary>
    public partial class MastersPage : Page
    {
        private List<Masters> allMasters;
        private List<MasterWorkSchedules> currentSchedule;
        private List<MasterUnavailability> currentUnavail;

        public MastersPage(string role, int? masterId, int? clientId, int userId)
        {
            InitializeComponent();
            if (role != "Администратор")
            {
                MessageBox.Show("Доступ запрещён");
                return;
            }
            LoadMasters();
            LoadScheduleCombo();
            LoadUnavailCombo();
        }

        private void LoadMasters()
        {
            allMasters = DBClass.connect.Masters.OrderBy(m => m.FullName).ToList();
            dgMasters.ItemsSource = allMasters;
        }

        private void LoadScheduleCombo()
        {
            cmbMasterSchedule.ItemsSource = allMasters;
            cmbMasterSchedule.DisplayMemberPath = "FullName";
            cmbMasterSchedule.SelectedValuePath = "Id";
        }

        private void LoadUnavailCombo()
        {
            cmbMasterUnavail.ItemsSource = allMasters;
            cmbMasterUnavail.DisplayMemberPath = "FullName";
            cmbMasterUnavail.SelectedValuePath = "Id";
        }

        private void BtnAddMaster_Click(object sender, RoutedEventArgs e)
        {
            var win = new Window { Title = "Новый мастер", Width = 400, Height = 400 };
            win.Content = new MasterEditControl(null);
            win.ShowDialog();
            LoadMasters();
            LoadScheduleCombo();
            LoadUnavailCombo();
        }

        private void BtnEditMaster_Click(object sender, RoutedEventArgs e)
        {
            if (dgMasters.SelectedItem is Masters master)
            {
                var win = new Window { Title = "Редактирование мастера", Width = 400, Height = 400 };
                win.Content = new MasterEditControl(master);
                win.ShowDialog();
                LoadMasters();
                LoadScheduleCombo();
                LoadUnavailCombo();
            }
            else
                MessageBox.Show("Выберите мастера для редактирования");
        }

        private void BtnDeleteMaster_Click(object sender, RoutedEventArgs e)
        {
            if (dgMasters.SelectedItem is Masters master) 
            {
                bool hasAnyAppointments = DBClass.connect.Appointments.Any(a => a.MasterId == master.Id);
                if (hasAnyAppointments)
                {
                    var result = MessageBox.Show(
                        "У мастера есть записи в истории. Удаление невозможно.\n" +
                        "Сделать мастера неактивным (скрыть из списка)?",
                        "Подтверждение", MessageBoxButton.YesNo);
                    if (result == MessageBoxResult.Yes)
                    {
                        master.IsActive = false;
                        DBClass.connect.SaveChanges();
                        LoadMasters();
                        LoadScheduleCombo();
                        LoadUnavailCombo();
                        MessageBox.Show("Мастер деактивирован");
                    }
                    return;
                }

                if (MessageBox.Show($"Удалить мастера '{master.FullName}'?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    DBClass.connect.Masters.Remove(master);
                    DBClass.connect.SaveChanges();
                    LoadMasters();
                    LoadScheduleCombo();
                    LoadUnavailCombo();
                }
            }
            else
                MessageBox.Show("Выберите мастера для удаления");
        }

        private void CmbMasterSchedule_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbMasterSchedule.SelectedValue != null)
            {
                int masterId = (int)cmbMasterSchedule.SelectedValue;
                currentSchedule = DBClass.connect.MasterWorkSchedules
                    .Where(ws => ws.MasterId == masterId).ToList();
                var scheduleView = currentSchedule.Select(ws => new
                {
                    ws.DayOfWeek,
                    DayOfWeekName = GetDayName(ws.DayOfWeek),
                    ws.StartTime,
                    ws.EndTime
                }).OrderBy(s => s.DayOfWeek).ToList();
                dgSchedule.ItemsSource = scheduleView;
            }
        }

        private string GetDayName(int dow)
        {
            string[] names = { "Воскресенье", "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота" };
            return names[dow % 7];
        }

        private void BtnEditSchedule_Click(object sender, RoutedEventArgs e)
        {
            if (cmbMasterSchedule.SelectedValue == null)
            {
                MessageBox.Show("Выберите мастера");
                return;
            }
            int masterId = (int)cmbMasterSchedule.SelectedValue;
            var win = new Window { Title = "График работы", Width = 450, Height = 500 };
            win.Content = new ScheduleEditControl(masterId);
            win.ShowDialog();
            CmbMasterSchedule_SelectionChanged(null, null);
        }

        private void CmbMasterUnavail_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbMasterUnavail.SelectedValue != null)
            {
                int masterId = (int)cmbMasterUnavail.SelectedValue;
                currentUnavail = DBClass.connect.MasterUnavailability
                    .Where(u => u.MasterId == masterId).OrderBy(u => u.UnavailableDate).ToList();
                dgUnavailability.ItemsSource = currentUnavail;
            }
        }

        private void BtnAddUnavail_Click(object sender, RoutedEventArgs e)
        {
            if (cmbMasterUnavail.SelectedValue == null)
            {
                MessageBox.Show("Выберите мастера");
                return;
            }
            int masterId = (int)cmbMasterUnavail.SelectedValue;
            var win = new Window { Title = "Добавить нерабочий день", Width = 400, Height = 300 };
            win.Content = new UnavailabilityEditControl(masterId, null);
            win.ShowDialog();
            CmbMasterUnavail_SelectionChanged(null, null);
        }

        private void BtnDeleteUnavail_Click(object sender, RoutedEventArgs e)
        {
            if (dgUnavailability.SelectedItem is MasterUnavailability unavail)
            {
                if (MessageBox.Show("Удалить этот нерабочий период?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    DBClass.connect.MasterUnavailability.Remove(unavail);
                    DBClass.connect.SaveChanges();
                    CmbMasterUnavail_SelectionChanged(null, null);
                }
            }
            else
                MessageBox.Show("Выберите нерабочий день в списке");
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string text = tbSearch.Text.Trim();
            if (text.Length > 0)
                dgMasters.ItemsSource = allMasters.Where(m => m.FullName.ToLower().Contains(text.ToLower())).ToList();
            else
                dgMasters.ItemsSource = allMasters;
        }
    }
}
