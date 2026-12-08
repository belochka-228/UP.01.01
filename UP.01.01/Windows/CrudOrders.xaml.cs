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
using UP._01._01.Pages;
namespace UP._01._01.Windows
{
    /// <summary>
    /// Логика взаимодействия для CrudOrders.xaml
    /// </summary>
    public partial class CrudOrders : Window
    {
        private Orders _currentOrder;

        public CrudOrders(Orders order)
        {
            InitializeComponent();
            LoadData();

            if (order != null)
            {
                _currentOrder = order;
                _currentOrder = Core.Context.Orders.FirstOrDefault(o => o.OrderID == order.OrderID) ?? order;
            }
            else
            {
                _currentOrder = new Orders
                {
                    OrderDate = DateTime.Today,
                    DeliveryDate = DateTime.Today.AddDays(3)
                };
            }
            FillFields();
        }

        private void LoadData()
        {
            cmbStatus.ItemsSource = Core.Context.OrderStatuses.ToList();
            cmbPVZ.ItemsSource = Core.Context.PickupPoints.ToList();
        }
        /// <summary>
        /// Заполняет элементы управления формы данными текущего заказа <c>_currentOrder</c>.
        /// Если даты заказа или доставки не заданы, устанавливает значения по умолчанию 
        /// (сегодняшняя дата и +3 дня)
        /// </summary>
        private void FillFields()
        {
            if (_currentOrder != null)
            {
                txtArtikul.Text = _currentOrder.Article;
            }

            if (_currentOrder.StatusID > 0)
            {
                cmbStatus.SelectedValue = _currentOrder.StatusID;
            }

            if (_currentOrder.PickupPointID > 0)
            {
                cmbPVZ.SelectedValue = _currentOrder.PickupPointID;
            }

            dpOrderDate.SelectedDate = _currentOrder.OrderDate == default(DateTime)
                ? DateTime.Today
                : _currentOrder.OrderDate;

            dpDeliveryDate.SelectedDate = _currentOrder.DeliveryDate == default(DateTime)
                ? DateTime.Today.AddDays(3)
                : _currentOrder.DeliveryDate;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArtikul.Text) ||
                cmbStatus.SelectedItem == null ||
                cmbPVZ.SelectedItem == null ||
                !dpOrderDate.SelectedDate.HasValue ||
                !dpDeliveryDate.SelectedDate.HasValue)
            {
                Message.MessageHelper.ShowError("Заполните все поля!");
                return;
            }

            if (dpDeliveryDate.SelectedDate.Value.Date < dpOrderDate.SelectedDate.Value.Date)
            {
                Message.MessageHelper.ShowError("Дата выдачи не может быть раньше даты заказа");
                return;
            }

            try
            {
                _currentOrder.Article = txtArtikul.Text;
                _currentOrder.StatusID = (int)cmbStatus.SelectedValue;
                _currentOrder.PickupPointID = (int)cmbPVZ.SelectedValue;
                _currentOrder.OrderDate = dpOrderDate.SelectedDate.Value;
                _currentOrder.DeliveryDate = dpDeliveryDate.SelectedDate.Value;

                if (_currentOrder.OrderID == 0)
                {
                    _currentOrder.UserID = UserData.users != null ? UserData.users.UserID : 1;
                    _currentOrder.PickupCode = (Core.Context.Orders.Max(o => (int?)o.PickupCode) ?? 0) + 1;
                    Core.Context.Orders.Add(_currentOrder);
                }

                Core.Context.SaveChanges();
                Message.MessageHelper.ShowInfo("Данные успешно сохранены!");
                Close();
            }
            catch (Exception ex)
            {
                Message.MessageHelper.ShowError($"Ошибка при сохранении: {ex.Message}");
            }
        }
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
