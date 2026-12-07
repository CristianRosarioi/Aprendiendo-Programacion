// SIMULACRO 09 - VENTA DE ENTRADAS DE CINE Seleccionar asientos, mostrar sala, cancelar entradas y total recaudado. Practica: matriz int[5][6], for anidados, funciones, switch y fstream.
using System;
using System.IO;
using System.Linq;

class Programa
{
    const int FILAS = 5;
    const int COLUMNAS = 6;
    const double PRECIO = 350.00;
    static int[][] asientos = Enumerable.Range(0, FILAS).Select(_ => new int[COLUMNAS]).ToArray();

    static void cargar()
    {
        StreamReader? archivo = Abrir_r("asientos.txt");

        if (archivo == null)
        {
            return;
        }

        for (int i = 0; i < FILAS; i++)
        {
            for (int j = 0; j < COLUMNAS; j++)
            {
                bool datoValido1 = true;

                try
                {
                    asientos[i][j] = int.Parse(PalabraArchivo(archivo));
                }
                catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
                {
                    datoValido1 = false;
                }

                if (!(datoValido1))
                {
                    asientos[i][j] = 0;
                }
            }
        }

        archivo?.Dispose();
    }

    static void guardar()
    {
        StreamWriter? archivo = Abrir_w("asientos.txt");

        if (archivo == null)
        {
            Console.Write("No se pudo guardar la sala.\n");

            return;
        }

        for (int i = 0; i < FILAS; i++)
        {
            for (int j = 0; j < COLUMNAS; j++)
            {
                archivo!.Write($"{asientos[i][j]} ");
            }

            archivo!.Write("\n");
        }

        archivo?.Dispose();
    }

    static void mostrarSala()
    {
        Console.Write("\n=== PANTALLA ===\n    1 2 3 4 5 6\n");

        for (int i = 0; i < FILAS; i++)
        {
            Console.Write($"F{i + 1}  ");

            for (int j = 0; j < COLUMNAS; j++)
            {
                Console.Write($"{(((asientos[i][j] == 0 ? 'L' : 'X')))} ");
            }

            Console.WriteLine();
        }

        Console.Write($"L = libre, X = ocupado | RD$ {PRECIO:F2} por entrada\n");
    }

    static void cambiarAsiento(bool comprar)
    {
        int fila = 0;
        int columna = 0;

        mostrarSala();
        Console.Write("Fila (1-5): ");
        fila = int.Parse(LeerPalabra());
        Console.Write("Asiento (1-6): ");
        columna = int.Parse(LeerPalabra());

        if ((((fila < 1) || (fila > FILAS)) || (columna < 1)) || (columna > COLUMNAS))
        {
            Console.Write("Asiento invalido.\n");

            return;
        }

        fila--;
        columna--;

        if (comprar)
        {
            if (asientos[fila][columna] == 1)
            {
                Console.Write("Asiento ocupado.\n");

                return;
            }

            asientos[fila][columna] = 1;

            Console.WriteLine($"Entrada vendida: RD$ {PRECIO:F2}");
        }
        else
        {
            if (asientos[fila][columna] == 0)
            {
                Console.Write("Ese asiento ya esta libre.\n");

                return;
            }

            asientos[fila][columna] = 0;

            Console.Write("Entrada cancelada.\n");
        }

        guardar();
    }

    static void reporte()
    {
        int ocupados = 0;

        for (int i = 0; i < FILAS; i++)
        {
            for (int j = 0; j < COLUMNAS; j++)
            {
                if (asientos[i][j] == 1)
                {
                    ocupados++;
                }
            }
        }

        Console.WriteLine($"Ocupados: {ocupados} | Libres: {FILAS * COLUMNAS - ocupados}");
        Console.WriteLine($"Valor de los boletos ocupados: RD$ {ocupados * PRECIO:F2}");
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        cargar();

        int opcion = 0;

        do
        {
            Console.Write("\n=== CINE ===\n1. Mostrar asientos\n2. Comprar entrada\n3. Cancelar entrada\n4. Reporte de sala\n0. Salir\nOpcion: ");
            opcion = int.Parse(LeerPalabra());

            if (opcion == 1)
            {
                mostrarSala();
            }
            else if (opcion == 2)
            {
                cambiarAsiento(true);
            }
            else if (opcion == 3)
            {
                cambiarAsiento(false);
            }
            else if (opcion == 4)
            {
                reporte();
            }
            else if (opcion == 0)
            {
            }
            else
            {
                Console.Write("Opcion invalida.\n");
            }
        }
        while (opcion != 0);

        return 0;
    }

    static string LeerPalabra()
    {
        while (Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek()))
            Console.Read();

        if (Console.In.Peek() < 0)
            throw new System.IO.EndOfStreamException();

        string palabra = "";

        while (Console.In.Peek() >= 0 && !char.IsWhiteSpace((char)Console.In.Peek()))
            palabra += (char)Console.Read();

        return palabra;
    }

    static string PalabraArchivo(StreamReader? archivo)
    {
        if (archivo == null)
            throw new System.IO.EndOfStreamException();

        while (archivo.Peek() >= 0 && char.IsWhiteSpace((char)archivo.Peek()))
            archivo.Read();

        if (archivo.Peek() < 0)
            throw new System.IO.EndOfStreamException();

        string palabra = "";

        while (archivo.Peek() >= 0 && !char.IsWhiteSpace((char)archivo.Peek()))
            palabra += (char)archivo.Read();

        return palabra;
    }
    static StreamReader? Abrir_r(string nombre)
    {
        try
        {
            return new StreamReader(nombre);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
    static StreamWriter? Abrir_w(string nombre)
    {
        try
        {
            return new StreamWriter(nombre);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
