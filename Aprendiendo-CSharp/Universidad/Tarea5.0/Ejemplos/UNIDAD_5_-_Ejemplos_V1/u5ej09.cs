// Sigue imprimeRectangulos, dibujaRectangulo en el programa.
using System;
using System.Collections.Generic;

class Programa
{
    class Rectangulo
    {
        public int ancho = 0;
        public int altura = 0;
        public Rectangulo Copiar() => (Rectangulo)MemberwiseClone();
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<Rectangulo> rectangulos = creaRectangulos(5);

        imprimeRectangulos(rectangulos);

        return 0;
    }

    static List<Rectangulo> creaRectangulos(int cantidad)
    {
        List<Rectangulo> temp = new();
        Rectangulo r = new();

        // El generador de números aleatorios ya se inicializa al arrancar.
        const int ANCHO = 40;
        const int ALTURA = 15;

        for (int i = 0; i < cantidad; i++)
        {
            r.ancho = Random.Shared.Next() % ANCHO + 1;
            r.altura = Random.Shared.Next() % ALTURA + 1;

            temp.Add(r.Copiar());
        }

        return temp;
    }

    static void imprimeRectangulos(List<Rectangulo> rects)
    {
        char[] caracteres = { '#', '$', '@', '*', '&', '~' };

        // El generador de números aleatorios ya se inicializa al arrancar.
        for (int i = 0; i < rects.Count; i++)
        {
            dibujaRectangulo(rects[i], caracteres[Random.Shared.Next() % 6]);
        }
    }

    static void dibujaRectangulo(Rectangulo r, char letra)
    {
        for (int fila = 0; fila < r.altura; fila++)
        {
            for (int columna = 0; columna < r.ancho; columna++)
            {
                Console.Write($"{letra}");
            }

            Console.WriteLine();
        }

        Console.WriteLine("\n");
    }

}
