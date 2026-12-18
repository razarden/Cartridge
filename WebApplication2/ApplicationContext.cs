using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using ClassLibrary.Entities;
public class ApplicationContext : DbContext
{
    // Создаём в базе данных таблицу «Cartriges» для хранения всех наших картриджей.
    // (= null!; — это техническая хитрость: мы как бы говорим программе «не волнуйся, что здесь пока пусто, при запуске система сама заполнит эту таблицу данными из базы»)
    public DbSet<Cartriges> Cartriges { get; set; } = null!;

    // Создаём в базе таблицу «Users» для хранения списка всех пользователей
    public DbSet<User> Users { get; set; } = null!;

    // Создаём в базе таблицу «Printers» для хранения информации обо всех принтерах
    public DbSet<Printers> Printers { get; set; } = null!;

    public DbSet<CartridgeStats> stats { get; set; } = null!;

    // Это конструктор — он срабатывает при запуске и принимает настройки подключения к базе (адрес, логин, пароль)
    // (: base(options) — сразу передаём эти настройки «главному начальнику» Entity Framework, который умеет работать с базами)
    public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
    {
        // Проверяем: если самой базы данных и этих трёх таблиц ещё не существует на сервере — программа автоматически создаст их с нуля
        Database.EnsureCreated();
    }





}
