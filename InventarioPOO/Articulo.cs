using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventarioPOO
{
    public class Articulo
    {
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public int Cantidad { get; set; }
        public double Precio { get; set; }
        public string Ubicacion { get; set; }

        public string EstadoStock
        {
            get
            {
                if (Cantidad <= 0) return "AGOTADO";
                if (Cantidad < 5) return "BAJO STOCK";
                return "EN STOCK";
            }
        }
    }
}
