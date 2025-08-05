using System;
using System.Collections.Generic;


public abstract class ComandoVoz
{
    public abstract void Ejecutar();
}


public class EncenderLuces : ComandoVoz
{
    public override void Ejecutar()
    {
        Console.WriteLine("Las luces han sido encendidas.");
    }
}


public class ReproducirMusica : ComandoVoz
{
    public override void Ejecutar()
    {
        Console.WriteLine("Reproduciendo música...");
    }
}


public class MostrarClima : ComandoVoz
{
    public override void Ejecutar()
    {
        Console.WriteLine("El clima actual es soleado con 25°C.");
    }
}
public class AsistenteVoz
{
    public void EjecutarComandos(List<ComandoVoz> comandos)
    {
        foreach (var comando in comandos)
        {
            comando.Ejecutar();
        }
    }
}
