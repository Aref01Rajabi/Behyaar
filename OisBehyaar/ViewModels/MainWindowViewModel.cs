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
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ScheduleView;


namespace OisBehyaar.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        //private readonly IModuleManager _moduleManager;
        //private readonly IRegionManager _regionManager;
        public MainWindowViewModel(IRegionManager regionManager/*, IModuleManager moduleManager*/)
        {
            regionManager.RegisterViewWithRegion("DetailInfoRegion", typeof(DetailUserControl));
            //_moduleManager = moduleManager;
            //_regionManager = regionManager;
        }
    }
}

