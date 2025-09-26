
using System;

public class Proceso
{
    // Función: calcular el total de una venta (paso por valor)
    public static double CalcularTotalVenta(int cantidad, double precioUnitario)
    {
        double total = cantidad * precioUnitario; // variable local
        return total;
    }

    // Procedimiento: calcular acumulado y ventas mayores a un límite (paso por referencia)
    public static void CalcularTotales(double[] totales, double limite, ref double ventaTotal, ref int mayores)
    {
        ventaTotal = 0;
        mayores = 0;

        for (int i = 0; i < Entrada.N; i++)
        {
            ventaTotal += totales[i];
            if (totales[i] > limite)
            {
                mayores++;
            }
        }
    }
}
