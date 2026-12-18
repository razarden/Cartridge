using ClassLibrary.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using WpfApp1.View;
using WpfApp1.ViewsModel;
using System.Net.Http;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using ClassLibrary.Entities;

namespace WpfApp1.Models
{ 
    public class UpdateStatsCartridge
    {
        
        public static async Task<CartridgeStats> UpdateStats() 
        {
            using var client = new HttpClient() {BaseAddress = new Uri("http://localhost:5194") };
            var responce = await client.GetFromJsonAsync<CartridgeStats>("api/cartridge/stats");

            if (responce != null)
                return responce;
            return null;


           


        }
    }
}
