using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID
{
    public interface IMetodoPago
    {
        void Procesar(decimal monto);
    }

    public class ProcesadorPagos
    {
        public void Procesar(IMetodoPago metodoPago, decimal monto)
        {
            metodoPago.Procesar(monto);
        }
    }
}
