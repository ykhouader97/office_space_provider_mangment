using System.Text.Json.Serialization;
using OfficeSpaceApp.API.Repositories;
using OfficeSpaceApp.API.Services;
using OfficeSpaceApp.API.Settings;

var builder = WebApplication.CreateBuilder(args);

// MongoDB settings
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

var mongoSettings = builder.Configuration
    .GetSection("MongoDbSettings")
    .Get<MongoDbSettings>() ?? new MongoDbSettings();

// Register repositories
builder.Services.AddSingleton(mongoSettings);
builder.Services.AddSingleton<SpaceRepository>();
builder.Services.AddSingleton<CustomerRepository>();
builder.Services.AddSingleton<ContractRepository>();
builder.Services.AddSingleton<InvoiceRepository>();
builder.Services.AddSingleton<BookingRepository>();
builder.Services.AddSingleton<SupportRequestRepository>();

// Register services
builder.Services.AddSingleton<InvoiceService>();

// Controllers and Swagger
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Office Space Provider API", Version = "v1" });
});

// CORS for Blazor frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorPolicy", policy =>
    {
        policy.WithOrigins("https://localhost:7053", "http://localhost:5012", "https://localhost:7001", "http://localhost:5001")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("BlazorPolicy");
app.MapControllers();

app.Run();
