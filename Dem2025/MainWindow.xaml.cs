using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using DemoExamSolution.RoleWindows;

namespace Dem2025
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            // Кнопка авторизации
            string login = LoginTextBox.Text.Trim();
            string password = PasswordTextBox.Password.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля или войдите через гостевой режим");
                return;
            }

            try
            {
                var user = Models.DemoExamEntities.GetContext().Users
                    .Include("Roles") // Явная загрузка связанных данных
                    .AsEnumerable()
                    .FirstOrDefault(u => u.Login.Trim() == login && u.Password.Trim() == password);

                if (user != null)
                {
                    string roleName = user.Roles.RoleName.ToString().Trim() ?? "Неизвестная роль";
                    MessageBox.Show($"Вы вошли под {roleName}");
                    LoadRoleWindow(roleName, user);
                }
                else
                {
                    MessageBox.Show("Ошибка входа! Проверьте логин и пароль");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка авторизации: {ex.Message}");
            }
        }

        private void GuestLoginBtn_Click(object sender, RoutedEventArgs e)
        {
            // Кнопка входа в гостевой режим
            MessageBox.Show("Вы вошли в гостевой режим");
            var guestWindow = new GuestWindow();
            guestWindow.Show();
            this.Close();
        }

        private void LoadRoleWindow(string _role, Models.Users user)
        {

            string normalizedRole = _role?.Trim() ?? "";


            Window newWindow;

            switch (normalizedRole)
            {
                case "Администратор":
                    newWindow = new AdminWindow(user);
                    break;
                
                case "Авторизированный клиент":
                    newWindow = new ClientWindow(user);
                    break;
                default:
                    newWindow = new GuestWindow();
                    break;
            }

            newWindow.Show();
            this.Close();
        }
    }
}
