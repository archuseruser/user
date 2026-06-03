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

namespace WpfApp2
{
    /// <summary>
    /// Логика взаимодействия для ProductWindow.xaml
    /// </summary>
    public partial class ProductWindow : Window
    {
        // Информация о текущем пользователе для отображения
        public string UserInfo { get; set; }

        // Конструктор окна товаров
        public ProductWindow()
        {
            InitializeComponent();
            DataContext = this;
        }
        public ProductWindow(Users user) : this()
        {
            // Формирование строки с данными пользователя
            UserInfo = $"Логин: {user.Login}\n Имя: {user.Name}";
        }
        private void Button_Logout(object sender, RoutedEventArgs e)
        {
            // Сброс текущей сессии и возврат на окно авторизации
            CurrentSession.CurrentUser = null;
            new MainWindow().Show();
            Close();
        }


        // страница с товарами
        Pages.ProductPage p = new Pages.ProductPage();
        private void Button_Product(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(p);
        }

        // страница с созданием
        Pages.CreatePage pp = new Pages.CreatePage();
        private void Button_create(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(pp);
        }

        // Обработчик кнопки "Вперед" для навигации
        private void GoForward_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoForward)
            {
                MainFrame.GoForward();
            }
        }
        // Обработчик кнопки "Назад" для навигации
        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }
    }
}
