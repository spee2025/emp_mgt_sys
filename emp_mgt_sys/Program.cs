
using System.Security.Claims;
using System.Text;
using emp_mgt_sys.DTO;
using emp_mgt_sys.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.IdentityModel.Tokens;
using emp_mgt_sys.Data;
using Scalar.AspNetCore;

namespace emp_mgt_sys
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            var jwtSecret = builder.Configuration["Jwt:Secret"] ?? "SuperSecretKeyThatIsAtLeast32CharactersLong!!";
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "EmployeeAPI",
                        ValidAudience = builder.Configuration["Jwt:Audience"] ?? "EmployeeAPI",
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
                    };
                });
            
            builder.Services.AddAuthorization();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddOpenApi();
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddOpenApi(options => { options.AddDocumentTransformer<BearerSecuritySchemeTransformer>(); });
            var app = builder.Build();

            
            if (app.Environment.IsDevelopment())
            {
                
               app.MapOpenApi();
                //app.MapScalarApiReference(options => { options.AddPreferredSecuritySchemes("Bearer");
                    app.MapScalarApiReference(options =>
                    {
                        // Tells Scalar which authentication layout should be preselected
                        options.Authentication = new ScalarAuthenticationOptions
                        {
                            PreferredSecurityScheme = JwtBearerDefaults.AuthenticationScheme
                        };

                    });
                //app.UseSwaggerUI(options =>
                //{
                //    options.SwaggerEndpoint("/openapi/v1.json", "API v1");
                //});

            }
            
            app.UseAuthentication();
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
