using GateWay.Aggregators;
using Microsoft.IdentityModel.Tokens;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using OrderAPI.Proto;
using ProductAPI.Proto;

namespace GateWay
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Load Ocelot config
            builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

            // JWT Authentication
            builder.Services.AddAuthentication("Bearer")
                .AddJwtBearer("Bearer", options =>
                {
                    options.Authority = "https://localhost:5001"; // IdentityServer
                    options.RequireHttpsMetadata = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateAudience = false
                    };
                });

            builder.Services.AddControllers();

            // Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Ocelot API Gateway
            builder.Services.AddOcelot();

            // gRPC Clients
            builder.Services.AddGrpcClient<OrderGrpcService.OrderGrpcServiceClient>(o =>
            {
                o.Address = new Uri(builder.Configuration["GrpcSettings:OrderServiceUrl"]);
            });

            builder.Services.AddGrpcClient<ProductGrpcService.ProductGrpcServiceClient>(o =>
            {
                o.Address = new Uri(builder.Configuration["GrpcSettings:ProductServiceUrl"]);
            });

            // Aggregator
            builder.Services.AddScoped<IOrderAggregator, OrderAggregator>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            // Ocelot middleware
            await app.UseOcelot();

            app.Run();
        }
    }
}
