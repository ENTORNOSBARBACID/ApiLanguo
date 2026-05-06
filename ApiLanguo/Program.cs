using ApiLanguo.Data; // Asegúrate de que coincida con el namespace de tu ProyectoContext
using ApiLanguo.Helpers;
using ApiLanguo.Repositories;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore; // Para el DbContext
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar Azure Key Vault
string keyVaultUrl = builder.Configuration["KeyVault:VaultUri"];
SecretClient secretClient = new SecretClient(new Uri(keyVaultUrl), new DefaultAzureCredential());
builder.Services.AddSingleton<SecretClient>(secretClient);

// 2. Recuperar los secretos desde la nube
// a) La clave secreta para los tokens JWT y la encriptación AES
KeyVaultSecret secretToken = secretClient.GetSecret("secret-token-secretkey");
HelperCifrado.Initialize(secretToken.Value);

// b) ¡NUEVO! Extraer la cadena de conexión de la BBDD
KeyVaultSecret secretDb = secretClient.GetSecret("secretconnectionstring");
string connectionString = secretDb.Value;

// 3. Configurar Entity Framework con la conexión ultra-segura
builder.Services.AddDbContext<ProyectoContext>(options =>
    options.UseSqlServer(connectionString));

// 4. Configurar la Autenticación JWT usando tu Helper
HelperActionOAuthService helperOAuth = new HelperActionOAuthService(builder.Configuration, secretClient);
builder.Services.AddSingleton<HelperActionOAuthService>(helperOAuth);
builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthentication(helperOAuth.GetAuthenticationSchema())
    .AddJwtBearer(helperOAuth.GetJWtBearerOptions());

builder.Services.AddTransient<RepositoryCursos>();
builder.Services.AddTransient<RepositoryLecciones>();
builder.Services.AddTransient<RepositoryLogIn>();
builder.Services.AddTransient<RepositoryPreguntas>();

builder.Services.AddControllers().AddJsonOptions(options =>
{
    // Seguimos manteniendo esto para evitar bucles de referencia con Entity Framework
    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

// 5. Configurar OpenAPI nativo de .NET para Scalar
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();
app.MapGet("/", context =>
{
    context.Response.Redirect("/scalar");
    return Task.CompletedTask;
});

app.UseHttpsRedirection();

// El orden de la seguridad es vital
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();