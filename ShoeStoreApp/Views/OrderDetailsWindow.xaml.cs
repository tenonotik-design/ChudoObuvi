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
    /// Логика взаимодействия для OrderDetailsWindow.xaml
    /// </summary>
    public partial class OrderDetailsWindow : Window
    {
        private int orderId;

        public OrderDetailsWindow(int orderId)
        {
            InitializeComponent();
            this.orderId = orderId;
            LoadOrderDetails();

            btnChangeDate.Visibility = CurrentUser.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            btnDeleteItem.Visibility = CurrentUser.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadOrderDetails()
        {
            string sqlQuery = @"
    SELECT oi.OrderItemId, si.StockItemId, p.ProductName, m.ManufacturerName, s.SizeValue,
           oi.Quantity, oi.UnitPrice,
           (oi.Quantity * oi.UnitPrice) AS TotalPrice
    FROM OrderItems oi
    JOIN StockItems si ON si.StockItemId = oi.StockItemId
    JOIN Products p ON p.ProductId = si.ProductId
    JOIN Manufacturers m ON m.ManufacturerId = p.ManufacturerId
    JOIN Sizes s ON s.SizeId = si.SizeId
    WHERE oi.OrderId = @OrderId";

            DataTable itemsTable = DatabaseHelper.ExecuteQuery(sqlQuery,
                new SqlParameter("@OrderId", orderId));

            gridItems.ItemsSource = itemsTable.DefaultView;

            decimal total = 0;
            foreach (DataRow row in itemsTable.Rows)
            {
                total += Convert.ToDecimal(row["TotalPrice"]);
            }

            txtHeader.Text = $"Заказ №{orderId}";
            txtTotal.Text = $"Итого: {total:N2} ₽";
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnChangeDate_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Изменение даты доступно только Администратору.",
                    "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Получаем текущую дату заказа
            string sqlQuery = "SELECT OrderDate FROM Orders WHERE OrderId = @OrderId";
            var dt = DatabaseHelper.ExecuteQuery(sqlQuery, new SqlParameter("@OrderId", orderId));
            DateTime currentDate = Convert.ToDateTime(dt.Rows[0]["OrderDate"]);

            // Открываем окно выбора даты
            DatePickerWindow dateWindow = new DatePickerWindow(currentDate);
            dateWindow.Owner = this;
            if (dateWindow.ShowDialog() == true)
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Orders SET OrderDate = @OrderDate WHERE OrderId = @OrderId",
                    new SqlParameter("@OrderDate", dateWindow.SelectedDate),
                    new SqlParameter("@OrderId", orderId));

                MessageBox.Show("Дата заказа изменена.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnDeleteItem_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Удаление позиций доступно только Администратору.",
                    "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (gridItems.SelectedItem is DataRowView row)
            {
                int orderItemId = Convert.ToInt32(row["OrderItemId"]);
                int quantity = Convert.ToInt32(row["Quantity"]);
                int stockItemId = Convert.ToInt32(row["StockItemId"]); // нужно добавить в запрос

                MessageBoxResult confirm = MessageBox.Show(
                    "Удалить выбранную позицию из заказа? Количество будет возвращено на склад.",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (confirm == MessageBoxResult.Yes)
                {
                    try
                    {
                        // Возвращаем количество на склад
                        DatabaseHelper.ExecuteNonQuery(
                            "UPDATE StockItems SET Quantity = Quantity + @Quantity WHERE StockItemId = @StockItemId",
                            new SqlParameter("@Quantity", quantity),
                            new SqlParameter("@StockItemId", stockItemId));

                        // Удаляем позицию
                        DatabaseHelper.ExecuteNonQuery(
                            "DELETE FROM OrderItems WHERE OrderItemId = @OrderItemId",
                            new SqlParameter("@OrderItemId", orderItemId));

                        LoadOrderDetails();
                        MessageBox.Show("Позиция удалена.", "Готово",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении позиции: {ex.Message}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите позицию для удаления.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
