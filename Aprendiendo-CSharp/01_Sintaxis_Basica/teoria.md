# 01 - Sintaxis básica en C#

Esta unidad conserva los cinco ejemplos y tres retos de [C++](../../Aprendiendo-Cplusplus/01_Sintaxis_Basica/teoria.md), sin copiar ejecutables ni materiales ajenos al código. Los archivos `.cs` se ejecutan **individualmente**: cada uno tiene su propio inicio de programa.

## Primer programa

```csharp
using System;                      // acceso a Console
Console.WriteLine("Hola Mundo");   // escribe y pasa a la siguiente línea
```

En estos archivos se usan instrucciones de nivel superior, por lo que no hace falta escribir una clase `Program` ni un método `Main`. Son programas de consola independientes. `//` comenta una línea y `/* ... */` un bloque.

## Datos y variables

| Tipo | Para qué sirve | Ejemplo |
|---|---|---|
| `bool` | verdadero o falso | `bool activo = true;` |
| `char` | un carácter | `char letra = 'A';` |
| `int` | entero | `int edad = 20;` |
| `float` | decimal de precisión simple | `float nota = 8.5f;` |
| `double` | decimal de mayor precisión | `double tasa = 58.5;` |
| `string` | texto | `string nombre = "Ana";` |

`const double IVA = 0.18;` declara un valor que no se puede reasignar. La conversión `(char)72` da `'H'`: se distingue el número del carácter que representa.

## Entrada y salida

- `Console.Write("Texto: ");` muestra un aviso sin salto de línea; `Console.WriteLine(...)` sí añade el salto.
- `Console.ReadLine()` lee una línea como texto. Para una **sola palabra**, los ejemplos toman `.Split()[0]`; para un nombre completo, conservan la línea con espacios. Escribe un dato en cada línea al ejecutarlos.
- `int.Parse(...)`, `float.Parse(...)` y `double.Parse(...)` convierten texto en número. Los ejemplos numéricos usan `CultureInfo.InvariantCulture` para aceptar el punto decimal (`8.5`, `58.5`), como en las pruebas de C++.
- Igual que los originales, los ejercicios no añaden validaciones de entradas inválidas; se prueban con datos del tipo pedido.

## Ejecución

Con **.NET SDK 10 o posterior**, desde la raíz del repositorio:

```bash
dotnet run --file Aprendiendo-CSharp/01_Sintaxis_Basica/ejemplos/Hola_mundo.cs
dotnet run --file Aprendiendo-CSharp/01_Sintaxis_Basica/retos/r01_ficha_universitaria_resuelto.cs
```

No ejecutes todos los `.cs` juntos: son ocho programas independientes. Consulta las [explicaciones paso a paso](EXPLICACIONES.md) y la [comparación de los tres lenguajes](COMPARACION.md). En `r02_edad_futura` se sigue la resta correcta del enunciado, aunque el programa C++ original la tiene invertida.
