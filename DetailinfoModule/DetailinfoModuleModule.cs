using DataBase.Interfaces;
using DataBase.Services;
using DetailinfoModule.ViewModels;
using DetailinfoModule.Views;
using MediaFoundation;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Regions;

namespace DetailinfoModule
{
    public class DetailinfoModuleModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {

        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<DetailUserControl>();
        }
    }
}