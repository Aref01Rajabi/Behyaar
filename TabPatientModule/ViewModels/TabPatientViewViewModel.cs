using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prism.Commands;
using Prism.Mvvm;
using DataBase.Models;
using DataBase.Interfaces;
using DataBase.Services;
using System.Collections.ObjectModel;

namespace TabPatientModule.ViewModels
{
    public class TabPatientViewViewModel : BindableBase
    {
        public ObservableCollection<DateTime> AvailableAppointmentDates { get; set; }
        public ObservableCollection<PatientModel> AllPatients { get; set; }


        private readonly ILoadPatient _loadPatient;
        public TabPatientViewViewModel(ILoadPatient loadPatient)
        {
            _loadPatient = loadPatient;
            AllPatients = _loadPatient.LoadMethod();

            AvailableAppointmentDates = new ObservableCollection<DateTime>(
                AllPatients.Select(p => p.Appointmeny.Date)
                          .Distinct()
                          .OrderBy(d => d)
            );

            FilteredPatients = new ObservableCollection<PatientModel>(AllPatients);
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

        public void ApplyFiltersForPatients()
        {
            var filtered = AllPatients.AsEnumerable();

            if (SelectedDatePatient.HasValue)
            {
                filtered = filtered.Where(p => p.Appointmeny.Date == SelectedDatePatient.Value.Date);
            }

            if (!string.IsNullOrWhiteSpace(SearchPatient))
            {
                filtered = filtered.Where(p => p.FullName.Contains(SearchPatient, StringComparison.OrdinalIgnoreCase));
            }

            FilteredPatients = new ObservableCollection<PatientModel>(filtered);
        }
    }
}
