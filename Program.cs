using Microsoft.EntityFrameworkCore;
using LocadoraCarros.Data;

var builder = WebApplication.CreateBuilder(args);




builder.Services.AddControllers();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title   = "Locadora de Carros API",
        Version = "v1",
        Description = "API REST para cadastro de carros e cálculo de locações."
    });
});


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseOracle(builder.Configuration.GetConnectionString("OracleConnection")));


var app = builder.Build();




app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Locadora de Carros API v1");
    options.RoutePrefix = string.Empty; 
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
