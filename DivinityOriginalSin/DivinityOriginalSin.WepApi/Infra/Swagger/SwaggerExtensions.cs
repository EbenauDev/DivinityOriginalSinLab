using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using System.Reflection;

namespace DivinityOriginalSin.WepApi.Infra.Swagger;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(gen =>
        {
       
            gen.EnableAnnotations();

            gen.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "API Divinity Original Sin",
                Version = "v1",
                Contact = new OpenApiContact
                {
                    Name = "EbenauDev",
                    Url = new Uri("https://exemplo.com")
                }
            });

            // Autenticação Bearer (JWT) global na UI
            gen.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization Header - utilizado com Bearer Authentication.\r\n\r\n" +
                              "Digite 'Bearer' [espaço] e então seu token no campo abaixo.",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer",
                BearerFormat = "JWT"
            });

            gen.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });

        });

        return services;
    }

    public static WebApplication UseSwaggerUi(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "API Divinity Original Sin");
            options.RoutePrefix = "documentacao";
        });

        return app;
    }
}
