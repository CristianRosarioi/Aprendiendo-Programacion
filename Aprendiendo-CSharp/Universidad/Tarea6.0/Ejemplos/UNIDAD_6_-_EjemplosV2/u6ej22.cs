// Una referencia de solo lectura no permite escribir en el dato. Se deja comentada la escritura que impediría compilar el original.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        char[] letra = new char[] { 'M' };
        char[] vocal = new char[] { 'A' };
        char[] ptrChr = letra;

        // No se puede escribir mediante una referencia de solo lectura.
        ptrChr = vocal;

        // Correcto!
        return 0;
    }

}
