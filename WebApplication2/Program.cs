using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using WebApplication2.Services;
using System.Text.Json.Serialization;



// Начинаем подготовку к запуску нашей программы
var builder = WebApplication.CreateBuilder(args);

// Берем из настроек пароль и адрес, по которому находится наша база данных
var connection = builder.Configuration.GetConnectionString("DefaultConnection");

// Подключаем саму базу данных (типа SQL Server) по этому адресу, чтобы программа могла сохранять и брать оттуда информацию
builder.Services.AddDbContext<ApplicationContext>(options => options.UseSqlServer(connection));

// Добавляем помощника, который отвечает за вход и регистрацию пользователей
builder.Services.AddScoped<AuthService>();

// Добавляем помощника, который умеет работать с картриджами (искать, добавлять, менять их)
builder.Services.AddScoped<CartridgeService>();

// Говорим программе, что мы будем использовать «контроллеры» — это как официанты, которые принимают заказы от пользователей и приносят ответ
builder.Services.AddControllers();

// Включаем поиск всех «кнопок» и команд, которые есть в нашей программе
builder.Services.AddEndpointsApiExplorer();

// Подключаем специальную панель управления (Swagger) — удобную страницу в браузере, через которую программист может проверять, как всё работает
builder.Services.AddSwaggerGen();

// Всё подготовили и настроили — теперь окончательно собираем программу
var app = builder.Build();

// Проверяем: сейчас программу тестирует разработчик у себя на компьютере?
if (app.Environment.IsDevelopment())
{
    // Если да, то включаем ту самую панель управления для проверки
    app.UseSwagger();

    // И показываем её на экране в красивом виде
    app.UseSwaggerUI();
}

// Заставляем всех заходить на сайт только по защищенному (зашифрованному) соединению
app.UseHttpsRedirection();

// Включаем «фейс-контроль» — программа будет проверять, есть ли у человека права на то, что он хочет сделать
app.UseAuthorization();

// Настраиваем маршруты, чтобы запросы от пользователей попадали точно к нужным «официантам» (контроллерам)
app.MapControllers();


app.Run();

