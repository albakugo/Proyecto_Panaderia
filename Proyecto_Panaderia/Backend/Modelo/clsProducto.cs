using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Panaderia.Backend.Modelo
{
    public class clsProducto
    {
        public int Id { get; set; }                
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }     
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public bool Descontinuado { get; set; }
        public string Imagen { get; set; }
    }
}