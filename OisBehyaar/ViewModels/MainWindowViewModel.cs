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
using TabTaskModule.Views;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ScheduleView;
using DelegateCommand = Prism.Commands.DelegateCommand;


namespace OisBehyaar.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        //public ICommand LoadedCommand { get; }
        IRegionManager _regionManager;

        public MainWindowViewModel(IRegionManager regionManager)
        {
            //LoadedCommand = new DelegateCommand(OnLoaded);
            _regionManager = regionManager;
            _regionManager.RegisterViewWithRegion("DetailInfoRegion", typeof(DetailUserControl));
        }

        //private void OnLoaded()
        //{
        //    _regionManager.RequestNavigate("TabTaskRegion", nameof(TabTaskView));
        //}
    }
}

