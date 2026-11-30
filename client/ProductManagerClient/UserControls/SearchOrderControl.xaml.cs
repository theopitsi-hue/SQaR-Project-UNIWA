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
using ManageProductsLib;

namespace ProductManagerClient.UserControls
{
    public partial class SearchOrderControl : UserControl
    {
        private List<Product> _products;

        public SearchOrderControl(List<Product> products)
        {
            InitializeComponent();
            _products = products;
        }

        // Αναζήτηση ανά Χώρα
        private void btnSearchCountry_Click(object sender, RoutedEventArgs e)
        {
            string country = txtSearchCountry.Text.Trim();
            if (string.IsNullOrEmpty(country))
            {
                MessageBox.Show("Πληκτρολογήστε μια χώρα (π.χ. Ελλάδα).", "Προσοχή", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Product[] found = LibFunctions.CountryProducts(_products.ToArray(), country);
            dgCountryProducts.ItemsSource = found.Select(p => new ProductRow(p)).ToList();
        }

        // Εντοπισμός Ελλείψεων ανά Χώρα & Όριο
        private void btnFindShortages_Click(object sender, RoutedEventArgs e)
        {
            string country = txtShortageCountry.Text.Trim();
            if (string.IsNullOrEmpty(country) || !int.TryParse(txtStockLimit.Text, out int limit) || limit < 0)
            {
                MessageBox.Show("Συμπληρώστε έγκυρη Χώρα και θετικό Όριο Αποθέματος.", "Σφάλμα", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Product[] shortages = [];
            LibFunctions.ProductsToOrder(_products.ToArray(), limit, country, ref shortages);
            dgShortages.ItemsSource = shortages.Select(p => new ProductRow(p)).ToList();
        }
    }
}