using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using OnlineTrainingHybrisApp.Web.Client;
using OnlineTrainingHybrisApp.Shared.Services;
using OnlineTrainingHybrisApp.Web.Components;


var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add(new App.Shared.App(), "#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// 1. Daftarkan HttpClient. 
// BaseAddress harus mengarah ke URL API (proyek Backend)
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7088/") // Ganti dengan URL/PORT Backend Anda!
});

// 2. Daftarkan Service Client ke Dependency Injection Container
builder.Services.AddScoped<ITrainerService, TrainerService>();

// builder.Services.AddScoped<ICourseService, CourseService>();
await builder.Build().RunAsync();
