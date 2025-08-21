using DetailinfoModule.Interface;
using DetailinfoModule.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace DetailinfoModule.Services
{
    public class LoadPatientService : ILoadPatient
    {
        public PatientModel Load_Patient()
        {
            var patient = new PatientModel
            {
                Id = 1,
                PatientImage = new BitmapImage(new Uri($"/DetailInfoModule;component/Avatar/no-profile-image.jpg", UriKind.Relative)),
                Name = "ali",
                Age = 34,
                Gender = "Man",
                Lname = "alizade",
                Stages = new List<Models.PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Follow_up
                }
            };

            return patient;
        }
    }
}
