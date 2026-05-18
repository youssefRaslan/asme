using Microsoft.EntityFrameworkCore;

namespace asme
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();

            // Database
            builder.Services.AddDbContext<asme.Infrastructure.Data.ApplicationDbContext>(options =>
               options.UseSqlServer(builder.Configuration.GetConnectionString("cs")));
            //  ?? "Server=localhost;Database=AsmeEventDb;User Id=sa;Password=YourPassword;TrustServerCertificate=True"));

            // Dependency Injection
            builder.Services.AddScoped<asme.Domain.Interfaces.IAdminRepository, asme.Infrastructure.Repositories.AdminRepository>();
            builder.Services.AddScoped<asme.Domain.Interfaces.IEventRepository, asme.Infrastructure.Repositories.EventRepository>();
            builder.Services.AddScoped<asme.Application.Interfaces.IAuthService, asme.Infrastructure.Services.AuthService>();
            builder.Services.AddScoped<asme.Application.Interfaces.IEventService, asme.Infrastructure.Services.EventService>();
            builder.Services.AddScoped<asme.Application.Interfaces.IPhotoService, asme.Infrastructure.Services.PhotoService>();

            // Cloudinary Settings
            builder.Services.Configure<asme.Infrastructure.Helpers.CloudinarySettings>(builder.Configuration.GetSection("CloudinarySettings"));

            // JWT Authentication
            var jwtKey = builder.Configuration["Jwt:Key"] ?? "super_secret_key_needs_to_be_long_123!";
            builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.ASCII.GetBytes(jwtKey)),
                        ValidateIssuer = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "asme_issuer",
                        ValidateAudience = true,
                        ValidAudience = builder.Configuration["Jwt:Audience"] ?? "asme_audience",
                        ValidateLifetime = true,
                        ClockSkew = System.TimeSpan.Zero
                    };
                });
            builder.Services.AddSwaggerGen(c =>
            {
                c.SupportNonNullableReferenceTypes();


            });

            var app = builder.Build();

            // Seed an initial Admin for testing
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<asme.Infrastructure.Data.ApplicationDbContext>();
                
                // Drop and recreate the database to ensure all tables exist
                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();

                if (!context.Admins.Any())
                {
                    context.Admins.Add(new asme.Domain.Entities.Admin 
                    { 
                        Name = "Super Admin", 
                        Email = "admin@asme.com", 
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                        IsSuperAdmin = true
                    });
                    context.SaveChanges();
                }
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(); 
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
