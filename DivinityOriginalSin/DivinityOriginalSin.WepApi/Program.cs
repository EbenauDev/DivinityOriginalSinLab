using Microsoft.EntityFrameworkCore;
using DivinityOriginalSin.WepApi.Infra.Repositories;
using DivinityOriginalSin.WepApi.Dominio.Services;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using DivinityOriginalSin.WepApi.Infra;
using DivinityOriginalSin.WepApi.Infra.Swagger;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using System.ComponentModel;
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

            // // Injeção de dependência dos repositórios (Scoped: uma instância por request)
            // builder.Services.AddScoped<IEscolaRepository, EscolaRepository>();
            // builder.Services.AddScoped<ILivroHabilidadeRepository, LivroHabilidadeRepository>();
            // builder.Services.AddScoped<IPergaminhoHabilidadeRepository, PergaminhoHabilidadeRepository>();
            // builder.Services.AddScoped<IPocaoRepository, PocaoRepository>();
            // builder.Services.AddScoped<IPersonagemRepository, PersonagemRepository>();
            // builder.Services.AddScoped<IImagemRepository, ImagemRepository>();

            // // Injeção de dependência dos serviços (Scoped: uma instância por request)
            // builder.Services.AddScoped<IEscolaService, EscolaService>();
            // builder.Services.AddScoped<ILivroHabilidadeService, LivroHabilidadeService>();
            // builder.Services.AddScoped<IPergaminhoHabilidadeService, PergaminhoHabilidadeService>();
            // builder.Services.AddScoped<IPocaoService, PocaoService>();
            // builder.Services.AddScoped<IPersonagemService, PersonagemService>();
            // builder.Services.AddScoped<IImagemService, ImagemService>();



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
