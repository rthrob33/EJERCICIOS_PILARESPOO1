using System;
using System.Collections.Generic;


public abstract class Pago
{
    public abstract void ProcesarPago();
}


public class PagoConTarjeta : Pago
{
    public override void ProcesarPago()
    {
        Console.WriteLine("Procesando pago con tarjeta...");
    }
}


public class PagoConEfectivo : Pago
{
    public override void ProcesarPago()
    {
        Console.WriteLine("Recibiendo efectivo...");
    }
}


public class PagoConTransferencia : Pago
{
    public override void ProcesarPago()
    {
        Console.WriteLine("Iniciando transferencia bancaria...");
    }
}
public class CajaRegistradora
{
    public void ProcesarPagos(List<Pago> pagos)
    {
        foreach (var pago in pagos)
        {
            pago.ProcesarPago();
        }
    }
}
