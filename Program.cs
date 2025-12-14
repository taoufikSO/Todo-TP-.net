using todos1tp.Services;
using todos1tp.Filters;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
   
    options.Filters.Add<ThemeFilter>();
    options.Filters.Add<LoggingFilter>();
    options.Filters.Add<LastDisconnectionFilter>();
});


builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<ISessionManagerService, SessionManagerService>();
builder.Services.AddScoped<IThemeService, ThemeService>();
builder.Services.AddSingleton<ILoggingService, LoggingService>(); 


builder.Services.AddScoped<AuthenticationFilter>();

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseSession();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Todos}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();