using MaterialDesignThemes.Wpf;
using RegistrForm.Models;
using RegistrForm.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;


namespace RegistrForm.Pages
{

    


    public partial class MainPage : Page
    {

        public List<Product> Products { get; set; }
        public List<Product> SelectedProducts { get; set; } = new();
        public int? currentUserId { get; set; }

        private bool isPanelOpen = false;
        
        public MainPage(int? CurrentUserId)
        {
            InitializeComponent();
            
            var db = new MarketContext();
            currentUserId = CurrentUserId;
            Products = db.Products.ToList();
            ProductList.ItemsSource = Products;
        }


        

        private void BtClose_Click(object sender, RoutedEventArgs e)
        {
            ClosePanel();
        }


        private void OpenPanel()
        {
            DoubleAnimation slideAnimation = new DoubleAnimation
            {
                To = 300,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            PanelTransform.BeginAnimation(TranslateTransform.XProperty, slideAnimation);
            isPanelOpen = true;
        }

        private void ClosePanel()
        {
            DoubleAnimation slideAnimation = new DoubleAnimation
            {
                To = 0,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            PanelTransform.BeginAnimation(TranslateTransform.XProperty, slideAnimation);
            isPanelOpen = false;
        }

        private void Bt_Catalog_Click(object sender, RoutedEventArgs e)
        {
            if (isPanelOpen)
            {
                ClosePanel();
            }
            else
            {
                OpenPanel();
            }
        }

        private void AddToOrder_Click(object sender, RoutedEventArgs e)
        {
           
            var product = (sender as FrameworkElement)?.DataContext as Product;
            if (product != null)
            {
                  
                SelectedProducts.Add(product);
                
                
                
            }
        }

        private void basket_Click(object sender, RoutedEventArgs e)
        {

            this.NavigationService.Navigate(new BasketPage(SelectedProducts, currentUserId));
        }

        private void Bt_Account_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new AccountInfo(currentUserId));
        }
    }


}
