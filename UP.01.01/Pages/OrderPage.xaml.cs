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
using UP._01._01.Windows;
using System.Data.Entity;


namespace UP._01._01.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrderPage.xaml
    /// </summary>
    public partial class OrderPage : Page
    {
        public OrderPage()
        {
            InitializeComponent();
            LoadData();
            UserRole();
        }
        private void UserRole()
        {
            if (UserData.users.RoleID == 1)
            {
                TovarPanel.Visibility = Visibility.Visible;
            }
            else
            {
                TovarPanel.Visibility = Visibility.Collapsed;
            }
        }
        private void LoadData()
        {
            lstOrders.ItemsSource = Core.Context.Orders.Include(o => o.OrderItems).ToList();
        }

        private void ButtonAddOrder_Click(object sender, RoutedEventArgs e)
        {
            var crudOrder = new CrudOrders(null);
            crudOrder.ShowDialog();

            LoadData();
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки удаления заказа.
        /// </summary>
        /// <param name="sender">Источник события (кнопка удаления заказа).</param>
        /// <param name="e">Данные события маршрутизации.</param>
        private void ButtonDeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            var order = lstOrders.SelectedItem as Orders;
            if (order == null)
            {
                Message.MessageHelper.ShowError("Сначала выберите заказ!");
                return;
            }
            if (Message.MessageHelper.ShowConfirmation($"Вы уверены в удалении заказа №{order.OrderID}?"))
            {
                try
                {
                    var orderProducts = Core.Context.OrderItems.Where(op => op.OrderID == order.OrderID).ToList();
                    Core.Context.OrderItems.RemoveRange(orderProducts);
                    Core.Context.Orders.Remove(order);

                    Core.Context.SaveChanges();
                    Message.MessageHelper.ShowInfo($"Заказ {order.OrderID} успешно удалён");
                    LoadData();
                }
                catch (Exception ex)
                {
                    Message.MessageHelper.ShowError($"Ошибка при удалении: {ex.Message}");
                }
            }
        }

        private void lstOrders_SelectionChanged(object sender, MouseButtonEventArgs e)
        {
            if (UserData.users == null || UserData.users.RoleID != 1)
                return;

            var selectedTovar = lstOrders.SelectedItem as Orders;
            if (selectedTovar == null || selectedTovar == null)
                return;

            var crudOrder = new CrudOrders(selectedTovar);
            crudOrder.ShowDialog();
            LoadData();
        }
    }
}
