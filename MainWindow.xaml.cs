using GroomingSalon.Pages;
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

namespace GroomingSalon
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string _role;
        private int? _masterId;
        private int? _clientId;
        private int _userId;

        public MainWindow()
        {
            InitializeComponent();
            HideMenuButtons();
            MainFrame.Navigate(new Pages.LoginPage());
        }

        private void HideMenuButtons()
        {
            btnAppointment.Visibility = Visibility.Collapsed;
            btnSchedule.Visibility = Visibility.Collapsed;
            btnClients.Visibility = Visibility.Collapsed;
            btnPets.Visibility = Visibility.Collapsed;
            btnServices.Visibility = Visibility.Collapsed;
            btnMasters.Visibility = Visibility.Collapsed;
            btnReports.Visibility = Visibility.Collapsed;
            btnExit.Visibility = Visibility.Collapsed;
        }

        public void SetUser(string role, int? masterId, int? clientId, int userId)
        {
            _role = role;
            _masterId = masterId;
            _clientId = clientId;
            _userId = userId;

            bool isAdmin = (role == "Администратор");
            bool isMaster = (role == "Мастер");
            bool isClient = (role == "Клиент");

            btnAppointment.Visibility = Visibility.Visible;
            btnExit.Visibility = Visibility.Visible;
            btnSchedule.Visibility = (isAdmin || isMaster) ? Visibility.Visible : Visibility.Collapsed;
            btnClients.Visibility = (isAdmin || isMaster) ? Visibility.Visible : Visibility.Collapsed;
            btnPets.Visibility = (isAdmin || isMaster) ? Visibility.Visible : Visibility.Collapsed;
            btnServices.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            btnMasters.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            btnReports.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;

            if (isClient)
            {
                btnSchedule.Visibility = Visibility.Collapsed;
                btnClients.Visibility = Visibility.Collapsed;
                btnPets.Visibility = Visibility.Collapsed;
            }
            DataBase.AppointmentStatusUpdater.UpdatePastAppointments();
        }

        public void NavigateToPage(Page page)
        {
            MainFrame.Navigate(page);
        }

        private void Btn_Click(object sender, RoutedEventArgs e)
        {
            string pageName = (sender as Button).Tag.ToString();
            switch (pageName)
            {
                case "AppointmentPage":
                    MainFrame.Navigate(new Pages.AppointmentPage(_role, _masterId, _clientId, _userId));
                    break;
                case "SchedulePage":
                    MainFrame.Navigate(new SchedulePage(_role, _masterId, _clientId, _userId));
                    break;
                case "ClientsPage":
                    MainFrame.Navigate(new Pages.ClientsPage(_role, _masterId, _clientId, _userId));
                    break;
                case "PetsPage":
                    MainFrame.Navigate(new Pages.PetsPage(_role, _masterId, _clientId, _userId));
                    break;
                case "ServicesPage":
                    MainFrame.Navigate(new Pages.ServicesPage(_role, _masterId, _clientId, _userId));
                    break;
                case "MastersPage":
                    MainFrame.Navigate(new Pages.MastersPage(_role, _masterId, _clientId, _userId));
                    break;
                case "ReportsPage":
                    MainFrame.Navigate(new Pages.ReportsPage(_role, _masterId, _clientId, _userId));
                    break;
            }
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            HideMenuButtons();
            MainFrame.Navigate(new Pages.LoginPage());
            _role = null;
            _masterId = null;
            _clientId = null;
            _userId = 0;
        }
    }
}
