// See https://aka.ms/new-console-template for more information
using SOLID;

Console.WriteLine("Hello, World!");
//TODO: crear 5 clientes con sus respectivos facturas e invocar a sus metodos


// Open/close
var procesador = new ProcesadorPagos();

procesador.Procesar( new PagoTarjetaCredito(), 1000m);
procesador.Procesar(new PagoTransferencia(), 2000m);
procesador.Procesar(new PagoPaypal(), 3000m);
procesador.Procesar(new TarjetaDebito(), 4000m);
procesador.Procesar(new Efectivo(), 5500m);