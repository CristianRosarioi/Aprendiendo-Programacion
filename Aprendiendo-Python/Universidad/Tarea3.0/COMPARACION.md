# Tarea3.0 · Comparación

Cadenas y registros.

| Concepto | C++ | C# | Python |
|---|---|---|---|
| Variables y tipos | `int`, `double`, `string` | `int`, `double`, `string`; `var` infiere el tipo al compilar | `int`, `float`, `str`; el tipo corresponde al valor |
| Condicionales | `if`, `else if`, `switch` | `if`, `else if`, `switch` | `if`, `elif`, `match` |
| Ciclos | `for`, `while`, `do…while` | `for`, `foreach`, `while`, `do…while` | `for … in`, `while`; `break` termina el ciclo |
| Funciones | `int sumar(int a, int b)` | `int Sumar(int a, int b)` | `def sumar(a, b):` |
| Arreglos y listas | arreglo, `vector<T>` | `T[]`, `List<T>` | `list` |
| Registros y clases | `struct`, `class` | `struct`, `class` | `@dataclass`, `class` |
| Archivos | `ifstream`, `ofstream`, `fstream` | `File`, `StreamReader`, `StreamWriter` | `open`, `with` |

Los ejemplos con entradas separadas por palabras conservan los datos restantes de la línea. En archivos, la ruta relativa parte del directorio actual. Las direcciones o capacidades internas de una colección dependen del entorno.

## Ejercicios y pruebas

- [Programas de la carpeta](EXPLICACIONES.md)
- [ejemplos/UNIDAD_3_-_Ejemplos1](ejemplos/UNIDAD_3_-_Ejemplos1/EXPLICACIONES.md)

## Contar sin perder categorías

Con `Hola 2!` hay 1 mayúscula, 3 minúsculas, 1 dígito, 1 signo y 5 alfanuméricos. Las condiciones deben ser independientes: `H` aumenta dos contadores. Para comparar con el recorrido por bytes de C++, usa texto ASCII; el índice de un carácter Unicode puede no coincidir.
