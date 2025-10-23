using ModuleA.ViewModels;
using ModuleA.Views;
using Prism.Ioc;
using Prism.Modularity;
using System.Windows.Controls;

namespace ModuleA
{
    public class ModuleAModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            
        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<ViewA>();
            containerRegistry.RegisterForNavigation<ViewB>();

            // 注册视图到区域
            containerRegistry.RegisterForNavigation<MainContent>();
            // 注册主菜单视图到菜单区域
            containerRegistry.RegisterForNavigation<MainMenu>();
            // 注册左部区域
            containerRegistry.RegisterForNavigation<LeftContent>();
            
            containerRegistry.RegisterDialogWindow<MyCustomWindow>();
            containerRegistry.RegisterDialog<NotificationDialog, NotificationDialogViewModel>();
        }
    }
}