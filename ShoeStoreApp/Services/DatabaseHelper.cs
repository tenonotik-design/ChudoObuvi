using ChudoObuvi.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChudoObuvi.Services
{
    public static class DatabaseHelper
    {
        private static readonly string connectionString =
           @"Data Source=localhost,1433;Initial Catalog=ShoeStoreDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                var adapter = new SqlDataAdapter(cmd);
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static List<ProductView> LoadProducts()
        {
            var result = new List<ProductView>();

            // Дата расчёта — сегодня
            DateTime today = DateTime.Today;
            DateTime prevMonthStart = new DateTime(today.Year, today.Month, 1).AddMonths(-1);
            DateTime prevMonthEnd = new DateTime(today.Year, today.Month, 1).AddDays(-1);

            string sqlQuery = @"
        SELECT 
            p.ProductId,
            p.ProductName,
            c.CategoryName,
            m.ManufacturerName,
            p.Composition,
            p.ImagePath,
            p.Price,
            ISNULL(SUM(si.Quantity), 0) AS TotalQuantity,
            (SELECT COUNT(*) 
             FROM OrderItems oi
             JOIN Orders o ON o.OrderId = oi.OrderId
             JOIN StockItems si2 ON si2.StockItemId = oi.StockItemId
             WHERE si2.ProductId = p.ProductId
               AND o.OrderDate BETWEEN @Start AND @End) AS OrdersLastMonth
        FROM Products p
        JOIN Categories c ON c.CategoryId = p.CategoryId
        JOIN Manufacturers m ON m.ManufacturerId = p.ManufacturerId
        LEFT JOIN StockItems si ON si.ProductId = p.ProductId
        GROUP BY p.ProductId, p.ProductName, c.CategoryName, m.ManufacturerName, 
                 p.Composition, p.ImagePath, p.Price
        ORDER BY p.ProductName";

            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(sqlQuery, conn))
            {
                cmd.Parameters.AddWithValue("@Start", prevMonthStart);
                cmd.Parameters.AddWithValue("@End", prevMonthEnd);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        decimal basePrice = reader.GetDecimal(reader.GetOrdinal("Price"));
                        int ordersLastMonth = reader.GetInt32(reader.GetOrdinal("OrdersLastMonth"));

                        var productView = new ProductView
                        {
                            ProductId = reader.GetInt32(reader.GetOrdinal("ProductId")),
                            ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                            CategoryName = reader.GetString(reader.GetOrdinal("CategoryName")),
                            ManufacturerName = reader.GetString(reader.GetOrdinal("ManufacturerName")),
                            Composition = reader.IsDBNull(reader.GetOrdinal("Composition")) ? "" : reader.GetString(reader.GetOrdinal("Composition")),
                            ImagePath = reader.IsDBNull(reader.GetOrdinal("ImagePath")) ? "" : reader.GetString(reader.GetOrdinal("ImagePath")),
                            TotalQuantity = reader.GetInt32(reader.GetOrdinal("TotalQuantity")),
                            Price = ordersLastMonth == 0 ? basePrice * 0.75m : basePrice
                        };

                        string imageFile = reader.IsDBNull(reader.GetOrdinal("ImagePath"))
                            ? "picture.png"
                            : reader.GetString(reader.GetOrdinal("ImagePath"));

                        string imagesFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                        string fullPath = System.IO.Path.Combine(imagesFolder, imageFile);

                        if (!System.IO.File.Exists(fullPath))
                        {
                            fullPath = System.IO.Path.Combine(imagesFolder, "picture.png");
                        }

                        productView.ImageSource = fullPath;
                        
                        result.Add(productView);
                    }
                }
            }
            return result;
        }
    }
}
