# Colecciones, recorridos y funciones anónimas: lectura de los programas en Python

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [auto_y_rangefor.py](ejemplos/auto_y_rangefor.py)

Recorre los valores directamente sin usar índices.
[Original C++](../../Aprendiendo-Cplusplus/13_STL_y_Cpp_Moderno/ejemplos/auto_y_rangefor.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Mis notas: 8 9 7 6`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/auto_y_rangefor.py#L2) | Guarda `42` en `x`. |
| [3](ejemplos/auto_y_rangefor.py#L3) | Guarda `8.5` en `nota`. |
| [4](ejemplos/auto_y_rangefor.py#L4) | Imprime `f"x = {x}, nota = {nota:.6g}"`. |
| [5](ejemplos/auto_y_rangefor.py#L5) | Guarda `[8, 9, 7, 6]` en `notas`. |
| [6](ejemplos/auto_y_rangefor.py#L6) | Muestra sin cambiar de línea `"Mis notas: "`. |
| [7](ejemplos/auto_y_rangefor.py#L7) | Toma un elemento por vuelta según `for n in notas`. |
| [8](ejemplos/auto_y_rangefor.py#L8) | Muestra sin cambiar de línea `f"{n} "`. |
| [9](ejemplos/auto_y_rangefor.py#L9) | Termina la línea de salida. |

## [lambda.py](ejemplos/lambda.py)

Una función anónima calcula el cuadrado; la lista se ordena de menor a mayor.
[Original C++](../../Aprendiendo-Cplusplus/13_STL_y_Cpp_Moderno/ejemplos/lambda.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Notas ordenadas: 6 7 8 9`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/lambda.py#L2) | Guarda `lambda x: x * x` en `al_cuadrado`. |
| [3](ejemplos/lambda.py#L3) | Imprime `f"5 al cuadrado = {al_cuadrado(5)}"`. |
| [4](ejemplos/lambda.py#L4) | Guarda `[7, 9, 8, 6]` en `notas`. |
| [5](ejemplos/lambda.py#L5) | Ejecuta `notas.sort()` con los valores disponibles en este punto. |
| [6](ejemplos/lambda.py#L6) | Muestra sin cambiar de línea `"Notas ordenadas: "`. |
| [7](ejemplos/lambda.py#L7) | Toma un elemento por vuelta según `for n in notas`. |
| [8](ejemplos/lambda.py#L8) | Muestra sin cambiar de línea `f"{n} "`. |
| [9](ejemplos/lambda.py#L9) | Termina la línea de salida. |

## [vector_map.py](ejemplos/vector_map.py)

Una materia es la clave; recorre el diccionario en orden de clave, como std::map.
[Original C++](../../Aprendiendo-Cplusplus/13_STL_y_Cpp_Moderno/ejemplos/vector_map.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Programacion -> 9`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/vector_map.py#L2) | Guarda `{"Matematicas": 8.5, "Programacion": 9.0, "Fisica": 7.5}` en `notas`. |
| [3](ejemplos/vector_map.py#L3) | Imprime `"Calificacion de Programacion:", format(notas["Programacion"], ".6g")`. |
| [4](ejemplos/vector_map.py#L4) | Imprime `"\nTodas las calificaciones:"`. |
| [5](ejemplos/vector_map.py#L5) | Toma un elemento por vuelta según `for materia in sorted(notas)`. |
| [6](ejemplos/vector_map.py#L6) | Imprime `f"{materia} -> {notas[materia]:.6g}"`. |

## [r01_promedio_moderno.py](retos/r01_promedio_moderno.py)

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
| [2](retos/r01_promedio_moderno.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r01_promedio_moderno.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r01_promedio_moderno.py#L7) | Guarda `[]` en `notas`. |
| [8](retos/r01_promedio_moderno.py#L8) | Recorre `i in range(4)`; el límite final de `range` queda fuera del recorrido. |
| [9](retos/r01_promedio_moderno.py#L9) | Muestra sin cambiar de línea `"Nota: "`. |
| [10](retos/r01_promedio_moderno.py#L10) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [11](retos/r01_promedio_moderno.py#L11) | Ejecuta `notas.append(nota)` con los valores disponibles en este punto. |
| [12](retos/r01_promedio_moderno.py#L12) | Guarda `0.0` en `suma`. |
| [13](retos/r01_promedio_moderno.py#L13) | Toma un elemento por vuelta según `for nota in notas`. |
| [14](retos/r01_promedio_moderno.py#L14) | Añade al valor anterior de `suma` la expresión `nota`. |
| [15](retos/r01_promedio_moderno.py#L15) | Imprime `f"Promedio: {suma / len(notas):.6g}"`. |

## [r02_materias_map.py](retos/r02_materias_map.py)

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
| [2](retos/r02_materias_map.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r02_materias_map.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r02_materias_map.py#L7) | Guarda `{}` en `notas`. |
| [8](retos/r02_materias_map.py#L8) | Recorre `i in range(4)`; el límite final de `range` queda fuera del recorrido. |
| [9](retos/r02_materias_map.py#L9) | Muestra sin cambiar de línea `"Materia: "`. |
| [10](retos/r02_materias_map.py#L10) | Lee el siguiente dato para `materia`. |
| [11](retos/r02_materias_map.py#L11) | Muestra sin cambiar de línea `"Nota: "`. |
| [12](retos/r02_materias_map.py#L12) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [13](retos/r02_materias_map.py#L13) | Guarda `nota` en `notas[materia]`. |
| [14](retos/r02_materias_map.py#L14) | Guarda `0.0` en `suma`. |
| [15](retos/r02_materias_map.py#L15) | Toma un elemento por vuelta según `for materia in sorted(notas)`. |
| [16](retos/r02_materias_map.py#L16) | Imprime `f"{materia} -> {notas[materia]:.6g}"`. |
| [17](retos/r02_materias_map.py#L17) | Añade al valor anterior de `suma` la expresión `notas[materia]`. |
| [18](retos/r02_materias_map.py#L18) | Imprime `f"Promedio: {suma / len(notas):.6g}"`. |

## [r03_ordenar_sort.py](retos/r03_ordenar_sort.py)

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
| [2](retos/r03_ordenar_sort.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r03_ordenar_sort.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r03_ordenar_sort.py#L7) | Guarda `[]` en `notas`. |
| [8](retos/r03_ordenar_sort.py#L8) | Recorre `i in range(5)`; el límite final de `range` queda fuera del recorrido. |
| [9](retos/r03_ordenar_sort.py#L9) | Muestra sin cambiar de línea `"Nota: "`. |
| [10](retos/r03_ordenar_sort.py#L10) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [11](retos/r03_ordenar_sort.py#L11) | Ejecuta `notas.append(nota)` con los valores disponibles en este punto. |
| [12](retos/r03_ordenar_sort.py#L12) | Ejecuta `notas.sort()` con los valores disponibles en este punto. |
| [13](retos/r03_ordenar_sort.py#L13) | Toma un elemento por vuelta según `for nota in notas`. |
| [14](retos/r03_ordenar_sort.py#L14) | Imprime `f"{nota:.6g}"`. |
| [15](retos/r03_ordenar_sort.py#L15) | Guarda `list(filter(lambda nota: nota >= 70, notas))` en `aprobadas`. |
| [16](retos/r03_ordenar_sort.py#L16) | Imprime `f"Aprobadas: {len(aprobadas)}"`. |
