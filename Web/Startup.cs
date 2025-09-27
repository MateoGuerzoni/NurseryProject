using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Dominio.InterfacesRepositorio;
using AccesoDatos.EF;
using CasosUso;

namespace Web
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
            services.AddControllersWithViews();
            services.AddSession();

            //services.AddDbContext<ViveroContext>
            //    (opt => opt.UseSqlServer(Configuration.GetConnectionString("ConexionVivero")));

            services.AddDbContext<ViveroContext>(
            options => options.UseSqlServer(
            Configuration.GetConnectionString("ConexionVivero"),
            providerOptions => providerOptions.EnableRetryOnFailure()));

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
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseSession();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Usuario}/{action=Index}/{id?}");
            });
        }
    }
}
