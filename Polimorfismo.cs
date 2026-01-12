using System;
using System.Collections.Generic;

// Clase base abstracta Figura
public abstract class Figura
{
    // Método abstracto que obliga a las clases derivadas a implementarlo
    public abstract double CalcularArea();
}

// Clase derivada Rectangulo
public class Rectangulo : Figura
{
    public double Base { get; set; }
    public double Altura { get; set; }

    public Rectangulo(double @base, double altura)
    {
        Base = @base;
        Altura = altura;
    }

    // Sobrescritura del método CalcularArea
    public override double CalcularArea()
    {
        return Base * Altura;
    }
}

// Clase derivada Circulo
public class Circulo : Figura
{
    public double Radio { get; set; }

    public Circulo(double radio)
    {
        Radio = radio;
    }

    // Sobrescritura del método CalcularArea
    public override double CalcularArea()
    {
        return Math.PI * Radio * Radio;
    }
}

// Programa principal
class Program
{
    static void Main(string[] args)
    {
        // Crear una lista de objetos de tipo Figura
        List<Figura> figuras = new List<Figura>();

        // Agregar objetos Rectangulo y Circulo a la lista
        figuras.Add(new Rectangulo(5, 3));
        figuras.Add(new Circulo(4));
        figuras.Add(new Rectangulo(2, 7));
        figuras.Add(new Circulo(2.5));

        // Recorrer la lista y llamar al método CalcularArea() para cada objeto
        Console.WriteLine("Áreas de las figuras:");
        Console.WriteLine("====================");
        
        for (int i = 0; i < figuras.Count; i++)
        {
            Console.WriteLine($"Figura {i + 1}: {figuras[i].CalcularArea():F2}");
        }

        // Alternativamente, usando foreach (más elegante)
        Console.WriteLine("\nUsando foreach:");
        Console.WriteLine("===============");
        int contador = 1;
        foreach (Figura figura in figuras)
        {
            Console.WriteLine($"Figura {contador++}: {figura.CalcularArea():F2}");
        }

        Console.ReadKey(); // Para mantener la consola abierta
    }
}