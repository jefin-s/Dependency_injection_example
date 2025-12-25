using System.ComponentModel;
using WebApplication3.Engines;
using WebApplication3.Interfaces;
using WebApplication3.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IEngine, PetrolEngine>();
builder.Services.AddScoped<Car>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();


//1.Controller needs Car(constructor parameter)
//        ↓
//2.DI container creates Car
//        ↓
//3. Car constructor needs IEngine
//        ↓
//4. DI container creates PetrolEngine (because of AddScoped<IEngine, PetrolEngine>())
//        ↓
//5. PetrolEngine object is passed into Car constructor
//        ↓
//6. Car object now has PetrolEngine injected
