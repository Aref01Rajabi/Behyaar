using DataBase.Models;
using DetailinfoModule.Interface;
using DetailinfoModule.Models;
using DetailinfoModule.Services;
using Microsoft.EntityFrameworkCore.Storage;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using DataBase.Services;

namespace DetailinfoModule.ViewModels
{
    public class DetailUserControlViewModel : BindableBase
    {

            public ObservableCollection<TreatmentStepModel> CarePath { get; set; }
        private PatientModel _patient;
        public PatientModel Patient
        {
            get => _patient;
            set => SetProperty(ref _patient, value);
        }
        public DelegateCommand<string> currentTask { get; set; }
            private readonly IRegionManager _regionManager;
            private readonly ILoadCarePath _loadCarePath;
            private LoadPatientService loadPatientService { get; set; }
            public DetailUserControlViewModel(IRegionManager regionManager, LoadPatientService loadPatient/*, LoadCarePathService loadCarePath*/)
            {
                _regionManager = regionManager;
                //_loadCarePath = loadCarePath;
                currentTask = new DelegateCommand<string>(OnClick);
                loadPatientService = loadPatient;
                loadPatientService.RefreshDetaiolUserControl += RefreshPage;
            //patient = loadPatientService.GetSelectedPatientDetailInfo(); 
            //CarePath = _loadCarePath.Load_CarePath(patient);
            }


            private void RefreshPage()
            {
            Patient = loadPatientService.GetSelectedPatientDetailInfo();
                 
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
