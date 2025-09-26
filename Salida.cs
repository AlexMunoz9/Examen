using System;
public class salida
{
    public static void MostrarResultados(double[] totales, double ventaTotalAcumulada, int ventasMayor)
    {
        Console.WriteLine("\nTotales de cada venta:");
        for (int i = 0; i < totales.Length; i++)
        {
            Console.WriteLine($"Venta {i + 1}: {totales[i]:C}");
        }

        Console.WriteLine($"\nVenta Total Acumulada: {ventaTotalAcumulada:C}");
        Console.WriteLine($"Cantidad de Ventas Mayores al Valor Dado: {ventasMayor}");
    }
}