using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
using MaterialDesignThemes.Wpf.Transitions;
using Microsoft.EntityFrameworkCore;
using RegistrForm.Models;

namespace RegistrForm.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        
        MarketContext market = new MarketContext();
        public LoginPage()
        {
            InitializeComponent();
        }

        private void Bt_login_Click(object sender, RoutedEventArgs e)
        {

            var user = market.Users.FirstOrDefault(x => x.Email == EmailTB.Text && x.PasswordHash == Log_Pass.Password);
            

            if (user != null)
            {
                var CurrentUserId = market.Users.FirstOrDefault(u => u.Email == EmailTB.Text)?.UserId;
                
                this.NavigationService.Navigate(new MainPage(CurrentUserId));
                return;
            }
            else
            {
                MessageBox.Show("Пароль или Почта введена не правильно", "Ошибка", MessageBoxButton.OK);
            }


        }
    }
}
