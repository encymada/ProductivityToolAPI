//using ProductivityToolAppService;
//using ProductivityToolDataServices;

//var builder = WebApplication.CreateBuilder(args);


//builder.Services.AddScoped<ProdToolDataServices>();
//builder.Services.AddScoped<ProdToolAppService>();
//// Add services to the container.

//builder.Services.AddControllers();
//// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

//app.UseHttpsRedirection();

//app.UseAuthorization();

//app.MapControllers();

//app.Run();

using ProductivityToolDataServices;
using ProductivityToolAppService;

namespace ProductivityToolAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services
            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            builder.Services.AddSingleton<ProdToolDataServices>();
            builder.Services.AddSingleton<ProdToolAppService>(provider =>
            {
                var dataService = provider.GetRequiredService<ProdToolDataServices>();
                return new ProdToolAppService(dataService);
            });
            var app = builder.Build();

            // OpenAPI/Swagger endpoint
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
