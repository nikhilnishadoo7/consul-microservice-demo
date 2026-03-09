using Microsoft.AspNetCore.Mvc;
using Consul;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace OrderService.Controllers;

[ApiController]
[Route("api/orders")]
public class OrderController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var consul = new ConsulClient(c =>
        {
            c.Address = new Uri("http://localhost:8500");
        });

        var services = await consul.Agent.Services();

        var userService = services.Response
            .FirstOrDefault(x => x.Value.Service == "userservice");

        return Ok(new
        {
            service = "Order Service",
            discoveredUserService = userService.Value.Address
        });
    }
}