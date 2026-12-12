using SupportFlowUI.Components;
using SupportFlowUI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddHttpClient<ApiClient>(c =>
    c.BaseAddress = new Uri(builder.Configuration["ApiBase"] ?? "http://localhost:5000/"));
builder.Services.AddScoped<SessionState>();
builder.Services.AddScoped<ToastService>();

var app = builder.Build();

app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
