using ModuleA.Views;
using System.Diagnostics;
using System.Windows;

namespace BasicRegionNavigation.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(IRegionManager regionManager)
        {
            InitializeComponent();
            // 注册视图到区域
            regionManager.RegisterViewWithRegion("ContentRegion", typeof(MainContent));
            // 注册主菜单视图到菜单区域
            regionManager.RegisterViewWithRegion("MenuRegion", typeof(MainMenu));
            // 注册左部区域
            regionManager.RegisterViewWithRegion("LeftContentRegion", typeof(LeftContent));
        }

        private void DockPanel_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void MaximizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = this.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Process.GetCurrentProcess().Kill();
        }
    }
}
