using Microsoft.EntityFrameworkCore;
using ModuleA.Database;
using System.Windows.Controls;
using System.Windows.Data;

namespace ModuleA.Views
{
    /// <summary>
    /// Interaction logic for ViewB
    /// </summary>
    public partial class ViewB : UserControl
    {
        private readonly ProductContext _context = new ProductContext();
        private CollectionViewSource categoryViewSource;
        public ViewB()
        {
            InitializeComponent();
            categoryViewSource = (CollectionViewSource)FindResource(nameof(categoryViewSource));
            this.Loaded += ViewB_Loaded;
        }

        private void ViewB_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            // this is for demo purposes only, to make it easier to get up and running
            _context.Database.EnsureCreated();

            // load the entities into EF Core
            _context.Categories.Load();

            // bind to the source
            categoryViewSource.Source =_context.Categories.Local.ToObservableCollection(); 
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
