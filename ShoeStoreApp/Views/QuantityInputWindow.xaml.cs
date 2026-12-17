using ChudoObuvi.Services;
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
    /// Логика взаимодействия для QuantityInputWindow.xaml
    /// </summary>
    public partial class QuantityInputWindow : Window
    {
        public int NewQuantity { get; private set; }
        private int availableQuantity;

        public QuantityInputWindow(int currentQuantity, int stockItemId)
        {
            InitializeComponent();

            txtQuantity.Text = currentQuantity.ToString();

            // Узнаём доступное количество
            string sqlQuery = "SELECT Quantity FROM StockItems WHERE StockItemId = @StockItemId";
            var dt = DatabaseHelper.ExecuteQuery(sqlQuery, new Microsoft.Data.SqlClient.SqlParameter("@StockItemId", stockItemId));
            availableQuantity = Convert.ToInt32(dt.Rows[0]["Quantity"]);
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtQuantity.Text, out int qty) || qty < 1 || qty > availableQuantity)
            {
                MessageBox.Show($"Некорректное количество. Доступно: {availableQuantity}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            NewQuantity = qty;
            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
