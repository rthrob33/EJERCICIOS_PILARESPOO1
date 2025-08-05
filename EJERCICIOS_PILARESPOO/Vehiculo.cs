using System;

namespace EJERCICIOS_PILARESPOO
{
    public class Vehiculo
    {
        public void Ejecutar()
        {
            Console.WriteLine("---- Vehículo ----");
            Vehiculo carro = new Vehiculo("encendido", "apagado");
            string estado = this.encendido;
            bool estaEncendido = verificarEncendido(estado);
            Console.WriteLine($"El carro está encendido: {estaEncendido}");
        }
        public string encendido;
        public string apagado;

        public Vehiculo(string encendido, string apagado)
        {
            this.encendido = encendido;
            this.apagado = apagado;
        }
        public bool verificarEncendido(string estado)
        {
            if (estado == "encendido")
            {
                return true;
            }
            else if (estado == "apagado")
            {
                return false;
            }
            else
            {
                Console.WriteLine("Estado no válido. Debe ser 'encendido' o 'apagado'.");
                return false;
            }

            
        }
        
    }
    public class Auto : Vehiculo
    {
        public Auto(string encendido, string apagado) : base(encendido, apagado)
        {
        }
        public void Avanzar()
        {
            Console.WriteLine("El auto está acelerando.");
        }
        public void EncenderRadio()
        {
                       Console.WriteLine("El radio del auto está encendido.");
        }
    }
    public class Motocicleta : Vehiculo
    {
        public Motocicleta(string encendido, string apagado) : base(encendido, apagado)
        {
        }
        public void Avanzar()
        {
            Console.WriteLine("La motocicleta está Avanzando.");
        }
        public void HacerCaballito() {
            Console.WriteLine("La motocicleta está haciendo un caballito.");

        }
    }
}
