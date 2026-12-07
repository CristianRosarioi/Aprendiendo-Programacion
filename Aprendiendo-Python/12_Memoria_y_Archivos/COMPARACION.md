# Memoria y archivos: C++, C# y Python

C++ separa `new[]` de `delete[]`; los otros lenguajes administran la memoria. Los archivos sí deben cerrarse: `with` en Python y `using` en C# acotan su vida.

Distingue reemplazar, agregar y leer. Guarda y cierra el archivo antes de leerlo de nuevo. La ruta relativa se resuelve desde la carpeta donde se inicia la ejecución.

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
