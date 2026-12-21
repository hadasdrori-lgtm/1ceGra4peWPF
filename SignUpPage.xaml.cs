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

namespace _1ceGra4peWPF
{
    /// <summary>
    /// Interaction logic for Signinpage.xaml
    /// </summary>
    public partial class SignUpPage : Page
    {
        public SignUpPage()
        {
            InitializeComponent();
        }

        //private void SignUpButton_Click(object sender, RoutedEventArgs e)
        //{
        //    // We will add the registration logic here
        //}

        private void LoginLink_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            NavigationService?.Navigate(new LoginPage());
        }

        private void SignUpButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
