using System;
using System.Linq;
using Prism.Mvvm;
using System.Collections.ObjectModel;
using DataBase.Models;
using DataBase.Services;
using Prism.Commands;
using Prism.Regions;
using System.Collections.Generic;


namespace TabPatientModule.ViewModels
{
    public class TabPatientViewModel : BindableBase, INavigationAware
    {
        //public ObservableCollection<DateTime> AvailableAppointmentDates
        //{ get => availableAppointmentDates;
        //    set { availableAppointmentDates = value;
        //        RaisePropertyChanged();
        //    }
        //}

        private ObservableCollection<DateTime> _availableAppointmentDates;
        public ObservableCollection<DateTime> AvailableAppointmentDates
        {
            get { return _availableAppointmentDates; }
            set { SetProperty(ref _availableAppointmentDates, value); }
        }

        public ObservableCollection<PatientModel> AllPatients { get; set; }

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
        private ObservableCollection<DateTime> availableAppointmentDates;

        public ObservableCollection<PatientModel> FilteredPatients
        {
            get => _filteredPatients;
            set => SetProperty(ref _filteredPatients, value);
        }

        public TabPatientViewModel(LoadPatientService loadPatientService)
        {
            AllPatients = DataBase.Services.LoadPatientService.Patients;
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

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            //var parameters = new NavigationParameters();
            AvailableAppointmentDates = new ObservableCollection<DateTime>(
                AllPatients.Select(p => p.Appointmeny.Date)
                          .Distinct()
                          .OrderBy(d => d)
            );
            //parameters.Add("AvailableDates", AvailableAppointmentDates.ToList());
            //var dates = navigationContext.Parameters["AvailableDates"] as List<DateTime>;
            //AvailableAppointmentDates = new ObservableCollection<DateTime>(dates);
            //navigationContext.Parameters.Add("AvailableAppointmentDates", AvailableAppointmentDates);
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
        }
    }
}
