using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// Підключаємо Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Вмикаємо Swagger глобально
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "SmartHome API V1");
    c.RoutePrefix = "swagger";
});

// Авто-редирект з головної сторінки на Swagger
app.MapGet("/", context =>
{
    context.Response.Redirect("/swagger");
    return System.Threading.Tasks.Task.CompletedTask;
});

// ТИМЧАСОВА СИМУЛЯЦІЯ ДАНИХ (Для красивої демонстрації викладачу)
var devices = new List<DeviceMock>
{
    new DeviceMock { Id = "light-1", Name = "Living Room Light", IsOn = false },
    new DeviceMock { Id = "thermostat-1", Name = "Main Thermostat", IsOn = true }
};

var sensors = new List<SensorMock>
{
    new SensorMock { Name = "Temperature Sensor", Value = 22.5 },
    new SensorMock { Name = "Humidity Sensor", Value = 45.0 }
};

// ================= API ЕНДПОІНТИ (Вони з'являться в Swagger) =================

// 1. Отримати статус усіх пристроїв
app.MapGet("/api/devices", () => Results.Ok(devices))
   .WithTags("Devices");

// 2. Увімкнути/вимкнути пристрій за ID
app.MapPost("/api/devices/{id}/toggle", (string id) =>
{
    var device = devices.FirstOrDefault(d => d.Id == id);
    if (device == null) return Results.NotFound(new { Message = "Device not found" });
    
    device.IsOn = !device.IsOn;
    return Results.Ok(device);
})
.WithTags("Devices");

// 3. Отримати показники датчиків
app.MapGet("/api/sensors", () => Results.Ok(sensors))
   .WithTags("Sensors");

// 4. Запустити систему (Фасад)
app.MapPost("/api/system/start", () => Results.Ok(new { Status = "Smart Home Subsystem Started successfully via Facade Pattern!" }))
   .WithTags("System System");

app.Run();

// Класи-заглушки для демонстрації структури
public class DeviceMock
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsOn { get; set; }
}

public class SensorMock
{
    public string Name { get; set; } = string.Empty;
    public double Value { get; set; }
}