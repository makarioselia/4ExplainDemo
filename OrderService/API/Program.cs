using Microsoft.EntityFrameworkCore;
using OrderAPI.GRPC;
using OrderApplication.Interfaces;
using OrderDomain.Commands;
using OrderInfrastructure.DTOS;
using OrderInfrastructure.Repositories;

namespace API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddAuthentication("Bearer").AddJwtBearer("Bearer", options =>
            {
                options.Authority = "https://localhost:7272";
                options.RequireHttpsMetadata = false;
                options.Audience = "OrderAPI";
            });

            // ✅ Add DbContext
            builder.Services.AddDbContext<OrderDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("SqlConnection")));

            // ✅ Dependency Injection for Repositories and UnitOfWork
            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            // ✅ Add MediatR
            builder.Services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(CreateOrderHandler).Assembly));

            // ✅ Add AutoMapper
            builder.Services.AddAutoMapper(typeof(OrderMappingProfile).Assembly);

            // ✅ Add gRPC Client 
            var productUrl = builder.Configuration["GrpcSettings:ProductServiceUrl"];

            builder.Services.AddSingleton(new ProductGrpcClient(productUrl));

            var app = builder.Build();

            // Configure middleware
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
