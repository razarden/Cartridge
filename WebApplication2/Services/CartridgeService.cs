using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using ClassLibrary.Entities;

namespace WebApplication2.Services
{
    public class CartridgeService
    {
        private readonly ApplicationContext _context;

        public CartridgeService (ApplicationContext context) 
        {
            _context = context;
        }

        public async Task<List<Cartriges>> LoadData() 
        {
            return await _context.Cartriges.Include(c => c.Printers).Include(c=> c.cartridgeType).ToListAsync();
        }

        public async Task<List<Printers>> GetPrintersAsync()
        {
            return await _context.Printers.ToListAsync();
        }

        public async Task<List<string>> GetPrintersNameForCompatibility() 
        {
             return await _context.Printers.Select(p=>p.PrinterName).Distinct().ToListAsync();
        }

        public async Task UpdateAsync(Cartriges cartridge)
        {
            _context.Cartriges.Update(cartridge);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var cart = await _context.Cartriges.FindAsync(id);
            if (cart == null) 
                return false;

            _context.Cartriges.Remove(cart);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task CreateAsync(Cartriges cartridge)
        {
            _context.Cartriges.Add(cartridge);
            await _context.SaveChangesAsync();
        }
        public async Task<CartridgeStats> GetCartridgeStats() 
        {
            return new CartridgeStats
            {
                Total = await _context.Cartriges.CountAsync(),
                New = await _context.Cartriges.CountAsync(c => c.Status == "Новый"),
                Use = await _context.Cartriges.CountAsync(c => c.Status == "В использовании"),
                Zapravka = await _context.Cartriges.CountAsync(c => c.Status == "На заправке"),
                Empty = await _context.Cartriges.CountAsync(c => c.Status == "Пустой"),
                Ytil = await _context.Cartriges.CountAsync(c => c.Status == "Утилизирован")
            };
        }

        public async Task<List<string>> GetCartridgeModel() 
        {
             return await _context.Cartriges.Select(c=>c.Model).Distinct().ToListAsync();
        }
    }
}
