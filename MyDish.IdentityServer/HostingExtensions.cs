using Serilog;

namespace MyDish.IdentityServer;

internal static class HostingExtensions
{
    public static WebApplication ConfigureServices(this WebApplicationBuilder builder)
    {
         builder.Services.AddControllers();
        // uncomment if you want to add a UI
        //builder.Services.AddRazorPages();

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("default", policy =>
            {
                policy.WithOrigins(
                    "http://localhost:5173",
                    "https://localhost:7298"
                )
                .AllowAnyHeader()
                .AllowAnyMethod();
            });
        });

        builder.Services.AddIdentityServer(options =>
            {
                // https://docs.duendesoftware.com/identityserver/v6/fundamentals/resources/api_scopes#authorization-based-on-scopes
                options.EmitStaticAudienceClaim = true;
            })
            .AddInMemoryIdentityResources(Config.IdentityResources)
            .AddInMemoryApiScopes(Config.ApiScopes)
            .AddInMemoryClients(Config.Clients);

        return builder.Build();
    }
    
    public static WebApplication ConfigurePipeline(this WebApplication app)
    { 


        app.UseSerilogRequestLogging();
    
        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
                app.UseStaticFiles();
        app.UseRouting();
        //
        app.UseCors("default");    
        app.UseIdentityServer();

        // uncomment if you want to add a UI
        //app.UseAuthorization();
        // Identity
        app.MapDefaultControllerRoute();
        //app.MapRazorPages().RequireAuthorization();

        return app;
    }
}
