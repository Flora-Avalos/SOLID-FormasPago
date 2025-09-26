using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID
{
    public class PagoTransferencia : IMetodoPago
    {
        public void Procesar(decimal monto)
        {
            Console.WriteLine($"Procesando {monto} con transferencia bancaria...");
        }
    }

}
