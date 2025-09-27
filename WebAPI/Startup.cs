using AccesoDatos.EF;
using CasosUso;
using Dominio.InterfacesRepositorio;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
            services.AddDbContext<ViveroContext>(
           options => options.UseSqlServer(
           Configuration.GetConnectionString("ConexionVivero"),
           providerOptions => providerOptions.EnableRetryOnFailure()));
            services.AddControllers().AddNewtonsoftJson(options =>
            options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);

            services.AddScoped<CasosUsoUsuario, CasosUsoUsuario>();
            services.AddScoped<IRepositorioUsuario, RepositorioUsuario>();

            services.AddScoped<CasosUsoTipo, CasosUsoTipo>();
            services.AddScoped<IRepositorioTipo, RepositorioTipo>();

            services.AddScoped<CasosUsoPlantas, CasosUsoPlantas>();
            services.AddScoped<IRepositorioPlanta, RepositorioPlanta>();

            services.AddScoped<CasosUsoIluminacion, CasosUsoIluminacion>();
            services.AddScoped<IRepositorioIluminacion, RepositorioIluminacion>();

            services.AddScoped<CasosUsoCompra, CasosUsoCompra>();
            services.AddScoped<IRepositorioCompra, RepositorioCompra>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
