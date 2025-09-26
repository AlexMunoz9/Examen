//Leer datos de N ventas (producto, cantidad, precio unitario)

using System;

public class Entrada
{
    public static int N;

    public static string[] productos;
    public static int[] cantidades;
    public static float[] preciosUnitarios;

    public static void LeerDatos()
    {
        Console.Write("Ingrese el número de ventas: ");
        N = int.Parse(Console.ReadLine());

        productos = new string[N];
        cantidades = new int[N];
        preciosUnitarios = new float[N];

        for (int i = 0; i < N; i++)
        {
            Console.WriteLine($"Venta {i + 1}:");
            Console.Write("Producto: ");
            productos[i] = Console.ReadLine();
            Console.Write("Cantidad: ");
            cantidades[i] = int.Parse(Console.ReadLine());
            Console.Write("Precio Unitario: ");
            preciosUnitarios[i] = float.Parse(Console.ReadLine());
        }
    }
}