using System;
using System.Collections.Generic;
using System.Linq;

namespace PracticaLINQ
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Cargar datos
            List<Producto> productos = GeneradorProductos.Generar(60);

            Console.WriteLine($"Total productos generados: {productos.Count}\n");

     
            Console.WriteLine("1. Primeros 10 productos:");
            productos.Take(10).ToList().ForEach(p => Console.WriteLine(p));
            Console.WriteLine();

    
            Console.WriteLine("2. Productos con stock < 10:");
            var bajosStock = productos
                .Where(p => p.Stock < 10 && p.Activo)
                .OrderBy(p => p.Stock)
                .ThenBy(p => p.Nombre);

            foreach (var p in bajosStock.Take(8)) Console.WriteLine(p);
            Console.WriteLine($"... y {bajosStock.Count() - 8} más\n");

        
            Console.WriteLine("3. 5 productos más caros:");
            var topCaros = productos
                .Where(p => p.Activo)
                .OrderByDescending(p => p.Precio)
                .Take(5);

            topCaros.ToList().ForEach(p => Console.WriteLine(p));
            Console.WriteLine();

       
            Console.WriteLine("4. Precio promedio por categoría:");
            var promedioPorCat = productos
                .GroupBy(p => p.Categoria)
                .Select(g => new
                {
                    Categoria = g.Key,
                    Promedio = g.Average(p => p.Precio),
                    Cantidad = g.Count(),
                    MaxPrecio = g.Max(p => p.Precio)
                })
                .OrderByDescending(x => x.Promedio);

            foreach (var item in promedioPorCat)
            {
                Console.WriteLine($"{item.Categoria,-15} ${item.Promedio,8:F2}  ({item.Cantidad} productos)  Máx: ${item.MaxPrecio:F2}");
            }
            Console.WriteLine();

         
            var fechaCorte = DateTime.Today.AddDays(-90);
            var recientes = productos
                .Where(p => p.FechaIngreso >= fechaCorte)
                .OrderByDescending(p => p.FechaIngreso)
                .Select(p => new { p.Nombre, p.Categoria, p.Precio, p.FechaIngreso });

            Console.WriteLine($"5. Productos ingresados desde {fechaCorte:yyyy-MM-dd} ({recientes.Count()}):");
            foreach (var p in recientes.Take(6))
            {
                Console.WriteLine($"{p.FechaIngreso:yyyy-MM-dd}  {p.Nombre,-40} ${p.Precio:F2}");
            }
            Console.WriteLine();

           
            Console.WriteLine("6. Valor de inventario por categoría:");
            var valorInventario = productos
                .GroupBy(p => p.Categoria)
                .Select(g => new
                {
                    Categoria = g.Key,
                    TotalStock = g.Sum(p => p.Stock),
                    ValorTotal = g.Sum(p => p.Precio * p.Stock)
                })
                .OrderByDescending(x => x.ValorTotal);

            foreach (var item in valorInventario)
            {
                Console.WriteLine($"{item.Categoria,-15} Stock: {item.TotalStock,5}  Valor: ${item.ValorTotal,12:N2}");
            }

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}