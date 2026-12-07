// Práctica mod1: sigue los argumentos, los valores iniciales y el resultado del código.
using System;

partial class Programa
{
    static long factorial(int n)
    {
        // [ -2147483648, 2147483647 ]
        long prod = 1;

        for (int i = 1; i <= n; i++)
        {
            prod = prod * i;
        }

        return prod;
    }
}
