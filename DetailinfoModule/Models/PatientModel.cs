using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace DetailinfoModule.Models
{
    public class PatientModel
    {
        public int Id { get; set; }
        public List<Stage> Stages { get; set; } = new List<Stage>();
        public ImageSource PatientImage { get; set; }
        public string Name { get; set; }
        public string Lname { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }

        public enum Stage
        {
            Registery,
            Scan,
            RadioTherapy,
            Follow_up
        }
    }
}
