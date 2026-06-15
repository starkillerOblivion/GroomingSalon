using GroomingSalon.Controls;
using GroomingSalon.DataBase;
using System;
using System.Collections.Generic;
using System.Data;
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
using System.Windows.Threading;

namespace GroomingSalon.Pages
{
    /// <summary>
    /// Логика взаимодействия для AppointmentPage.xaml
    /// </summary>
    public partial class AppointmentPage : Page
    {
        private bool _isClient = false;
        private string _role;
        private int? _masterId;
        private int? _clientId;
        private int _userId;
        private List<Clients> clients;
        private List<Services> services;
        private List<dynamic> freeSlots;
        private bool _isFirstLoad = true;
        private bool _hasShownNoMastersWarning = false;
        private bool _suppressMessages = false;

        public AppointmentPage(string role, int? masterId, int? clientId, int userId)
        {
            InitializeComponent();
            _role = role;
            _masterId = masterId;
            _clientId = clientId;
            _userId = userId;

            this.Loaded += AppointmentPage_Loaded;
        }

        private void AppointmentPage_Loaded(object sender, RoutedEventArgs e)
        {
            _suppressMessages = true;
            _isClient = (_role == "Клиент");

            if (_isClient)
            {
                LoadClientsForClient();
                cmbClients.IsEnabled = false;
                if (BtnNewClient != null)
                    BtnNewClient.Visibility = Visibility.Collapsed;
                if (BtnNewPet != null)
                    BtnNewPet.Visibility = Visibility.Visible;
            }
            else 
            {
                LoadClients(); 
                if (_role == "Мастер")
                {
                    BtnNewClient.Visibility = Visibility.Collapsed;
                }
            }

            LoadServices();
            LoadMasters();
            dpDate.SelectedDate = DateTime.Today;

            if (_isClient && borderMyAppointments != null)
                borderMyAppointments.Visibility = Visibility.Visible;

            _isFirstLoad = false;
            Dispatcher.BeginInvoke(new Action(() => { _suppressMessages = false; }), DispatcherPriority.Background);
        }
        private void LoadClientAppointments()
        {
            if (!_isClient || _clientId == null) return;
            DataBase.AppointmentStatusUpdater.UpdatePastAppointments();
            var appointments = DBClass.connect.Appointments
                .Where(a => a.ClientId == _clientId)
                .OrderByDescending(a => a.StartTime)
                .ToList()
                .Select(a => new
                {
                    a.Id,
                    StartTime = a.StartTime,
                    ServiceName = a.Services?.Name ?? "Не указана",
                    MasterName = a.Masters?.FullName ?? "Не указан",
                    StatusName = a.AppointmentStatuses?.StatusName ?? "Неизвестно",
                    Price = a.ServicePriceAtMoment
                }).ToList();

            dgMyAppointments.ItemsSource = appointments;
        }

        private void ClearForm()
        {
            tbNotes.Text = "";
            dpDate.SelectedDate = DateTime.Today;
            cmbTime.SelectedItem = null;

            if (_isClient)
            {
                if (cmbClients.SelectedValue != null)
                {
                    int clientId = (int)cmbClients.SelectedValue;
                    var pets = DBClass.connect.Pets.Where(p => p.ClientId == clientId).ToList();
                    cmbPets.ItemsSource = pets;
                    cmbPets.DisplayMemberPath = "Name";
                    cmbPets.SelectedValuePath = "Id";
                    if (pets.Any())
                        cmbPets.SelectedIndex = 0;
                }
            }
            else
            {
                if (cmbPets.ItemsSource != null && cmbPets.Items.Cast<object>().Any())
                    cmbPets.SelectedIndex = 0;
                if (cmbServices.ItemsSource != null && cmbServices.Items.Cast<object>().Any())
                    cmbServices.SelectedIndex = 0;
                LoadClients();
                LoadMasters();
            }
        }

