using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Azure.Storage.Files.Shares;
using Microsoft.EntityFrameworkCore;
using ABCretail.Data;
using ABCretail.Services;
using System;
using Microsoft.Extensions.Azure;
using System.Globalization;
using Microsoft.AspNetCore.Localization;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<ABCretailContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ABCretailContext")
        ?? throw new InvalidOperationException("Connection string 'ABCretailContext' not found.")));


builder.Services.AddControllersWithViews();

// Session configuration
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var storageSection = builder.Configuration.GetSection("Storage");
string cs = storageSection["connectionString"];

if (string.IsNullOrWhiteSpace(cs))
{
    throw new InvalidOperationException("Storage:connectionString is missing in appsettings.json or user secrets.");
}


builder.Services.AddSingleton(new TableServiceClient(cs));
builder.Services.AddSingleton(new BlobServiceClient(cs));
builder.Services.AddSingleton(new QueueServiceClient(cs));
builder.Services.AddSingleton(new ShareServiceClient(cs));

// Names holder 
builder.Services.AddSingleton(new StorageNames(
    BlobContainer: storageSection["BlobContainer"] ?? "product-images",
    QueueName: storageSection["QueueName"] ?? "orders",
    TableCustomers: storageSection["TableCustomers"] ?? "Customers",
    TableProducts: storageSection["TableProducts"] ?? "Products",
    TableOrders: storageSection["TableOrders"] ?? "Orders",
    FileShare: storageSection["FileShare"] ?? "contracts"
));


builder.Services.AddSingleton<CustomerTableService>();
builder.Services.AddSingleton<ProductTableService>();
builder.Services.AddSingleton<OrdersTableService>();
builder.Services.AddSingleton<OrdersQueueService>();
builder.Services.AddSingleton<ProductBlobService>();
builder.Services.AddSingleton<ContractFileService>();
builder.Services.AddSingleton<SqlDBcontext>();          
builder.Services.AddTransient<DatabaseHealthService>();
builder.Services.AddTransient<LoginService>();
builder.Services.AddTransient<CartService>();


var sa = new CultureInfo("en-ZA");
builder.Services.Configure<RequestLocalizationOptions>(opts =>
{
    opts.DefaultRequestCulture = new RequestCulture(sa);
    opts.SupportedCultures = new[] { sa };
    opts.SupportedUICultures = new[] { sa };
});
builder.Services.AddAzureClients(clientBuilder =>
{
    clientBuilder.AddBlobServiceClient(builder.Configuration["StorageConnection:blobServiceUri"]!).WithName("StorageConnection");
    clientBuilder.AddQueueServiceClient(builder.Configuration["StorageConnection:queueServiceUri"]!).WithName("StorageConnection");
    clientBuilder.AddTableServiceClient(builder.Configuration["StorageConnection:tableServiceUri"]!).WithName("StorageConnection");
});



var app = builder.Build();

var locOptions = app.Services
    .GetRequiredService<Microsoft.Extensions.Options.IOptions<RequestLocalizationOptions>>()
    .Value;
app.UseRequestLocalization(locOptions);


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");



app.Run();