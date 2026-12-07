// Sigue getRandomNumber, writeNumber, openFile, closeFile en el programa y observa la salida «Escribiendo numeros».
using System;
using System.IO;

class Programa
{
    const int TOTAL_NUMBER = 10;
    const int LIMIT_NUMBER = 100;

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        StreamWriter? oddFile = null;
        StreamWriter? evenFile = null;

        oddFile = abrirNumeros("impares.txt");
        evenFile = abrirNumeros("pares.txt");

        int number = 0;

        // El generador de números aleatorios ya se inicializa al arrancar.
        Console.Write("Escribiendo numeros:\n\n");

        for (int i = 0; i < TOTAL_NUMBER; i++)
        {
            number = getRandomNumber();

            Console.Write($"{number}  ");

            if (number % 2 == 0)
            {
                writeNumber(evenFile, number);
            }
            else
            {
                writeNumber(oddFile, number);
            }
        }

        closeFile(oddFile);
        closeFile(evenFile);
        Console.WriteLine("\n\nTerminado!");

        return 0;
    }

    static int getRandomNumber()
    {
        return Random.Shared.Next() % LIMIT_NUMBER + 1;
    }

    static void writeNumber(StreamWriter? file, int number)
    {
        file!.Write($"{number}\n");
    }

    static StreamWriter? abrirNumeros(string fileName)
    {
        StreamWriter? file = null;

        file = Abrir_w(fileName);

        return file;
    }

    static void closeFile(StreamWriter? file)
    {
        file?.Dispose();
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
