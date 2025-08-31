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
using System.Windows.Media;
using DataBase.LoadCarePathService;
using System.ComponentModel;
using Prism.Regions;

namespace TabTaskModule.ViewModels
{
    public class TabTaskViewModel : BindableBase, INavigationAware
    {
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
            if(SelectedPatient!=null)
                LoadPatientService.SetSelectedPatientDetailInfo(SelectedPatient);
        }


        private PatientModel _selectedPatient;
        public PatientModel SelectedPatient
        {
            get { return _selectedPatient; }
            set { SetProperty(ref _selectedPatient, value); }
        }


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


        public TabTaskViewModel(LoadPatientService loadPatientService,LoadCarePathService loadCarePathService)
        {
            AllPatients = DataBase.Services.LoadPatientService.Patients;
            FilteredTasks = new ObservableCollection<PatientModel>(AllPatients);
            LoadPatientService = loadPatientService;
            SelectedItemChangedCommand = new DelegateCommand(SendPatienDeltialInfoToDB);
 
        }

        public void ApplyFiltersForTasks()
        {
            var filtered = AllPatients.AsEnumerable();

            if (SelectedDateTask != null)
            {
                filtered = filtered.Where(p => p.Appointmeny.Date == SelectedDateTask.Value.Date);
            }

            if (!string.IsNullOrWhiteSpace(SearchTask))
            {
                filtered = filtered.Where(p => p.Task.Contains(SearchTask, StringComparison.OrdinalIgnoreCase));
            }

            FilteredTasks = new ObservableCollection<PatientModel>(filtered);
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            AvailableAppointmentDates = new ObservableCollection<DateTime>(
                            AllPatients.Select(p => p.Appointmeny.Date)
                                      .Distinct()
                                      .OrderBy(d => d)
                        );
        }
    }
}
