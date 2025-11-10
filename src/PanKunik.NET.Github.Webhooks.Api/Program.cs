using PanKunik.NET.Github.Webhooks.Configuration;

var builder = WebApplication.CreateBuilder(args);
{
    builder.Services
        .AddHttpContextAccessor()
        .AddControllers();
    
    builder.Services.Configure<AuthorizationOptions>(builder.Configuration.GetSection("Authorization"));
    builder.Services.Configure<ApplicationOptions>(builder.Configuration.GetSection("Application"));
}

var app = builder.Build();
{
    app.MapControllers();
    app.UseHttpsRedirection();
    app.Run();
}