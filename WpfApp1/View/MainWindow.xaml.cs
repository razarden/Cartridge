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
using System.Windows.Shapes;
using Microsoft.SqlServer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ClassLibrary.Entities;
using WpfApp1.Models;
using WpfApp1.View;
using System.Net.Http;
using System.Net.Http.Json;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        public MainWindow()
        {
            InitializeComponent();
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Loaded += MainWindow_Loaded;
            Loaded += ShowStats;
        }

        public MainWindow(bool IsAdmin): this()
        {
            if (!IsAdmin)
            {
                ContextMenu.Visibility = Visibility.Collapsed;
                AddCartrige_Image.Visibility = Visibility.Collapsed;
                AddCartrige_text.Visibility = Visibility.Collapsed;
                Export_Image.Visibility = Visibility.Collapsed;
            }
        }
        private async void ShowStats(object sender, RoutedEventArgs e) 
        {
            var list = await UpdateStatsCartridge.UpdateStats();
            Total_text.Text = list.Total.ToString();
            New_Text.Text = list.New.ToString();
            Use_text.Text = list.Use.ToString();
            Zapravka_text.Text = list.Zapravka.ToString();
            Empty_text.Text = list.Empty.ToString();
            Ytil_text.Text = list.Ytil.ToString();
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }
        private async Task LoadData() 
        {
            try 
            {
                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7171/") };
                var data = await client.GetFromJsonAsync<List<Cartriges>>("api/cartridge");
                CartrigeGrid.ItemsSource = data;
      
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Ошибка загрузки данных о картриджах: {ex.Message}");
            }
        }
        private void GotFocus_search(object sender, RoutedEventArgs e) 
        {
            if (search_text.Text == "Поиск по модели, принтеру...")
                search_text.Text = "";
        }
        private void LostFocus_search(object sender, RoutedEventArgs e)
        {
            if (search_text.Text == "")
                search_text.Text = "Поиск по модели, принтеру...";
        }

        //Это метод который вызывает метод для сортировки текста
        private async void Text_Changed_Search_NeededRows(object sender, TextChangedEventArgs e) 
        {
            string quary = search_text.Text.Trim();
            if (CartrigeGrid == null)
                return;
            List<Cartriges> cart = await Search.Search_Rows(quary);
            if (cart == null || cart.Count == 0) 
            {
                HaveOrnotCartridge_text.Visibility = Visibility.Visible;
                CartrigeGrid.ItemsSource = null;
            }   
            else 
            {
                HaveOrnotCartridge_text.Visibility = Visibility.Collapsed;  
                CartrigeGrid.ItemsSource = cart;
 
            }
                 
        }

        private void EditRows_Click(object sender, RoutedEventArgs e) 
        {
            Cartriges _selectedcartrige = (Cartriges)CartrigeGrid.SelectedItem;

            if (_selectedcartrige == null) 
            {
                MessageBox.Show("Сначала выберите картридж, чтобы приступить к его редактированию");
                return;
            }
            EditCartrigeWindow editwindow = new EditCartrigeWindow(_selectedcartrige);
            editwindow.Owner = this;

            if (editwindow.ShowDialog() == true)
                LoadData();
        }
        private async void Delete_Row(object sender, RoutedEventArgs e) 
        {
            Cartriges _selectedcartrige = (Cartriges)CartrigeGrid.SelectedItem;
            if (_selectedcartrige == null)
            {
                MessageBox.Show("Сначала выберите картридж, чтобы удалить его");
                return;
            }

            using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7171/swagger/") };
            var response = await client.DeleteAsync($"api/cartridge/{_selectedcartrige.CartridgeId}");
            if (response.IsSuccessStatusCode)
            {
                await LoadData();
            }
        }

        private void AddCartridgeInDB_Click (object sender, MouseButtonEventArgs e) 
        {
            AddCartridgeWindow add = new AddCartridgeWindow();
            add.ShowDialog();
        }

        private void Export_Click(object sender, MouseButtonEventArgs e) 
        {
            ExportDataModel.Export(this, CartrigeGrid);
        }

    }
}
