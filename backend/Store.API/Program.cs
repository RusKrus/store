using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Handlers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using Store.API.AutoMapperTypeConverters;
using Store.Api.Middlewares;
using Store.Application.Interfaces;
using Store.Application.Requests.Handlers.Product;
using Store.Infrastructure.Auth;
using Store.Infrastructure.Persistence;
using Store.Infrastructure;
using Store.Infrastructure.ObjectStorage;
using Store.Infrastructure.Services.BackgroundServices;


var builder = WebApplication.CreateBuilder(args);
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
      options.JsonSerializerOptions.PropertyNamingPolicy =
          JsonNamingPolicy.CamelCase;
      options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddCors();

builder.Services.AddHostedService<CartCleaningBackgroundService>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddAutoMapper(_ => { }, typeof(AutoMapperProfileConfiguration));

builder.Services.AddPostgresRepositories();
builder.Services.AddPostgres(builder.Configuration);

builder.Services.AddObjectStorage(builder.Configuration);

builder.Services.AddHasherService();
builder.Services.AddJwtService();
builder.Services.AddScoped<ICurrentUserProvider, CurrentUserProvider>();
builder.Services.AddAuthorization();

builder.Services.AddCartCookiesService();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
  options.SwaggerDoc("v1", new OpenApiInfo
  {
    Title = "Store API",
    Version = "v1",
    Description = "API store description"
  });

  var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
  var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
  options.IncludeXmlComments(xmlPath);

  options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
  {
    In = ParameterLocation.Header,
    Description = "Please enter token",
    Name = "Authorization",
    Type = SecuritySchemeType.Http,
    BearerFormat = "JWT",
    Scheme = "bearer"
  });
  options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("Bearer", document),
            []
        }
    });

  options.UseInlineDefinitionsForEnums();

  options.DescribeAllParametersInCamelCase();
});

#region handlers
var handlers = typeof(CreateProductHandler)
    .Assembly
    .GetTypes()
    .Where(t =>
        t.Namespace is not null &&
        t.Namespace.Contains("Handlers"));

foreach (var handler in handlers)
{
  builder.Services.AddScoped(handler);
}
#endregion

#region auth
builder.Services.AddAuthentication(options =>
{
  options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
  options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
  options.TokenValidationParameters = new TokenValidationParameters
  {
    ValidateIssuer = true,
    ValidateAudience = true,
    ValidateLifetime = true,
    ValidateIssuerSigningKey = true,
    ValidIssuer = builder.Configuration.GetSection("JwtIssuer").Value,
    ValidAudience = builder.Configuration.GetSection("JwtAudience").Value,
    IssuerSigningKey =
          new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetSection("JwtKey").Value))
  };
});
builder.Services.AddAuthorization();

builder.Services.AddRabbitMq(builder.Configuration);
#endregion

var app = builder.Build();

// if (app.Environment.IsDevelopment())
// {
//     using var scope = app.Services.CreateScope();
//     var mapper = scope.ServiceProvider.GetRequiredService<IMapper>();
//     mapper.ConfigurationProvider.AssertConfigurationIsValid();
// }
app.MapControllers();
if (app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI();
  app.MapScalarApiReference(options =>
    options.WithOpenApiRoutePattern("/swagger/{documentName}/swagger.json"));
}
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<ExceptionMiddleware>();
app.UseCors(corsBuilder => corsBuilder
  .WithOrigins("http://localhost:4200")
  .AllowAnyMethod()
  .AllowAnyHeader());
await app.Services
  .GetRequiredService<BucketsInitializer>()
  .EnsureBucketsAsync();

await app.Services.MigrateDbAsync();

app.Run();
