using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.Models
{
    public class PatientModel
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Mobile { get; set; }
        public DateTime Appointmeny { get; set; }
        public string Grade { get; set; }
        public string Task { get; set; }
        public string Description { get; set; }
    }
}
