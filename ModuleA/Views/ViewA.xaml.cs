using ModuleA.Database;
using System.Windows.Controls;
using System.Windows.Data;

namespace ModuleA.Views
{
    /// <summary>
    /// Interaction logic for ViewA
    /// </summary>
    public partial class ViewA : UserControl
    {
        private readonly ProductContext _context = new ProductContext();
        private CollectionViewSource categoryViewSource;
        public ViewA()
        {
            InitializeComponent();
            this.Loaded += ViewA_Loaded;
        }

        private void ViewA_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            categoryViewSource = (CollectionViewSource)FindResource(nameof(categoryViewSource));
        }

        private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            // all changes are automatically tracked, including
            // deletes!
            _context.SaveChanges();

            // this forces the grid to refresh to latest values
            categoryDataGrid.Items.Refresh();
            productsDataGrid.Items.Refresh();
        }
    }
}
