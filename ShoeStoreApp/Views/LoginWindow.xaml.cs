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
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();

            System.Diagnostics.Debug.WriteLine($"Login attempt: {login}");

            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Введите логин.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                string sqlQuery = @"
                    SELECT UserId, LastName, FirstName, MiddleName, Role
                    FROM Users
                    WHERE Login = @Login";

                DataTable usersTable = DatabaseHelper.ExecuteQuery(sqlQuery,
                    new SqlParameter("@Login", login));

                if (usersTable.Rows.Count == 0)
                {
                    MessageBox.Show("Пользователь с таким логином не найден. Проверьте правильность ввода.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                DataRow row = usersTable.Rows[0];
                CurrentUser.UserId = Convert.ToInt32(row["UserId"]);
                CurrentUser.Login = login;
                CurrentUser.Role = row["Role"].ToString()!;
                CurrentUser.FullName =
                    $"{row["LastName"]} {row["FirstName"]} {row["MiddleName"]}".Trim();

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}",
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
