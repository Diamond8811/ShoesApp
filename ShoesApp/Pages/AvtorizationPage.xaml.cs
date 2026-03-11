using ShoesApp.Connection;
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

namespace ShoesApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для AvtorizationPage.xaml
    /// </summary>
    public partial class AvtorizationPage : Page
    {
        public AvtorizationPage()
        {
            InitializeComponent();
            App.mainWindow.TitleTb.Text = "Страница авторизации";
        }

        private void AvtorizedBtn_Click(object sender, RoutedEventArgs e)
        {
            App.avtorizationuser = Connect.db.User.FirstOrDefault(x => x.Login == LoginTb.Text && x.Password == PasswordPb.Password);
            if (App.avtorizationuser != null)
            {
                MessageBox.Show("Вы авторизованы!");
            }
            else 
            {
                MessageBox.Show("Пользователь не найден");

            }
        }

        private void VisitorBtn_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
