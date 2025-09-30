using System.Reflection;
using System.Text.Json.Serialization;
using WebApi.Helpers;
using WebApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// add services to DI container
{
    var services = builder.Services;
    var env = builder.Environment;

    services.AddDbContext<DataContext>();
    services.AddCors();
    services.AddControllers().AddJsonOptions(x =>
    {
        x.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        x.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });
    services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

    services.AddEndpointsApiExplorer();
    services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "CRUD API",
            Version = "v1",
            Description = ".NET 8 Web API for CRUD operations with SQL Server and React.js integration",
            Contact = new Microsoft.OpenApi.Models.OpenApiContact
            {
                Name = "API Documentation",
                Url = new Uri("https://github.com/knowledgefactory4u/dotnet6-sqlserver-reactjs-crud")
            }
        });
        
        // Configure custom schema IDs to avoid conflicts
        c.CustomSchemaIds(type => 
        {
            // Use the full type name to ensure uniqueness
            var name = type.FullName?.Replace("+", ".");
            // For nested classes or generic types, clean up the name
            if (name?.Contains("`") == true)
            {
                name = name.Substring(0, name.IndexOf("`"));
            }
            return name?.Replace("WebApi.", "");
        });
        
        var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath);
    });

    services.AddScoped<IUserService, UserService>();
}

var app = builder.Build();

// Always apply migrations (will create DB & tables if missing)
using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<DataContext>();
    try
    {
       // ctx.Database.Migrate();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Database migration failed: {ex.Message}");
        throw;
    }
}

// configure HTTP request pipeline
{
    app.UseCors(x => x.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "CRUD API v1");
        c.RoutePrefix = "swagger";
        c.DocumentTitle = "CRUD API Documentation";
        c.DefaultModelsExpandDepth(-1);
        c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
    });
    app.UseMiddleware<ErrorHandlerMiddleware>();
    app.MapControllers();
}

app.Run("http://localhost:9080");