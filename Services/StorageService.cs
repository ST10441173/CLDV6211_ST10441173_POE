using Azure;
using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using CLDV6212_POE.Models;

namespace CLDV6212_POE.Services;

public class StorageService
{
    private readonly TableServiceClient _tables;
    private readonly BlobServiceClient _blobs;
    private readonly QueueClient _queue;
    private readonly ShareClient _share;

    public StorageService(TableServiceClient t, BlobServiceClient b, QueueClient q, ShareClient s)
    {
        _tables = t; _blobs = b; _queue = q; _share = s;
    }

    public async Task EnsureReadyAsync()
    {
        await _tables.CreateTableIfNotExistsAsync("Customers");
        await _tables.CreateTableIfNotExistsAsync("Products");
        await _blobs.CreateBlobContainerAsync("media", Azure.Storage.Blobs.Models.PublicAccessType.Blob);
        await _queue.CreateIfNotExistsAsync();
        await _share.CreateIfNotExistsAsync();
    }

    // Tables: Customers
    public async Task AddCustomerAsync(Customer c)
    {
        var table = _tables.GetTableClient("Customers");
        var entity = new TableEntity("CUSTOMER", c.RowKey) { ["Name"] = c.Name, ["Email"] = c.Email };
        await table.AddEntityAsync(entity);
    }
    public IEnumerable<Customer> ListCustomers()
    {
        var table = _tables.GetTableClient("Customers");
        return table.Query<TableEntity>(e => e.PartitionKey == "CUSTOMER")
            .Select(e => new Customer { RowKey = e.RowKey, Name = e.GetString("Name")!, Email = e.GetString("Email")! })
            .ToList();
    }

    // Tables: Products
    public async Task AddProductAsync(Product p)
    {
        var table = _tables.GetTableClient("Products");


        var entity = new TableEntity("PRODUCT", p.RowKey)
        {
            ["Sku"] = p.Sku,
            ["Title"] = p.Title,
            ["Price"] = Convert.ToDouble(p.Price) 
        };

        await table.AddEntityAsync(entity);
    }

    public IEnumerable<Product> ListProducts()
    {
        var table = _tables.GetTableClient("Products");

        return table.Query<TableEntity>(e => e.PartitionKey == "PRODUCT")
            .Select(e =>
            {
                decimal price = 0m;

                if (e.TryGetValue("Price", out object? val) && val is not null)
                {
                    switch (val)
                    {
                        case int i: price = i; break;
                        case long l: price = l; break;
                        case double d: price = (decimal)d; break;
                        case float f: price = (decimal)f; break;
                        case decimal m: price = m; break;
                        case string s when double.TryParse(s, out var dv):
                            price = (decimal)dv; break;
                        default: price = 0m; break;
                    }
                }

                return new Product
                {
                    RowKey = e.RowKey,
                    Sku = e.GetString("Sku")!,
                    Title = e.GetString("Title")!,
                    Price = price
                };
            })
            .ToList();
    }




    // Blobs
    public async Task<string> UploadBlobAsync(IFormFile file)
    {
        var c = _blobs.GetBlobContainerClient("media");
        var bc = c.GetBlobClient(file.FileName);
        using var s = file.OpenReadStream();
        await bc.UploadAsync(s, overwrite: true);
        return bc.Uri.ToString();
    }
    public async Task<List<string>> ListBlobsAsync()
    {
        var c = _blobs.GetBlobContainerClient("media");
        var urls = new List<string>();
        await foreach (var b in c.GetBlobsAsync())
            urls.Add(c.GetBlobClient(b.Name).Uri.ToString());
        return urls;
    }

    // Queue
    public async Task EnqueueAsync(string msg)
    {
        await _queue.SendMessageAsync(Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(msg)));
    }
    public async Task<List<string>> PeekAsync()
    {
        var peek = await _queue.PeekMessagesAsync(16);
        return peek.Value.Select(m => System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(m.MessageText))).ToList();
    }

    // File Share
    public async Task UploadFileAsync(IFormFile file)
    {
        var root = _share.GetRootDirectoryClient();
        var f = root.GetFileClient(file.FileName);
        await f.CreateAsync(file.Length);
        using var s = file.OpenReadStream();
        await f.UploadAsync(s);
    }
    public async Task<List<string>> ListFilesAsync()
    {
        var root = _share.GetRootDirectoryClient();
        var list = new List<string>();
        await foreach (ShareFileItem item in root.GetFilesAndDirectoriesAsync())
            if (!item.IsDirectory) list.Add(item.Name);
        return list;
    }
}
