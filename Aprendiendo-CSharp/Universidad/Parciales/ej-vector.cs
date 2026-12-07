// Práctica ej-vector: sigue los argumentos, los valores iniciales y el resultado del código.
using System;
using System.Collections.Generic;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<int> edades = new();

        // Contenedor vacío: edades = []
        int numero = 0;

        // Variable temporal donde guardo un valor a la vez
        // 1. Asigno un valor a la variable
        numero = 25;

        // 2. Le paso la variable a push_back para que la agregue al vector
        edades.Add(numero);

        // Ahora edades = [25]
        // Reutilizo la misma variable con otro dato
        numero = 30;

        edades.Add(numero);

        // Ahora edades = [25, 30]
        // También puedes pasar el valor directo sin usar la variable:
        edades.Add(18);

        // Ahora edades = [25, 30, 18]
        return 0;
    }

}
