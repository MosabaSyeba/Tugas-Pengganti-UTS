using Microsoft.EntityFrameworkCore;
using OnlineTrainingHybrisApp.Backend.Data;
using OnlineTrainingHybrisApp.Backend.Mapping;

var builder = WebApplication.CreateBuilder(args);

// Tambahkan layanan penting
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Daftarkan DbContext (pakai InMemory biar gampang jalan di UTS)
builder.Services.AddDbContext<TrainingDbContext>(options =>
    options.UseInMemoryDatabase("TrainingDB"));

// Daftarkan AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Tambahkan CORS biar Blazor Hybrid bisa akses API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Swagger (buat test API di browser)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
