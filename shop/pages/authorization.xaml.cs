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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace shop.pages
{
    /// <summary>
    /// Логика взаимодействия для authorization.xaml
    /// </summary>
    public partial class authorization : Page
    {
        public authorization()
        {
            InitializeComponent();
        }
        private void LoginButtonClick(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text;
            string password = PasswordPasswordBox.Password.Trim();
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var user = Entities.GetContext().Users.FirstOrDefault(u => u.Login == login && u.Password == password);
            if (user != null)
            {
                AppData.UserID = user.UserID;
                AppData.RoleID = user.RoleID;
                MessageBox.Show("Успешно!");
                NavigationService.Navigate(new pages.products());
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void LoginAsAGuestButtonClick(object sender, RoutedEventArgs e)
        {
            AppData.UserID = 0;
            AppData.RoleID = 0;
            MessageBox.Show("Вы вошли как гость!");
            NavigationService.Navigate(new pages.products());
        }
    }
}
