using GroomingSalon.DataBase;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Логика взаимодействия для ReportsPage.xaml
    /// </summary>
    public partial class ReportsPage : Page
    {
        public ReportsPage(string role, int? masterId, int? clientId, int userId)
        {
            InitializeComponent();
            if (role != "Администратор")
            {
                MessageBox.Show("Доступ запрещён");
                return;
            }
            dpStart.SelectedDate = DateTime.Today.AddMonths(-1);
            dpEnd.SelectedDate = DateTime.Today;
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            DataBase.AppointmentStatusUpdater.UpdatePastAppointments();
            DateTime start = dpStart.SelectedDate ?? DateTime.Today.AddMonths(-1);
            DateTime end = dpEnd.SelectedDate ?? DateTime.Today;
            DateTime endNext = end.AddDays(1); 

            var appointments = DBClass.connect.Appointments
                .Where(a => a.StartTime >= start && a.StartTime < endNext && a.StatusId != 3)
                .ToList(); 

            var revenueByDay = appointments
                .GroupBy(a => a.StartTime.Date)
                .Select(g => new
                {
                    Дата = g.Key.ToString("dd.MM.yyyy"),
                    Выручка = g.Sum(a => a.ServicePriceAtMoment),
                    Количество_записей = g.Count()
                })
                .OrderBy(r => r.Дата)
                .ToList();
            dgRevenue.ItemsSource = revenueByDay;

            var topServices = appointments
                .GroupBy(a => a.ServiceId)
                .Select(g => new
                {
                    Услуга = g.First().Services?.Name ?? "Не указано",
                    Количество = g.Count(),
                    Выручка = g.Sum(a => a.ServicePriceAtMoment)
                })
                .OrderByDescending(t => t.Количество)
                .Take(5)
                .ToList();
            dgTopServices.ItemsSource = topServices;

            var topMasters = appointments
                .GroupBy(a => a.MasterId)
                .Select(g => new
                {
                    Мастер = g.First().Masters?.FullName ?? "Не указан",
                    Количество_записей = g.Count(),
                    Выручка = g.Sum(a => a.ServicePriceAtMoment)
                })
                .OrderByDescending(m => m.Количество_записей)
                .Take(5)
                .ToList();
            dgTopMasters.ItemsSource = topMasters;
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            if (dgRevenue.ItemsSource == null)
            {
                MessageBox.Show("Сначала сформируйте отчёт.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                DefaultExt = ".csv",
                FileName = $"Отчёт_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (sfd.ShowDialog() == true)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                {
                    sw.WriteLine("Дата;Выручка;Количество записей");
                    foreach (var item in dgRevenue.ItemsSource as dynamic)
                    {
                        sw.WriteLine($"{item.Дата};{item.Выручка};{item.Количество_записей}");
                    }
                    sw.WriteLine();

                    sw.WriteLine("Услуга;Количество;Выручка");
                    foreach (var item in dgTopServices.ItemsSource as dynamic)
                    {
                        sw.WriteLine($"{item.Услуга};{item.Количество};{item.Выручка}");
                    }
                    sw.WriteLine();

                    sw.WriteLine("Мастер;Количество записей;Выручка");
                    foreach (var item in dgTopMasters.ItemsSource as dynamic)
                    {
                        sw.WriteLine($"{item.Мастер};{item.Количество_записей};{item.Выручка}");
                    }
                }
                MessageBox.Show("Отчёт экспортирован в CSV.");
            }
        }
    }
}
