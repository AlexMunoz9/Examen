using System;

class MainClass
{
    public static void Main(string[] args)
    {
        
        Entrada.LeerDatos();

        
        double[] totales = new double[Entrada.N];
        for (int i = 0; i < Entrada.N; i++)
        {
            totales[i] = Proceso.CalcularTotalVenta(Entrada.cantidades[i], Entrada.precios[i]);
        }

        // 3. Pedir valor límite
        Console.Write("\nIngrese el valor límite para contar ventas mayores: ");
        double limite = double.Parse(Console.ReadLine());

        // 4. Calcular venta total y número de mayores
        double ventaTotal = 0;
        int mayores = 0;
        Proceso.CalcularTotales(totales, limite, ref ventaTotal, ref mayores);

        // 5. Mostrar salida
        Salida.MostrarResultados(totales, ventaTotal, mayores, limite);
    }
}
