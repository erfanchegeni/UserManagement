using Application.Interfaces;
using Application.Mappings;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using UserManagement.Infrastructure.Repositories;


var builder = WebApplication.CreateBuilder(args);

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient", policy =>
    {
        policy.WithOrigins("https://localhost:7111", "http://localhost:5111") // پورت Blazor Client
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// دریافت Connection String از appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// ثبت دیتابیس با استفاده از رشته اتصال ویندوز
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// ثبت سرویس‌ها
builder.Services.AddControllers(); 
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// تنظیمات Swagger (فقط برای Api)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAutoMapper(typeof(UserMappingProfile));

var app = builder.Build();

// ایجاد خودکار دیتابیس
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}
// 2. استفاده از CORS - باید قبل از UseAuthorization باشد!
app.UseCors("AllowBlazorClient");
// Middlewareها
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();