using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();

            // Configuração do banco de dados e população inicial dos países
            builder.Services.AddDbContext<AgenciaTurismoContext>(options =>
                options.UseSqlite(
                    builder.Configuration.GetConnectionString("DefaultConnection"))
                .UseSeeding((context, _) =>
                {
                    var paises = new[]
                    {
                         "Brasil",
                         "Argentina",
                         "Portugal",
                         "Japão",
                         "França"
                    };

                    foreach (var nome in paises)
                    {
                        if (!context.Set<PaisDestino>().Any(p => p.Nome == nome))
                        {
                            context.Set<PaisDestino>().Add(
                                new PaisDestino { Nome = nome });
                        }
                    }

                    context.SaveChanges();
                }));

            builder.Services.AddSingleton<LogService>();
            builder.Services.AddScoped<TurismoService>();

            // Configuração da autenticação

            builder.Services.AddAuthentication(
                CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Login";
                    options.AccessDeniedPath = "/Login";

                    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
                    options.SlidingExpiration = true;

                    options.Cookie.HttpOnly = true;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                });

            builder.Services.AddAuthorization();

            var app = builder.Build();

            // Ex. 4 - Teste do evento CapacityReached

            if (app.Environment.IsDevelopment())
            {
                Reserva reserva = new Reserva();

                int capacidadeMaxima = 3;
                int reservasAtuais = 0;

                reserva.CapacityReached += mensagem =>
                {
                    Console.WriteLine($"ALERTA: {mensagem}");
                };

                for (int i = 1; i <= 4; i++)
                {
                    Console.WriteLine($"Tentativa de reserva {i}");

                    if (reserva.VerificarCapacidade(
                        reservasAtuais, capacidadeMaxima))
                    {
                        reservasAtuais++;

                        Console.WriteLine(
                            $"Reserva realizada! {reservasAtuais}/{capacidadeMaxima}");
                    }
                }
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.Use(async (context, next) =>
            {
                if (context.Request.Path.StartsWithSegments("/files"))
                {
                    context.Response.StatusCode = 404;
                    return;
                }

                await next();
            });

            app.UseRouting();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}