        private void LoadClientsForClient()
        {
            try
            {
                var client = DBClass.connect.Clients.FirstOrDefault(c => c.UserId == _userId);
                if (client != null)
                {
                    var clientsList = new List<Clients> { client };
                    cmbClients.ItemsSource = clientsList;
                    cmbClients.SelectedValue = client.Id;

                    var pets = DBClass.connect.Pets.Where(p => p.ClientId == client.Id).ToList();
                    cmbPets.ItemsSource = pets;

                    if (!pets.Any() && !_suppressMessages)
                    {
                        ShowDelayedMessage("У вас нет добавленных питомцев. Добавьте питомца перед записью.",
                            "Информация", MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                if (!_suppressMessages)
                    ShowDelayedMessage($"Ошибка загрузки данных клиента: {ex.Message}", "Ошибка", MessageBoxImage.Error);
            }
        }

        private void LoadClients()
        {
            try
            {
                clients = DBClass.connect.Clients.OrderBy(c => c.FullName).ToList();
                cmbClients.ItemsSource = clients;
                cmbClients.DisplayMemberPath = "FullName";
                cmbClients.SelectedValuePath = "Id";
                if (clients.Any())
                    cmbClients.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                if (!_suppressMessages)
                    ShowDelayedMessage($"Ошибка загрузки клиентов: {ex.Message}", "Ошибка", MessageBoxImage.Error);
            }
        }

        private void LoadServices()
        {
            try
            {
                services = DBClass.connect.Services.Where(s => s.IsActive == true).ToList();
                cmbServices.ItemsSource = services;
                cmbServices.DisplayMemberPath = "Name";
                cmbServices.SelectedValuePath = "Id";

                if (!services.Any() && !_suppressMessages)
                {
                    ShowDelayedMessage("В системе нет активных услуг. Обратитесь к администратору.",
                        "Предупреждение", MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                if (!_suppressMessages)
                    ShowDelayedMessage($"Ошибка загрузки услуг: {ex.Message}", "Ошибка", MessageBoxImage.Error);
            }
        }

        private void LoadMasters()
        {
            try
            {
                List<Masters> mastersList;

                if (_role == "Администратор")
                    mastersList = DBClass.connect.Masters.Where(m => m.IsActive == true).ToList();
                else if (_role == "Мастер")
                    mastersList = DBClass.connect.Masters.Where(m => m.Id == _masterId && m.IsActive == true).ToList();
                else
                    mastersList = DBClass.connect.Masters.Where(m => m.IsActive == true).ToList();

                cmbMasters.ItemsSource = mastersList;
                cmbMasters.DisplayMemberPath = "FullName";
                cmbMasters.SelectedValuePath = "Id";

                if (!mastersList.Any() && !_hasShownNoMastersWarning)
                {
                    _hasShownNoMastersWarning = true;
                    if (!_suppressMessages)
                        ShowDelayedMessage("В системе нет активных мастеров. Обратитесь к администратору.",
                            "Предупреждение", MessageBoxImage.Warning);
                    cmbMasters.IsEnabled = false;
                }
                else if (mastersList.Any())
                {
                    cmbMasters.IsEnabled = true;
                    cmbMasters.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                if (!_suppressMessages)
                    ShowDelayedMessage($"Ошибка загрузки мастеров: {ex.Message}", "Ошибка", MessageBoxImage.Error);
            }
        }

        private void ShowDelayedMessage(string message, string title, MessageBoxImage icon)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                MessageBox.Show(message, title, MessageBoxButton.OK, icon);
            }), DispatcherPriority.Background);
        }

        private void CmbClients_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isFirstLoad) return;

            if (cmbClients.SelectedValue != null)
            {
                int clientId = (int)cmbClients.SelectedValue;
                var pets = DBClass.connect.Pets.Where(p => p.ClientId == clientId).ToList();
                cmbPets.ItemsSource = pets;
                cmbPets.DisplayMemberPath = "Name";
                cmbPets.SelectedValuePath = "Id";

                if (!pets.Any() && !_suppressMessages)
                {
                    ShowDelayedMessage("У выбранного клиента нет питомцев. Добавьте питомца перед записью.",
                        "Информация", MessageBoxImage.Information);
                }
            }
        }

