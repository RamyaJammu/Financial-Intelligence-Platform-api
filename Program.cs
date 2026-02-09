using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Noodle.Api.Data;
using Noodle.Api.Repositories;
using Noodle.Api.Services;
using Noodle.Api.Helpers;

var builder = WebApplication.CreateBuilder(args);

// 2️⃣ Bind DatabaseSettings (Mongo)
builder.Services.Configure<DatabaseSettings>(
    builder.Configuration.GetSection("DatabaseSettings"));

builder.Services.AddSingleton<IMongoClient>(s =>
{
    var settings = s.GetRequiredService<IOptions<DatabaseSettings>>().Value;
    return new MongoClient(settings.ConnectionString);
});

// 3️⃣ CORS đa môi trường
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .SetIsOriginAllowed(_ => true) // allow ALL (localhost, IP, any port)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// Controllers
builder.Services.AddControllers();

// Repositories + Services
builder.Services.AddScoped<IStablecoinsRepository, StablecoinsRepository>();
builder.Services.AddScoped<IStablecoinsService, StablecoinsService>();
builder.Services.AddScoped<IStocksRepository, StocksRepository>();
builder.Services.AddScoped<IStocksService, StocksService>();
builder.Services.AddScoped<ICommoditiesService, CommoditiesService>();
builder.Services.AddScoped<ICommoditiesRepository, CommoditiesRepository>();
builder.Services.AddScoped<IPriceHistoryService, PriceHistoryService>();
builder.Services.AddScoped<IPriceHistoryRepository, PriceHistoryRepository>();
builder.Services.AddScoped<IComparisonService, ComparisonService>();
builder.Services.AddScoped<IComparisonRepository, ComparisonRepository>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// builder.Services.AddSingleton<IMongoClient>(s =>
// {
//     var settings = s.GetRequiredService<IOptions<DatabaseSettings>>().Value;

//     Console.WriteLine("Mongo ConnectionString from config: " + settings.ConnectionString);
//     Console.WriteLine("Mongo DatabaseName from config: " + settings.DatabaseName);

//     if (string.IsNullOrWhiteSpace(settings.ConnectionString))
//         throw new Exception("Mongo ConnectionString is EMPTY");

//     return new MongoClient(settings.ConnectionString);
// });

var app = builder.Build();

var isRunningInDocker =
    Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true";

if (!isRunningInDocker)
{
    BestYieldHelper.StartAutoRefresh();
}
// Enable CORS
app.UseCors("AllowAll");

// Swagger chỉ chạy khi KHÔNG ở trong Docker
if (app.Environment.IsDevelopment() &&
    Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") != "true")
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// if (!isRunningInDocker)
// {
//     app.UseHttpsRedirection();
// }

// Basic middleware
app.UseAuthorization();
app.MapControllers();

app.Run();