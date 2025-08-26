using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataBase.Interfaces;
using DataBase.Models;

namespace DataBase.Services
{
    public class LoadPatientService /*: ILoadPatient*/
    {
        public PatientModel SelectedPatientDetailInfo { get; set; } 

        public void SetSelectedPatientDetailInfo(PatientModel patient)
        {
            SelectedPatientDetailInfo = patient;
        }
        public PatientModel GetSelectedPatientDetailInfo(PatientModel patient)
        {
            return SelectedPatientDetailInfo;
        }
        public static ObservableCollection<PatientModel> Patients = new ObservableCollection<PatientModel>
        {
            new PatientModel()
            {
                Id = 1,
                Task = "Radio Therapy Step 3",
                FirstName = "Ali",
                LastName = "Dadkhah1",
                Mobile = "09998887777",
                Age = 45,
                Gender = "Man",
                Appointmeny = new DateTime(1998, 12, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,15),
                EndTime = new TimeOnly(10,30),
                Grade = "A",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },
            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "Kian",
                LastName = "Dadkhah1",
                Mobile = "09998887777",
                Age = 45,
                Gender = "Man",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "A",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            }
        };
    }
}