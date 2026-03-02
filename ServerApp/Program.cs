// Minimal API Back-End:

// Construye la aplicación y servicios mínimos. Esta es una API muy simple
// pensada para propósitos de desarrollo/ejemplo.
var builder = WebApplication.CreateBuilder(args);

// Habilitar CORS para el cliente Blazor en desarrollo
// La política `AllowBlazorDev` permite peticiones desde cualquier origen,
// cabecera y método. En producción debes restringir esto adecuadamente.
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        name: "AllowBlazorDev",
        policy =>
        {
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        }
    );
});

var app = builder.Build();

// Aplicar la política CORS antes de mapear endpoints
app.UseCors("AllowBlazorDev");

// Endpoint minimal que devuelve un arreglo anónimo de productos.
// Observaciones:
// - Devuelve objetos con la forma { Id, Name, Price, Stock, Category }.
// - `Category` también es un objeto anidado con { Id, Name }.
// - En escenarios reales conviene devolver DTOs/POCOs tipados y serializables.
app.MapGet(
        "/api/productlist",
        () =>
        {
            return new[]
            {
                new
                {
                    Id = 1,
                    Name = "Laptop",
                    Price = 1200.50,
                    Stock = 25,
                    Category = new { Id = 101, Name = "Electronics" },
                },
                new
                {
                    Id = 2,
                    Name = "Headphones",
                    Price = 50.00,
                    Stock = 100,
                    Category = new { Id = 102, Name = "Accessories" },
                },
                new
                {
                    Id = 3,
                    Name = "Mouse",
                    Price = 25.00,
                    Stock = 200,
                    Category = new { Id = 102, Name = "Accessories" },
                },
            };
        }
    )
    .RequireCors("AllowBlazorDev");

// Ejecutar la app (escucha en el puerto configurado por defecto)
app.Run();
