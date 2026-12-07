# Colecciones, recorridos y funciones anónimas: lectura de los programas en C#

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [auto_y_rangefor.cs](ejemplos/auto_y_rangefor.cs)

Recorre los valores directamente sin usar índices.
[Original C++](../../Aprendiendo-Cplusplus/13_STL_y_Cpp_Moderno/ejemplos/auto_y_rangefor.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Mis notas: 8 9 7 6`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/auto_y_rangefor.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/auto_y_rangefor.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](ejemplos/auto_y_rangefor.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [6](ejemplos/auto_y_rangefor.cs#L6) | Fija el punto como separador decimal en la lectura y la impresión. |
| [8](ejemplos/auto_y_rangefor.cs#L8) | Guarda `42` en `x`. |
| [9](ejemplos/auto_y_rangefor.cs#L9) | Guarda `8.5` en `nota`. |
| [10](ejemplos/auto_y_rangefor.cs#L10) | Imprime `$"x = {x}, nota = {nota:g6}"`. |
| [11](ejemplos/auto_y_rangefor.cs#L11) | Guarda `new List<int> { 8, 9, 7, 6 }` en `notas`. |
| [12](ejemplos/auto_y_rangefor.cs#L12) | Muestra sin cambiar de línea `"Mis notas: "`. |
| [13](ejemplos/auto_y_rangefor.cs#L13) | Toma un elemento por vuelta según `foreach (var n in notas)`. |
| [14](ejemplos/auto_y_rangefor.cs#L14) | Muestra sin cambiar de línea `$"{n} "`. |
| [15](ejemplos/auto_y_rangefor.cs#L15) | Termina la línea de salida. |

## [lambda.cs](ejemplos/lambda.cs)

Una función anónima calcula el cuadrado; la lista se ordena de menor a mayor.
[Original C++](../../Aprendiendo-Cplusplus/13_STL_y_Cpp_Moderno/ejemplos/lambda.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Notas ordenadas: 6 7 8 9`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/lambda.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/lambda.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](ejemplos/lambda.cs#L5) | Guarda `x => x * x` en `alCuadrado`. |
| [6](ejemplos/lambda.cs#L6) | Imprime `$"5 al cuadrado = {alCuadrado(5)}"`. |
| [7](ejemplos/lambda.cs#L7) | Guarda `new List<int> { 7, 9, 8, 6 }` en `notas`. |
| [8](ejemplos/lambda.cs#L8) | Ejecuta `notas.Sort()` con los valores disponibles en este punto. |
| [9](ejemplos/lambda.cs#L9) | Muestra sin cambiar de línea `"Notas ordenadas: "`. |
| [10](ejemplos/lambda.cs#L10) | Toma un elemento por vuelta según `foreach (int n in notas)`. |
| [11](ejemplos/lambda.cs#L11) | Muestra sin cambiar de línea `$"{n} "`. |
| [12](ejemplos/lambda.cs#L12) | Termina la línea de salida. |

## [vector_map.cs](ejemplos/vector_map.cs)

Una materia es la clave; recorre el diccionario en orden de clave, como std::map.
[Original C++](../../Aprendiendo-Cplusplus/13_STL_y_Cpp_Moderno/ejemplos/vector_map.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Programacion -> 9`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/vector_map.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/vector_map.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](ejemplos/vector_map.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [6](ejemplos/vector_map.cs#L6) | Fija el punto como separador decimal en la lectura y la impresión. |
| [8](ejemplos/vector_map.cs#L8) | Guarda `new SortedDictionary<string, float>(StringComparer.Ordinal)` en `notas`. |
| [10](ejemplos/vector_map.cs#L10) | Guarda `8.5f, ["Programacion"] = 9.0f, ["Fisica"] = 7.5f` en `["Matematicas"]`. |
| [12](ejemplos/vector_map.cs#L12) | Guarda `notas["Programacion"]` en `programacion`. |
| [13](ejemplos/vector_map.cs#L13) | Imprime `$"Calificacion de Programacion: {programacion:g6}"`. |
| [14](ejemplos/vector_map.cs#L14) | Imprime `"\nTodas las calificaciones:"`. |
| [15](ejemplos/vector_map.cs#L15) | Toma un elemento por vuelta según `foreach (var par in notas)`. |
| [16](ejemplos/vector_map.cs#L16) | Imprime `$"{par.Key} -> {par.Value:g6}"`. |

## [r01_promedio_moderno.cs](retos/r01_promedio_moderno.cs)

Acumula las cuatro notas recorriendo los valores directamente.
[Original C++](../../Aprendiendo-Cplusplus/13_STL_y_Cpp_Moderno/retos/r01_promedio_moderno.cpp).

**Enunciado original (C++):**

> RETO r01 - "Promedio con vector y range-for"
> Escribe un programa que:
> 1. Pida 4 calificaciones y guarden en un vector<double> con push_back.
> 2. Use auto para el tamaño: auto n = notas.size();
> 3. Recorra con range-for (for (double nota : notas)) y acumule la suma.
> 4. Muestre el promedio.
> Pistas: for (auto nota : notas) { suma += nota; }

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `7 8 9 10`. Última línea observada: `Nota: Nota: Nota: Nota: Promedio: 8.5`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r01_promedio_moderno.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r01_promedio_moderno.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](retos/r01_promedio_moderno.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](retos/r01_promedio_moderno.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](retos/r01_promedio_moderno.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](retos/r01_promedio_moderno.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](retos/r01_promedio_moderno.cs#L12) | Lee una línea completa para `linea`. |
| [13](retos/r01_promedio_moderno.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](retos/r01_promedio_moderno.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](retos/r01_promedio_moderno.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](retos/r01_promedio_moderno.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](retos/r01_promedio_moderno.cs#L21) | Guarda `new List<double>()` en `notas`. |
| [22](retos/r01_promedio_moderno.cs#L22) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 4; i++`. |
| [24](retos/r01_promedio_moderno.cs#L24) | Muestra sin cambiar de línea `"Nota: "`. |
| [25](retos/r01_promedio_moderno.cs#L25) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [26](retos/r01_promedio_moderno.cs#L26) | Ejecuta `notas.Add(nota)` con los valores disponibles en este punto. |
| [28](retos/r01_promedio_moderno.cs#L28) | Guarda `0` en `suma`. |
| [29](retos/r01_promedio_moderno.cs#L29) | Toma un elemento por vuelta según `foreach (var nota in notas) suma += nota`. |
| [30](retos/r01_promedio_moderno.cs#L30) | Guarda `notas.Count` en `cantidad`. |
| [31](retos/r01_promedio_moderno.cs#L31) | Imprime `$"Promedio: {suma / cantidad:g6}"`. |

## [r02_materias_map.cs](retos/r02_materias_map.cs)

Una segunda nota para la misma clave sustituye a la anterior.
[Original C++](../../Aprendiendo-Cplusplus/13_STL_y_Cpp_Moderno/retos/r02_materias_map.cpp).

**Enunciado original (C++):**

> RETO r02 - "Diccionario de materias con map"
> Escribe un programa que:
> 1. Use map<string, double> para guardar 4 materias con su calificacion.
> 2. Pida las 4 materias y notas (cin).
> 3. Muestre todas con range-for: par.first (materia) y par.second (nota).
> 4. Calcule y muestre el promedio.
> Pistas:
> map<string, double> c;
> cin >> materia >> nota;  c[materia] = nota;
> for (auto& par : c) { cout << par.first << " -> " << par.second << endl; }

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `Z 60 A 70 C 80 Z 90`. Última línea observada: `Promedio: 80`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r02_materias_map.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r02_materias_map.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](retos/r02_materias_map.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](retos/r02_materias_map.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](retos/r02_materias_map.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](retos/r02_materias_map.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](retos/r02_materias_map.cs#L12) | Lee una línea completa para `linea`. |
| [13](retos/r02_materias_map.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](retos/r02_materias_map.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](retos/r02_materias_map.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](retos/r02_materias_map.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](retos/r02_materias_map.cs#L21) | Guarda `new SortedDictionary<string, double>(StringComparer.Ordinal)` en `notas`. |
| [22](retos/r02_materias_map.cs#L22) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 4; i++`. |
| [24](retos/r02_materias_map.cs#L24) | Muestra sin cambiar de línea `"Materia: "`. |
| [25](retos/r02_materias_map.cs#L25) | Lee el siguiente dato para `materia`. |
| [26](retos/r02_materias_map.cs#L26) | Muestra sin cambiar de línea `"Nota: "`. |
| [27](retos/r02_materias_map.cs#L27) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [28](retos/r02_materias_map.cs#L28) | Guarda `nota` en `notas[materia]`. |
| [30](retos/r02_materias_map.cs#L30) | Guarda `0` en `suma`. |
| [31](retos/r02_materias_map.cs#L31) | Toma un elemento por vuelta según `foreach (var par in notas)`. |
| [33](retos/r02_materias_map.cs#L33) | Imprime `$"{par.Key} -> {par.Value:g6}"`. |
| [34](retos/r02_materias_map.cs#L34) | Añade al valor anterior de `suma` la expresión `par.Value`. |
| [36](retos/r02_materias_map.cs#L36) | Imprime `$"Promedio: {suma / notas.Count:g6}"`. |

## [r03_ordenar_sort.cs](retos/r03_ordenar_sort.cs)

Ordena cinco calificaciones y cuenta las aprobadas con un predicado.
[Original C++](../../Aprendiendo-Cplusplus/13_STL_y_Cpp_Moderno/retos/r03_ordenar_sort.cpp).

**Enunciado original (C++):**

> RETO r03 - "Ordenar calificaciones con sort"
> Escribe un programa que:
> 1. Pida 5 calificaciones y guarden en vector<double>.
> 2. Ordene de menor a mayor con sort(notas.begin(), notas.end()).
> 3. Muestre la lista ordenada con range-for.
> 4. Con una lambda calcula cuantas son >= 70.
> Pistas:
> #include <algorithm>
> `int aprobadas = count_if(notas.begin(), notas.end(), [](double n){ return n >= 70; });`

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `99 70 80 60 0`. Última línea observada: `Aprobadas: 3`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r03_ordenar_sort.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r03_ordenar_sort.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](retos/r03_ordenar_sort.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [5](retos/r03_ordenar_sort.cs#L5) | Habilita los tipos de `System.Linq`. |
| [8](retos/r03_ordenar_sort.cs#L8) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [9](retos/r03_ordenar_sort.cs#L9) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [11](retos/r03_ordenar_sort.cs#L11) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [13](retos/r03_ordenar_sort.cs#L13) | Lee una línea completa para `linea`. |
| [14](retos/r03_ordenar_sort.cs#L14) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [15](retos/r03_ordenar_sort.cs#L15) | Guarda la palabra al final de la cola para una lectura posterior. |
| [17](retos/r03_ordenar_sort.cs#L17) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [20](retos/r03_ordenar_sort.cs#L20) | Fija el punto como separador decimal en la lectura y la impresión. |
| [22](retos/r03_ordenar_sort.cs#L22) | Guarda `new List<double>()` en `notas`. |
| [23](retos/r03_ordenar_sort.cs#L23) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 5; i++`. |
| [25](retos/r03_ordenar_sort.cs#L25) | Muestra sin cambiar de línea `"Nota: "`. |
| [26](retos/r03_ordenar_sort.cs#L26) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [27](retos/r03_ordenar_sort.cs#L27) | Ejecuta `notas.Add(nota)` con los valores disponibles en este punto. |
| [29](retos/r03_ordenar_sort.cs#L29) | Ejecuta `notas.Sort()` con los valores disponibles en este punto. |
| [30](retos/r03_ordenar_sort.cs#L30) | Toma un elemento por vuelta según `foreach (double nota in notas)`. |
| [31](retos/r03_ordenar_sort.cs#L31) | Imprime `$"{nota:g6}"`. |
| [32](retos/r03_ordenar_sort.cs#L32) | Guarda `notas.Count(nota => nota >= 70)` en `aprobadas`. |
| [33](retos/r03_ordenar_sort.cs#L33) | Imprime `$"Aprobadas: {aprobadas}"`. |
