// Sigue los datos desde el mensaje «DEL VECTOR vect1» hasta «DEL VECTOR vect2».
using System;
using System.Collections.Generic;
using System.Linq;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<string> vect1 = Enumerable.Repeat((string)("Fresdebindo Perez"), 33).ToList();
        List<string> vect2 = Enumerable.Repeat((string)("Guebon idiota"), 67).ToList();

        Console.WriteLine($"\n\nDEL VECTOR vect1:\ncapacity() es: {vect1.Capacity}\n    size() es: {vect1.Count}\nmax_size() es: {Array.MaxLength.ToString()}");
        Console.WriteLine($"\n\nDEL VECTOR vect2:\ncapacity() es: {vect2.Capacity}\n    size() es: {vect2.Count}\nmax_size() es: {Array.MaxLength.ToString()}\n");

        return 0;
    }

}
