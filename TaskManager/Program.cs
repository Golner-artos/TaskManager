using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;

var builder = WebApplication.CreateBuilder(args);

// MVC: контроллеры + представления
builder.Services.AddControllersWithViews();

// База данных SQLite (файл taskmanager.db создаётся рядом с приложением)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")
                      ?? "Data Source=taskmanager.db"));

// Аутентификация на основе cookie
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";          // куда отправлять неавторизованных
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.Cookie.Name = "TaskManager.Auth";
        options.Cookie.HttpOnly = true;                // cookie недоступна из JavaScript
        options.ExpireTimeSpan = TimeSpan.FromDays(7); // срок жизни cookie
        options.SlidingExpiration = true;              // продлевать при активности
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Создаём базу данных и таблицы при первом запуске
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Account/Login");
}

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication(); // сначала определяем, кто пользователь
app.UseAuthorization();  // затем проверяем права

// По умолчанию открываем страницу заметок
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Notes}/{action=Index}/{id?}");

app.Run();