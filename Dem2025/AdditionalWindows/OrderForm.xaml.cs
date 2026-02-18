using System;
using System.Windows;
using System.Linq;
using Dem2025.Models;
using System.Runtime.Remoting.Contexts;
using System.Windows.Controls;
using System.Data.Entity;

namespace DemoExamSolution.AdditionalWindows
{
    public partial class OrderForm : Window
    {
        private readonly DemoExamEntities _context;
        private Orders _currentOrder;
        private bool _isEditMode;

        public OrderForm()
        {
            InitializeComponent();
            _context = DemoExamEntities.GetContext();
            LoadComboBoxData();
            InitializeForAdd();
        }

        public OrderForm(Orders order) : this()
        {
            _currentOrder = order;
            _isEditMode = true;
            InitializeForEdit();
        }

        private void LoadComboBoxData()
        {
            try
            {
                // Загрузка товаров
                ProductCbx.ItemsSource = _context.Products
                    .AsNoTracking()
                    .ToList();

                // Загрузка статусов заказов
                StatusCbx.ItemsSource = _context.OrderStatuses
                    .AsNoTracking()
                    .ToList();

                // Загрузка пунктов выдачи
                DeliveryPlaceCbx.ItemsSource = _context.OrderDeliveryPlaces
                    .AsNoTracking()
                    .ToList();

                // Загрузка клиентов
                ClientCbx.ItemsSource = _context.Users
                    .AsNoTracking()
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void InitializeForAdd()
        {
            Title = "Добавление заказа";

            // Устанавливаем текущую дату для заказа
            OrderDatePicker.SelectedDate = DateTime.Today;

            // Устанавливаем дату выдачи на 3 дня вперед
            DeliveryDatePicker.SelectedDate = DateTime.Today.AddDays(3);

            // Генерируем номер заказа
            OrderNumberTxt.Text = GenerateOrderNumber().ToString();

            // Генерируем код получения
            CodeTxt.Text = GenerateCode().ToString();
        }

        private void InitializeForEdit()
        {
            Title = "Редактирование заказа";

            if (_currentOrder != null)
            {
                OrderNumberTxt.Text = _currentOrder.OrderNumber.ToString();
                ProductCbx.SelectedValue = _currentOrder.IdProduct;
                StatusCbx.SelectedValue = _currentOrder.IdOrderStatus;
                DeliveryPlaceCbx.SelectedValue = _currentOrder.IdOrderDeliveryPlace;
                ClientCbx.SelectedValue = _currentOrder.IdClient;
                CodeTxt.Text = _currentOrder.Code.ToString();

                OrderDatePicker.SelectedDate = new DateTime(
                    _currentOrder.OrderDate.Year,
                    _currentOrder.OrderDate.Month,
                    _currentOrder.OrderDate.Day);

                DeliveryDatePicker.SelectedDate = new DateTime(
                    _currentOrder.DeliveryDate.Year,
                    _currentOrder.DeliveryDate.Month,
                    _currentOrder.DeliveryDate.Day);
            }
        }

        private int GenerateOrderNumber()
        {
            var context = DemoExamEntities.GetContext();
            int maxNumber = context.Orders.Any()
                    ? context.Orders.Max(o => o.Id)
                    : 1000;
            return maxNumber + 1;
        }

        private int GenerateCode()
        {
            Random random = new Random();
            return random.Next(1000, 9999);
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateInput())
                    return;

                var saveContext = DemoExamEntities.GetContext();

                if (_isEditMode)
                {
                    // Редактирование существующего заказа
                    var existingOrder = saveContext.Orders
                        .FirstOrDefault(o => o.Id == _currentOrder.Id);

                    if (existingOrder != null)
                    {
                        UpdateOrderFromForm(existingOrder);
                        saveContext.Entry(existingOrder).State = EntityState.Modified;
                    }
                }
                else
                {
                    // Добавление нового заказа
                    var newOrder = new Orders();
                    newOrder.Id = GenerateOrderNumber();
                    UpdateOrderFromForm(newOrder);
                    saveContext.Orders.Add(newOrder);
                }

                saveContext.SaveChanges();
                MessageBox.Show("Данные заказа успешно сохранены!");
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(OrderNumberTxt.Text) ||
                !int.TryParse(OrderNumberTxt.Text, out int orderNumber))
            {
                MessageBox.Show("Введите корректный номер заказа!");
                OrderNumberTxt.Focus();
                return false;
            }

            if (ProductCbx.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар!");
                ProductCbx.Focus();
                return false;
            }

            if (StatusCbx.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус заказа!");
                StatusCbx.Focus();
                return false;
            }

            if (DeliveryPlaceCbx.SelectedItem == null)
            {
                MessageBox.Show("Выберите пункт выдачи!");
                DeliveryPlaceCbx.Focus();
                return false;
            }

            if (ClientCbx.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента!");
                ClientCbx.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(CodeTxt.Text) ||
                !int.TryParse(CodeTxt.Text, out int code))
            {
                MessageBox.Show("Введите корректный код получения!");
                CodeTxt.Focus();
                return false;
            }

            if (OrderDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату заказа!");
                OrderDatePicker.Focus();
                return false;
            }

            if (DeliveryDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату выдачи!");
                DeliveryDatePicker.Focus();
                return false;
            }

            if (OrderDatePicker.SelectedDate > DeliveryDatePicker.SelectedDate)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты заказа!");
                DeliveryDatePicker.Focus();
                return false;
            }

            return true;
        }

        private void UpdateOrderFromForm(Orders order)
        {
            if (!int.TryParse(OrderNumberTxt.Text, out int orderNumber) ||
                !int.TryParse(CodeTxt.Text, out int code))
            {
                MessageBox.Show("Номер заказа и код должны быть числами");
                return;
            }

            if (!IsValidComboValue(ProductCbx, out int productId) ||
                !IsValidComboValue(StatusCbx, out int statusId) ||
                !IsValidComboValue(DeliveryPlaceCbx, out int deliveryPlaceId) ||
                !IsValidComboValue(ClientCbx, out int clientId))
            {
                MessageBox.Show("Выберите значения из всех списков");
                return;
            }

            if (!OrderDatePicker.SelectedDate.HasValue || !DeliveryDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите даты заказа и доставки");
                return;
            }

            order.OrderNumber = orderNumber;
            order.IdProduct = productId;
            order.IdOrderStatus = statusId;
            order.IdOrderDeliveryPlace = deliveryPlaceId;
            order.IdClient = clientId;
            order.Code = code;

            order.OrderDate = OrderDatePicker.SelectedDate.Value.Date;
            order.DeliveryDate = DeliveryDatePicker.SelectedDate.Value.Date;
        }

        private static bool IsValidComboValue(ComboBox comboBox, out int value)
        {
            value = 0;
            if (comboBox.SelectedValue == null ||
                !int.TryParse(comboBox.SelectedValue.ToString(), out value))
                return false;
            return true;
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
        }
    }
}