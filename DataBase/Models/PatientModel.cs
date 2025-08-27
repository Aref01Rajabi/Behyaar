using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DataBase.Models
{
    public class PatientModel
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Mobile { get; set; }
        public DateTime Appointmeny { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string Grade { get; set; }
        public string Task { get; set; }
        public string Description { get; set; }
        public ImageSource PatientImage { get; set; }
        public List<Stage> Stages { get; set; } = new List<Stage>();

        public enum Stage
        {
            Registery,
            Scan,
            RadioTherapy,
            Follow_up
        }
        public ImageSource StepIcon
        {
            get
            {
                if (Stages.Count == 0)
                    return new BitmapImage(new Uri("pack://application:,,,/DataBase;component/Icons/default.png", UriKind.Absolute));

                return new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Icons/{Stages.Last()}.png", UriKind.Absolute));
            }
        }

        //public ImageSource GetStepIcon()
        //{
        //    return new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Icons/{Stages.Last()}.png", UriKind.Absolute));
        //}
    }
}
