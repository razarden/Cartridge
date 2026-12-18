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
using WpfApp1.ViewsModel;
using System.Net.Http;
using System.Net.Http.Json;
using ClassLibrary.Entities;


namespace WpfApp1.View
{
    /// <summary>
    /// Логика взаимодействия для AddCartridgeWindow.xaml
    /// </summary>
    public partial class AddCartridgeWindow : Window
    {
        public AddCartridgeWindow()
        {
            InitializeComponent();
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            LoadDataForAddCartridge();
        }

        private async void LoadDataForAddCartridge() 
        {
            using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7171/") };
            var response = await client.GetFromJsonAsync<List<Cartriges>>("api/cartridge");

            if (response != null)
                Edit_Model.ItemsSource = response.Select(m => m.Model).Distinct().ToList();
            Edit_Printer.ItemsSource = await client.GetFromJsonAsync<List<Printers>>("api/cartridge/printers");
        }

        private void SaveChange_Click(object sender, RoutedEventArgs e)
        {
            CreateCartridge createCartridge = new CreateCartridge();
            createCartridge.Create(this);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
