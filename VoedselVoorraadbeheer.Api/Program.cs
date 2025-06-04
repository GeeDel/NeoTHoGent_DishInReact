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
// cors.policy
builder.Services.AddCors(options =>
    options.AddPolicy("ApiCorsPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials();
    })

);
builder.Services.AddAuthentication()
    .AddJwtBearer(options => 
    {
        options.Authority = builder.Configuration["IdentityAuthority"]; 
        options.TokenValidationParameters.ValidateAudience = false; 
    });
builder.Services.AddAuthorization();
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
app.UseCors("ApiCorsPolicy");
//
if (app.Environment.IsDevelopment())
{
    // corsPolicy.AllowAnyOrigin(); // Alleen voor development!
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
app.UseAuthentication();    
app.UseAuthorization();

app.MapControllers();
app.Run();
