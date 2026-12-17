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
    /// Логика взаимодействия для OrdersWindow.xaml
    /// </summary>
    public partial class OrdersWindow : Window
    {
        public OrdersWindow()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                string sqlQuery = @"
            SELECT o.OrderId, o.OrderDate, o.ClientFullName,
                   SUM(oi.Quantity * oi.UnitPrice) AS TotalSum
            FROM Orders o
            JOIN OrderItems oi ON oi.OrderId = o.OrderId
            GROUP BY o.OrderId, o.OrderDate, o.ClientFullName
            ORDER BY o.OrderDate DESC";
                gridOrders.ItemsSource = DatabaseHelper.ExecuteQuery(sqlQuery).DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void gridOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (gridOrders.SelectedItem is DataRowView row)
            {
                int orderId = Convert.ToInt32(row["OrderId"]);
                OpenOrderDetails(orderId);
            }
        }

        private void btnViewOrder_Click(object sender, RoutedEventArgs e)
        {
            if (gridOrders.SelectedItem is DataRowView row)
            {
                int orderId = Convert.ToInt32(row["OrderId"]);
                OpenOrderDetails(orderId);
            }
            else
            {
                MessageBox.Show("Выберите заказ.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OpenOrderDetails(int orderId)
        {
            OrderDetailsWindow detailsWindow = new OrderDetailsWindow(orderId);
            detailsWindow.Owner = this;
            detailsWindow.ShowDialog();
            LoadOrders();
        }

        private void btnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            AddOrderWindow addWindow = new AddOrderWindow();
            addWindow.Owner = this;
            if (addWindow.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        private void btnDeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (gridOrders.SelectedItem is DataRowView row)
            {
                int orderId = Convert.ToInt32(row["OrderId"]);

                MessageBoxResult confirm = MessageBox.Show(
                    $"Вы уверены, что хотите удалить заказ №{orderId}?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (confirm == MessageBoxResult.Yes)
                {
                    try
                    {
                        DatabaseHelper.ExecuteNonQuery(
                            "DELETE FROM Orders WHERE OrderId = @OrderId",
                            new SqlParameter("@OrderId", orderId));
                        LoadOrders();
                        MessageBox.Show("Заказ удалён.", "Информация",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении заказа: {ex.Message}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите заказ для удаления.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
