using Microsoft.SqlServer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Security.Cryptography;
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
using System.Net.Http;
using System.Net.Http.Json;

namespace WpfApp1
{
    
    public partial class LoginWindow : Window
    {

        public LoginWindow()
        {
            InitializeComponent();
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            bool IsAdmin = true;
            var client = new HttpClient();

            var logindata = new
            {
                name = Name.Text,
                role = Role.Text,
                password = Password.Password,
                mail = ""
            };

            string role = logindata.role.ToLower();
            if (role != "admin")
                IsAdmin = false;

            var response = await client.PostAsJsonAsync("https://localhost:7171/api/auth/login", logindata);

            if (response.IsSuccessStatusCode)
            {
                MainWindow mainWindow = new MainWindow(IsAdmin);
                mainWindow.Show();
                this.Close();
            }
            else 
            {
                string error = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Ошибка {(int)response.StatusCode}: {error}");
            } 
        }
        private void GotFocus_Click(object sender, RoutedEventArgs e) 
        {
            if (sender is TextBox textBox) 
            {
                if (textBox.Text == "Your Name" || textBox.Text == "Your Role" || textBox.Text == "Your Password") 
                {
                    textBox.Text = "";
                }
            }
        }
        private void LostFocus_Click(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox && string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Text = textBox.Tag?.ToString();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            RegistrationWindow regWindow = new RegistrationWindow();
            regWindow.Show();
            this.Close();
        }
    }
}
