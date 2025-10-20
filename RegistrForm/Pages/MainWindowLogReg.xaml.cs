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
    /// Логика взаимодействия для MainWindowLogReg.xaml
    /// </summary>
    public partial class MainWindowLogReg : Page
    {
        public MainWindowLogReg()
        {
            InitializeComponent();
        }


        private void Bt_Registr_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new RegistrPage());
        }

        private void Bt_Login_Click(object sender, RoutedEventArgs e)
        {
            
            this.NavigationService.Navigate(new LoginPage());
        }
    }
}
