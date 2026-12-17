using ChudoObuvi.Models;
using ChudoObuvi.Services;
using Microsoft.Data.SqlClient;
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
using System.Windows.Shapes;

namespace ChudoObuvi
{
    /// <summary>
    /// Логика взаимодействия для OrderWindow.xaml
    /// </summary>
    public partial class OrderWindow : Window
    {
        public OrderWindow()
        {
            InitializeComponent();
            RefreshCart();
        }

        private void RefreshCart()
        {
            gridOrderItems.ItemsSource = null;
            gridOrderItems.ItemsSource = OrderCart.Items;

            decimal total = OrderCart.Items.Sum(item => item.TotalPrice);
            txtTotal.Text = $"Итого: {total:N2} ₽";
        }

        private void btnRemove_Click(object sender, RoutedEventArgs e)
        {
            if (gridOrderItems.SelectedItem is OrderItemView selectedItem)
            {
                OrderCart.Items.Remove(selectedItem);
                RefreshCart();
            }
            else
            {
                MessageBox.Show("Выберите позицию для удаления.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnChangeQuantity_Click(object sender, RoutedEventArgs e)
        {
            if (gridOrderItems.SelectedItem is OrderItemView selectedItem)
            {
                // Запрашиваем новое количество через простое окно ввода
                QuantityInputWindow inputWindow = new QuantityInputWindow(selectedItem.Quantity, selectedItem.StockItemId);
                inputWindow.Owner = this;
                if (inputWindow.ShowDialog() == true)
                {
                    selectedItem.Quantity = inputWindow.NewQuantity;
                    RefreshCart();
                }
            }
            else
            {
                MessageBox.Show("Выберите позицию для изменения количества.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnConfirm_Click(object sender, RoutedEventArgs e)
        {
            if (OrderCart.Items.Count == 0)
            {
                MessageBox.Show("Заказ пуст. Добавьте товары перед подтверждением.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                // Создаём заказ
                string insertOrderQuery = @"
                    INSERT INTO Orders (OrderDate, ClientFullName)
                    VALUES (GETDATE(), @ClientFullName);
                    SELECT SCOPE_IDENTITY();";

                var orderIdParam = new SqlParameter("@ClientFullName", CurrentUser.FullName);
                var orderIdTable = DatabaseHelper.ExecuteQuery(insertOrderQuery, orderIdParam);
                int orderId = Convert.ToInt32(orderIdTable.Rows[0][0]);

                // Вставляем позиции и обновляем остатки
                foreach (var item in OrderCart.Items)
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

                OrderCart.Clear();
                MessageBox.Show($"Заказ №{orderId} успешно оформлен!", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}",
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
