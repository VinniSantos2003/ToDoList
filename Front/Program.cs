using Front.Components;
using Front.Services;

var builder = WebApplication.CreateBuilder(args);
string backendUri = "https://localhost:7004/";
// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

//Injeção de serviço httpclient para o back end
builder.Services.AddScoped(x => new HttpClient { BaseAddress = new Uri(backendUri) });
builder.Services.AddScoped<HtmlUserServices>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<AppHtml>()
    .AddInteractiveServerRenderMode();

app.Run();
