using Microsoft.EntityFrameworkCore;
using DivinityOriginalSin.WepApi.Infra.Repositorios;
using DivinityOriginalSin.WepApi.Dominio.Servicos;
using DivinityOriginalSin.WepApi.Dominio.Entidades;
using DivinityOriginalSin.WepApi.Infra;
using DivinityOriginalSin.WepApi.Infra.Swagger;

namespace DivinityOriginalSin.WepApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);



            builder.Services.AddDbContext<Infra.DivinityDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            // Injeção de dependência dos repositórios (Scoped: uma instância por request)
            builder.Services.AddScoped<IEscolaRepositorio, EscolaRepositorio>();
            builder.Services.AddScoped<ILivroHabilidadeRepositorio, LivroHabilidadeRepositorio>();
            builder.Services.AddScoped<IPergaminhoHabilidadeRepositorio, PergaminhoHabilidadeRepositorio>();
            builder.Services.AddScoped<IPocaoRepositorio, PocaoRepositorio>();

            // Injeção de dependência dos serviços (Scoped: uma instância por request)
            builder.Services.AddScoped<IEscolaServico, EscolaServico>();
            builder.Services.AddScoped<ILivroHabilidadeServico, LivroHabilidadeServico>();
            builder.Services.AddScoped<IPergaminhoHabilidadeServico, PergaminhoHabilidadeServico>();
            builder.Services.AddScoped<IPocaoServico, PocaoServico>();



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
