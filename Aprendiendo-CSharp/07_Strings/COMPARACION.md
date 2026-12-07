# Cadenas de caracteres: C++, C# y Python

`getline` y `Console.ReadLine()` leen una línea; `input()` quita el salto final. C++ puede limitar una captura por bytes, C# indexa unidades UTF-16 y Python puntos de código; no todas las longitudes Unicode coinciden.

Introduce `20` seguido de Enter y luego `Ana Maria`: después de leer el entero hay un salto pendiente. Los ejemplos de `ignore` permiten comprobar cuándo una captura de nombre queda vacía.

| Concepto | C++ | C# | Python |
|---|---|---|---|
| Variables y tipos | `int`, `double`, `string` | `int`, `double`, `string`; `var` infiere el tipo al compilar | `int`, `float`, `str`; el tipo corresponde al valor |
| Condicionales | `if`, `else if`, `switch` | `if`, `else if`, `switch` | `if`, `elif`, `match` |
| Ciclos | `for`, `while`, `do…while` | `for`, `foreach`, `while`, `do…while` | `for … in`, `while`; `break` termina el ciclo |
| Funciones | `int sumar(int a, int b)` | `int Sumar(int a, int b)` | `def sumar(a, b):` |
| Arreglos y listas | arreglo, `vector<T>` | `T[]`, `List<T>` | `list` |
| Registros y clases | `struct`, `class` | `struct`, `class` | `@dataclass`, `class` |
| Archivos | `ifstream`, `ofstream`, `fstream` | `File`, `StreamReader`, `StreamWriter` | `open`, `with` |

[Ver los casos de esta unidad](EXPLICACIONES.md).
