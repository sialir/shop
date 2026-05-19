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
    /// Логика взаимодействия для products.xaml
    /// </summary>
    public partial class products : Page
    {
        public products()
        {
            InitializeComponent();

            // Подписываемся на события изменения текста и выбора в ComboBox
            SearchTextBox.TextChanged += (s, e) => UpdateData();
            SortComboBox.SelectionChanged += (s, e) => UpdateData();
            FilterComboBox.SelectionChanged += (s, e) => UpdateData();

            // Подписываемся на события кнопок
            CartButton.Click += CartButton_Click;
            OrdersButton.Click += OrdersButton_Click;

            // Устанавливаем значения по умолчанию для ComboBox (чтобы не было пустых значений)
            SortComboBox.SelectedIndex = 0;
            FilterComboBox.SelectedIndex = 0;

            // Проверяем роль пользователя и настраиваем интерфейс
            CheckRole();

            // Первичная загрузка данных
            UpdateData();
        }

        /// <summary>
        /// Метод для настройки интерфейса в зависимости от роли
        /// </summary>
        private void CheckRole()
        {
            // Гость
            if (AppData.RoleID == 0)
            {
                CartButton.Visibility = Visibility.Collapsed;
                OrdersButton.Visibility = Visibility.Collapsed;
            }
            // Клиент (предположим, RoleID == 1)
            else if (AppData.RoleID == 1)
            {
                CartButton.Visibility = Visibility.Visible;
                OrdersButton.Visibility = Visibility.Visible;
            }
            // Администратор/Менеджер (предположим, RoleID == 2 или 3)
            else
            {
                CartButton.Visibility = Visibility.Visible;
                OrdersButton.Visibility = Visibility.Visible;

                // Если у админа есть кнопка "Добавить товар" или "Редактировать", 
                // их можно сделать видимыми здесь.
            }
        }

        /// <summary>
        /// Метод загрузки, фильтрации, поиска и сортировки данных
        /// </summary>
        private void UpdateData()
        {
            // Получаем все данные из БД (замените .Products на название вашей таблицы товаров)
            // Используем AsQueryable для оптимизации запросов к БД
            var currentProducts = Entities.GetContext().Products.AsQueryable();

            // 1. Поиск по названию (SearchTextBox)
            if (!string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                var searchText = SearchTextBox.Text.ToLower();
                currentProducts = currentProducts.Where(p => p.ProductName.ToLower().Contains(searchText));
            }

            // 2. Фильтрация по типу продукции (FilterComboBox)
            if (FilterComboBox.SelectedIndex > 0) // Если не "Без фильтрации"
            {
                // Получаем текст выбранного элемента (Капсулы, Спрей и т.д.)
                var selectedFilter = ((ComboBoxItem)FilterComboBox.SelectedItem).Content.ToString();

                // Если тип хранится как строка

                // ВАЖНО: Если у вас ProductType - это отдельная таблица (связь), 
                // то код будет выглядеть так:
                currentProducts = currentProducts.Where(p => p.ProductType.ProductTypeName == selectedFilter);
            }

            // 3. Сортировка по стоимости (SortComboBox)
            if (SortComboBox.SelectedIndex == 1) // По возрастанию
            {
                currentProducts = currentProducts.OrderBy(p => p.Price);
            }
            else if (SortComboBox.SelectedIndex == 2) // По убыванию
            {
                currentProducts = currentProducts.OrderByDescending(p => p.Price);
            }

            // Выводим итоговый список в наш ItemsControl
            ProductCardItemsControl.ItemsSource = currentProducts.ToList();
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            // Переход на страницу корзины
            // NavigationService.Navigate(new CartPage());
            MessageBox.Show("Переход в корзину...");
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            // Переход на страницу заказов
            // NavigationService.Navigate(new OrdersPage());
            MessageBox.Show("Переход к заказам...");
        }
    }
}
