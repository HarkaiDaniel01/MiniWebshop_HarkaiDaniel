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
using NetworkHelper;

namespace WPF_miniwebshopHD
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Products> products = new List<Products>();
        List<string> categoryList = new List<string>();
        public MainWindow()
        {
            InitializeComponent();
            TablazatFeltolt();
            KategoriaFeltolt();
        }

        private void KategoriaFeltolt()
        {
            categoryList = products.Select(x => x.category).Distinct().ToList();

            cb_category.ItemsSource = categoryList;
            cb_category.SelectedIndex = 0;

            cb_kategoriaSzures.Items.Add("Összes");
            foreach (var item in categoryList) cb_kategoriaSzures.Items.Add(item);
            cb_kategoriaSzures.SelectedIndex = 0;
        }

        private void TablazatFeltolt()
        {
            string url = "http://localhost:3000/products";
            products = Backend.GET(url).Send().As<List<Products>>();
            productsTable.ItemsSource = products;
        }

        private void btn_add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tx_name.Text) || string.IsNullOrWhiteSpace(tx_price.Text) || cb_category.SelectedIndex == -1)
            {
                MessageBox.Show("Hiba!", "Minden mezőt ki kell tölteni!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(tx_price.Text, out decimal price) || price < 1)
            {
                MessageBox.Show("Az ár csak szám lehet és nem lehet negatív vagy nulla!", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool ok = false;
            if (checkbox_inStock.IsChecked == true) ok = true;

            var newProduct = new
            {
                name = tx_name.Text,
                price = tx_price.Text,
                category = cb_category.SelectedItem,
                inStock = ok
            };

            string url = "http://localhost:3000/termekFeltolt";

            try
            {
                Backend.POST(url).Body(newProduct).Send();
                MessageBox.Show("Sikeres adatfelvitel!", "A termék sikeresen hozzáadva!", MessageBoxButton.OK, MessageBoxImage.Information);

                tx_name.Text = "";
                tx_price.Text = "";
                TablazatFeltolt();
            } catch (Exception ex)
            {
                MessageBox.Show("Hiba!", "Hiba történt a hozzáadás során!\n" + ex.Message, MessageBoxButton.OK,MessageBoxImage.Warning);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Products selectedProduct = productsTable.SelectedItem as Products;
            if (selectedProduct == null)
            {
                MessageBox.Show("Válassz ki egy terméket");
                return;
            }

            if (string.IsNullOrWhiteSpace(tx_name.Text) || string.IsNullOrWhiteSpace(tx_price.Text) || cb_category.SelectedIndex == -1)
            {
                MessageBox.Show("Hiba!", "Minden mezőt ki kell tölteni!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(tx_price.Text, out decimal price) || price < 1)
            {
                MessageBox.Show("Az ár csak szám lehet és nem lehet negatív vagy nulla!", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool ok = false;
            if (checkbox_inStock.IsChecked == true) ok = true;

            var newProduct = new
            {
                name = tx_name.Text,
                price = tx_price.Text,
                category = cb_category.SelectedItem,
                inStock = ok
            };

            string url = $"http://localhost:3000/termekModosit/{selectedProduct.id}";

            try
            {
                Backend.PUT(url).Body(newProduct).Send();
                MessageBox.Show("Sikeres módosítás!", "A termék sikeresen módosítva!", MessageBoxButton.OK, MessageBoxImage.Information);
                TablazatFeltolt();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba!", "Hiba történt a módosítás során!\n" + ex.Message, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void productsTable_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Products selectedProduct = productsTable.SelectedItem as Products;

            if (selectedProduct != null)
            {
                tx_name.Text = selectedProduct.name;
                tx_price.Text = selectedProduct.price.ToString();
                cb_category.SelectedItem = selectedProduct.category;

                if (selectedProduct.inStock == true) checkbox_inStock.IsChecked = true;
                else checkbox_inStock.IsChecked= false;
            }
        }

        private void bt_Torles_Click(object sender, RoutedEventArgs e)
        {
            Products selectedProduct = productsTable.SelectedItem as Products;
            if (selectedProduct == null)
            {
                MessageBox.Show("Válassz ki egy terméket!");
                return;
            }

            MessageBoxResult confirm = MessageBox.Show($"Biztosan törlöd ezt a terméket? {selectedProduct.name}\n", "Törlés", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            string url = $"http://localhost:3000/termekTorol/{selectedProduct.id}";

            try
            {
                Backend.DELETE(url).Send();
                MessageBox.Show("Termék törlése megtörtént", "Törlés", MessageBoxButton.OK, MessageBoxImage.Information);
                TablazatFeltolt();
            } catch (Exception ex)
            {
                MessageBox.Show("Hiba!", "Hiba történt a törlés során!\n" + ex.Message, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void bt_frissites_Click(object sender, RoutedEventArgs e)
        {
            tx_name.Text = "";
            tx_price.Text = "";
            TablazatFeltolt();
        }

        private void bt_szures_Click(object sender, RoutedEventArgs e)
        {
            var ok = false;
            if (checkbox_szures.IsChecked == true) ok = true;

            var szurtAdatok = products.Where(x => x.inStock == ok).ToList();

            if (cb_kategoriaSzures.SelectedItem.ToString() != "Összes") szurtAdatok = szurtAdatok.Where(x => x.category == cb_kategoriaSzures.SelectedItem.ToString()).ToList();

            productsTable.ItemsSource = szurtAdatok;

        }
    }
}
