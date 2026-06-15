using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroomingSalon.DataBase
{
    public class DBClass
    {
        public static GroomingSalonDBEntities5 connect = new GroomingSalonDBEntities5();
    }
    public static class AppointmentStatusUpdater
    {
        public static void UpdatePastAppointments()
        {
            var now = DateTime.Now;
            var pastAppointments = DBClass.connect.Appointments
                .Where(a => a.StartTime < now && a.StatusId == 1) 
                .ToList();

            foreach (var app in pastAppointments)
            {
                app.StatusId = 2; 
            }

            if (pastAppointments.Any())
            {
                DBClass.connect.SaveChanges();
            }
        }
    }
}
