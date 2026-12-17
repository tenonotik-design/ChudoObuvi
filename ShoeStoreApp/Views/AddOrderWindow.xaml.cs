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
    /// Логика взаимодействия для AddOrderWindow.xaml
    /// </summary>
    public partial class AddOrderWindow : Window
    {
        private List<OrderItemView> orderItems = new List<OrderItemView>();

        public AddOrderWindow()
        {
            InitializeComponent();
            dpOrderDate.SelectedDate = DateTime.Today;
            LoadProducts();
        }

        private void LoadProducts(string search = "")
        {
            string sqlQuery = @"
                SELECT p.ProductId, p.ProductName, c.CategoryName, m.ManufacturerName, p.Price
                FROM Products p
                JOIN Categories c ON c.CategoryId = p.CategoryId
                JOIN Manufacturers m ON m.ManufacturerId = p.ManufacturerId
                WHERE p.ProductName LIKE @Search OR p.Composition LIKE @Search
                ORDER BY p.ProductName";

            DataTable productsTable = DatabaseHelper.ExecuteQuery(sqlQuery,
                new SqlParameter("@Search", $"%{search}%"));
            gridProducts.ItemsSource = productsTable.DefaultView;
        }

        private void txtSearchProduct_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            LoadProducts(txtSearchProduct.Text.Trim());
        }

        private void gridProducts_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            AddSelectedProduct();
        }

        private void btnAddItem_Click(object sender, RoutedEventArgs e)
        {
            AddSelectedProduct();
        }

        private void AddSelectedProduct()
        {
            if (gridProducts.SelectedItem is DataRowView row)
            {
                int productId = Convert.ToInt32(row["ProductId"]);
                ProductDetailWindow detailWindow = new ProductDetailWindow(productId);
                detailWindow.Owner = this;
                detailWindow.ShowDialog();

                // После закрытия формы товара, если товар добавлен в OrderCart — переносим в локальный список
                if (OrderCart.Items.Count > 0)
                {
                    foreach (var item in OrderCart.Items)
                    {
                        orderItems.Add(item);
                    }
                    OrderCart.Clear();
                    MessageBox.Show($"Товаров в заказе: {orderItems.Count}", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClientName.Text))
            {
                MessageBox.Show("Введите ФИО клиента.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (orderItems.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один товар в заказ.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                DateTime orderDate = dpOrderDate.SelectedDate ?? DateTime.Now;
                string insertOrderQuery = @"
                    INSERT INTO Orders (OrderDate, ClientFullName)
                    VALUES (@OrderDate, @ClientFullName);
                    SELECT SCOPE_IDENTITY();";

                DataTable orderTable = DatabaseHelper.ExecuteQuery(insertOrderQuery,
                    new SqlParameter("@OrderDate", orderDate),
                    new SqlParameter("@ClientFullName", txtClientName.Text.Trim()));

                int orderId = Convert.ToInt32(orderTable.Rows[0][0]);

                foreach (var item in orderItems)
                {
                    string insertItemQuery = @"
                        INSERT INTO OrderItems (OrderId, StockItemId, Quantity, UnitPrice)
                        VALUES (@OrderId, @StockItemId, @Quantity, @UnitPrice);
                        UPDATE StockItems SET Quantity = Quantity - @Quantity WHERE StockItemId = @StockItemId;";

                    DatabaseHelper.ExecuteNonQuery(insertItemQuery,
                        new SqlParameter("@OrderId", orderId),
                        new SqlParameter("@StockItemId", item.StockItemId),
                        new SqlParameter("@Quantity", item.Quantity),
                        new SqlParameter("@UnitPrice", item.UnitPrice));
                }

                MessageBox.Show($"Заказ №{orderId} создан.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении заказа: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
