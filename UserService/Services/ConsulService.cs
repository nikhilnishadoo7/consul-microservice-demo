using Consul;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;

public static class ConsulService
{
    public static async Task RegisterService(IApplicationBuilder app, IConfiguration config)
    {
        var consulClient = new ConsulClient(c =>
        {
            c.Address = new Uri(config["Consul:Host"]);
        });

        var registration = new AgentServiceRegistration()
        {
            ID = Guid.NewGuid().ToString(),
            Name = "userservice",
            Address = "localhost",
            Port = 5001
        };

        await consulClient.Agent.ServiceRegister(registration);
    }
}