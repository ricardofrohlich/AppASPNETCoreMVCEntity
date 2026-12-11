using AppASPNETCoreMVCEntity.Data;
using AppASPNETCoreMVCEntity.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AppASPNETCoreMVCEntity
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<Contexto>(options =>
                options.UseSqlite(builder.Configuration.GetConnectionString("Contexto")));
            //vamos precisar adicionar o Identity e referenciando onde está a configuração do banco -> contexto
            builder.Services.AddDefaultIdentity<IdentityUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false; //sem email de confirmaçao
                options.Password.RequireNonAlphanumeric = false;
            })
                .AddRoles<IdentityRole>() //estou adicionando e ligando os papéis aos usuários
                .AddEntityFrameworkStores<Contexto>();
            builder.Services.AddScoped<ICategoriaService, CategoriaService>();
            builder.Services.AddScoped<IProdutoService, ProdutoService>();
            var app = builder.Build();
            await SeedIdentity.CriarAsync(app.Services); // criar uma classe SeedIdentity -> estárica que vai ter os apeis que eu preciso

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication(); //quem é
            app.UseAuthorization(); // quem pode

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            app.MapRazorPages(); // estou adicionando o mapeamento do razorpages pois meu projeto é MVC

            app.Run();
        }
    }
}
