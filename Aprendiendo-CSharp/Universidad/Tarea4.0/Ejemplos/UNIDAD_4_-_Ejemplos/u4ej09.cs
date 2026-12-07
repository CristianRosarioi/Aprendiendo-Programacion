// Práctica u4ej09: sigue los argumentos, los valores iniciales y el resultado del código.
using System;
using System.Linq;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int CANT_VENDEDORES = 3;
        const int CANT_TRIMESTRES = 4;
        int row = 0;
        int col = 0;
        double total_general = 0;
        double[][] ventas = Enumerable.Range(0, CANT_VENDEDORES).Select(_ => new double[CANT_TRIMESTRES]).ToArray();
        double[] ventas_por_vendedor = new double[CANT_VENDEDORES];
        double[] ventas_por_trimestre = new double[CANT_TRIMESTRES];
        string[] trimestres = { "Ene-Mar", "Abr-Jun", "Jul-Sep", "Oct-Dic" };
        string[] vendedores = { "Silvia", "Yeimy", "Maria" };

        ventas_por_vendedor[0] = 0;
        ventas_por_vendedor[1] = 0;
        ventas_por_vendedor[2] = 0;
        ventas_por_trimestre[0] = 0;
        ventas_por_trimestre[1] = 0;
        ventas_por_trimestre[2] = 0;
        ventas_por_trimestre[3] = 0;

        // Inicializando el arreglo ventas
        ventas[row][col] = 50500;
        col++;
        ventas[row][col] = 48023;
        col++;
        ventas[row][col] = 35490;
        col++;
        ventas[row][col] = 49099;
        col++;
        col = 0;
        row++;
        ventas[row][col] = 56900;
        col++;
        ventas[row][col] = 34564;
        col++;
        ventas[row][col] = 68098;
        col++;
        ventas[row][col] = 55980;
        col++;
        col = 0;
        row++;
        ventas[row][col] = 89002;
        col++;
        ventas[row][col] = 54090;
        col++;
        ventas[row][col] = 43090;
        col++;
        ventas[row][col] = 34234;
        col++;

        // obtener totales por vendedor y totales por trimestre
        row = 0;

        while (row < CANT_VENDEDORES)
        {
            col = 0;

            while (col < CANT_TRIMESTRES)
            {
                ventas_por_vendedor[row] += ventas[row][col];
                ventas_por_trimestre[col] += ventas[row][col];
                total_general += ventas[row][col];
                col++;
            }

            row++;
        }

        Console.Write($"{"Vendedor",-10}");

        col = 0;

        while (col < CANT_TRIMESTRES)
        {
            Console.Write($"{trimestres[col],12}");

            col++;
        }

        Console.WriteLine($"{"Total",12}");

        for (int i = 0; i < (5 * 12 + 10); i++)
        {
            Console.Write("-");
        }

        Console.WriteLine();

        row = 0;

        while (row < CANT_VENDEDORES)
        {
            Console.Write($"{vendedores[row],-10}");

            col = 0;

            while (col < CANT_TRIMESTRES)
            {
                Console.Write($"{ventas[row][col],12:F2}");

                col++;
            }

            Console.Write($"{ventas_por_vendedor[row],12:F2}");
            Console.WriteLine();

            row++;
        }

        Console.WriteLine();
        Console.Write($"{"Total",-10}");

        col = 0;

        while (col < CANT_TRIMESTRES)
        {
            Console.Write($"{ventas_por_trimestre[col],12:F2}");

            col++;
        }

        Console.WriteLine($"{total_general,12:F2}\n");

        return 0;
    }

}
