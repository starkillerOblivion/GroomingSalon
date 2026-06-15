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

namespace GroomingSalon.Pages
{
    /// <summary>
    /// Логика взаимодействия для SchedulePage.xaml
    /// </summary>
    public partial class SchedulePage : Page
    {
        private string _role;
        private int? _masterId;
        private int _userId;

        public SchedulePage(string role, int? masterId, int? clientId, int userId)
        {
            InitializeComponent();
            _role = role;
            _masterId = masterId;
            _userId = userId;
            this.Loaded += SchedulePage_Loaded;
        }

        private void SchedulePage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadMasters();
            dpDateFrom.SelectedDate = DateTime.Today;
            dpDateTo.SelectedDate = DateTime.Today.AddDays(7);
            LoadAppointments();
        }

        private void LoadMasters()
        {
            var mastersList = DBClass.connect.Masters.Where(m => m.IsActive == true).ToList();
            var filterList = new System.Collections.Generic.List<dynamic>();
            filterList.Add(new { Id = -1, FullName = "Все мастера" });
            foreach (var m in mastersList)
                filterList.Add(new { m.Id, m.FullName });

            cmbMasterFilter.ItemsSource = filterList;
            cmbMasterFilter.DisplayMemberPath = "FullName";
            cmbMasterFilter.SelectedValuePath = "Id";

            if (_role == "Мастер" && _masterId.HasValue)
            {
                cmbMasterFilter.SelectedValue = _masterId.Value;
                cmbMasterFilter.IsEnabled = false;
            }
            else
            {
                cmbMasterFilter.SelectedValue = -1;
            }
        }

        private void LoadAppointments()
        {
            DataBase.AppointmentStatusUpdater.UpdatePastAppointments();
            if (dpDateFrom.SelectedDate == null || dpDateTo.SelectedDate == null) return;

            DateTime startDate = dpDateFrom.SelectedDate.Value.Date;
            DateTime endDate = dpDateTo.SelectedDate.Value.Date.AddDays(1); 

            int? selectedMasterId = null;
            if (cmbMasterFilter.SelectedValue != null && (int)cmbMasterFilter.SelectedValue != -1)
                selectedMasterId = (int)cmbMasterFilter.SelectedValue;

            var query = DBClass.connect.Appointments
                .Where(a => a.StartTime >= startDate && a.StartTime < endDate && a.StatusId != 3);

            if (selectedMasterId.HasValue)
                query = query.Where(a => a.MasterId == selectedMasterId.Value);

            var list = query.ToList().Select(a => new
            {
                a.Id,
                StartTime = a.StartTime,
                ClientFullName = a.Clients?.FullName ?? "Не указан",
                PetName = a.Pets?.Name ?? "Не указан",
                ServiceName = a.Services?.Name ?? "Не указана",
                MasterFullName = a.Masters?.FullName ?? "Не указан",
                StatusName = a.AppointmentStatuses?.StatusName ?? "Не указан"
            }).OrderBy(a => a.StartTime).ToList();

            dgAppointments.ItemsSource = list;
        }

