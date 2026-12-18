using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.SqlServer;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp1.Models;
using WpfApp1.View;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WpfApp1.View
{
    /// <summary>
    /// Логика взаимодействия для CompatibilityWindow.xaml
    /// </summary>
    public partial class CompatibilityWindow : Window
    {
        public class CompatibilityRow 
        {
            public string PrinterName { get; set; }
            public string Cartridge { get; set; }
        }
        public CompatibilityWindow()
        {
            InitializeComponent();
            Loaded += WindowLoaded;
            CompatibilityDataGrid.ItemsSource = _rows;
        }
        private async void WindowLoaded(object sender, RoutedEventArgs e) 
        {
            //Загрузка принтеров в список 
            var client = new HttpClient { BaseAddress = new Uri("https://localhost:7171/") };
            var responsePrinters = await client.GetFromJsonAsync<List<string>>("api/cartridge/printers-name");
            PrintersListBox.ItemsSource = responsePrinters;

            var responsecartModel = await client.GetFromJsonAsync<List<string>>("api/cartridge/model");
            CartridgesComboBox.ItemsSource = responsecartModel;

        }
        private void GotFocus_search(object sender,RoutedEventArgs e) 
        {
            if (search_text.Text == "Поиск принтера...")
                search_text.Text = "";
        }
        private void LostFocus_search(object sender, RoutedEventArgs e)
        {
            if (search_text.Text == "")
                search_text.Text = "Поиск принтера...";
        }

        private async void Text_Changed_Search_NeededRows(object sender, TextChangedEventArgs e)
        {
            string quary = search_text.Text.Trim();
            if (PrintersListBox == null)
                return;
            List<string> print = await Search.SearchPrinterInCompatibility(quary);
            if (print == null || print.Count == 0)
            {
                PrintersListBox.ItemsSource = null;
            }
            else
            {
                PrintersListBox.ItemsSource = print;

            }  

        }

        private void CloseButton_Click (object sender, RoutedEventArgs e) 
        {
            this.Close();
        }

        private async void CartridgesComboBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string quary = CartridgesComboBox.Text.Trim();

            if (CartridgesComboBox == null || CartridgesComboBox?.ItemsSource == null)
                return;

            var view = CollectionViewSource.GetDefaultView(CartridgesComboBox.ItemsSource);
            if (CartridgesComboBox.SelectedItem != null && CartridgesComboBox.SelectedItem.ToString() == CartridgesComboBox.Text)
            {
                view.Filter = null;
                return;
            }

            if (string.IsNullOrWhiteSpace(quary))
            {
                view.Filter = null;
            }
            else
            {
                view.Filter = item => item is string text && text.Contains(quary, StringComparison.OrdinalIgnoreCase);
                CartridgesComboBox.IsDropDownOpen = true;
            }  
        }

        private ObservableCollection<CompatibilityRow> _rows = new ObservableCollection<CompatibilityRow>();

        private void AddLinkButton_Click(object sender, RoutedEventArgs e)
        {
            if (PrintersListBox.SelectedItem == null || CartridgesComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите принтер и картридж!");
                return;
            }

            string selectedCartridge = CartridgesComboBox.SelectedItem.ToString();
            string selectedPrinter = PrintersListBox.SelectedItem.ToString();
            
            foreach (var row in _rows) 
            {
                if (row.PrinterName == selectedPrinter && row.Cartridge == selectedCartridge) 
                {
                    MessageBox.Show("Связь уже установлена");
                    return;
                }
            }
            _rows.Add(new CompatibilityRow
            {
                Cartridge = CartridgesComboBox.SelectedItem.ToString(),
                PrinterName = PrintersListBox.SelectedItem.ToString()
            });
        }
    }
}
