using System;
using System.Collections.Generic;

namespace PracticaLINQ
{
    public static class GeneradorProductos
    {
        private static readonly Random rnd = new Random(123); 

        private static readonly string[] categorias = { "Electrónica", "Ropa", "Alimentos", "Hogar", "Deportes", "Juguetes", "Libros", "Belleza" };
        private static readonly string[] marcas = { "Samsung", "Apple", "Nike", "Adidas", "Sony", "LG", "Nestlé", "Coca-Cola", "HP", "Lenovo", "Xiaomi" };
        private static readonly string[] prefijos = { "Smart", "Ultra", "Pro", "Max", "Lite", "Plus", "Gaming", "Home", "Fresh", "Power", "Super" };

        public static List<Producto> Generar(int cantidad = 60)
        {
            var lista = new List<Producto>();

            for (int i = 1; i <= cantidad; i++)
            {
                string categoria = categorias[rnd.Next(categorias.Length)];
                string marca = marcas[rnd.Next(marcas.Length)];
                string nombre = $"{prefijos[rnd.Next(prefijos.Length)]} {categoria} {marca} {rnd.Next(100, 9999)}";

                var p = new Producto
                {
                    Id = i,
                    Nombre = nombre,
                    Categoria = categoria,
                    Marca = marca,
                    Precio = Math.Round((decimal)(rnd.NextDouble() * 1800 + 5), 2),
                    Stock = rnd.Next(0, 301),
                    FechaIngreso = DateTime.Today.AddDays(-rnd.Next(0, 730)), 
                    Activo = rnd.NextDouble() > 0.08 
                };

                lista.Add(p);
            }

            return lista;
        }
    }
}