using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Net.Http.Json;
using WpfApp1;

namespace WpfApp1.Models
{
    public static class Search
    {

        //Это метод который выполняет мгновенный, повторюсь, МГНОВЕННЫЙ поиск нужных нам строк
        public static async Task<List<Cartriges>> Search_Rows(string quary)
        {

            using var client = new HttpClient { BaseAddress = new Uri("http://localhost:5194/") };

            var all = await client.GetFromJsonAsync<List<Cartriges>>("api/cartridge");

            if (string.IsNullOrWhiteSpace(quary) || quary == "Поиск по модели, принтеру...")
                return all;

            quary = quary.ToLower();

            return all.Where(c =>
                (c.Model != null && c.Model.ToLower().Contains(quary, StringComparison.OrdinalIgnoreCase)) ||
                (c.SerialNumber != null && c.SerialNumber.ToLower().Contains(quary, StringComparison.OrdinalIgnoreCase) ||
                (c.SerialNumber != null && c.SerialNumber.ToLower().Contains(quary, StringComparison.OrdinalIgnoreCase)))
            ).ToList(); 
        }
        public static async Task<List<string>> SearchPrinterInCompatibility(string quary) 
        {
            using var client = new HttpClient { BaseAddress = new Uri("http://localhost:5194") };
            var allPrinters = await client.GetFromJsonAsync<List<string>>("api/cartridge/printers-name");

            if (string.IsNullOrWhiteSpace(quary) || quary == "Поиск принтера...")
                return allPrinters;

            return allPrinters.Where(printerName => printerName != null && printerName.Contains(quary, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public static async Task<List<string>> SearchCartridgeInCompatibility(string quary)
        {
            using var client = new HttpClient { BaseAddress = new Uri("http://localhost:5194") };
            var allCartridge = await client.GetFromJsonAsync<List<string>>("api/cartridge/model");

            if (string.IsNullOrWhiteSpace(quary))
                return allCartridge;
 
            return allCartridge.Where(cModel => cModel != null && cModel.Contains(quary, StringComparison.OrdinalIgnoreCase)).ToList();
        }

    }
}
