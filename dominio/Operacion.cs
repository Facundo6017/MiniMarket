using dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Operacion 
    {
        public int Id { get; set; }
        public string CodigoOperacion { get; set; }
        public DateTime Fecha { get; set; }
        public TipoOperacion Tipo { get; set; }
        public List<DetalleOperacion> Detalles { get; set; }
        public decimal Total { get; set; }




        void GeneraCodigo(string tipo, int numero) //genera el codigo de compra o venta el cual deberia estar validado
        {
            string numeroFormateado = numero.ToString("D4"); // → 0001, 0023, 0456, etc.

            if (tipo == "Compra")
            {
                CodigoOperacion = $"COMP-{numeroFormateado}";
            }
            else
            {
                CodigoOperacion = $"VENT-{numeroFormateado}";
            }
        }

    }
}
