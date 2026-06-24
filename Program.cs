using DIT_DIARY_PORTAL.Components;
using DIT_DIARY_PORTAL.Data;
using DIT_DIARY_PORTAL.Interfaces;
using DIT_DIARY_PORTAL.Services;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Database Configuration (Direct DbContext)
var connectionString = builder.Configuration.GetConnectionString("OracleDb");
//builder.Services.AddDbContext<AppDbContext>(options =>
//{
//    options.UseOracle(connectionString);
//});

builder.Services.AddPooledDbContextFactory<AppDbContext>(options =>
    options.UseOracle(connectionString));

builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext());

// 2. Domain Service Registrations
builder.Services.AddScoped<IProjectMasterService, ProjectMasterService>();
builder.Services.AddScoped<IManpowerService, ManpowerService>();
builder.Services.AddScoped<ISmsService, SmsService>();
builder.Services.AddScoped<INetworkService, NetworkService>();
builder.Services.AddScoped<IAppInventoryService, AppInventoryService>();
builder.Services.AddScoped<IVendorService, VendorService>();
builder.Services.AddScoped<IBudgetService, BudgetService>();
builder.Services.AddScoped<ITeamManagementService, TeamManagementService>();
builder.Services.AddScoped<IPmsService, PmsService>();
builder.Services.AddScoped<IHyperAutoService, HyperAutoService>();
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<ISocialMediaService, SocialMediaService>();


// 3. MudBlazor & UI Services
builder.Services.AddMudServices();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddServerSideBlazor()
    .AddHubOptions(options =>
    {
        // Increase to 10MB to handle large Excel Base64 strings
        options.MaximumReceiveMessageSize = 10 * 1024 * 1024;
    });

// 4. SignalR & Blazor Server Configuration (Merged)
// We combine Hub options and Circuit options here to avoid redundancy
builder.Services.AddServerSideBlazor()
    .AddHubOptions(options =>
    {
        options.MaximumReceiveMessageSize = 10 * 1024 * 1024; // 10MB for large data transfers
    })
    .AddCircuitOptions(options =>
    {
        options.DetailedErrors = builder.Environment.IsDevelopment();
    });

var app = builder.Build();

// 5. HTTP Request Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// 6. Mapping
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();