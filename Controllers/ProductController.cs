using backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private static readonly Product[] Products =
    [
        new()
        {
            Name  = "Mikrochip",
            Location = "R2-H1-04",
            Quantity = 833
        },
        new()
        {
            Name  = "Kondensator",
            Location = "R2-H1-05",
            Quantity = 13
        },
        new()
        {
            Name  = "LTC1877",
            Location = "R3-H1-06",
            Quantity = 42
        }
    ];
    
    [HttpPut("update-product")]
    public IActionResult UpdateProduct([FromBody] Product? product)
    {
        if (product is null)
            return BadRequest(new { Message = "Produktet kan ikke være null." });
        
        var existingProduct = Products.FirstOrDefault(p => p.Name.Equals(product.Name, StringComparison.OrdinalIgnoreCase));
        if (existingProduct is null)
            return NotFound(new { Message = "Varen blev ikke fundet." });
        
        existingProduct.Location = product.Location;
        existingProduct.Quantity = product.Quantity;
        
        return Ok(new { Message = "Varen blev opdateret." });
    }
    
    [HttpGet("get-product")]
    public IActionResult GetProduct([FromQuery] string productName)
    {
        var product = Products.FirstOrDefault(p => p.Name.Equals(productName, StringComparison.OrdinalIgnoreCase));
        
        if (product is null)
            return NotFound(new { Message = "Varen blev ikke fundet." });
        
        return Ok(product);
    }
}