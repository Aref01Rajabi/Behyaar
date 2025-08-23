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
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Mobile { get; set; }
        public DateTime Appointmeny { get; set; }
        public string Grade { get; set; }
        public string Task { get; set; }
        public string Description { get; set; }
        public string PatientImage { get; set; }
        public List<Stage> Stages { get; set; } = new List<Stage>();
        public enum Stage
        {
            Registery,
            Scan,
            RadioTherapy,
            Follow_up
        }
    }
}
