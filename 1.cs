using System;

public class Producto
{
    // Atributos privados
    private string codigo;
    private string descripcion;
    private double precio;

    // Constructor (opcional)
    public Producto()
    {
    }

    // Constructor sobrecargado (opcional, pero útil)
    public Producto(string codigo, string descripcion, double precio)
    {
        this.codigo = codigo;
        this.descripcion = descripcion;
        this.precio = precio;
    }

    // Métodos públicos Get y Set (propiedades en C#)
    public string Codigo
    {
        get { return codigo; }
        set { codigo = value; }
    }

    public string Descripcion
    {
        get { return descripcion; }
        set { descripcion = value; }
    }

    public double Precio
    {
        get { return precio; }
        set { precio = value; }
    }
}