using Dem2025;
using Dem2025.Models;
using DemoExamSolution.AdditionalWindows;
using DemoExamSolution.DTO;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace DemoExamSolution.RoleWindows
{
    /// <summary>
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        public Users CurrentUser { get; set; }
        private ObservableCollection<ProductViewModel> _allProducts;
        private readonly DemoExamEntities _context;

        public AdminWindow()
        {
            InitializeComponent();
            _context= DemoExamEntities.GetContext();
        }

        // Дополнительный конструктор класса для отображения ФИО пользователя
        public AdminWindow(Users user) : this()
        {
            CurrentUser = user;
            InitializeUserInfo();
            LoadProducts();
        }

        // Инициализация ФИО пользователя
        private void InitializeUserInfo()
        {
            if (CurrentUser != null)
            {
                string fullName = $"{CurrentUser.Surname.Trim()} {CurrentUser.Name.Trim()} {CurrentUser.Patronymic.Trim()}";
                UserNameTextBlock.Text = fullName.Trim();
            }
            else
            {
                UserNameTextBlock.Text = "Неизвестный пользователь";
            }
        }

        private void LoadProducts()
        {
            // Загрузка данных о продуктах
            try
            {
                var productsCount = _context.Products.ToList().Count;

                var products = _context.Products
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



                _allProducts = new ObservableCollection<ProductViewModel>(products);
                ProductsListBox.ItemsSource = _allProducts;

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

        private void SortCbx_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void FilterCbx_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        // Применение фильтров (поиск, сортировка, фильтрация)
        private void ApplyFilters()
        {
            
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new ProductForm();
            if (addWindow.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsListBox.SelectedItem is ProductViewModel selectedProduct)
            {
                var context = DemoExamEntities.GetContext();
                var product = context.Products
                    .Include("ProductTypes")
                    .FirstOrDefault(p => p.Id == selectedProduct.Id);

                if (product != null)
                {
                    var editWindow = new ProductForm(product);
                    if (editWindow.ShowDialog() == true)
                    {
                        LoadProducts();
                    }
                }
            }
        }

        private void DelBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ProductsListBox.SelectedItem is ProductViewModel selectedProduct)
                {
                    var context = DemoExamEntities.GetContext();
                    var product = context.Products
                        .Include("ProductTypes")
                        .FirstOrDefault(p => p.Id == selectedProduct.Id);

                    if (product == null || product.Id == 0)
                    {
                        MessageBox.Show("Товар для удаления не выбран! Пожалуйста, выберите товар.");
                        return;
                    }

                    if (IsProductInOrders(product.Id))
                    {
                        MessageBox.Show("Невозможно удалить товар, так как он содержится в заказах!",
                          "Ошибка удаления",
                          MessageBoxButton.OK,
                          MessageBoxImage.Warning);
                        return;
                    }

                    var result = MessageBox.Show($"Вы уверены, что хотите удалить товар \"{product.Articul}\"?",
                                   "Подтверждение удаления",
                                   MessageBoxButton.YesNo,
                                   MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        var productToDelete = context.Products
                            .FirstOrDefault(p => p.Id == product.Id);

                        if (productToDelete != null)
                        {
                            context.Products.Remove(productToDelete);
                            context.SaveChanges();

                            MessageBox.Show("Товар успешно удален!");
                            LoadProducts();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении товара: {ex.Message}");
            }
        }

        // Метод проверки товара на нахождение в заказе
        private bool IsProductInOrders(int productId)
        {
            var context = DemoExamEntities.GetContext();
            return context.Orders.Any(o => o.IdProduct == productId);
        }

        private void ProductsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelection = ProductsListBox.SelectedItem != null;
            EditBtn.IsEnabled = hasSelection;
            DelBtn.IsEnabled = hasSelection;
        }

        private void OrderBtn_Click(object sender, RoutedEventArgs e)
        {
            var orderWindow = new OrderWindow(CurrentUser, "admin");
            orderWindow.Show();
            this.Hide();
        }
    }
}
