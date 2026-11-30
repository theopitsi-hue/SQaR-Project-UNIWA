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
        // Η κεντρική αποθήκη προϊόντων που μοιράζονται και οι 3 οθόνες
        public List<Product> SharedProducts { get; set; } = new List<Product>();

        private AddProductControl addView;
        private InventoryControl inventoryView;
        private SearchOrderControl searchView;

        public MainWindow()
        {
            InitializeComponent();

            // Αρχικοποίηση των 3 οθονών περνώντας τους την κοινή λίστα
            addView = new AddProductControl(SharedProducts);
            inventoryView = new InventoryControl(SharedProducts);
            searchView = new SearchOrderControl(SharedProducts);

            MainContentArea.Content = addView;
        }

        private void btnNavAdd_Click(object sender, RoutedEventArgs e)
        {
            MainContentArea.Content = addView;
            HighlightButton(btnNavAdd);
        }

        private void btnNavInventory_Click(object sender, RoutedEventArgs e)
        {
            inventoryView.RefreshInventory(); 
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
            var activeBg = (SolidColorBrush)Application.Current.Resources["amethyst"];

            btnNavAdd.Background = transparent;
            btnNavInventory.Background = transparent;
            btnNavSearch.Background = transparent;

            activeButton.Background = activeBg;
        }
    }

    // Βοηθητική κλάση ώστε τα DataGrids του WPF να διαβάζουν τα fields της κλάσης Product
    public class ProductRow
    {
        public Product RawProduct { get; }
        public string Barcode => RawProduct.barcode;
        public string Κατηγορία => RawProduct.category;
        public string Χώρα => RawProduct.country;
        public int Απόθεμα => RawProduct.stock;
        public double Τιμή => RawProduct.price;
        public int Έκπτωση => RawProduct.discount;

        public ProductRow(Product p)
        {
            RawProduct = p;
        }
    }
}