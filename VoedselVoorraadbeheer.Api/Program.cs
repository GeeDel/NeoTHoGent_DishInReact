using Microsoft.EntityFrameworkCore;
using VoedselVoorraadbeheer.Api.Services;
using VoedselVoorraadbeheer.Persistence.Data;
using VoedselVoorraadbeheer.Persistence.Data.Seeding;
using VoedselVoorraadbeheer.Persistence.Repositories;
using VoedselVoorraadbeheer.Persistence.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);
// database connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var serverVersion = new MySqlServerVersion(new Version(8, 0, 29));
builder.Services.AddDbContext<VoedselVoorraadbeheerContext>(options =>
    options.UseMySql(connectionString,serverVersion  )
                    .LogTo(Console.WriteLine, LogLevel.Information)
                .EnableSensitiveDataLogging()
                .EnableDetailedErrors()
    );
//
builder.Services.AddControllers();
//
builder.Services.AddScoped<IGerechtRepository, GerechtRepository>();
builder.Services.AddScoped<IVoedselVoorraadRepository, VoedselVoorraadRepository>();
builder.Services.AddScoped<IVoedselItemRepository, VoedselItemRepository>();
builder.Services.AddScoped<IVoedselgroepRepository, VoedselgroepRepository>();
builder.Services.AddScoped<IGerechtIngredientRepository, GerechtIngredientRepository>();
builder.Services.AddScoped<IFileService, FileService>();
//
var app = builder.Build();
//
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts(); 
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllers();
app.Run();
