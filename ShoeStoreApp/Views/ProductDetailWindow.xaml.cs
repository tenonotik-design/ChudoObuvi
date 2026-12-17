using ChudoObuvi.Models;
using ChudoObuvi.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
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
using System.Windows.Shapes;

namespace ChudoObuvi
{
    /// <summary>
    /// Логика взаимодействия для ProductDetailWindow.xaml
    /// </summary>
    public partial class ProductDetailWindow : Window
    {
        private int productId;
        private decimal currentPrice;
        private int selectedStockItemId;
        private int selectedAvailableQuantity;

        public ProductDetailWindow(int productId)
        {
            InitializeComponent();
            this.productId = productId;
            LoadProduct();
            LoadSizes();
        }

        private void LoadProduct()
        {
            string sqlQuery = @"
                SELECT p.ProductName, p.Composition, p.Description, p.Price, p.ImagePath,
                       c.CategoryName, m.ManufacturerName
                FROM Products p
                JOIN Categories c ON c.CategoryId = p.CategoryId
                JOIN Manufacturers m ON m.ManufacturerId = p.ManufacturerId
                WHERE p.ProductId = @ProductId";

            DataTable productTable = DatabaseHelper.ExecuteQuery(sqlQuery,
                new SqlParameter("@ProductId", productId));
            DataRow row = productTable.Rows[0];

            txtManufacturer.Text = row["ManufacturerName"].ToString();
            txtProductName.Text = row["ProductName"].ToString();
            txtCategory.Text = row["CategoryName"].ToString();
            txtComposition.Text = "Состав: " + row["Composition"];
            txtDescription.Text = row["Description"].ToString();

            currentPrice = Convert.ToDecimal(row["Price"]);
            txtPrice.Text = $"{currentPrice:N2} ₽ (со скидкой)";

            string imageFile = row["ImagePath"] == DBNull.Value ? "picture.png" : row["ImagePath"].ToString()!;
            string imagesFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            string fullPath = System.IO.Path.Combine(imagesFolder, imageFile);
            if (!System.IO.File.Exists(fullPath))
                fullPath = System.IO.Path.Combine(imagesFolder, "picture.png");
            imgProduct.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(fullPath));
        }

        private void LoadSizes()
        {
            string sqlQuery = @"
                SELECT si.StockItemId, s.SizeValue, si.Quantity
                FROM StockItems si
                JOIN Sizes s ON s.SizeId = si.SizeId
                WHERE si.ProductId = @ProductId AND si.Quantity > 0
                ORDER BY s.SizeValue";

            DataTable sizesTable = DatabaseHelper.ExecuteQuery(sqlQuery,
                new SqlParameter("@ProductId", productId));

            comboSize.Items.Clear();
            foreach (DataRow row in sizesTable.Rows)
            {
                ComboBoxItem item = new ComboBoxItem
                {
                    Content = row["SizeValue"].ToString(),
                    Tag = new
                    {
                        StockItemId = Convert.ToInt32(row["StockItemId"]),
                        Quantity = Convert.ToInt32(row["Quantity"])
                    }
                };
                comboSize.Items.Add(item);
            }
        }

        private void comboSize_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comboSize.SelectedItem is ComboBoxItem item && item.Tag != null)
            {
                dynamic data = item.Tag;
                selectedStockItemId = data.StockItemId;
                selectedAvailableQuantity = data.Quantity;
                txtAvailable.Text = $"Доступно: {selectedAvailableQuantity} пар";
                txtQuantity.Text = "1";
            }
        }

        private void btnMinus_Click(object sender, RoutedEventArgs e)
        {
            int qty = int.Parse(txtQuantity.Text);
            if (qty > 1)
                txtQuantity.Text = (qty - 1).ToString();
        }

        private void btnPlus_Click(object sender, RoutedEventArgs e)
        {
            int qty = int.Parse(txtQuantity.Text);
            if (qty < selectedAvailableQuantity)
                txtQuantity.Text = (qty + 1).ToString();
        }

        private void btnAddToOrder_Click(object sender, RoutedEventArgs e)
        {
            if (comboSize.SelectedItem == null)
            {
                MessageBox.Show("Выберите размер.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int qty = int.Parse(txtQuantity.Text);
            if (qty < 1 || qty > selectedAvailableQuantity)
            {
                MessageBox.Show($"Некорректное количество. Доступно: {selectedAvailableQuantity}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Проверка, нет ли уже этой позиции в заказе
            if (OrderCart.Items.Any(i => i.StockItemId == selectedStockItemId))
            {
                MessageBox.Show("Эта позиция уже добавлена в заказ. Измените количество в корзине.",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OrderCart.Items.Add(new OrderItemView
            {
                StockItemId = selectedStockItemId,
                ProductName = txtProductName.Text,
                ManufacturerName = txtManufacturer.Text,
                SizeValue = decimal.Parse(((ComboBoxItem)comboSize.SelectedItem).Content.ToString()!),
                Quantity = qty,
                UnitPrice = currentPrice
            });

            MessageBox.Show("Товар добавлен в заказ.", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
