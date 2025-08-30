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
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/b.jpg", UriKind.Absolute)),
                Appointmeny = new DateTime(1998, 12, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,15),
                EndTime = new TimeOnly(10,30),
                Grade = "A",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.RadioTherapy,
                },
                Description = "Description for treatment level... \nlevel 5 of radio"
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
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/c.png", UriKind.Absolute)),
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
                Id = 3,
                Task = "Follow Up ",
                FirstName = "Hosein",
                LastName = "Abbasi",
                Mobile = "09998887777",
                Age = 89,
                Gender = "Man",
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/c.png", UriKind.Absolute)),
                Appointmeny = new DateTime(2024, 12, 19, 13, 00, 00),
                StartTime = new TimeOnly(10,15),
                EndTime = new TimeOnly(10,30),
                Grade = "D",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.RadioTherapy,
                },
                Description = "Description for treatment level... \nlevel 5 of radio\nlevel 5 of radio\nlevel 5 of radio\nlevel 5 of radio\nlevel 5 of radio"
            },
            new PatientModel()
            {
                Id = 4,
                Task = "Scan Step 1",
                FirstName = "Amir",
                LastName = "Amiri",
                Mobile = "09998887777",
                Age = 12,
                Gender = "man",
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/c.png", UriKind.Absolute)),
                Appointmeny = new DateTime(2024, 12, 11, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.Follow_up,

                },
                Description = "Description for treatment level... bljhbkuhvycjgvhbvhgjyuhijhgyuhjggty uihhjkmlkjbyuovu icvyicycvljknlb gfyguihjkmcg hjdtfygujb khvmg h fjd rtfy gubhkh ghgv ghbkhv jgyc vhkjbllj bl blhjblh bhj kbkjhbk jh bhk j bk hbk hj bk jhbmf"
            },
            new PatientModel()
            {
                Id = 5,
                Task = "Scan",
                FirstName = "Abbas",
                LastName = "Mahdavi",
                Mobile = "09998887777",
                Age = 45,
                Gender = "Man",
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/c.png", UriKind.Absolute)),
                Appointmeny = new DateTime(1998, 12, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,15),
                EndTime = new TimeOnly(10,30),
                Grade = "A",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.RadioTherapy,
                },
                Description = "Description for treatment level... \nlevel 5 of radio"
            },
            new PatientModel()
            {
                Id = 6,
                Task = "Radio Therapy",
                FirstName = "aref",
                LastName = "rajabi",
                Mobile = "09998887777",
                Age = 18,
                Gender = "woman",
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/c.png", UriKind.Absolute)),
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
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/c.png", UriKind.Absolute)),
                Appointmeny = new DateTime(2030, 11, 19, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up
                },
                Description = "Description for treatment level..."
            },
            new PatientModel()
            {
                Id = 7,
                Task = "Follow Up ",
                FirstName = "Hosein",
                LastName = "Abbasi",
                Mobile = "09998887777",
                Age = 89,
                Gender = "Man",
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/c.png", UriKind.Absolute)),
                Appointmeny = new DateTime(2024, 12, 19, 13, 00, 00),
                StartTime = new TimeOnly(10,15),
                EndTime = new TimeOnly(10,30),
                Grade = "D",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.RadioTherapy,

                },
                Description = "Description for treatment level... \nlevel 5 of radio"
            },
            new PatientModel()
            {
                Id = 8,
                Task = "Scan Step 1",
                FirstName = "Sara",
                LastName = "Imani",
                Mobile = "09998887777",
                Age = 12,
                Gender = "woman",
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/c.png", UriKind.Absolute)),
                Appointmeny = new DateTime(2024, 12, 11, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.Registery,
                },
                Description = "Description for treatment level... bljhbkuhvycjgvhbvhgjyuhijhgyuhjggty uihhjkmlkjbyuovu icvyicycvljknlb gfyguihjkmcg hjdtfygujb khvmg h fjd rtfy gubhkh ghgv ghbkhv jgyc vhkjbllj bl blhjblh bhj kbkjhbk jh bhk j bk hbk hj bk jhbmf"
            },
                        new PatientModel()
            {
                Id = 8,
                Task = "Scan Step 1",
                FirstName = "Sara",
                LastName = "Imani",
                Mobile = "09998887777",
                Age = 12,
                Gender = "woman",
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/c.png", UriKind.Absolute)),
                Appointmeny = new DateTime(2024, 12, 11, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Registery,
                },
                Description = "Description for treatment level... bljhbkuhvy cjgvh b vhgjyuhi jhgyuhjg gtyuihh jkmlkjbyu ovuic vyicycv    jdt fy gujbkhvm ghfjdrt f g hkh g  vghbkhv jgycvhkjblljblblhjblhjbhjk kjh b kjhbhk jbkhbkhjb  kjhbmf"
            },            new PatientModel()
            {
                Id = 8,
                Task = "Scan Step 1",
                FirstName = "Sara",
                LastName = "Imani",
                Mobile = "09998887777",
                Age = 12,
                Gender = "woman",
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/c.png", UriKind.Absolute)),
                Appointmeny = new DateTime(2024, 12, 11, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.Registery,
                },
                Description = "Description for treatment level... bljhbku hvycj bvhgjyuhi jhg yuhjg gt yuihhj kmlkj byu ovui cvyicyc vljknlbgf yg u ihjk mcgh jdtfy gujb khv mghfjdrtfygubhkhghgvghbkhvjgycvhkjblljblblhjblhjbhjkbkjhbkjhbhkjbkhbkhjbkjhbmf"
            },            new PatientModel()  
            {
                Id = 8,
                Task = "Scan Step 1",
                FirstName = "Sara",
                LastName = "Imani",
                Mobile = "09998887777",
                Age = 12,
                Gender = "woman",
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/c.png", UriKind.Absolute)),
                Appointmeny = new DateTime(2024, 12, 11, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Registery,
                },
                Description = "Description for treatment level... blj hbkuhvycj gvhbvhg jyuhijhgy hjggtyuihhj kmlkjb uovu icv yic ycv jkn lbgf ygui hjkm cghjd tfygujb khvmg hfj drtfyg ubhkhghgvghbkhvjgycvhkjblljblblhjblhjbhjkbkjhb jhbhkjbkh bkhjbkjhbmf"
            },            new PatientModel()
            {
                Id = 8,
                Task = "Scan Step 1",
                FirstName = "Sara",
                LastName = "Imani",
                Mobile = "09998887777",
                Age = 12,
                Gender = "woman",
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/c.png", UriKind.Absolute)),
                Appointmeny = new DateTime(2024, 12, 11, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Registery,
                },
                Description = "Description for treatment level... bljhbkuh ycjgv hbvh gjyuh ijhgyuhjggtyuihhjkm kj yuovui   yicycvljknlbgfygu ihjkmc ghjdtfy   gujbk hvmg hfjdrtfygu bhkhghgv gh bkhvjgyc vhkjblljblb l hjblhj bhjk bkjhbkjh bhkjb khbkhjb kjhbmf "
            },            new PatientModel()
            {
                Id = 8,
                Task = "Scan Step 1",
                FirstName = "Sara",
                LastName = "Imani",
                Mobile = "09998887777",
                Age = 12,
                Gender = "woman",
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/c.png", UriKind.Absolute)),
                Appointmeny = new DateTime(2024, 12, 11, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Registery,
                },
                Description = "Description for treatment level... bljhbkuhvycjgvhbvhgjyuhijhgyuhjggtyuihhjkmlkjbyuovuicvyicycvljknlbgfyguihjkmcghjdtfygujbkhvmghfjdrtfygubhkhghgvghbkhvjgycvhkjblljblblhjblhjbhjkbkjhbkjhbhkjbkhbkhjbkjhbmf"
            },            new PatientModel()
            {
                Id = 8,
                Task = "Scan Step 1",
                FirstName = "Sara",
                LastName = "Imani",
                Mobile = "09998887777",
                Age = 12,
                Gender = "woman",
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/c.png", UriKind.Absolute)),
                Appointmeny = new DateTime(2024, 12, 11, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Registery,
                },
                Description = "Description for treatment level... bljhbkuhvycjgvhbvhgjyuhijhgyuhjggtyuihhjkmlkjbyuovuicvyicycvljknlbgfyguihjkmcghjdtfygujbkhvmghfjdrtfygubhkhghgvghbkhvjgycvhkjblljblblhjblhjbhjkbkjhbkjhbhkjbkhbkhjbkjhbmf"
            },            new PatientModel()
            {
                Id = 8,
                Task = "Scan Step 1",
                FirstName = "Sara",
                LastName = "Imani",
                Mobile = "09998887777",
                Age = 12,
                Gender = "woman",
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/c.png", UriKind.Absolute)),
                Appointmeny = new DateTime(2024, 12, 11, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Registery,
                },
                Description = "Description for treatment level... bljhbkuhvycjgvhbvhgjyuhijhgyuhjggtyuihhjkmlkjbyuovuicvyicycvljknlbgfyguihjkmcghjdtfygujbkhvmghfjdrtfygubhkhghgvghbkhvjgycvhkjblljblblhjblhjbhjkbkjhbkjhbhkjbkhbkhjbkjhbmf"
            },            new PatientModel()
            {
                Id = 8,
                Task = "Scan Step 1",
                FirstName = "Sara",
                LastName = "Imani",
                Mobile = "09998887777",
                Age = 12,
                Gender = "woman",
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/c.png", UriKind.Absolute)),
                Appointmeny = new DateTime(2024, 12, 11, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Registery,
                },
                Description = "Description for treatment level... bljhbkuhvycjgvhbvhgjyuhijhgyuhjggtyuihhjkmlkjbyuovuicvyicycvljknlbgfyguihjkmcghjdtfygujbkhvmghfjdrtfygubhkhghgvghbkhvjgycvhkjblljblblhjblhjbhjkbkjhbkjhbhkjbkhbkhjbkjhbmf"
            },            new PatientModel()
            {
                Id = 8,
                Task = "Scan Step 1",
                FirstName = "Sara",
                LastName = "Imani",
                Mobile = "09998887777",
                Age = 12,
                Gender = "woman",
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/c.png", UriKind.Absolute)),
                Appointmeny = new DateTime(2024, 12, 11, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Registery,
                },
                Description = "Description for treatment level... bljhbkuhvycjgvhbvhgjyuhijhgyuhjggtyuihhjkmlkjbyuovuicvyicycvljknlbgfyguihjkmcghjdtfygujbkhvmghfjdrtfygubhkhghgvghbkhvjgycvhkjblljblblhjblhjbhjkbkjhbkjhbhkjbkhbkhjbkjhbmf"
            },            new PatientModel()
            {
                Id = 8,
                Task = "Scan Step 1",
                FirstName = "Sara",
                LastName = "Imani",
                Mobile = "09998887777",
                Age = 12,
                Gender = "woman",
                PatientImage = new BitmapImage(new Uri($"pack://application:,,,/DataBase;component/Avatar/c.png", UriKind.Absolute)),
                Appointmeny = new DateTime(2024, 12, 11, 12, 00, 00),
                StartTime = new TimeOnly(10,30),
                EndTime = new TimeOnly(10,45),
                Grade = "B",
                Stages = new List<PatientModel.Stage>
                {
                    PatientModel.Stage.Registery,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Scan,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Follow_up,
                    PatientModel.Stage.RadioTherapy,
                    PatientModel.Stage.Registery,
                },
                Description = "Description for treatment level... bljhbkuhvycjgvhbvhgjyuhijhgyuhjggtyuihhjkmlkjbyuovuicvyicycvljknlbgfyguihjkmcghjdtfygujbkhvmghfjdrtfygubhkhghgvghbkhvjgycvhkjblljblblhjblhjbhjkbkjhbkjhbhkjbkhbkhjbkjhbmf"
            },
        };
    }
}