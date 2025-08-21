using OisBehyaar.Views;
using Prism.Ioc;
using Prism.Modularity;
using System.Windows;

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
           
        }

        protected override void ConfigureModuleCatalog(IModuleCatalog moduleCatalog)
        {
            moduleCatalog.AddModule<TabTaskModule.TabTaskModuleModule>();
            moduleCatalog.AddModule<TabPatientModule.TabPatientModuleModule>();
            moduleCatalog.AddModule<DetailinfoModule.DetailinfoModuleModule>();
            //base.ConfigureModuleCatalog(moduleCatalog);

            //moduleCatalog.AddModule
            //    (
            //    new ModuleInfo
            //    {
            //        ModuleName = "TabTaskModule",
            //        ModuleType = "TabTaskModule.TabTaskModuleModule",
            //        InitializationMode = InitializationMode.OnDemand
            //    }
            //    );

            //moduleCatalog.AddModule
            //    (
            //    new ModuleInfo
            //    {
            //        ModuleName = "TabTaskModule",
            //        ModuleType = "TabPatientModule.TabPatientModuleModule",
            //        InitializationMode = InitializationMode.OnDemand
            //    }
            //    );
        }
    }
}
