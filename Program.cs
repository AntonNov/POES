using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using VoltageRegulatorApp.Data;
using VoltageRegulatorApp.Hubs;
using VoltageRegulatorApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Числа во всём приложении (в том числе value у <input>) форматируем и разбираем
// с точкой в качестве десятичного разделителя. Иначе при системной локали с запятой
// (ru-RU, be-BY и т. п.) в поля редактирования попадают значения вида «1,25»:
// браузер считает их невалидными, а клиентская валидация jQuery не пропускает форму.
var invariantCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentCulture = invariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = invariantCulture;

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;

    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ReturnUrlParameter = "returnUrl";
});

builder.Services.AddControllersWithViews(options =>
{
    options.ModelBinderProviders.Insert(0, new VoltageRegulatorApp.Models.DecimalModelBinderProvider());
});

builder.Services.AddSignalR();
builder.Services.AddSingleton<IRegulatorExporter, RegulatorExporter>();
builder.Services.AddSingleton<MonitoringSimulator>();
builder.Services.AddHostedService<MonitoringBackgroundService>();

var app = builder.Build();

var seedOptions = builder.Configuration.GetSection(SeedOptions.SectionName).Get<SeedOptions>();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        string[] roles = { "Admin", "User" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        if (seedOptions == null)
        {
            logger.LogWarning(
                "Секция конфигурации '{Section}' не найдена — демо-пользователи не созданы.",
                SeedOptions.SectionName);
        }
        else
        {
            await EnsureUserAsync(userManager, logger, seedOptions.AdminEmail, seedOptions.AdminPassword, "Admin");
            await EnsureUserAsync(userManager, logger, seedOptions.UserEmail, seedOptions.UserPassword, "User");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
    }
}

static async Task EnsureUserAsync(
    UserManager<IdentityUser> userManager,
    ILogger logger,
    string? email,
    string? password,
    string role)
{
    if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
    {
        logger.LogWarning("Не заданы email/пароль для роли {Role} — пользователь пропущен.", role);
        return;
    }

    var user = await userManager.FindByEmailAsync(email);
    if (user != null)
    {
        return;
    }

    user = new IdentityUser { UserName = email, Email = email };
    var result = await userManager.CreateAsync(user, password);
    if (result.Succeeded)
    {
        await userManager.AddToRoleAsync(user, role);
    }
    else
    {
        logger.LogError(
            "Не удалось создать пользователя {Email}: {Errors}",
            email,
            string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Культура запроса всегда InvariantCulture — независимо от заголовка Accept-Language
// и системной локали машины, на которой запущено приложение.
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(invariantCulture),
    SupportedCultures = new List<CultureInfo> { invariantCulture },
    SupportedUICultures = new List<CultureInfo> { invariantCulture }
};
localizationOptions.RequestCultureProviders.Clear();

app.UseRequestLocalization(localizationOptions);
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<MonitoringHub>("/monitoringHub");
app.MapHub<RegulatorsHub>("/regulatorsHub");

app.Run();
