using InspectionApi.Data;
using Microsoft.AspNetCore.Cors;
using Microsoft.EntityFrameworkCore; // Обязательно для AddDbContext и методов Use...

var builder = WebApplication.CreateBuilder(args);




// Регистрация контекста БД
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=inspections.db"));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalHost",
        policy => policy.WithOrigins("http://localhost:3000")
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()      // Разрешаем запросы с ЛЮБОГО адреса (твоего Live Server)
              .AllowAnyMethod()      // Разрешаем POST, GET и т.д.
              .AllowAnyHeader();     // Разрешаем любые заголовки
    });
});

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.UseCors("AllowLocalHost");
app.UseCors("AllowAll");

app.MapControllers();
app.UseStaticFiles();

app.Run();