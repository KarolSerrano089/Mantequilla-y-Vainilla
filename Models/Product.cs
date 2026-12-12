namespace Proyecto_Final_UD2_KarolSerranoMartín.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool Available { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = "";
}
