using System;

namespace PracticaLINQ
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }     
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string Marca { get; set; }         
        public bool Activo { get; set; } = true;  

        public override string ToString()
        {
            return $"{Id,-4} {Nombre,-25} {Categoria,-15} ${Precio,8:F2}  Stock: {Stock,4}  {FechaIngreso:yyyy-MM-dd}";
        }
    }
}