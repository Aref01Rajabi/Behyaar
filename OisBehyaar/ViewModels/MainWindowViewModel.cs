using DetailinfoModule.Views;
using Prism.Commands;
using Prism.Modularity;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using System.Windows.Input;
using TabPatientModule.Views;
using TabTaskModule.Views;
using TabTimeLineModule.Views;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ScheduleView;
using DelegateCommand = Prism.Commands.DelegateCommand;


namespace OisBehyaar.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        public DelegateCommand WindowLoadedCommand { get; set; }

        IRegionManager _regionManager;

        public MainWindowViewModel(IRegionManager regionManager)
        {
            _regionManager = regionManager;
            _regionManager.RegisterViewWithRegion("DetailInfoRegion", typeof(DetailUserControl));
            WindowLoadedCommand = new DelegateCommand(Window_Loaded);
        }

        private void Window_Loaded()
        {
            _regionManager.RequestNavigate("TabTaskRegion", nameof(TabTaskView));
            _regionManager.RequestNavigate("TabPatientRegion", nameof(TabPatientView));
            _regionManager.RequestNavigate("TabTimeLineRegion", nameof(TabTimeLineView));
        }
    }
}

