using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prism.Commands;
using Prism.Mvvm;
using DataBase.Models;
using DataBase.Services;
using DataBase.Interfaces;

namespace TabTaskModule.ViewModels
{
    public class TabTaskViewViewModel : BindableBase
    {
        public ObservableCollection<DateTime> AvailableAppointmentDates { get; set; }
        public ObservableCollection<PatientModel> AllPatients { get; set; }




        private DateTime? _selectedDateTask;
        public DateTime? SelectedDateTask
        {
            get => _selectedDateTask;
            set
            {
                SetProperty(ref _selectedDateTask, value);
                ApplyFiltersForTasks();
            }
        }


        private string _searchTast;
        public string SearchTask
        {
            get => _searchTast;
            set
            {
                SetProperty(ref _searchTast, value);
                ApplyFiltersForTasks();
            }
        }


        private ObservableCollection<PatientModel> _filteredTask;
        public ObservableCollection<PatientModel> FilteredTasks
        {
            get => _filteredTask;
            set => SetProperty(ref _filteredTask, value);
        }


        //private readonly ILoadPatient _loadPatient;
        public TabTaskViewViewModel(/*ILoadPatient loadPatient*/)
        {
            //_loadPatient = loadPatient;
            //AllPatients = _loadPatient.LoadMethod();

            AllPatients = new ObservableCollection<PatientModel>();
            PatientModel p1 = new PatientModel()
            {
                Id = 1,
                Task = "Radio Therapy Step 3",
                FullName = "Ali Dadkhah1",
                Mobile = "09998887777",
                Appointmeny = new DateTime(1998, 12, 19, 12, 00, 00),
                Grade = "A",
                Description = "Description for treatment level... fhehilgnljgnlkjblefbgldsbnvlfejdbvljefbvlrwbflvjkdbnvbljefgfdlvkjbehjklbrvjldjklvbrjlhgbljdk vjkledbvljeknfndvjkdfjklvbefjkvv vdjkvbeflhjv k,jfd vdfjkbnlkfj kjfbbvjlhefbvjkldf vjlhefbvljenvlkjrjbnblirnvlkjnviurhgiuernbvilernbliurenrig reireilgnerjlgnrig rjvrniljijrnljvnrwkljvnrljnerlkbjn vklkjdnf olvn flobn viojgnprirjgpnfwrjrepngh"
            };

            PatientModel p2 = new PatientModel()
            {
                Id = 2,
                Task = "Radio Therapy Step 7",
                FullName = "Hasan Ahmadi2",
                Mobile = "09995552222",
                Appointmeny = new DateTime(2025, 7, 13, 12, 30, 00),
                Grade = "B",
                Description = "Description for treatment level..."

            };

            PatientModel p3 = new PatientModel()
            {
                Id = 3,
                Task = "Radio Therapy Step 6",
                FullName = "Iman Zakeri3",
                Mobile = "09993332222",
                Appointmeny = new DateTime(2025, 7, 13, 13, 0, 00),
                Grade = "C",
                Description = "Description for treatment level..."
            };

            PatientModel p4 = new PatientModel()
            {
                Id = 4,
                Task = "Radio Therapy Step 3",
                FullName = "Ali Dadkhah4",
                Mobile = "09998887777",
                Appointmeny = new DateTime(2025, 5, 13, 13, 30, 00),
                Grade = "A",
                Description = "Description for treatment level..."
            };

            PatientModel p5 = new PatientModel()
            {
                Id = 5,
                Task = "Radio Therapy Step 7",
                FullName = "Hasan Ahmadi5",
                Mobile = "09995552222",
                Appointmeny = new DateTime(2025, 5, 13, 14, 00, 00),
                Grade = "B",
                Description = "Description for treatment level..."
            };

            PatientModel p6 = new PatientModel()
            {
                Id = 6,
                Task = "Radio Therapy Step 6",
                FullName = "Iman Zakeri6",
                Mobile = "09993332222",
                Appointmeny = new DateTime(2025, 8, 15, 14, 30, 00),
                Grade = "C",
                Description = "Description for treatment level..."
            };

            PatientModel p7 = new PatientModel()
            {
                Id = 7,
                Task = "Radio Therapy Step 3",
                FullName = "Ali Dadkhah7",
                Mobile = "09998887777",
                Appointmeny = new DateTime(2025, 8, 16, 15, 00, 00),
                Grade = "A",
                Description = "Description for treatment level..."
            };

            PatientModel p8 = new PatientModel()
            {
                Id = 8,
                Task = "Radio Therapy Step 7",
                FullName = "Hasan Ahmadi8",
                Mobile = "09995552222",
                Appointmeny = new DateTime(2025, 8, 13, 15, 30, 00),
                Grade = "B",
                Description = "Description for treatment level..."
            };

            PatientModel p9 = new PatientModel()
            {
                Id = 9,
                Task = "Radio Therapy Step 6",
                FullName = "Iman Zakeri9",
                Mobile = "09993332222",
                Appointmeny = new DateTime(2025, 8, 13, 12, 0, 00),
                Grade = "C",
                Description = "Description for treatment level..."
            };

            PatientModel p10 = new PatientModel()
            {
                Id = 10,
                Task = "Radio Therapy Step 3",
                FullName = "Ali Dadkhah10",
                Mobile = "09998887777",
                Appointmeny = new DateTime(2025, 8, 13, 12, 15, 00),
                Grade = "A",
                Description = "Description for treatment level..."
            };

            PatientModel p11 = new PatientModel()
            {
                Id = 11,
                Task = "Radio Therapy Step 7",
                FullName = "Hasan Ahmadi11",
                Mobile = "09995552222",
                Appointmeny = new DateTime(2025, 8, 13, 12, 30, 00),
                Grade = "B",
                Description = "Description for treatment level..."
            };

            PatientModel p12 = new PatientModel()
            {
                Id = 12,
                Task = "Radio Therapy Step 6",
                FullName = "Iman Zakeri12",
                Mobile = "09993332222",
                Appointmeny = new DateTime(2025, 8, 13, 13, 45, 00),
                Grade = "C",
                Description = "Description for treatment level..."
            };

            PatientModel p13 = new PatientModel()
            {
                Id = 13,
                Task = "Radio Therapy Step 3",
                FullName = "Ali Dadkhah13",
                Mobile = "09998887777",
                Appointmeny = new DateTime(2025, 8, 13, 13, 00, 00),
                Grade = "A",
                Description = "Description for treatment level..."
            };

            PatientModel p14 = new PatientModel()
            {
                Id = 14,
                Task = "Radio Therapy Step 7",
                FullName = "Hasan Ahmadi14",
                Mobile = "09995552222",
                Appointmeny = new DateTime(2025, 8, 13, 13, 15, 00),
                Grade = "B",
                Description = "Description for treatment level..."
            };

            PatientModel p15 = new PatientModel()
            {
                Id = 15,
                Task = "Radinbvcvcdfdgfh5820 Step 6",
                FullName = "Iman Zakeri15",
                Mobile = "09993332222",
                Appointmeny = new DateTime(2025, 8, 13, 13, 30, 00),
                Grade = "C",
                Description = "Description for treatment level..."
            };

            PatientModel p16 = new PatientModel()
            {
                Id = 16,
                Task = "Radio Tgbfgdtep 3",
                FullName = "Ali Dadkhah16",
                Mobile = "09998887777",
                Appointmeny = new DateTime(2025, 8, 13, 13, 45, 00),
                Grade = "A",
                Description = "Description for treatment level..."
            };

            PatientModel p17 = new PatientModel()
            {
                Id = 17,
                Task = "Radio fgbnhngfdtep 7",
                FullName = "Hasan Ahmadi17",
                Mobile = "09995552222",
                Appointmeny = new DateTime(2025, 8, 13, 14, 00, 00),
                Grade = "B",
                Description = "Description for treatment level..."
            };

            PatientModel p18 = new PatientModel()
            {
                Id = 18,
                Task = "Ragfcgbgp 6",
                FullName = "Iman Zakeri18",
                Mobile = "09993332222",
                Appointmeny = new DateTime(2025, 8, 13, 14, 15, 00),
                Grade = "C",
                Description = "Description for treatment level..."
            };

            PatientModel p19 = new PatientModel()
            {
                Id = 19,
                Task = "Radgvbgfdgxfvbp 3",
                FullName = "Ali Dadkhah19",
                Mobile = "09998887777",
                Appointmeny = new DateTime(2025, 8, 13, 14, 30, 00),
                Grade = "A",
                Description = "Description for treatment level..."
            };

            PatientModel p20 = new PatientModel()
            {
                Id = 20,
                Task = "jkhgfdsghjk4582",
                FullName = "Hasan Ahmadi20",
                Mobile = "09995552222",
                Appointmeny = new DateTime(2025, 8, 13, 14, 45, 00),
                Grade = "B",
                Description = "Description for treatment level..."
            };

            PatientModel p21 = new PatientModel()
            {
                Id = 21,
                Task = "Radjhgfdsdfgfhjbmnv852",
                FullName = "Iman Zakeri21",
                Mobile = "09993332222",
                Appointmeny = new DateTime(2025, 8, 13, 15, 00, 00),
                Grade = "C",
                Description = "Description for treatment level..."
            };

            PatientModel p22 = new PatientModel()
            {
                Id = 22,
                Task = "Radi42454024541cghj53",
                FullName = "Ali Dadkhah22",
                Mobile = "09998887777",
                Appointmeny = new DateTime(2025, 9, 13, 15, 15, 00),
                Grade = "A",
                Description = "Description for treatment level..."
            };

            PatientModel p23 = new PatientModel()
            {
                Id = 23,
                Task = "Radio hhoiuyftgcvh78524522225ep 7",
                FullName = "Hasan Ahmadi23",
                Mobile = "09995552222",
                Appointmeny = new DateTime(2025, 11, 13, 15, 30, 00),
                Grade = "B",
                Description = "Description for treatment level..."
            };

            PatientModel p24 = new PatientModel()
            {
                Id = 24,
                Task = "Rhgfgbdfhgjkhyuitydfdxgcvbjk Step 6",
                FullName = "Iman Zakeri24",
                Mobile = "09993332222",
                Appointmeny = new DateTime(2025, 5, 13, 15, 45, 00),
                Grade = "C",
                Description = "Description for treatment level..."
            };

            PatientModel p25 = new PatientModel()
            {
                Id = 25,
                Task = "Radio bfdndgdhngfhmngfmnp 3",
                FullName = "Ali Dadkhah25",
                Mobile = "09998887777",
                Appointmeny = new DateTime(2025, 1, 13, 16, 00, 00),
                Grade = "A",
                Description = "Description for treatment level..."
            };

            PatientModel p26 = new PatientModel()
            {
                Id = 26,
                Task = "Radio fgghsep 7",
                FullName = "Hasan Ahmadi26",
                Mobile = "09995552222",
                Appointmeny = new DateTime(2025, 2, 13, 16, 15, 00),
                Grade = "B",
                Description = "Description for treatment level..."
            };

            PatientModel p27 = new PatientModel()
            {
                Id = 27,
                Task = "Radio2222222222222222222222ep 6",
                FullName = "Iman Zakeri27",
                Mobile = "09993332222",
                Appointmeny = new DateTime(2025, 5, 13, 16, 30, 00),
                Grade = "C",
                Description = "Description for treatment level..."
            };

            AllPatients.Add(p1);
            AllPatients.Add(p2);
            AllPatients.Add(p3);
            AllPatients.Add(p4);
            AllPatients.Add(p5);
            AllPatients.Add(p6);
            AllPatients.Add(p7);
            AllPatients.Add(p8);
            AllPatients.Add(p9);
            AllPatients.Add(p10);
            AllPatients.Add(p11);
            AllPatients.Add(p12);
            AllPatients.Add(p13);
            AllPatients.Add(p14);
            AllPatients.Add(p15);
            AllPatients.Add(p16);
            AllPatients.Add(p17);
            AllPatients.Add(p18);
            AllPatients.Add(p19);
            AllPatients.Add(p20);
            AllPatients.Add(p21);
            AllPatients.Add(p22);
            AllPatients.Add(p23);
            AllPatients.Add(p24);
            AllPatients.Add(p25);
            AllPatients.Add(p26);
            AllPatients.Add(p27);

            AvailableAppointmentDates = new ObservableCollection<DateTime>(
                AllPatients.Select(p => p.Appointmeny.Date)
                          .Distinct()
                          .OrderBy(d => d)
            );

            FilteredTasks = new ObservableCollection<PatientModel>(AllPatients);
        }

        public void ApplyFiltersForTasks()
        {
            var filtered = AllPatients.AsEnumerable();

            if (SelectedDateTask.HasValue)
            {
                filtered = filtered.Where(p => p.Appointmeny.Date == SelectedDateTask.Value.Date);
            }

            if (!string.IsNullOrWhiteSpace(SearchTask))
            {
                filtered = filtered.Where(p => p.Task.Contains(SearchTask, StringComparison.OrdinalIgnoreCase));
            }

            FilteredTasks = new ObservableCollection<PatientModel>(filtered);
        }
    }
}
