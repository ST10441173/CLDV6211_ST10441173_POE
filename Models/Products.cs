namespace CLDV6212_POE.Models;

public class Product
{
    public string RowKey { get; set; } = Guid.NewGuid().ToString();
    public string Sku { get; set; } = "";
    public string Title { get; set; } = "";
    public decimal Price { get; set; }
}
