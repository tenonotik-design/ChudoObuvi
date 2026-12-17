using ChudoObuvi.Models;
using ChudoObuvi.Services;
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

namespace ChudoObuvi
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<ProductView> allProducts = null!;

        public MainWindow()
        {
            InitializeComponent();
            LoadCategories();
            LoadProducts();

            btnOrder.Visibility = CurrentUser.IsAuthorized ? Visibility.Visible : Visibility.Collapsed;
            btnOrders.Visibility = CurrentUser.IsManager ? Visibility.Visible : Visibility.Collapsed;

            txtUserInfo.Text = $"{CurrentUser.FullName} ({CurrentUser.Role})";
        }

        private void LoadProducts()
        {
            allProducts = DatabaseHelper.LoadProducts();
            ApplyFilters();
        }

        private void LoadCategories()
        {
            comboCategory.Items.Clear();
            comboCategory.Items.Add(new ComboBoxItem { Content = "Все категории", IsSelected = true });

            var categoriesTable = DatabaseHelper.ExecuteQuery("SELECT CategoryName FROM Categories ORDER BY CategoryName");
            foreach (System.Data.DataRow row in categoriesTable.Rows)
            {
                comboCategory.Items.Add(row["CategoryName"].ToString());
            }
        }

        private void ApplyFilters()
        {
            if (allProducts == null) return;

            var query = allProducts.AsEnumerable();

            // Фильтр по категории
            if (comboCategory.SelectedItem is ComboBoxItem item && item.Content.ToString() == "Все категории")
            {
                // без фильтра
            }
            else if (comboCategory.SelectedItem != null)
            {
                string? selectedCategoryName = comboCategory.SelectedItem?.ToString();
                if (selectedCategoryName is not null)
                {
                    query = query.Where(p => p.CategoryName == selectedCategoryName);
                }
            }

            // Поиск по наименованию и описанию (описание в модели нет — добавим позже)
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                string search = txtSearch.Text.Trim().ToLower();
                query = query.Where(p => p.ProductName.ToLower().Contains(search) || p.Composition.ToLower().Contains(search));
            }

            // Сортировка
            if (comboSort.SelectedIndex == 1)
                query = query.OrderBy(p => p.Price);
            else if (comboSort.SelectedIndex == 2)
                query = query.OrderByDescending(p => p.Price);

            var list = query.ToList();
            itemsProducts.ItemsSource = list;
        }

        private void btnOrder_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAuthorized)
            {
                MessageBox.Show("Для оформления заказа необходимо войти в систему.",
                    "Требуется авторизация", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OrderWindow orderWindow = new OrderWindow();
            orderWindow.Owner = this;
            orderWindow.ShowDialog();
        }

        private void btnOrders_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow ordersWindow = new OrdersWindow();
            ordersWindow.Owner = this;
            ordersWindow.ShowDialog();
            LoadProducts();
        }

        private void ProductCard_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement element && element.Tag is int productId)
            {
                if (!CurrentUser.IsAuthorized)
                {
                    MessageBox.Show("Для оформления заказа необходимо войти в систему.",
                        "Требуется авторизация", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                ProductDetailWindow detailWindow = new ProductDetailWindow(productId);
                detailWindow.Owner = this;
                detailWindow.ShowDialog();
                LoadProducts();
            }
        }

        private void comboCategory_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void comboSort_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
    }

}