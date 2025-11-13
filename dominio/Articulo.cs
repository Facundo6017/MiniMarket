using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Articulo
    {
        public int Codigo { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public bool Activo { get; set; }

        public Articulo(int codigo, string nombre, decimal precio, int stock)
        {
            if (codigo <= 0)
                throw new ArgumentException("El código debe ser mayor a cero");
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre no puede estar vacío");
            if (precio <= 0)
                throw new ArgumentException("El precio debe ser mayor a cero");
            if (stock < 0)
                throw new ArgumentException("El stock no puede ser negativo");

            this.Codigo = codigo;
            this.Nombre = nombre;
            this.Precio = precio;
            this.Stock = stock;
            this.Activo = true;
        }

        public void Activar() //cambia el estado del articulo a activo o devuelve una exepcion
        {
            if (this.Activo)
                throw new InvalidOperationException("El artículo ya está activo");
            this.Activo = true;
        }

        public void Desactivar() //cambia el estado del articulo a desactivo o devuelve una exepcion
        {
            if (!this.Activo)
                throw new InvalidOperationException("El artículo ya está desactivado");
            this.Activo = false;
        }

        public void AumentarStock(int cantidad) //aumenta el stock o devuelve una exepcion
        {
            if (cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a cero", nameof(cantidad));

            this.Stock += cantidad;
        }

        public void ReducirStock(int cantidad) //disminuye el stock o devuelve una exepcion
        {
            if (cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a cero", nameof(cantidad));
            if (this.Stock < cantidad)
                throw new InvalidOperationException("Stock insuficiente");

            this.Stock -= cantidad;
        }
    }
}
