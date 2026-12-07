// Un puntero constante de C++ puede modificar el dato pero no cambiar de destino. Se deja comentada la reasignación que impediría compilar.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        char[] letra = new char[] { 'M' };
        char vocal = 'A';
        char[] ptrChr = letra;

        ptrChr[0] = 'Z';

        // Correcto!
        // Un puntero constante no puede cambiar de destino.
        return 0;
    }

}
