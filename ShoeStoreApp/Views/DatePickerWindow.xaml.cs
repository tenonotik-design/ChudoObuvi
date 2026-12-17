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
    /// Логика взаимодействия для DatePickerWindow.xaml
    /// </summary>
    public partial class DatePickerWindow : Window
    {
        public DateTime SelectedDate { get; private set; }

        public DatePickerWindow(DateTime currentDate)
        {
            InitializeComponent();
            dpNewDate.SelectedDate = currentDate;
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            if (dpNewDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            SelectedDate = dpNewDate.SelectedDate.Value;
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
