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
    /// Логика взаимодействия для ScheduleEditControl.xaml
    /// </summary>
    public partial class ScheduleEditControl : UserControl
    {
        private int _masterId;
        private List<MasterWorkSchedules> _schedule;

        public ScheduleEditControl(int masterId)
        {
            InitializeComponent();
            _masterId = masterId;
            LoadSchedule();
        }

        private void LoadSchedule()
        {
            _schedule = DBClass.connect.MasterWorkSchedules
                .Where(ws => ws.MasterId == _masterId)
                .ToList();

            for (int i = 0; i <= 6; i++)
            {
                if (!_schedule.Any(ws => ws.DayOfWeek == i))
                {
                    _schedule.Add(new MasterWorkSchedules
                    {
                        MasterId = _masterId,
                        DayOfWeek = (byte)i,
                        StartTime = new TimeSpan(9, 0, 0),
                        EndTime = new TimeSpan(18, 0, 0)
                    });
                }
            }

            var scheduleView = _schedule.Select(ws => new ScheduleDayViewModel
            {
                DayOfWeek = ws.DayOfWeek,
                DayOfWeekName = GetDayName(ws.DayOfWeek),
                StartTime = ws.StartTime,
                EndTime = ws.EndTime,
                Entity = ws
            }).OrderBy(s => s.DayOfWeek).ToList();

            dgSchedule.ItemsSource = scheduleView;
        }

        private string GetDayName(int dow)
        {
            string[] names = { "Воскресенье", "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота" };
            return names[dow % 7];
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var items = dgSchedule.ItemsSource as IEnumerable<ScheduleDayViewModel>;
            if (items == null) return;

            foreach (var item in items)
            {
                var entity = item.Entity;
                entity.StartTime = item.StartTime;
                entity.EndTime = item.EndTime;

                if (entity.Id == 0)
                    DBClass.connect.MasterWorkSchedules.Add(entity);
            }

            DBClass.connect.SaveChanges();
            MessageBox.Show("Расписание сохранено");
            ((Window)this.Parent).Close();
        }
    }

    public class ScheduleDayViewModel
    {
        public byte DayOfWeek { get; set; }
        public string DayOfWeekName { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public MasterWorkSchedules Entity { get; set; }
    }
}