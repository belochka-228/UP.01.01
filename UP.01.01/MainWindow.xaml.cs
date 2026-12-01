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
using UP._01._01.Pages;

namespace UP._01._01
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Manager.MainFrame = MainFrame;
            MainFrame.Navigate(new AuthPage());
        }
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (UserData.users == null)
            {
                txtFIO.Text = string.Empty;
                BtnExit.Visibility = Visibility.Collapsed;
                if (e.Content is AuthPage)
                {
                    btn_Back.Visibility = Visibility.Collapsed;
                }
                else
                {
                    btn_Back.Visibility = Visibility.Visible;
                }
            }
            else
            {
                txtFIO.Text = UserData.users.FullName;
                BtnExit.Visibility = Visibility.Visible;
                btn_Back.Visibility = Visibility.Collapsed;
            }
            if (e.Content is Page page)
            {
                string title = "";
                switch (page.GetType().Name)
                {
                    case "AuthPage":
                        title = "Авторизация";
                        break;
                    case "CatalogPage":
                        title = "Каталог товаров";
                        break;
                    case "OrderPage":
                        title = "Выбор ресторана";
                        break;
                    case "_4HallPage":
                        title = "Выбор зала";
                        break;
                }
                txtTitle.Text = title;
            }
        }
        private void BtnBackLogin_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Выйти из системы?", "Выход", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                UserData.users = null;
                MainFrame.Navigate(new AuthPage());
            }
        }
        private void btn_Back_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.GoBack();
        }
    }
}
