# Parciales · Comparación

Modelos de parciales y prácticas integradoras.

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
- [2doParcial](2doParcial/EXPLICACIONES.md)
- [Ejemplos](Ejemplos/EXPLICACIONES.md)

## Seguir un registro por el menú

Introduce un estudiante, consulta su matrícula y calcula el promedio. La búsqueda usa su identificador, no el número de opción que aparece en el menú. Los arreglos deben conservarse entre iteraciones y el promedio no se calcula si aún no hay registros.
