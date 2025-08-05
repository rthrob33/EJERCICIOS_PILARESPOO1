using System;


namespace EJERCICIOS_PILARESPOO
{
    public class CuentaBancaria
    {
        public void Ejecutar()
        {
            Console.WriteLine("\n---- Cuenta Bancaria ----");
            CuentaBancaria cuenta = new CuentaBancaria(1000, 500);
            cuenta.MostrarSaldo();
            cuenta.Retirar(300);
            cuenta.Retirar(600);
            cuenta.MostrarSaldo();
        }
        private double saldo;
        private double limiteDiario;

        public CuentaBancaria(double saldoInicial, double limiteDiario)
        {
            if (saldoInicial < 0)
            {
                Console.WriteLine("El saldo inicial no puede ser negativo.");
                this.saldo = 0;
            }
            else
            {
                this.saldo = saldoInicial;
            }

            this.limiteDiario = limiteDiario;
        }

        public void Retirar(double cantidad)
        {
            if (cantidad > limiteDiario)
            {
                Console.WriteLine($"No puedes retirar más de {limiteDiario:C} por día.");
            }
            else if (cantidad > saldo)
            {
                Console.WriteLine("Fondos insuficientes.");
            }
            else
            {
                saldo -= cantidad;
                Console.WriteLine($"Has retirado {cantidad:C}. Nuevo saldo: {saldo:C}");
            }
        }

        public void MostrarSaldo()
        {
            Console.WriteLine($"Saldo actual: {saldo:C}");
        }
        public void Depositar() { 
            Console.WriteLine("------------SELECCIONE EL TIPO DE CUENTA---------------");
               Console.WriteLine("1. Cuenta de Ahorros");
                Console.WriteLine("2. Cuenta Corriente");
            Console.Write("Ingrese su opción: ");

        }            public void calcularinteres()
            {
                Console.WriteLine("Ingrese el monto a depositar:");
                double monto = Convert.ToDouble(Console.ReadLine());
                if (monto <= 0)
                {
                    Console.WriteLine("El monto debe ser mayor que cero.");
                    return;
                }
                saldo += monto;
                Console.WriteLine($"Has depositado {monto:C}. Nuevo saldo: {saldo:C}");


        }
    }
}
