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
    public class TabTaskViewModel : BindableBase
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
        public TabTaskViewModel(/*ILoadPatient loadPatient*/)
        {
            //_loadPatient = loadPatient;
            //AllPatients = _loadPatient.LoadMethod();

            AllPatients = DataBase.Services.LoadPatientService.Patients;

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
