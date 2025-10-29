using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desktop_приложение_для_записи_на_прием_к_врачу.Models
{
 
        public class Patient
        {
            public int Id { get; set; }
            public string FullName { get; set; }
            public string BirthDate { get; set; } 
            public string Phone { get; set; }
            public string Email { get; set; }
        }
    }

