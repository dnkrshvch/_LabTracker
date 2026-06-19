using DB6BookByWebApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Добавляем сервисы для контроллеров и представлений
builder.Services.AddControllersWithViews();

// Регистрируем DatabaseService как сервис
builder.Services.AddScoped<DatabaseService>();

var app = builder.Build();

// Настройка конвейера HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Настройка маршрутов
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");

app.Run();
