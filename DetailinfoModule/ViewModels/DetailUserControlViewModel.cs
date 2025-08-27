using DataBase.Interfaces;
using DataBase.Models;
using DataBase.Services;
using Microsoft.EntityFrameworkCore.Storage;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace DetailinfoModule.ViewModels
{
    public class DetailUserControlViewModel : BindableBase
    {

        private ObservableCollection<TreatmentStepModel> _carePath;
        public ObservableCollection<TreatmentStepModel> CarePath
        {
            get { return _carePath; }
            set => SetProperty(ref _carePath, value);
        }
        private PatientModel _patient;
        public PatientModel Patient
        {
            get => _patient;
            set => SetProperty(ref _patient, value);
        }
        public DelegateCommand<string> currentTask { get; set; }
            private readonly IRegionManager _regionManager;
            private readonly ILoadCarePathService _loadCarePath;
            private LoadPatientService loadPatientService { get; set; }
            public DetailUserControlViewModel(IRegionManager regionManager, LoadPatientService loadPatient, ILoadCarePathService loadCarePath)
            {
                _regionManager = regionManager;
            _loadCarePath = loadCarePath;
            currentTask = new DelegateCommand<string>(OnClick);
                loadPatientService = loadPatient;
                loadPatientService.RefreshDetaiolUserControl += RefreshPage;
            Patient = loadPatientService.GetSelectedPatientDetailInfo();
            
        }

          
            private void RefreshPage()
            {
            Patient = loadPatientService.GetSelectedPatientDetailInfo();
            CarePath = _loadCarePath.Load_CarePath(Patient);
        }


            private void OnClick(string StepName)
            {
                string viewName = StepName switch
                {
                    "Registery" => "RegisteryUserControl",
                    "Scan" => "ScanUserControl",
                    "RadioTherapy" => "RadioTherapyUserControl",
                    "Follow_up" => "FollowUpUserControl",
                    _ => throw new NotImplementedException()
                };

                _regionManager.RequestNavigate("ContentRegion", viewName);
            }
        
    }
}
