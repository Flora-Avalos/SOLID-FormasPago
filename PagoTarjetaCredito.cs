using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID
{
    public class PagoTarjetaCredito : IMetodoPago
    {
        public void Procesar(decimal monto)
        {
            Console.WriteLine($"Procesando {monto} con tarjeta de credito bancaria");
        }

    }
}
