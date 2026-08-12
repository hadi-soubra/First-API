using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<First_API.Services.SupplierService>();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<First_API.Models.DbFirst.WarehouseDbFirstContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("WarehouseDbFirst")));


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
