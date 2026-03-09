using System;
using Consul;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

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
        Name = "userservice",
        Address = "localhost",
        Port = 5001
    };

    consul.Agent.ServiceRegister(registration).Wait();
}