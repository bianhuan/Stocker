using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ModuleA.Views
{
    /// <summary>
    /// MainMenu.xaml 的交互逻辑
    /// </summary>
    public partial class MainMenu : UserControl
    {
        //private readonly IRegionManager _regionManager;
        public MainMenu(IRegionManager _regionManager)
        {
            InitializeComponent();
        }

        private void ClickMenu(object sender, RoutedEventArgs e)
        {
            var item = sender as MenuItem;
            //_regionManager.RequestNavigate("ContentRegion", item.Tag?.ToString());
        }
    }
}
