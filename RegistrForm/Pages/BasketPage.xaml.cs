using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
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
using RegistrForm.Models;
using RegistrForm.Pages;
using System.Data.SqlClient;


namespace RegistrForm.Pages 
{
    /// <summary>
    /// Логика взаимодействия для BasketPage.xaml
    /// </summary>
    public partial class BasketPage : Page
    {
        private ObservableCollection<OrderItem> orderItems = new ObservableCollection<OrderItem>();
        public List<Product> Products { get; set; }
        public int? currentUserId { get; set; }

        public BasketPage(List<Product> Products, int? currentUserId)
        {
            InitializeComponent();
            MarketContext market = new MarketContext();
            this.Products = Products;
            this.currentUserId = currentUserId;
            
            foreach (var product in Products)
            {

                var orderItem = new OrderItem
                {
                    Name = product.Name,
                    Price = product.Price,
                    ProductId = product.ProductId,
                    Quantity = 1
                };
                orderItem.PropertyChanged += OrderItem_PropertyChanged;
                orderItems.Add(orderItem);
            }

            OrderList.ItemsSource = orderItems;

            UpdateTotal();
        }

        private void OrderItem_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Quantity")
            {
                UpdateTotal();
            }
        }
        private decimal totalSum;
        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (var item in orderItems)
            {
                total += item.Price * item.Quantity;
            }
            totalSum = total;
            TotalText.Text = $"Общая сумма: {total:C}";
        }

        private void Bt_Plus_Click(object sender, RoutedEventArgs e)
        {

            var button = sender as Button;
            if (button != null)
            {
                var orderItem = button.DataContext as OrderItem;
                if (orderItem != null)
                {
                    orderItem.Quantity++;
                }
            }
        }

        public class OrderItem : INotifyPropertyChanged
        {
            public string Name { get; set; }
            private int quantity;
            public int Quantity
            {
                get => quantity;
                set
                {
                    if (quantity != value)
                    {
                        quantity = value;
                        OnPropertyChanged(nameof(Quantity));
                    }
                }
            }

            public decimal Price { get; set; }
            public int ProductId { get; internal set; }

            public event PropertyChangedEventHandler PropertyChanged;

            protected void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private void SubmitOrderButton_Click(object sender, RoutedEventArgs e)
        {
            SaveOrderToDatabase();
        }

        private void SaveOrderToDatabase()
        {
            try
            {
               
                string connectionString = "Data Source=DERFIN\\SQLEXPRESS01;Initial Catalog=Market;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    
                    string insertOrderQuery = "INSERT INTO Orders (UserID, OrderDate, Total, Status) OUTPUT INSERTED.OrderID VALUES (@UserID, @OrderDate, @Total, @Status)";
                    using (var command = new System.Data.SqlClient.SqlCommand(insertOrderQuery, connection))
                    {
                        string status = "Упаковываем";
                        command.Parameters.AddWithValue("@OrderDate", DateTime.Now);
                        command.Parameters.AddWithValue("@Total", totalSum);
                        command.Parameters.AddWithValue("@UserID", currentUserId);
                        command.Parameters.AddWithValue("@Status", status);

                        int orderId = (int)command.ExecuteScalar();

                       

                        foreach (var item in orderItems)
                        {
                            string insertItemQuery = "INSERT INTO OrderItems (OrderID, ProductID, Quantity, Price) VALUES ( @OrderID, @ProductID, @Quantity, @Price)";
                            using (var cmdItem = new System.Data.SqlClient.SqlCommand(insertItemQuery, connection))
                            {
                                
                                
                                cmdItem.Parameters.AddWithValue("@OrderID", orderId);
                                cmdItem.Parameters.AddWithValue("@ProductID", item.ProductId);
                                cmdItem.Parameters.AddWithValue("@Quantity", item.Quantity);
                                cmdItem.Parameters.AddWithValue("@Price", item.Price);
                                cmdItem.ExecuteNonQuery();
                            }
                        }
                    }
                }

                MessageBox.Show("Заказ успешно отправлен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении заказа: {ex.Message}");
            }
        }

        private void ToBackButton_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new MainPage(currentUserId));
        }
    }
}
