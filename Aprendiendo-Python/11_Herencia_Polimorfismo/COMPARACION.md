# Herencia y polimorfismo: C++, C# y Python

C++ y C# marcan los métodos virtuales; C# exige `override` al sobrescribir. En Python se busca el método en la clase del objeto y luego en sus bases.

Al recorrer un círculo y un rectángulo, la llamada a área es la misma. Cada objeto usa su fórmula: con radio 2 resulta 12.5664 y con lados 3 y 4 resulta 12.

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
