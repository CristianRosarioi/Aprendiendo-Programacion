# Examen · Comparación

Preparación del examen y asistente de plantillas.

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

- [apoyo_examen](apoyo_examen/EXPLICACIONES.md)
- [asistente_offline](asistente_offline/EXPLICACIONES.md)
- [asistente_offline/generados](asistente_offline/generados/EXPLICACIONES.md)

## Del enunciado a la condición

Subraya si el problema pide suma, cantidad o promedio: para 7 y 14 son 21, 2 y 10.5, respectivamente. Decide si se incluyen los extremos y qué hacer si el filtro no selecciona nada. En el asistente se decide el algoritmo; los datos de una ejecución se dan después al programa generado.

- [README.md](apoyo_examen/README.md)
- [GUIA_DE_USO.md](asistente_offline/GUIA_DE_USO.md)
