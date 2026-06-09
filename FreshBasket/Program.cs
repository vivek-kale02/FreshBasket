using FreshBasket.Data;
using FreshBasket.Middleware;
using FreshBasket.Repositories;
using FreshBasket.Security;
using FreshBasket.Service;

using Microsoft.EntityFrameworkCore;

using System.Text.Json.Serialization;

namespace FreshBasket
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder =
                WebApplication.CreateBuilder(args);

            // Database
            builder.Services.AddDbContext<AppDbContext>(
                options =>
                    options.UseSqlServer(
                        builder.Configuration
                            .GetConnectionString(
                                "DefaultConnection")));

            // Controllers
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters
                        .Add(new JsonStringEnumConverter());
                });

            // Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // JWT Security
            builder.Services.AddJwtSecurity(
                builder.Configuration);

            // CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(
                    "Frontend",
                    policy =>
                    {
                        policy
                            .AllowAnyOrigin()
                            .AllowAnyHeader()
                            .AllowAnyMethod();
                    });
            });

            // =========================
            // Dependency Injection
            // =========================

            // User
            builder.Services.AddScoped<
                IUserRepository,
                UserRepository>();

            builder.Services.AddScoped<
                IUserService,
                UserService>();

            // Category
            builder.Services.AddScoped<
                ICategoryRepository,
                CategoryRepository>();

            builder.Services.AddScoped<
                ICategoryService,
                CategoryService>();

            // Product
            builder.Services.AddScoped<
                IProductRepository,
                ProductRepository>();

            builder.Services.AddScoped<
                IProductService,
                ProductService>();

            // Cart
            builder.Services.AddScoped<
                ICartRepository,
                CartRepository>();

            builder.Services.AddScoped<
                ICartService,
                CartService>();

            // Order
            builder.Services.AddScoped<
                IOrderRepository,
                OrderRepository>();

            builder.Services.AddScoped<
                IOrderService,
                OrderService>();

            // Address
            builder.Services.AddScoped<
                IAddressRepository,
                AddressRepository>();

            builder.Services.AddScoped<
                IAddressService,
                AddressService>();
            builder.Services.AddScoped<
    IPaymentRepository,
    PaymentRepository>();

            builder.Services.AddScoped<
                IPaymentService,
                PaymentService>();
            // Security
            builder.Services.AddScoped<
                JwtHelper>();

            builder.Services.AddHttpContextAccessor();

            builder.Services.AddScoped<
                CurrentUserService>();

            var app = builder.Build();

            // Swagger
            app.UseSwagger();
            app.UseSwaggerUI();

            // Global Exception Middleware
            app.UseMiddleware<
                ExceptionMiddleware>();

            // HTTPS
            app.UseHttpsRedirection();

            // CORS
            app.UseCors("Frontend");

            // Authentication
            app.UseAuthentication();

            // Authorization
            app.UseAuthorization();

            // Controllers
            app.MapControllers();

            app.Run();
        }
    }
}