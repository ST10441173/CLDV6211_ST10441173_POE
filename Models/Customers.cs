namespace CLDV6212_POE.Models;

public class Customer
{
    public string RowKey { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
}
