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

namespace WpfApp4
{
    /// <summary>
    /// Логика взаимодействия для ProductWindow.xaml
    /// </summary>
    public partial class ProductWindow : Window
    {
        public string UserInfo { get; set; }
        public List<Products> AllProducts { get; set; }
        public ProductWindow()
        {
            InitializeComponent();
            DataContext = this;
            AllProducts = Core.DB.Products.ToList();
        }

        public ProductWindow(Users user) : this() 
        {
            UserInfo = $"Логин: {user.Login}\nИмя: {user.Name}";
        }
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            CurrentSession.CurrentUser = null;
            Close();
            new MainWindow().Show();
        }
    }
}
