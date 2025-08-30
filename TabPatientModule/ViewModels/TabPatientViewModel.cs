using System;
using System.Linq;
using Prism.Mvvm;
using System.Collections.ObjectModel;
using DataBase.Models;
using DataBase.Services;
using Prism.Commands;


namespace TabPatientModule.ViewModels
{
    public class TabPatientViewModel : BindableBase
    {
        public ObservableCollection<DateTime> AvailableAppointmentDates { get; set; }
        public ObservableCollection<PatientModel> AllPatients { get; set; }
        //public string Description { get; set; }
        public LoadPatientService LoadPatientService { get; set; }
        public DelegateCommand SelectedItemChangedCommand { get; set; }

        private void SendPatienDeltialInfoToDB()
        {
            if (SelectedPatient != null)
                LoadPatientService.SetSelectedPatientDetailInfo(SelectedPatient);
        }

        private PatientModel _selectedPatient;
        public PatientModel SelectedPatient
        {
            get { return _selectedPatient; }
            set { SetProperty(ref _selectedPatient, value); }
        }

        private DateTime? _selectedDatePatient;
        public DateTime? SelectedDatePatient
        {
            get => _selectedDatePatient;
            set
            {
                SetProperty(ref _selectedDatePatient, value);
                ApplyFiltersForPatients();
            }
        }

        private string _searchPatients;
        public string SearchPatient
        {
            get => _searchPatients;
            set
            {
                SetProperty(ref _searchPatients, value);
                ApplyFiltersForPatients();
            }
        }

        private ObservableCollection<PatientModel> _filteredPatients;
        public ObservableCollection<PatientModel> FilteredPatients
        {
            get => _filteredPatients;
            set => SetProperty(ref _filteredPatients, value);
        }

        public TabPatientViewModel(LoadPatientService loadPatientService)
        {
            AllPatients = DataBase.Services.LoadPatientService.Patients;

            AvailableAppointmentDates = new ObservableCollection<DateTime>(
                AllPatients.Select(p => p.Appointmeny.Date)
                          .Distinct()
                          .OrderBy(d => d)
            );

            FilteredPatients = new ObservableCollection<PatientModel>(AllPatients);
            LoadPatientService = loadPatientService;
            SelectedItemChangedCommand = new DelegateCommand(SendPatienDeltialInfoToDB);
        }


        public void ApplyFiltersForPatients()
        {
            var filtered = AllPatients.AsEnumerable();

            if (SelectedDatePatient.HasValue)
            {
                filtered = filtered.Where(p => p.Appointmeny.Date == SelectedDatePatient.Value.Date);
            }

            if (!string.IsNullOrWhiteSpace(SearchPatient))
            {
                filtered = filtered.Where(p => $"{p.FirstName}{p.LastName}".Trim().ToLower().Contains(SearchPatient.Trim().ToLower(), StringComparison.OrdinalIgnoreCase));
            }

            FilteredPatients = new ObservableCollection<PatientModel>(filtered);
        }
        //private void FillDescription()
        //{

        //}
    }
}
