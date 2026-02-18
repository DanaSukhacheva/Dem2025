using Dem2025;
using Dem2025.Models;
using DemoExamSolution.DTO;
using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;

namespace DemoExamSolution.RoleWindows
{
    /// <summary>
    /// Логика взаимодействия для GuestWindow.xaml
    /// </summary>
    public partial class GuestWindow : Window
    {
        public GuestWindow()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            // Загрузка данных о продуктах
            try
            {
                var context = DemoExamEntities.GetContext();
                var productsCount = context.Products.Count();

                var products = context.Products
                    .Include("Categories")
                    .Include("Manufacturer")
                    .Include("Suppliers")
                    .Include("ProductTypes")
                    .AsEnumerable()
                    .Select(p => new ProductViewModel
                    {
                        Id = p.Id,
                        Articul = p.Articul,
                        ProductName = p.ProductTypes.Type.Trim(),
                        CategoryName = p.Categories.CategoryName.Trim(),
                        Description = p.Description.Trim(),
                        Manufacturer = p.Manufacturer.ManufacturerName.Trim(),
                        Supplier = p.Suppliers.SupplierName.Trim(),
                        Price = p.Price,
                        UnitOfMeasurement = p.UnitOfMeasurement,
                        QuantityInStock = p.QuantityInStock,
                        Discount = p.Discount,
                        PhotoPath = p.PhotoPath,
                        ImgPath = p.ImgPath
                    }).ToList();

                ProductsListBox.ItemsSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}\n\n{ex.InnerException?.Message}");
            }
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
