using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    interface IRepositorioOperacion
    {
        void Registrar(Operacion operacion);
        List<Operacion> ListarPorArticulo(int codigo);
    }
}
