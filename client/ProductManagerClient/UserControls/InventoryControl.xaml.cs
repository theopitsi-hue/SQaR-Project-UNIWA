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
    public partial class InventoryControl : UserControl
    {
        private List<Product> _products;

        public InventoryControl(List<Product> products)
        {
            InitializeComponent();
            _products = products;
        }

        public void RefreshInventory()
        {
            // Γέμισμα του πίνακα
            dgProducts.ItemsSource = _products.Select(p => new ProductRow(p)).ToList();

            // Υπολογισμός συνολικού κόστους αποθήκης 
            double totalCost = 0;
            foreach (var product in _products)
            {
                double priceWithSupplyAndTaxes = 0;
                double discountAmount = 0;
                double finalPrice = 0;
                // Υπολογισμός κόστους 
                LibFunctions.CalculateCost(product, ref priceWithSupplyAndTaxes, ref discountAmount, ref finalPrice);
                totalCost += finalPrice * product.stock;
            }
            lblTotalWarehouseCost.Text = $"{totalCost:F2} €";

            // Μηδενισμός ανάλυσης επιλεγμένου προϊόντος
            lblInitialPrice.Text = "0.00 €";
            lblPriceWithTaxes.Text = "0.00 €";
            lblDiscountAmount.Text = "0.00 €";
            lblFinalPrice.Text = "0.00 €";
        }

        private void dgProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgProducts.SelectedItem is ProductRow selectedRow)
            {
                Product prd = selectedRow.RawProduct;
                double priceWithSupplyAndTaxes = 0;
                double discountAmount = 0;
                double finalPrice = 0;

                // Υπολογισμός κόστους 
                LibFunctions.CalculateCost(prd, ref priceWithSupplyAndTaxes, ref discountAmount, ref finalPrice);

                lblInitialPrice.Text = $"{prd.price:F2} €";
                lblPriceWithTaxes.Text = $"{priceWithSupplyAndTaxes:F2} €";
                lblDiscountAmount.Text = $"{discountAmount:F2} €";
                lblFinalPrice.Text = $"{finalPrice:F2} €";
            }
        }
    }
}
