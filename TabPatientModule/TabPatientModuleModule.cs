using Prism.Ioc;
using Prism.Modularity;
using Prism.Regions;
using TabPatientModule.Views;

namespace TabPatientModule
{
    public class TabPatientModuleModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            //var regionManager = containerProvider.Resolve<IRegionManager>();
            //regionManager.RegisterViewWithRegion("TabPatientRegion", typeof(TabPatientView));
        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<TabPatientView>();
        }
    }
}