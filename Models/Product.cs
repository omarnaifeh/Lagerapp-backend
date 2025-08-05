namespace backend.Models;

public class Product
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    
    public required string Name { get; set; }
    
    public required string Location { get; set; }
    
    public required int Quantity { get; set; }
}