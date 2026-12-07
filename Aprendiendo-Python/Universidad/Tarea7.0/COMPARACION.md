# Tarea7.0 · Comparación

Archivos de texto y registros binarios.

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
- [Ejemplos/UNIDAD_7_-_Ejemplos](Ejemplos/UNIDAD_7_-_Ejemplos/EXPLICACIONES.md)

## Bytes, líneas y registros

Leer el texto `100` consume tres caracteres, pero un entero binario de 32 bits consume cuatro bytes. Para acceder al registro de índice 1 se salta exactamente el tamaño del registro 0. Los ejercicios usan formatos de longitud fija y orden little-endian; el relleno de una estructura C++ puede variar entre compiladores.

En `copiar`, el bucle del C++ original escribe un byte `FF` de más al encontrar EOF. Las adaptaciones copian exactamente los bytes, también cuando el origen está vacío. `curso.dat` trae dos personas ficticias; `invent.dat`, `contacto.dat` y `lugar.dat` permiten practicar lecturas directas. En `fechas.txt` cada fecha ocupa ocho bytes ASCII sin saltos de línea.
