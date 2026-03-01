using System.Text.Json;
using System.Text.Json.Serialization;
using OfficeSpaceApp.Web.Components;
using OfficeSpaceApp.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add HttpClient pointing to our API
builder.Services.AddHttpClient("OfficeSpaceAPI", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5035/");
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler());

// Configure JSON serialization with string enum support
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// Register API service wrappers
builder.Services.AddScoped<SpaceApiService>();
builder.Services.AddScoped<CustomerApiService>();
builder.Services.AddScoped<ContractApiService>();
builder.Services.AddScoped<InvoiceApiService>();
builder.Services.AddScoped<BookingApiService>();
builder.Services.AddScoped<SupportRequestApiService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
