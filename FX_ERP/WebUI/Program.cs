var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
builder.Services.AddHttpClient("BankApiClient", client =>
{
    client.BaseAddress = new Uri("https://localhost:7039/api/");
});

// Add session
builder.Services.AddDistributedMemoryCache(); // Required for session storage
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Set session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Register Menu Services for dynamic menu from database
builder.Services.AddScoped<SimpleBankReceiptApp.Domain.Interfaces.IMenuRepository, WebUI.Data.Repositories.MenuRepository>();
builder.Services.AddScoped<WebUI.Services.MenuService>();

// Register User Management Service
builder.Services.AddScoped<WebUI.Services.UserManagementService>();
builder.Services.AddScoped<WebUI.Services.UserRightsService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
// Add session middleware before UseAuthorization
app.UseSession();

app.UseAuthorization();

app.UseStaticFiles();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=BankReceipt}/{action=Index}");


app.Run();
