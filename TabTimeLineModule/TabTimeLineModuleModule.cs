using Prism.Ioc;
using Prism.Modularity;
using Prism.Regions;
using TabTimeLineModule.Views;

namespace TabTimeLineModule
{
    public class TabTimeLineModuleModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {

        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<TabTimeLineView>();
        }
    }
}