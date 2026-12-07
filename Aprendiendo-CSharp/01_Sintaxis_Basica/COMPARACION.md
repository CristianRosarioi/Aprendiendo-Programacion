# Comparación - 01 Sintaxis básica

Esta unidad usa los mismos nombres de ejercicios en [C++](../../Aprendiendo-Cplusplus/01_Sintaxis_Basica/), [C#](./) y [Python](../../Aprendiendo-Python/01_Sintaxis_Basica/). Cada archivo se ejecuta por separado.

| Concepto | C++ | C# | Python |
|---|---|---|---|
| Inicio y salida | `int main()`, `cout` | instrucciones de nivel superior, `Console.Write/WriteLine` | instrucciones del archivo, `print` |
| Variables | `int edad = 20;` | `int edad = 20;` | `edad = 20` |
| Tipos | `char`, `int`, `float`, `double`, `string`, `bool` | `char`, `int`, `float`, `double`, `string`, `bool` | `str`, `int`, `float`, `bool` (sin `char`) |
| Entrada de una palabra | `cin >> nombre` | `Console.ReadLine()` y `.Split()[0]` | `input(...).split()[0]` |
| Entrada de una línea | `getline(cin, nombre)` | `Console.ReadLine()` | `input(...)` |
| Convertir un número | `cin >> edad` con variable `int` | `int.Parse(Console.ReadLine()!)` | `int(input(...))` |
| Suma y división | `edad + 5`, `dop / tasa` | iguales | iguales |

En estos programas se escribe **un dato por línea**. `cin >>` admite además varias palabras en una línea y consume un dato cada vez; `ReadLine` e `input` consumen la línea completa. La primera palabra es suficiente para las entradas previstas aquí.

## Conceptos que llegarán en otras unidades

| Tema | C++ | C# inicial | Python inicial |
|---|---|---|---|
| Condicionales | `if (condicion) { ... }` | `if (condicion) { ... }` | `if condicion:` y sangría |
| Ciclos | `for`, `while` | `for`, `while` | `for ... in range(...)`, `while` |
| Funciones | tipo de retorno y parámetros | tipo de retorno y parámetros | `def nombre(...):` |
| Arreglos/listas | arreglo fijo y `vector` | arreglo `int[]` y `List<int>` | lista `list` |
| Estructuras/clases | `struct`, `class` | `struct`, `class` | `class` (o datos simples) |
| Archivos | `ifstream`, `ofstream` | `File.ReadAllText`, `File.WriteAllText` | `open(...)` con `with` |

Esas construcciones **no se añaden** a los ejercicios básicos de esta unidad: se estudiarán al llegar a sus temas. Para decimales, C++ usa `float` en la ficha y `double` en el cambio; C# conserva esos tipos y Python usa `float` (doble precisión). La salida de decimales de las conversiones muestra hasta seis dígitos significativos para aproximar el formato predeterminado de `cout`.

**Excepción importante:** `r02_edad_futura.cpp` calcula por error `nacimiento - futuro`, contrario a su propio enunciado. Las conversiones hacen `futuro - nacimiento`, según lo acordado, sin modificar C++. Ejemplo: nacimiento `2000`, futuro `2030` da `-30` en C++ y `30` en C# y Python. Con una tasa de cambio `0`, Python rechaza la división mientras C++ y C# pueden mostrar infinito: usa la tasa positiva indicada por el enunciado.

## Casos comprobados

Se ejecutaron los ocho programas en los tres lenguajes, compilando los C++ fuera del repositorio. En los siete casos sin excepción, la salida completa (avisos, espacios y saltos) coincidió.

| Programa | Entrada (una respuesta por línea) | Resultado destacado |
|---|---|---|
| `Hola_mundo` | ninguna | `Hola Mundo` |
| `hola` | ninguna | `hola mundo` sin salto final |
| `char_ascii` | ninguna | `letra1 = H` / `letra2 = B` |
| `cin_nombre_apellido` | `Ana`, `Lopez` | `Su nombre completo es: Ana Lopez` |
| `getline_string` | `Ana Maria Lopez` | `Su nombre completo es: Ana Maria Lopez` |
| `r01_ficha_universitaria_resuelto` | `Ana`, `20`, `8.5` | edad `20`, promedio `8.5`, edad en cinco años `25` |
| `r02_edad_futura` | `2000`, `2030` | `30anos` en C#/Python; `-30anos` en C++ (error original) |
| `r03_cambio_moneda` | `117`, `58.5` | `el cambio a usd es: 2` |
