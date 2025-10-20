using RegistrForm.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace RegistrForm.Pages
{
    /// <summary>
    /// Логика взаимодействия для HistoryPay.xaml
    /// </summary>
    public partial class HistoryPay : Page
    {
        private MarketContext market = new MarketContext();
        public int? currentUserId { get; set; }

        public HistoryPay(int? CurrentUserId)
        {
            InitializeComponent();
            currentUserId = CurrentUserId;
            LoadOrders();
        }

        private void LoadOrders()
        {
            if (currentUserId == null)
            {
                MessageBox.Show("Пользователь не авторизован");
                return;
            }

            try
            {
                var orders = market.Orders
                    .Where(x => x.UserId == currentUserId)
                    .OrderByDescending(x => x.OrderDate)
                    .ToList();

                LvOrders.ItemsSource = orders;

                if (!orders.Any())
                {
                    MessageBox.Show("У вас пока нет заказов.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void Bt_Back_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.GoBack();
        }
    }
}

