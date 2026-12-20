using System.Text;
using System.Text.Json.Serialization;
using Dukkan.Api.OpenApi;
using Dukkan.Application;
using Dukkan.Application.Common;
using Dukkan.Infrastructure;
using Dukkan.Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

namespace Dukkan.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ---- Layers: each one registers its own services ----
            builder.Services.AddApplication();
            builder.Services.AddInfrastructure(
                builder.Configuration.GetConnectionString("DefaultConnection")!);

            // ---- JWT authentication ----
            var jwt = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()!;
            builder.Services.AddSingleton(jwt); // AuthService asks for JwtSettings

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwt.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwt.Audience,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key))
                    };
                });
            builder.Services.AddAuthorization();

            builder.Services.AddControllers()
                // Enums as text in JSON: "Pending" instead of 0
                .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

            // Unexpected errors become a clean JSON 500 instead of a stack trace
            builder.Services.AddProblemDetails();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi(options => options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());

            var app = builder.Build();

            // ---- Create the roles, and make admin@dukkan.om an Admin ----
            await SeedRolesAsync(app);

            // Configure the HTTP request pipeline.
            app.UseExceptionHandler();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();               // /openapi/v1.json
                app.MapScalarApiReference();    // /scalar/v1  (test page)
            }

            app.UseHttpsRedirection();

            app.UseAuthentication(); // who are you?
            app.UseAuthorization();  // are you allowed?

            app.MapControllers();

            app.Run();
        }

        private static async Task SeedRolesAsync(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

            foreach (var role in new[] { Roles.Admin, Roles.Customer })
            {
                if (!await roles.RoleExistsAsync(role))
                    await roles.CreateAsync(new IdentityRole(role));
            }

            // Register this email normally first. The next start gives it the Admin role.
            var adminEmail = app.Configuration["AdminEmail"] ?? "admin@dukkan.om";
            var admin = await users.FindByEmailAsync(adminEmail);
            if (admin is not null && !await users.IsInRoleAsync(admin, Roles.Admin))
                await users.AddToRoleAsync(admin, Roles.Admin);
        }
    }
}
