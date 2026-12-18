using Microsoft.EntityFrameworkCore;
using ClassLibrary.Entities;

namespace WebApplication2.Services
{
    public class AuthService
    {
        // Создаём переменную для хранения доступа к базе данных.
        private readonly ApplicationContext _context;

        // Конструктор: когда этот помощник создаётся, система сама передаёт ему готовое подключение к базе данных (context)
        public AuthService (ApplicationContext context) 
        {
            // Запоминаем переданную базу данных в нашу переменную, чтобы использовать её в методах ниже
            _context = context;
        }

        public async Task<User> Login(string name, string role, string password) 
        {
            return await _context.Users.FirstOrDefaultAsync(u=>u.Name == name && u.Role == role && u.Password == password);
        }

        public async Task<bool> Registration(string name, string password, string mail) 
        {
            bool exist = await _context.Users.AnyAsync(u => u.Name == name);

            if (exist)
                return false;

            var user = new User { 
                Name = name, 
                Password  = password,
                Mail = mail,
                Role = "User"
            };

            // Кладем нового пользователя в список на добавление
            _context.Users.Add(user);

            // Окончательно сохраняем все изменения в настоящую базу данных
            await _context.SaveChangesAsync();
            return true;

        }


    }
}
