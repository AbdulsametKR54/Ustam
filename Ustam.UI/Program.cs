using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Ustam.UI;
using Ustam.UI.Helpers;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// 📦 localStorage servisini ekle
builder.Services.AddBlazoredLocalStorage();

// 🔐 Token'ı header'a otomatik ekleyen handler
builder.Services.AddTransient<CustomAuthorizationMessageHandler>();

// 🔗 HttpClient ayarı: Token'ı otomatik eklesin
builder.Services.AddHttpClient("UstamAPI", client =>
{
    client.BaseAddress = new Uri("https://localhost:7084"); // API adresin
})
.AddHttpMessageHandler<CustomAuthorizationMessageHandler>();

// 📦 Blazor'da HttpClient kullanıldığında bu yapı çalışır
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("UstamAPI"));

await builder.Build().RunAsync();

