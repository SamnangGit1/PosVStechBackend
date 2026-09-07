using Eletronic_Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eletronic_Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class NotificationController(APIContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var logins = await context.LoginActivities.OrderByDescending(x => x.ActivityTime).Take(8)
            .Select(x => new { id = $"login-{x.LoginActivityID}", type = "login", title = x.Message, detail = x.Location, time = x.ActivityTime }).ToListAsync();
        // Always report an empty product, even if it was later marked inactive.
        // Low-stock warnings are limited to active products.
        var stock = await context.Products.Where(x => x.StockQuantity <= 0 || (x.IsActive && x.StockQuantity <= 10)).OrderBy(x => x.StockQuantity)
            .Select(x => new { id = $"stock-{x.ProductID}", type = x.StockQuantity <= 0 ? "out" : "low", title = x.ProductName, detail = x.StockQuantity <= 0 ? "Out of stock" : $"Low stock: {x.StockQuantity:0.##} {x.StockUnit}", time = (DateTime?)null }).ToListAsync();
        return Ok(logins.Cast<object>().Concat(stock).ToList());
    }
}
