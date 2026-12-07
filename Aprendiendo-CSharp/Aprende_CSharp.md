# Guía básica de C#

## Tu primer programa

El SDK de .NET compila los archivos del curso y ejecuta el punto de entrada. En un archivo sencillo, las instrucciones pueden escribirse directamente; los programas con varias funciones también usan `Main`.

Desde esta carpeta: `dotnet run --file 01_Sintaxis_Basica/ejemplos/Hola_mundo.cs`.

## Datos, entrada y decisiones

```csharp
using System;

Console.Write("Nombre: ");
string nombre = Console.ReadLine() ?? "";
Console.Write("Edad: ");
int edad = int.Parse(Console.ReadLine() ?? "");
if (edad >= 18)
    Console.WriteLine($"{nombre} es mayor de edad");
else
    Console.WriteLine($"{nombre} es menor de edad");
```

Con `Ana Ruiz` y `18`, se toma la primera rama. Con `17`, se toma la segunda. El operador `>=` incluye la igualdad. [Distinguir números, caracteres y texto](Fundamentos/Tipos_de_datos.md).

## Operadores

`+`, `-` y `*` suman, restan y multiplican. Con enteros, `%` calcula el residuo; `n % 2 == 0` identifica los pares. `7 / 2` da `3` por ser enteros; `7.0 / 2` da `3.5`. La división entera trunca hacia cero. Comprueba que el divisor sea distinto de cero.

## Funciones, ciclos y colecciones

```csharp
using System;

double Promedio(int[] notas)
{
    int suma = 0;
    foreach (int nota in notas)
        suma += nota;
    return (double)suma / notas.Length;
}
Console.WriteLine(Promedio(new int[] { 60, 90 }));
```

La llamada aporta dos notas. El acumulador pasa de 0 a 60 y después a 150. Se divide entre dos y se devuelve 75. La función presupone al menos una nota. Si se admite la colección vacía, hay que decidir qué mostrar antes de dividir. Un índice comienza en cero; el último es la longitud menos uno.

## Texto, referencias y archivos

`nombre.Length` cuenta unidades UTF-16. Para tomar hasta dos sin salir de la cadena, usa `nombre[..Math.Min(2, nombre.Length)]`. Las cadenas son inmutables. Si `b = a` y `a` es un arreglo, cambiar `b[0]` modifica también lo que se ve a través de `a`.

`File.AppendAllText("notas.txt", "75\\n")` añade una línea. `File.WriteAllText` reemplaza el contenido. Un `StreamReader` o `StreamWriter` dentro de `using` se cierra al terminar el bloque.

## Orden de estudio

1. Unidades 01–05: lectura, operaciones, condiciones, ciclos y funciones.
2. Unidades 06–09: índices, cadenas, registros y referencias.
3. Unidades 10–13: clases, polimorfismo, archivos y colecciones.
4. [Universidad](Universidad/README.md): aplica las mismas ideas a tareas, parciales y proyectos que guardan datos.

En cada ejercicio, predice primero una salida y busca un dato de frontera: cero, el primer índice o una cantidad exactamente igual al límite. [Índice de unidades](README.md) · [Guía original en C++](../Aprendiendo-Cplusplus/Aprende_C%2B%2B.md) · [Referencia del lenguaje](https://learn.microsoft.com/es-es/dotnet/csharp/).
