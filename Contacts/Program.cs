using Contacts.Data;
using Contacts.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Register MVC controllers and OpenAPI documentation services
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Register Entity Framework Core DbContext connected to SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure JWT Bearer token authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["JWT:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["JWT:Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!))
        };
    });

// Configure CORS policy allowing requests from the Blazor WebAssembly SPA frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors("AllowFrontend");

// Ensure the default initial administrator account exists in the database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Contacts.Any(c => c.Email == "admin@admin.com"))
    {
        var contact = new Contact();
        var hasher = new PasswordHasher<Contact>();

        contact.FirstName = "Admin";
        contact.LastName = "Admin";
        contact.Email = "admin@admin.com";
        contact.PasswordHashed = hasher.HashPassword(contact, "Admin123!");
        contact.Phone = "000000000";
        contact.BirthDate = new DateOnly(1990, 12, 12);
        contact.CategoryId = 3; // Private category

        db.Contacts.Add(contact);
        db.SaveChanges();
    }
}

// Expose OpenAPI specification and Scalar API UI in Development mode
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

// Enable authentication and authorization middleware
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
