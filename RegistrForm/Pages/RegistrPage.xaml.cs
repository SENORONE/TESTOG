using MaterialDesignThemes.Wpf;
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
using RegistrForm.Pages;
using System.ComponentModel.DataAnnotations;

namespace RegistrForm.Pages
{
    /// <summary>
    /// Логика взаимодействия для RegistrPage.xaml
    /// </summary>
    public partial class RegistrPage : Page
    {
        public RegistrPage()
        {
            InitializeComponent();
        }

        private void Bt_Signup_Click(object sender, RoutedEventArgs e)
        {
            var Email = new EmailAddressAttribute();
            if (!Email.IsValid(EmailTextBox.Text))
            {
                EmailTextBox.Text = "";
                MessageBox.Show("Пиши заново", "Ошибка", MessageBoxButton.OK);
            }
            if (Pb_FirstPass.Password.ToString() == "" && Pb_SecPass.Password.ToString() == "")
            {
                MessageBox.Show("Пароль не может быть путсым", "Мошенник", MessageBoxButton.OK);
                return;
            }
            if (Pb_FirstPass.Password.ToString() != Pb_SecPass.Password.ToString())
            {
                MessageBox.Show("Пароль отличается", "Мошенник", MessageBoxButton.OK);
                return;
            }
            
            




        }
    }
}
