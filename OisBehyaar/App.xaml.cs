using DataBase.Interfaces;
using DataBase.LoadCarePathService;
using DataBase.Services;
using DryIoc;
using OisBehyaar.Views;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Regions;
using System.Windows;
using TabTimeLineModule.ViewModels;

namespace OisBehyaar
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App
    {
        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterSingleton<LoadPatientService>();
            containerRegistry.Register<ILoadCarePathService,  LoadCarePathService>();
        }

        protected override void ConfigureModuleCatalog(IModuleCatalog moduleCatalog)
        {
            moduleCatalog.AddModule<TabTaskModule.TabTaskModuleModule>();
            moduleCatalog.AddModule<TabPatientModule.TabPatientModuleModule>();
            moduleCatalog.AddModule<DetailinfoModule.DetailinfoModuleModule>();
            moduleCatalog.AddModule<TabTimeLineModule.TabTimeLineModuleModule>();
        }
    }
}
