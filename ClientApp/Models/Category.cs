using System;

namespace ClientApp.Models
{
    /// <summary>
    /// Representa una categoría de producto simple con Id y Name.
    /// Se corresponde con el objeto anidado que devuelve la API.
    /// </summary>
    public class Category
    {
        /// <summary>Identificador de la categoría.</summary>
        public int Id { get; set; }

        /// <summary>Nombre legible de la categoría.</summary>
        public string? Name { get; set; }
    }
}
