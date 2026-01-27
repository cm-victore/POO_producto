using System;

public class Producto
{
    // Atributos privados (encapsulados)
    private string codigo;
    private string descripcion;
    private double precio;

    // Constructor por defecto
    public Producto()
    {
        codigo = string.Empty;
        descripcion = string.Empty;
        precio = 0.0;
    }

    // Constructor con parámetros
    public Producto(string codigo, string descripcion, double precio)
    {
        Codigo = codigo;        // Usa la propiedad para validar
        Descripcion = descripcion;
        Precio = precio;
    }

    // Propiedad para 'codigo' con validación básica
    public string Codigo
    {
        get => codigo;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El código no puede ser nulo ni vacío.");
            codigo = value.Trim();
        }
    }

    // Propiedad para 'descripcion'
    public string Descripcion
    {
        get => descripcion;
        set
        {
            descripcion = value ?? string.Empty;
        }
    }

    // Propiedad para 'precio' con validación (no negativo)
    public double Precio
    {
        get => precio;
        set
        {
            if (value < 0)
                throw new ArgumentException("El precio no puede ser negativo.");
            precio = value;
        }
    }

    // Método para mostrar información del producto (opcional, para pruebas)
    public override string ToString()
    {
        return $"Producto [Código: {Codigo}, Descripción: {Descripcion}, Precio: ${Precio:F2}]";
    }
}