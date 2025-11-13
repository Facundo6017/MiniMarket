using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public interface IRepositorioArticulo
    {
        void Crear(Articulo articulo);
        void Modificar(Articulo articulo);
        Articulo ObtenerPorCodigo(int codigo);
        List<Articulo> ObtenerPorNombre(string nombre);
        List<Articulo> ListarTodos();
    }
}
