using BlogSsr.Components;
using Microsoft.AspNetCore.Components.Web;

var builder = WebApplication.CreateBuilder(args);

// Dodaj wsparcie dla Razor Components + interaktywności (Blazor Server)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();

// Mapowanie komponentów Blazor SSR z trybem interaktywnym
app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

app.Run();
