using System;
using System.Windows;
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
        public DrawingImage StepIcon
        {
            get
            {
                if (Stages.Count == 0)
                    return (DrawingImage)Application.Current.Resources[Stages.Last().ToString()];

                return (DrawingImage)Application.Current.Resources[Stages.Last().ToString()];
            }
        }

        public ImageSource GetStepIcon()
        {
            return new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Icons/{Stages.Last()}.png", UriKind.Absolute));
        }
    }
}
