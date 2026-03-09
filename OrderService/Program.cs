using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Consul;
using System;
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

RegisterConsul();

app.Run();

void RegisterConsul()
{
    var consul = new ConsulClient(c =>
    {
        c.Address = new Uri("http://localhost:8500");
    });

    var registration = new AgentServiceRegistration()
    {
        ID = Guid.NewGuid().ToString(),
        Name = "orderservice",
        Address = "localhost",
        Port = 5002
    };

    consul.Agent.ServiceRegister(registration).Wait();
}