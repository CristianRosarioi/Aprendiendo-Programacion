# Tarea6.0 · Comparación

Referencias, recorridos y arreglos dinámicos.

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
- [Ejemplos/EjemplosAI](Ejemplos/EjemplosAI/EXPLICACIONES.md)
- [Ejemplos/UNIDAD_6_-_EjemplosV2](Ejemplos/UNIDAD_6_-_EjemplosV2/EXPLICACIONES.md)

## Alias, posición y dato

En C++, `*(p+i)` accede al elemento de la posición `i` a partir de `p`. Con una colección y un índice se obtiene el mismo valor, sin inventar direcciones de memoria. Avanzar el índice deja los elementos intactos; incrementar el elemento cambia lo que verán sus otros alias.

`u6ej14` y `u6ej15` inicializan a cero posiciones que en C++ se leen sin inicializar. `u6ej21` (puntero constante) y `u6ej22` (dato constante) dejan comentadas las operaciones prohibidas; los originales están escritos para que el compilador las rechace.
