# Tarea5.0 · Comparación

Funciones, módulos, argumentos y archivos.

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
- [Archivos/INF510_archivos1](Archivos/INF510_archivos1/EXPLICACIONES.md)
- [Ejemplos/EjemplosAI](Ejemplos/EjemplosAI/EXPLICACIONES.md)
- [Ejemplos/EjemplosFunciones](Ejemplos/EjemplosFunciones/EXPLICACIONES.md)
- [Ejemplos/UNIDAD_5_-_Ejemplos_V1](Ejemplos/UNIDAD_5_-_Ejemplos_V1/EXPLICACIONES.md)
- [Ejemplos/UNIDAD_5_-_Ejemplos_V1/libreria](Ejemplos/UNIDAD_5_-_Ejemplos_V1/libreria/EXPLICACIONES.md)
- [Ejemplos/UNIDAD_5_-_Ejemplos_V1/prueba](Ejemplos/UNIDAD_5_-_Ejemplos_V1/prueba/EXPLICACIONES.md)
- [Ejemplos/modular](Ejemplos/modular/EXPLICACIONES.md)
- [punteros/INF510_ptros](punteros/INF510_ptros/EXPLICACIONES.md)

## Funciones, argumentos y archivos

Distingue entre devolver un valor e imprimirlo: `fibonacci(8)` devuelve 13; es el código que llama a la función el que lo muestra. Una calculadora de consola recibe operandos como argumentos al arrancar, no como respuestas a preguntas. En los proyectos modulares las declaraciones de los `.h` de C++ se resuelven con importaciones en Python y métodos del proyecto en C#.

`ptro4`: el C++ original elige el tipo por `sizeof`; un `float` y un `int` pueden ocupar cuatro bytes. Las adaptaciones incrementan según el tipo del dato. `asescr0a` y `asescr1` usan creación exclusiva, equivalente al propósito de `noreplace` en Borland. Los ejemplos de `conio` conservan la interacción de la práctica sin exigir esa biblioteca.
