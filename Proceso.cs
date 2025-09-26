//Calcular el total de cada venta (función con paso por valor).
//- Calcular la venta total acumulada y la cantidad de ventas mayores a un valor dado
//(procedimiento con paso por referencia).


using system;
public class Proceso
{
    public static void double CalcularTotalVenta(int cantidad, float precioUnitario)
    {
        double total = cantidad * precioUnitario;
        return total;
    } 
    public static void CalcularTotalVentasAcumuladaYMayoresAValor(double[] totales, double valorDado, out double ventaTotalAcumulada, out int VentasMayor)
    {
        ventaTotalAcumulada = 0;
        VentasMayor = 0;

        for (int i = 0; i < totales.Length; i++)
        {
            double total = totales[i];
            ventaTotalAcumulada += total;
            if (total > valorDado)
            {
                VentasMayor++;
            }
        }
    }
}
  