        private void DpDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadAppointments();
        }

        private void CmbMasterFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadAppointments();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadAppointments();
        }
        private void BtnToday_Click(object sender, RoutedEventArgs e)
        {
            dpDateFrom.SelectedDate = DateTime.Today;
            dpDateTo.SelectedDate = DateTime.Today;
        }

        private void BtnWeek_Click(object sender, RoutedEventArgs e)
        {
            dpDateFrom.SelectedDate = DateTime.Today;
            dpDateTo.SelectedDate = DateTime.Today.AddDays(6);
        }

        private void BtnMonth_Click(object sender, RoutedEventArgs e)
        {
            dpDateFrom.SelectedDate = DateTime.Today;
            dpDateTo.SelectedDate = DateTime.Today.AddMonths(1).AddDays(-1);
        }
        private void BtnCancelApp_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            var app = DBClass.connect.Appointments.Find(id);
            if (app == null) return;

            if (app.StatusId != 1) 
            {
                MessageBox.Show("Можно отменить только запланированную запись.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadAppointments(); 
                return;
            }

            if (_role == "Мастер" && app.MasterId != _masterId)
            {
                MessageBox.Show("Вы можете отменять только свои записи.", "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Отменить запись на {app.StartTime:dd.MM.yyyy HH:mm}?",
                "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                app.StatusId = 3;
                DBClass.connect.SaveChanges();
                LoadAppointments();
            }
        }

        private void BtnReschedule_Click(object sender, RoutedEventArgs e)
        {
            int appointmentId = (int)((Button)sender).Tag;
            var appointment = DBClass.connect.Appointments.Find(appointmentId);
            if (appointment == null) return;

            if (appointment.StatusId != 1)
            {
                MessageBox.Show("Можно перенести только запланированную запись.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadAppointments();
                return;
            }

            if (appointment == null) return;

            if (_role == "Мастер" && appointment.MasterId != _masterId)
            {
                MessageBox.Show("Вы можете переносить только свои записи.", "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new Window
            {
                Title = "Перенос записи",
                Width = 400,
                Height = 330,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ResizeMode = ResizeMode.NoResize
            };

            var panel = new StackPanel { Margin = new Thickness(15) };

            var tbDateLabel = new TextBlock { Text = "Новая дата:", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 10, 0, 5) };
            var dpNewDate = new DatePicker { SelectedDate = appointment.StartTime.Date, Margin = new Thickness(0, 0, 0, 10) };
            var tbTimeLabel = new TextBlock { Text = "Новое время:", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 10, 0, 5) };
            var cmbNewTime = new ComboBox { Margin = new Thickness(0, 0, 0, 10), IsEnabled = false };
            var tbError = new TextBlock { Foreground = System.Windows.Media.Brushes.Red, Margin = new Thickness(0, 5, 0, 0) };

            var btnSave = new Button { Content = "✅ Перенести", Width = 120, Margin = new Thickness(0, 10, 10, 0) };
            var btnCancel = new Button { Content = "❌ Отмена", Width = 120, Margin = new Thickness(10, 10, 0, 0) };
            var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
            buttonPanel.Children.Add(btnSave);
            buttonPanel.Children.Add(btnCancel);

            panel.Children.Add(tbDateLabel);
            panel.Children.Add(dpNewDate);
            panel.Children.Add(tbTimeLabel);
            panel.Children.Add(cmbNewTime);
            panel.Children.Add(tbError);
            panel.Children.Add(buttonPanel);
            dialog.Content = panel;

            void UpdateFreeSlots()
            {
                if (dpNewDate.SelectedDate == null) return;
                DateTime date = dpNewDate.SelectedDate.Value;
                DateTime nextDay = date.AddDays(1);
                int masterId = appointment.MasterId;

                var schedule = DBClass.connect.MasterWorkSchedules
                    .FirstOrDefault(ws => ws.MasterId == masterId && ws.DayOfWeek == (int)date.DayOfWeek);
                if (schedule == null)
                {
                    cmbNewTime.ItemsSource = null;
                    cmbNewTime.IsEnabled = false;
                    return;
                }

                TimeSpan start = schedule.StartTime;
                TimeSpan end = schedule.EndTime;

                var busyList = DBClass.connect.Appointments
                    .Where(a => a.MasterId == masterId &&
                                a.StartTime >= date &&
                                a.StartTime < nextDay &&
                                a.StatusId != 3 &&
                                a.Id != appointmentId)
                    .Select(a => new { a.StartTime, a.ServiceDurationAtMoment })
                    .ToList();

                var busy = busyList.Select(b => new
                {
                    Start = b.StartTime.TimeOfDay,
                    Duration = b.ServiceDurationAtMoment
                }).ToList();

                List<TimeSpan> slots = new List<TimeSpan>();
                for (TimeSpan t = start; t < end; t = t.Add(TimeSpan.FromMinutes(30)))
                {
                    bool free = true;
                    foreach (var b in busy)
                    {
                        if (t >= b.Start && t < b.Start.Add(TimeSpan.FromMinutes(b.Duration)))
                        {
                            free = false;
                            break;
                        }
                    }
                    if (free && date.Date == DateTime.Today.Date && t < DateTime.Now.TimeOfDay)
                        free = false;
                    if (free) slots.Add(t);
                }

                cmbNewTime.ItemsSource = slots.Select(ts => ts.ToString(@"hh\:mm")).ToList();
                cmbNewTime.IsEnabled = slots.Any();
            }

            dpNewDate.SelectedDateChanged += (s, ev) => UpdateFreeSlots();
            btnSave.Click += (s, ev) =>
            {
                if (dpNewDate.SelectedDate == null || cmbNewTime.SelectedItem == null)
                {
                    tbError.Text = "Выберите дату и время.";
                    return;
                }
                DateTime newStart = dpNewDate.SelectedDate.Value.Add(TimeSpan.Parse(cmbNewTime.SelectedItem.ToString()));
                if (newStart < DateTime.Now)
                {
                    tbError.Text = "Нельзя перенести на прошедшее время.";
                    return;
                }

                bool isBusy = DBClass.connect.Appointments.Any(a =>
                    a.MasterId == appointment.MasterId &&
                    a.StartTime == newStart &&
                    a.StatusId != 3 &&
                    a.Id != appointmentId);
                if (isBusy)
                {
                    tbError.Text = "Это время уже занято.";
                    return;
                }

                appointment.StartTime = newStart;
                appointment.StatusId = 4;
                DBClass.connect.SaveChanges();
                MessageBox.Show("Запись успешно перенесена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                dialog.Close();
                LoadAppointments(); 
            };
            btnCancel.Click += (s, ev) => dialog.Close();

            UpdateFreeSlots(); 
            dialog.ShowDialog();
        }
    }
}
