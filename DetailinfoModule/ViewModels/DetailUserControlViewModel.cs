using DataBase.Interfaces;
using DataBase.Models;
using DataBase.Services;
using Microsoft.EntityFrameworkCore.Storage;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Regions;
using System.Collections.ObjectModel;


namespace DetailinfoModule.ViewModels
{
    public class DetailUserControlViewModel : BindableBase
    {
        //Defining Services and Commands
        public DelegateCommand<string> currentTask { get; set; }
        private readonly IRegionManager _regionManager;
        private readonly ILoadCarePathService _loadCarePath;
        private LoadPatientService loadPatientService { get; set; }

        //Constructor
        public DetailUserControlViewModel(IRegionManager regionManager, LoadPatientService loadPatient, ILoadCarePathService loadCarePath)
        {
            _regionManager = regionManager;
            _loadCarePath = loadCarePath;
            currentTask = new DelegateCommand<string>(OnClick);
            loadPatientService = loadPatient;
            loadPatientService.RefreshDetaiolUserControl += RefreshPage;
        }


        //Care Path Property 
        private ObservableCollection<TreatmentStepModel> _carePath;
        public ObservableCollection<TreatmentStepModel> CarePath
        {
            get { return _carePath; }
            set => SetProperty(ref _carePath, value);
        }

        //Patient Property
        private PatientModel _patient;
        public PatientModel Patient
        {
            get => _patient;
            set => SetProperty(ref _patient, value);
        }




        //Refresh Page Method
        private void RefreshPage()
        {
        Patient = loadPatientService.GetSelectedPatientDetailInfo();
        CarePath = _loadCarePath.Load_CarePath(Patient);
        }

        //Navigation Method
        private void OnClick(string StepName)
        {
            string viewName = StepName switch
            {
                "Registery" => "RegisteryUserControl",
                "Scan" => "ScanUserControl",
                "RadioTherapy" => "RadioTherapyUserControl",
                "Follow_up" => "FollowUpUserControl"
            };

            _regionManager.RequestNavigate("ContentRegion", viewName);
        }
        
    }
}
