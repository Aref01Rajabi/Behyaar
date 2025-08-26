using Prism.Ioc;
using Prism.Modularity;
using Prism.Regions;
using TimeLineModule.Views;

namespace TimeLineModule
{
    public class TimeLineModuleModule : IModule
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