using ManageProductsLib;
using ProductManagerClient.UserControls;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace ProductManagerClient
{
    public partial class MainWindow : Window
    {
       
        private AddProductControl addView = new AddProductControl();
        private InventoryControl inventoryView = new InventoryControl();
        private SearchOrderControl searchView = new SearchOrderControl();

        public MainWindow()
        {
            InitializeComponent();
            MainContentArea.Content = addView;
        }

        private void btnNavAdd_Click(object sender, RoutedEventArgs e)
        {
            MainContentArea.Content = addView;
            HighlightButton(btnNavAdd);
        }

        private void btnNavInventory_Click(object sender, RoutedEventArgs e)
        {
            MainContentArea.Content = inventoryView;
            HighlightButton(btnNavInventory);
        }

        private void btnNavSearch_Click(object sender, RoutedEventArgs e)
        {
            MainContentArea.Content = searchView;
            HighlightButton(btnNavSearch);
        }

     
        private void HighlightButton(System.Windows.Controls.Button activeButton)
        {
            var transparent = Brushes.Transparent;
            var activeBg = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#AD3DB3"));

            btnNavAdd.Background = transparent;
            btnNavInventory.Background = transparent;
            btnNavSearch.Background = transparent;

            activeButton.Background = activeBg;
        }
    }
}