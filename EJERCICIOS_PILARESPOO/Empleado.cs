using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;


namespace EJERCICIOS_PILARESPOO
{
    public class Empleado
    {
        public void Ejecutar()
        {
            Console.WriteLine("---- Empleado ----");
            Empleado empleado = new Empleado("Rober", 3000);
            empleado.MostrarDatos();
        }
        private string Nombre { get; set; }
        private int Salario { get; set; }

        public Empleado(string nombre, int salario)
        {
            if (string.IsNullOrEmpty(nombre))
            {
                Console.WriteLine("El nombre no puede ser nulo o vacío.");
            }
            else
            {
                Nombre = nombre;
            }

            if (salario < 0)
            {
                Console.WriteLine("El salario no puede ser negativo.");
            }
            else
            {
                Salario = salario;
            }
        }

        public void MostrarDatos()
        {
            Console.WriteLine($"Nombre: {Nombre}, Salario: {Salario}");
        }
        public class Gerente : Empleado
        {
            public Gerente(string nombre, int salario) : base(nombre, salario)
            {
            }
            public void TomarDecision()
            {
                Console.WriteLine("El gerente ha tomado una decisión importante.");
            }
            public class Desarrollador : Empleado
            {
                public Desarrollador(string nombre, int salario) : base(nombre, salario)
                {
                }
                public void Programar()
                {
                    Console.WriteLine("El Programmador ha programado el codigo.");
                }

            }
        }
    }
    

}



