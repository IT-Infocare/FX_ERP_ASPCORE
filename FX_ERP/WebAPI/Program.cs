using WebAPI.Data;
using WebAPI.Interface;

var builder = WebApplication.CreateBuilder(args);
// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register repository
builder.Services.AddScoped<BankReceiptRepository>();
builder.Services.AddScoped<IUserRoleRepository, UserRoleRepository>();
builder.Services.AddScoped<SimpleBankReceiptApp.Domain.Interfaces.IUserRepository, WebAPI.Repositories.UserRepository>();
builder.Services.AddScoped<IUserRoleRightsRepository, UserRoleRightsRepository>();
builder.Services.AddScoped<SimpleBankReceiptApp.Domain.Interfaces.IUserRightsRepository, WebAPI.Repositories.UserRightsRepository>();




var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();

app.UseRouting();
app.UseCors("AllowAll");
// Configure the HTTP request pipeline
//app.UseSwagger();
//app.UseSwaggerUI();

app.UseAuthorization();
app.MapControllers();

app.Run();
