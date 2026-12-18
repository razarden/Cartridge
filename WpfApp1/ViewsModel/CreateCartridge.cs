using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Windows.Controls;
using WpfApp1.View;


namespace WpfApp1.ViewsModel
{
    public class CreateCartridge
    {
        public async Task<bool> Create(AddCartridgeWindow window) 
        {
            string model = window.Edit_Model.Text.Trim();
            string serialnumber = window.Edit_SerialNumber.Text.Trim();
            string printer = window.Edit_Printer.Text.Trim();
            DateTime datapurchase = Convert.ToDateTime(window.Edit_DataPurchase.Text);

            string status = "";
            if (window.Edit_Status.SelectedItem is ComboBoxItem item)
            {
                status = item.Tag.ToString();
            }


            int printerId = 0;
            if (window.Edit_Printer.SelectedItem is Printers selectedPrinter)
            {
                printerId = selectedPrinter.PrinterId;
            }

            var cart = new Cartriges
            {
                Model = model,
                SerialNumber = serialnumber,
                PrinterId = printerId,
                DataPurchase = datapurchase,
                Status = status,
            };
            try 
            {
                using var client = new HttpClient { BaseAddress = new Uri("https://localhost:7171/")};
                var response = await client.PostAsJsonAsync("api/cartridge",cart);
                return response.IsSuccessStatusCode;
            }
            catch 
            {
                return false;
            }
        }
    }
}
