using Prism.Ioc;
using Prism.Modularity;
using Prism.Regions;
using TabTaskModule.ViewModels;
using TabTaskModule.Views;

namespace TabTaskModule
{
    public class TabTaskModuleModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            //var regionManager = containerProvider.Resolve<IRegionManager>();
            //regionManager.RegisterViewWithRegion("TabTaskRegion", typeof(TabTaskView));
        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<TabTaskView>();
        }
    }
}