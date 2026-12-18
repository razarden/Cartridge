using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp1.ViewsModel;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для RegistrationWindow.xaml
    /// </summary>
    public partial class RegistrationWindow : Window
    {
        public RegistrationWindow()
        {
            InitializeComponent();
        }
        private void GotFocus_Click(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                if (textBox.Text == "Имя пользователя" || textBox.Text == "Электронная почта" || textBox.Text == "Пароль" || textBox.Text == "Подтвердите пароль")
                {
                    textBox.Text = "";
                    textBox.Foreground = Brushes.Black;
                    textBox.FontWeight = FontWeights.SemiBold;
                }
            }
        }
        private void LostFocus_Click(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox && string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Text = textBox.Tag?.ToString();
                textBox.Foreground = Brushes.Gray;
            }
        }

        private async void RegButton_Click(object sender, RoutedEventArgs e)
        {
            string name = Name.Text.Trim();
            string pass = passtext.Text.Trim();
            string passrepeat = pass2.Text.Trim();
            string Mail = mail.Text.Trim();

            string IsOkDataReg = Validators.IsValidReg(name,pass,passrepeat,Mail);

            if (IsOkDataReg != "") 
            {
                MessageBox.Show(IsOkDataReg, "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var client = new HttpClient();

            var regData = new
            {
                name = Name.Text,
                password = passtext.Text,
                mail = mail.Text,
                Role = "User"
            };
            
            try 
            {
                var response = await client.PostAsJsonAsync("https://localhost:7171/api/auth/register", regData);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Регистрация прошла успешно!", "Ок", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    string serverError = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Код: {(int)response.StatusCode} ({response.StatusCode})\nОтвет: {serverError}", "Ошибка регистрации");
                }
            }

            catch (Exception ex) 
            {
                MessageBox.Show("Ошибка", ex.Message);
            }        
        }
    }
}
