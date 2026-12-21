using _1ceGra4pe;
using Service;
using System.Windows;
using System.Windows.Controls;

namespace _1ceGra4peWPF
{
    /// <summary>
    /// Interaction logic for LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        APIService service = new APIService();
        PersonTblList people;
  
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            GetAllPeople();
            PersonTbl? p=people.Find(x => x.Passw == PasswordBox.Password && x.Name == UsernameTextBox.Text);
            if (p == null)
            {

            }
            NavigationService.Navigate(new SearchPage());

        }

        public async void GetAllPeople()
        {
            people = await service.GetAllPersons();
        }

        private void SignUpButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
