using DataBase.Interfaces;
using DataBase.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DataBase.Services
{
    public class LoadPatientService /*: ILoadPatient*/
    {
        public PatientModel SelectedPatientDetailInfo { get; set; } 

        public event Action RefreshDetaiolUserControl;
        public void SetSelectedPatientDetailInfo(PatientModel patient)
        {
            SelectedPatientDetailInfo = patient;
            RefreshDetaiolUserControl?.Invoke();
        }
        public PatientModel GetSelectedPatientDetailInfo()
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
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.RadioTherapy,
                },
                Description = "Description for treatment level... \n  level 5 of radio"
            },
            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },
                        new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"E:\OisBehyaar\DataBase\Avatar\c.png",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "afdsa",
                LastName = "fdafda",
                Mobile = "09998887777",
                Age = 33,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(2030, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "fdafdsa",
                LastName = "fghhh",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(2000, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "fhhtr",
                LastName = "eeeee",
                Mobile = "09998887777",
                Age = 43,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(2020, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },            new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 4",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = @"../Avatar/no-profile-image.jpg",
                Appointmeny = new DateTime(1998, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },
        };
    }
}