        private void CmbServices_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isFirstLoad) return;

            if (cmbServices.SelectedItem is Services s)
            {
                tbPriceDuration.Text = $"💰 Цена: {s.Price:N0} руб. | ⏱️ Длительность: {s.DurationMin} мин";
                LoadMasters();
                if (cmbMasters.SelectedValue != null && dpDate.SelectedDate != null)
                    UpdateFreeSlots();
            }
        }

        private void CmbMasters_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isFirstLoad) return;
            UpdateFreeSlots();
        }

        private void DpDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isFirstLoad) return;

            if (dpDate.SelectedDate.HasValue)
            {
                if (dpDate.SelectedDate.Value.Date < DateTime.Today.Date)
                {
                    MessageBox.Show("❌ Нельзя выбрать прошедшую дату. Пожалуйста, выберите сегодняшнюю или будущую дату.",
                        "Ошибка выбора даты", MessageBoxButton.OK, MessageBoxImage.Warning);
                    dpDate.SelectedDate = DateTime.Today;
                    return;
                }
                UpdateFreeSlots();
            }
        }

        private void UpdateFreeSlots()
        {
            if (cmbMasters.SelectedValue == null || dpDate.SelectedDate == null) return;

            int masterId = (int)cmbMasters.SelectedValue;
            DateTime selectedDate = dpDate.SelectedDate.Value;
            DateTime nextDay = selectedDate.AddDays(1);
            DateTime today = DateTime.Today;

            var master = DBClass.connect.Masters.Find(masterId);
            string masterName = master?.FullName ?? "Выбранный мастер";

            if (selectedDate.Date < today.Date)
            {
                cmbTime.ItemsSource = null;
                cmbTime.IsEnabled = false;
                dgBusySlots.ItemsSource = null;
                return;
            }

            int dow = (int)selectedDate.DayOfWeek;
            var schedule = DBClass.connect.MasterWorkSchedules
                .FirstOrDefault(ws => ws.MasterId == masterId && ws.DayOfWeek == dow);

            if (schedule == null)
            {
                cmbTime.ItemsSource = null;
                cmbTime.IsEnabled = false;
                dgBusySlots.ItemsSource = null;
                if (!_suppressMessages)
                {
                    string dayName = GetRussianDayName(dow);
                    ShowDelayedMessage($"⚠️ {masterName} не работает в {dayName}.\nПожалуйста, выберите другой день недели.",
                        "Мастер не работает", MessageBoxImage.Warning);
                }
                return;
            }

            TimeSpan start = schedule.StartTime;
            TimeSpan end = schedule.EndTime;

            var fullDayUnavailable = DBClass.connect.MasterUnavailability
                .FirstOrDefault(u => u.MasterId == masterId &&
                                     u.UnavailableDate == selectedDate.Date &&
                                     u.StartTime == null);

            if (fullDayUnavailable != null)
            {
                cmbTime.ItemsSource = null;
                cmbTime.IsEnabled = false;
                dgBusySlots.ItemsSource = null;
                if (!_suppressMessages)
                {
                    ShowDelayedMessage($"⚠️ {masterName} не работает {selectedDate:dd.MM.yyyy} (нерабочий день).\nПожалуйста, выберите другую дату.",
                        "Мастер не работает", MessageBoxImage.Warning);
                }
                return;
            }

            var busyList = DBClass.connect.Appointments
                .Where(a => a.MasterId == masterId &&
                            a.StartTime >= selectedDate &&
                            a.StartTime < nextDay &&
                            a.StatusId != 3)
                .Select(a => new { a.StartTime, a.ServiceDurationAtMoment })
                .ToList();

            var timeRangeUnavailable = DBClass.connect.MasterUnavailability
                .Where(u => u.MasterId == masterId &&
                            u.UnavailableDate == selectedDate.Date &&
                            u.StartTime != null)
                .ToList();

            List<TimeSpan> slots = new List<TimeSpan>();
            for (TimeSpan t = start; t < end; t = t.Add(TimeSpan.FromMinutes(30)))
            {
                bool isFree = true;

                foreach (var b in busyList)
                {
                    TimeSpan bStart = b.StartTime.TimeOfDay;
                    TimeSpan bEnd = bStart.Add(TimeSpan.FromMinutes(b.ServiceDurationAtMoment));
                    if (t >= bStart && t < bEnd)
                    {
                        isFree = false;
                        break;
                    }
                }

                if (isFree)
                {
                    foreach (var u in timeRangeUnavailable)
                    {
                        if (u.StartTime.HasValue && u.EndTime.HasValue)
                        {
                            if (t >= u.StartTime.Value && t < u.EndTime.Value)
                            {
                                isFree = false;
                                break;
                            }
                        }
                    }
                }

                if (isFree && selectedDate.Date == today.Date && t < DateTime.Now.TimeOfDay)
                {
                    isFree = false;
                }

                if (isFree) slots.Add(t);
            }

            if (!slots.Any() && !_suppressMessages)
            {
                if (busyList.Count > 0)
                {
                    ShowDelayedMessage($"⏰ {masterName} полностью занят {selectedDate:dd.MM.yyyy}.\nНет свободных слотов для записи. Пожалуйста, выберите другую дату.",
                        "Мастер занят", MessageBoxImage.Information);
                }
                else if (selectedDate.Date == today.Date && DateTime.Now.TimeOfDay > end)
                {
                    ShowDelayedMessage($"⏰ {masterName} уже закончил работу сегодня.\nПожалуйста, выберите другой день.",
                        "Рабочий день закончен", MessageBoxImage.Information);
                }
                else if (selectedDate.Date == today.Date && DateTime.Now.TimeOfDay >= start)
                {
                    
                }
                else
                {
                    ShowDelayedMessage($"⏰ На {selectedDate:dd.MM.yyyy} нет свободных слотов для записи к {masterName}.\nПожалуйста, выберите другую дату.",
                        "Нет свободных слотов", MessageBoxImage.Information);
                }
            }

            cmbTime.ItemsSource = slots.Select(ts => ts.ToString(@"hh\:mm")).ToList();
            cmbTime.IsEnabled = slots.Any();

            var busySlots = busyList.Select(b => new
            {
                StartTime = b.StartTime.ToString("HH:mm"),
                ClientFullName = GetClientNameByAppointment(b.StartTime, masterId),
                PetName = GetPetNameByAppointment(b.StartTime, masterId),
                ServiceName = GetServiceNameByAppointment(b.StartTime, masterId)
            }).ToList();

            dgBusySlots.ItemsSource = busySlots;
        }

        private string GetRussianDayName(int dayOfWeek)
        {
            string[] days = { "воскресенье", "понедельник", "вторник", "среду", "четверг", "пятницу", "субботу" };
            return days[dayOfWeek % 7];
        }

        private string GetClientNameByAppointment(DateTime startTime, int masterId)
        {
            var app = DBClass.connect.Appointments
                .FirstOrDefault(a => a.MasterId == masterId && a.StartTime == startTime);
            if (app == null) return "";
            var client = DBClass.connect.Clients.Find(app.ClientId);
            return client?.FullName ?? "";
        }

        private string GetPetNameByAppointment(DateTime startTime, int masterId)
        {
            var app = DBClass.connect.Appointments
                .FirstOrDefault(a => a.MasterId == masterId && a.StartTime == startTime);
            if (app == null) return "";
            var pet = DBClass.connect.Pets.Find(app.PetId);
            return pet?.Name ?? "";
        }

        private string GetServiceNameByAppointment(DateTime startTime, int masterId)
        {
            var app = DBClass.connect.Appointments
                .FirstOrDefault(a => a.MasterId == masterId && a.StartTime == startTime);
            if (app == null) return "";
            var service = DBClass.connect.Services.Find(app.ServiceId);
            return service?.Name ?? "";
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbClients.SelectedValue == null)
            {
                MessageBox.Show("❌ Выберите клиента.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (cmbPets.SelectedValue == null)
            {
                MessageBox.Show("❌ Выберите питомца.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (cmbServices.SelectedValue == null)
            {
                MessageBox.Show("❌ Выберите услугу.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (cmbMasters.SelectedValue == null)
            {
                MessageBox.Show("❌ Выберите мастера.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (dpDate.SelectedDate == null)
            {
                MessageBox.Show("❌ Выберите дату.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (cmbTime.SelectedItem == null)
            {
                MessageBox.Show("❌ Выберите время.\n\nНет свободных слотов для записи к выбранному мастеру на эту дату.",
                    "Нет свободного времени", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime selectedDate = dpDate.SelectedDate.Value;
            string selectedTime = cmbTime.SelectedItem.ToString();
            DateTime startDateTime = selectedDate.Add(TimeSpan.Parse(selectedTime));

            if (startDateTime < DateTime.Now)
            {
                MessageBox.Show("❌ Нельзя записаться на прошедшее время.\nПожалуйста, выберите будущую дату или время.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int serviceId = (int)cmbServices.SelectedValue;
            var service = DBClass.connect.Services.Find(serviceId);

            bool isBusy = DBClass.connect.Appointments.Any(a =>
                a.MasterId == (int)cmbMasters.SelectedValue &&
                a.StartTime == startDateTime &&
                a.StatusId != 3);

            if (isBusy)
            {
                MessageBox.Show("❌ Это время уже занято другим клиентом.\nПожалуйста, выберите другое время.",
                    "Время занято", MessageBoxButton.OK, MessageBoxImage.Warning);
                UpdateFreeSlots();
                return;
            }

            var isUnavailable = DBClass.connect.MasterUnavailability.Any(u =>
                u.MasterId == (int)cmbMasters.SelectedValue &&
                u.UnavailableDate == selectedDate.Date);

            if (isUnavailable)
            {
                MessageBox.Show($"❌ Мастер не работает {selectedDate:dd.MM.yyyy}.\nПожалуйста, выберите другую дату.",
                    "Нерабочий день", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var appointment = new Appointments
            {
                ClientId = (int)cmbClients.SelectedValue,
                PetId = (int)cmbPets.SelectedValue,
                MasterId = (int)cmbMasters.SelectedValue,
                ServiceId = serviceId,
                StartTime = startDateTime,
                StatusId = 1,
                CreatedAt = DateTime.Now,
                Notes = tbNotes.Text,
                ServicePriceAtMoment = service.Price,
                ServiceDurationAtMoment = service.DurationMin
            };

            DBClass.connect.Appointments.Add(appointment);
            DBClass.connect.SaveChanges();

            MessageBox.Show($"✅ Запись успешно создана!\n\n" +
                $"📅 Дата: {startDateTime:dd.MM.yyyy}\n" +
                $"⏰ Время: {startDateTime:HH:mm}\n" +
                $"👤 Мастер: {(cmbMasters.SelectedItem as Masters)?.FullName}\n" +
                $"💇 Услуга: {service.Name}\n" +
                $"💰 Стоимость: {service.Price:N0} руб.",
                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            _suppressMessages = true;

            if (_isClient)
            {
                LoadClientAppointments();
                tbNotes.Text = "";
                dpDate.SelectedDate = DateTime.Today;
                cmbTime.SelectedItem = null;
                int clientId = (int)cmbClients.SelectedValue;
                var pets = DBClass.connect.Pets.Where(p => p.ClientId == clientId).ToList();
                cmbPets.ItemsSource = pets;
                if (pets.Any()) cmbPets.SelectedIndex = 0;
            }
            else
            {
                ClearForm();
            }
            UpdateFreeSlots();

            Dispatcher.BeginInvoke(new Action(() => { _suppressMessages = false; }), DispatcherPriority.Background);
        }


        private void BtnNewClient_Click(object sender, RoutedEventArgs e)
        {
            var win = new Window { Title = "Новый клиент", Width = 450, Height = 400 };
            win.Content = new ClientsEditControl(null);
            win.ShowDialog();
            LoadClients();
        }

        private void BtnNewPet_Click(object sender, RoutedEventArgs e)
        {
            if (cmbClients.SelectedValue == null)
            {
                MessageBox.Show("Сначала выберите клиента", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var win = new Window { Title = "Новый питомец", Width = 450, Height = 450 };
            win.Content = new PetsEditControl((int)cmbClients.SelectedValue);
            win.ShowDialog();
            CmbClients_SelectionChanged(null, null);
        }
        private void CancelAppointment_Click(object sender, RoutedEventArgs e)
        {
            int appointmentId = (int)((Button)sender).Tag;
            var appointment = DBClass.connect.Appointments.Find(appointmentId);
            if (appointment == null) return;

            if (_isClient && appointment.ClientId != _clientId)
            {
                MessageBox.Show("Это не ваша запись.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (appointment.StatusId != 1)
            {
                MessageBox.Show("Можно отменить только запланированную запись.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadClientAppointments();
                return;
            }

            if (MessageBox.Show($"Отменить запись на {appointment.StartTime:dd.MM.yyyy HH:mm}?",
                "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                appointment.StatusId = 3;
                DBClass.connect.SaveChanges();
                MessageBox.Show("Запись отменена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadClientAppointments();
                UpdateFreeSlots();
            }
        }

        private void RescheduleAppointment_Click(object sender, RoutedEventArgs e)
        {
            int appointmentId = (int)((Button)sender).Tag;
            var appointment = DBClass.connect.Appointments.Find(appointmentId);
            if (appointment == null) return;

            if (_isClient && appointment.ClientId != _clientId)
            {
                MessageBox.Show("Это не ваша запись.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (appointment.StatusId != 1)
            {
                MessageBox.Show("Можно перенести только запланированную запись.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadClientAppointments();
                return;
            }

            var dialog = new Window
            {
                Title = "Перенос записи",
                Width = 400,
                Height = 350,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ResizeMode = ResizeMode.NoResize
            };

            var panel = new StackPanel { Margin = new Thickness(15) };

            var tbDateLabel = new TextBlock { Text = "Новая дата:", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 10, 0, 5) };
            var dpNewDate = new DatePicker { SelectedDate = appointment.StartTime.Date, Margin = new Thickness(0, 0, 0, 10) };
            var tbTimeLabel = new TextBlock { Text = "Новое время:", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 10, 0, 5) };
            var cmbNewTime = new ComboBox { Margin = new Thickness(0, 0, 0, 10), IsEnabled = false };
            var tbError = new TextBlock { Foreground = Brushes.Red, Margin = new Thickness(0, 5, 0, 0) };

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

            void UpdateFreeSlotsInDialog()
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

                List<TimeSpan> slots = new List<TimeSpan>();
                for (TimeSpan t = start; t < end; t = t.Add(TimeSpan.FromMinutes(30)))
                {
                    bool free = true;
                    foreach (var b in busyList)
                    {
                        TimeSpan bStart = b.StartTime.TimeOfDay;
                        TimeSpan bEnd = bStart.Add(TimeSpan.FromMinutes(b.ServiceDurationAtMoment));
                        if (t >= bStart && t < bEnd)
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

            dpNewDate.SelectedDateChanged += (s, ev) => UpdateFreeSlotsInDialog();
            UpdateFreeSlotsInDialog();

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

                LoadClientAppointments();
                UpdateFreeSlots();
            };
            btnCancel.Click += (s, ev) => dialog.Close();

            dialog.ShowDialog();
        }
    }
}