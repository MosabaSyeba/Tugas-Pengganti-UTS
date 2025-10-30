using OnlineTrainingHybrisApp.Shared.Services;
using OnlineTrainingHybrisApp.Web.Components;
using OnlineTrainingHybrisApp.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

// Add device-specific services used by the OnlineTrainingHybrisApp.Shared project
builder.Services.AddSingleton<IFormFactor, FormFactor>();

// ====================================================================
// !!! KOREKSI / TAMBAHAN: REGISTRASI SERVICES UNTUK HOST SERVER !!!
// ====================================================================

// 1. Daftarkan HttpClient
// Di sisi Server Host, HttpClient didaftarkan untuk koneksi keluar ke API Backend
builder.Services.AddHttpClient();

// 2. Daftarkan Service Client ke Dependency Injection Container
// TrainerService dan CourseService menggunakan HttpClient yang sudah didaftarkan di atas
builder.Services.AddScoped<ITrainerService, TrainerService>();
// Anda juga perlu mendaftarkan Course Service
builder.Services.AddScoped<ICourseService, CourseService>();


// ====================================================================

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(
        typeof(OnlineTrainingHybrisApp.Shared._Imports).Assembly,
        typeof(OnlineTrainingHybrisApp.Web.Client._Imports).Assembly);

app.Run();
