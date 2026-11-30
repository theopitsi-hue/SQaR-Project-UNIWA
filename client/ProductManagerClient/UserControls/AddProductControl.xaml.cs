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
    public partial class AddProductControl : UserControl
    {
        private List<Product> _products;

        public AddProductControl(List<Product> products)
        {
            InitializeComponent();
            _products = products;

            // Φόρτωση των κατηγοριών από τη βιβλιοθήκη
            cmbCategory.ItemsSource = LibFunctions.PRD_CATEGORIES;
            cmbCategory.SelectedIndex = 0;
        }

        // Κουμπί Έλεγχος
        private void btnCheck_Click(object sender, RoutedEventArgs e)
        {
            string barcode = txtBarcode.Text.Trim();
            string errorMsg = "";

            if (LibFunctions.CheckBarcode(barcode, ref errorMsg))
            {
                string country = LibFunctions.FindCountry(barcode);
                lblBarcodeStatus.Text = $"Έγκυρο EAN-13 ({country})";
                lblBarcodeStatus.Foreground = Brushes.LightGreen;
            }
            else
            {
                lblBarcodeStatus.Text = $"Άκυρο: {errorMsg}";
                lblBarcodeStatus.Foreground = Brushes.IndianRed;
            }
        }

        // Κουμπί Καταχώρηση Προϊόντος
        private void btnSaveProduct_Click(object sender, RoutedEventArgs e)
        {
            string barcode = txtBarcode.Text.Trim();
            string errorMsg = "";

            //  Έλεγχος εγκυρότητας Barcode
            if (!LibFunctions.CheckBarcode(barcode, ref errorMsg))
            {
                lblSystemMessage.Text = $"Μη έγκυρο Barcode: {errorMsg}";
                lblSystemMessage.Foreground = Brushes.IndianRed;
                return;
            }

            //  Έλεγχος αριθμητικών πεδίων
            if (!int.TryParse(txtStock.Text, out int stock) || stock < 0 ||
                !double.TryParse(txtPrice.Text, out double price) || price < 0 ||
                !int.TryParse(txtDiscount.Text, out int discount) || discount < 0 || discount > 100)
            {
                lblSystemMessage.Text = "Ελέγξτε τους αριθμούς (Απόθεμα >= 0, Τιμή >= 0, Έκπτωση 0-100).";
                lblSystemMessage.Foreground = Brushes.IndianRed;
                return;
            }

            //  Δημιουργία & Αποθήκευση Product
            string country = LibFunctions.FindCountry(barcode);
            string category = cmbCategory.SelectedItem?.ToString() ?? "Ηλεκτρονικά";

            Product newPrd = new Product(barcode, country, stock, category, price, discount);
            _products.Add(newPrd);

            lblSystemMessage.Text = $"Το προϊόν ({barcode} - {country}) καταχωρήθηκε επιτυχώς!";
            lblSystemMessage.Foreground = Brushes.LightGreen;

            // Καθαρισμός φόρμας
            txtBarcode.Clear();
            txtStock.Clear();
            txtPrice.Clear();
            txtDiscount.Text = "0";
            lblBarcodeStatus.Text = "...";
            lblBarcodeStatus.Foreground = Brushes.White;
        }
    }
}