using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desktop_приложение_для_записи_на_прием_к_врачу.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
        public string Date { get; set; } //"гггг-мм-дд"
        public string Time { get; set; } //"чч:мм"
    }
}
