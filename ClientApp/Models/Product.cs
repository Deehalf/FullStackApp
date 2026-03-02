using System;

namespace ClientApp.Models
{
    /// <summary>
    /// Representa un producto tal como se recibe desde la API.
    /// Incluye información básica y la categoría anidada.
    /// </summary>
    public class Product
    {
        /// <summary>Identificador único del producto.</summary>
        public int Id { get; set; }

        /// <summary>Nombre descriptivo del producto.</summary>
        public string? Name { get; set; }

        /// <summary>Precio unitario del producto.</summary>
        public double Price { get; set; }

        /// <summary>Cantidad disponible en stock.</summary>
        public int Stock { get; set; }

        /// <summary>Categoría a la que pertenece el producto (puede ser null).</summary>
        public Category? Category { get; set; }
    }
}
