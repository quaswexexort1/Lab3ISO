using Kursa4API.Models;
using Kursa4API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo { Title = "Simple Test API", Version = "v1" });
        options.AddSecurityDefinition("JWT_OR_COOKIE", new OpenApiSecurityScheme()
        {
            In = ParameterLocation.Header,
            Description = "Please enter a valid token",
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            BearerFormat = "JWT",
            Scheme = JwtBearerDefaults.AuthenticationScheme
        });
        options.AddSecurityRequirement(new OpenApiSecurityRequirement()
        {
            {
                new OpenApiSecurityScheme()
                {
                    Reference = new OpenApiReference()
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id=JwtBearerDefaults.AuthenticationScheme
                    }
                },
                new string[]{}
            }
        });
    });
    string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
builder.Services.AddDbContext<KursovayaaContext>(opt => opt.UseSqlServer(connectionString));
builder.Services.AddScoped<AbonimentService, AbonimentService>();
builder.Services.AddScoped<ChitateliService, ChitateliService>();
builder.Services.AddScoped<EkzemplyariService, EkzemplyariService>();
builder.Services.AddScoped<KatalogKnigService, KatalogKnigService>();
builder.Services.AddScoped<KnigiVNalichiiService, KnigiVNalichiiService>();
builder.Services.AddScoped<VidachaKnigService, VidachaKnigService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        // Указывает, будет ли валидироваться издатель при валидации токена
        ValidateIssuer = true,
        // строка, представляющая издателя
        ValidIssuer=AuthOptions.ISSUER,
        // будет ли валидиолваьбся потребитель токена
        ValidateAudience = true,
        // Установка потребителя токена
        ValidAudience = AuthOptions.AUDIENCE,
        //будет ли валидироваться время существования
        ValidateLifetime = true,
        //установка ключа безопасности
        IssuerSigningKey = AuthOptions.GetSymmetricSecurityKey(),
        // Валидация ключа безопасности
        ValidateIssuerSigningKey = true
    };
});

var app = builder.Build();
app.MapControllers();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.MapPost("/login",async (Person user,KursovayaaContext db) => 
{
    Person? person = await db.Persons!.FirstOrDefaultAsync(p => p.Email == user.Email);
    string Passsword = AuthOptions.GetHash(user.Password);
    if (person is null) return Results.Unauthorized();
    if (person.Password != Passsword) return Results.Unauthorized();
    var claims = new List<Claim> { new Claim(ClaimTypes.Email, user.Email) };
    var jwt = new JwtSecurityToken
    (
        issuer: AuthOptions.ISSUER,
        audience: AuthOptions.AUDIENCE,
        claims: claims,         
        expires: DateTime.UtcNow.Add(TimeSpan.FromMinutes(5)),
        signingCredentials: new SigningCredentials(AuthOptions.
        GetSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256));
    var encodedJWT = new JwtSecurityTokenHandler().WriteToken(jwt);
    var response = new
    {
        access_token = encodedJWT,
        username = person.Email
    };
    return Results.Json(response);
});
app.MapPost("/register", async (Person user, KursovayaaContext db) =>
{
    user.Password = AuthOptions.GetHash(user.Password);
    db.Persons.Add(user);
    await db.SaveChangesAsync();
    Person createdUser = db.Persons.FirstOrDefault(p => p.Email == user.Email)!;
    return Results.Ok(createdUser);
});
var context = app.Services.CreateScope().ServiceProvider.
    GetRequiredService<KursovayaaContext>();
SeedData.SeedDatabase(context);
    app.Run();
app.Run();
public class AuthOptions
{
    public const string ISSUER = "MyAuthServer"; //Издатель токена
    public const string AUDIENCE = "MyAuthClient"; //Потребитель токена
    const string KEY = "mysupersecret_secretsecretkey!123"; // Ключ для шифрации
    public static SymmetricSecurityKey GetSymmetricSecurityKey() =>
        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(KEY));
    public static string GetHash(string plaintext)
    {
        var sha = new SHA1Managed();
        byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(plaintext));
        return Convert.ToBase64String(hash);
    }
}