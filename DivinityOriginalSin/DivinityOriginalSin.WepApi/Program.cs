using Microsoft.EntityFrameworkCore;
using DivinityOriginalSin.WepApi.Infra.Swagger;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using DivinityOriginalSin.WepApi.DependencyInjection.DependencyInjection;


namespace DivinityOriginalSin.WepApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

            builder.Host.ConfigureContainer<ContainerBuilder>(container =>
            {
               container.RegisterModule<AutofacModule>();
            });

            builder.Services.AddDbContext<Infra.DivinityDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("ConfiguracaoCors", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            builder.Services.AddControllers();
            builder.Services.AddSwagger();


            builder.WebHost.ConfigureKestrel(options =>
            {
                options.ListenAnyIP(builder.Configuration.GetValue<int>("Porta"));
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwaggerUi();
            }

            app.UseAuthorization();


            app.UseCors("ConfiguracaoCors");
            app.MapControllers();

            app.Run();
        }
    }
}
