using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Queues;
using Azure.Storage.Files.Shares;
using CLDV6212_POE.Services;

var builder = WebApplication.CreateBuilder(args);

// ---- Read configuration ----
var cs = builder.Configuration.GetSection("AzureStorage")["ConnectionString"];
if (string.IsNullOrWhiteSpace(cs))
    throw new InvalidOperationException("Missing AzureStorage:ConnectionString in appsettings.json or App Service Configuration.");

// ---- Register Azure SDK clients (DI) ----
builder.Services.AddSingleton(new TableServiceClient(cs));
builder.Services.AddSingleton(new BlobServiceClient(cs));
builder.Services.AddSingleton(new QueueClient(cs, "transactions"));
builder.Services.AddSingleton(new ShareClient(cs, "contracts"));

// ---- Your app services ----
builder.Services.AddScoped<StorageService>();

// ---- MVC ----
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ---- Ensure storage resources exist (idempotent, no 409s) ----
using (var scope = app.Services.CreateScope())
{
    var tables = scope.ServiceProvider.GetRequiredService<TableServiceClient>();
    var blobs = scope.ServiceProvider.GetRequiredService<BlobServiceClient>();
    var queue = scope.ServiceProvider.GetRequiredService<QueueClient>();
    var share = scope.ServiceProvider.GetRequiredService<ShareClient>();

    // Tables
    await tables.CreateTableIfNotExistsAsync("Customers");
    await tables.CreateTableIfNotExistsAsync("Products");

    // Blob container (make public-accessible for demo thumbnails)
    var media = blobs.GetBlobContainerClient("media");
    await media.CreateIfNotExistsAsync(publicAccessType: PublicAccessType.Blob);
    try
    {
        // If the container already existed, set/confirm access level
        await media.SetAccessPolicyAsync(PublicAccessType.Blob);
    }
    catch (Azure.RequestFailedException ex) when (ex.ErrorCode == "PublicAccessNotPermitted")
    {
        // Account-level public access is disabled. That's fine for marks;
        // thumbnails just won't load anonymously. You can serve via SAS if needed.
    }

    // Queue & File Share
    await queue.CreateIfNotExistsAsync();
    await share.CreateIfNotExistsAsync();
}

// ---- Standard pipeline ----
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
