using RegistrForm.Models;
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

namespace RegistrForm.Pages
{
    /// <summary>
    /// Логика взаимодействия для AccountInfo.xaml
    /// </summary>
    public partial class AccountInfo : Page
    {
        public MarketContext market = new MarketContext();
        public int? currentUserId { get; set; }
        public AccountInfo(int? CurrentUserId)
        {
            InitializeComponent();

            currentUserId = CurrentUserId;

            TbUserName.Text += market.Users.Where(x => x.UserId.ToString() == currentUserId.ToString()).Select(x => x.UserName + " ").FirstOrDefault();
            TbEmail.Text += market.Users.Where(x => x.UserId.ToString() == currentUserId.ToString()).Select(x => x.Email + " ").FirstOrDefault();
            TbPhone.Text += market.Users.Where(x => x.UserId.ToString() == currentUserId.ToString()).Select(x => x.Phone + " ").FirstOrDefault();
            TbAdress.Text += market.Users.Where(x => x.UserId.ToString() == currentUserId.ToString()).Select(x => x.Address + " ").FirstOrDefault();
            TbRegistrDate.Text += market.Users.Where(x => x.UserId.ToString() == currentUserId.ToString()).Select(x => x.RegistrationDate + " ").FirstOrDefault();


        }

        private void Bt_LogOut_Click(object sender, RoutedEventArgs e)
        {

            this.NavigationService.Navigate(new LoginPage());
        }

        private void Bt_DeleteAccount_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Bt_Back_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.GoBack();
        }

        private void Bt_HistoryPay_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new HistoryPay(currentUserId));
        }
    }
}
