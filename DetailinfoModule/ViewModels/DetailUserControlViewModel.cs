using DetailinfoModule.Interface;
using DetailinfoModule.Models;
using DetailinfoModule.Services;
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

            public ObservableCollection<TreatmentStepModel> CarePath { get; set; }
            public PatientModel patient { get; set; }
            public DelegateCommand<string> currentTask { get; set; }
            private readonly IRegionManager _regionManager;
            private readonly ILoadPatient _loadPatient;
            private readonly ILoadCarePath _loadCarePath;

            public DetailUserControlViewModel(IRegionManager regionManager, LoadPatientService loadPatient, LoadCarePathService loadCarePath)
            {
                _regionManager = regionManager;
                _loadPatient = loadPatient;
                _loadCarePath = loadCarePath;
                currentTask = new DelegateCommand<string>(OnClick);

                patient = _loadPatient.Load_Patient();
                CarePath = _loadCarePath.Load_CarePath(patient);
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
