using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ClassLibrary.Entities;
using WpfApp1.Models;
using WpfApp1.ViewsModel;
using System.Net.Http;
using System.Net.Http.Json;

namespace WpfApp1.View
{
    /// <summary>
    /// Логика взаимодействия для EditCartrigeWindow.xaml
    /// </summary>
    public partial class EditCartrigeWindow : Window
    {
        public Cartriges _currentcartrige;
        public EditCartrigeWindow(Cartriges cartrige)
        {
            InitializeComponent();
            _currentcartrige = cartrige;
            LoadDataForEditCartrige();
        }
        private async void LoadDataForEditCartrige() 
        {
            using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7171/") };

            var list = await client.GetFromJsonAsync<List<Cartriges>>("api/cartridge");

            if (list != null)
                Edit_Model.ItemsSource = list.Select(c => c.Model).Distinct().ToList();

            Edit_Printer.ItemsSource = await client.GetFromJsonAsync<List<Printers>>("api/cartridge/printers");
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }

        private async void SaveChange_Click(object sender, RoutedEventArgs e)
        {
            bool isSaved = await SaveChangeCartrige.Save(this,_currentcartrige);
            if (isSaved) 
            {
                MessageBox.Show("Данные успешно изменены");
                this.DialogResult = true;
            }
            else 
            {
                MessageBox.Show("Ошибка изменения данных картриджа");
            }
        }
    }
}
