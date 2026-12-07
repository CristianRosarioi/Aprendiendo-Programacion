// Sigue los datos desde el mensaje «ANTES DE LA ASIGNACION» hasta «DESPUES DE LA ASIGNACION».
using System;
using System.Collections.Generic;
using System.Linq;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<string> vect1 = Enumerable.Repeat((string)("Fresdebindo Perez"), 7).ToList();
        List<string> vect2 = Enumerable.Repeat((string)("Gran Dominicano"), 15).ToList();

        Console.WriteLine($"\n\nANTES DE LA ASIGNACION: \nsize de vect1 es: {vect1.Count}\nsize de vect2 es: {vect2.Count}\nprimer elemento en vect1 es: {vect1[0]}\nprimer elemento en vect2 es: {vect2[0]}");

        vect2 = new List<string>(vect1);

        Console.WriteLine($"\n\nDESPUES DE LA ASIGNACION: \nsize de vect1 es: {vect1.Count}\nsize de vect2 es: {vect2.Count}\n\nprimer elemento en vect1 es: {vect1[0]}\nprimer elemento en vect2 es: {vect2[0]}\n");

        return 0;
    }

}
