# Arreglos y vectores: lectura de los programas en Python

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [arreglo_notas.py](ejemplos/arreglo_notas.py)

La posición cero contiene la primera nota.
[Original C++](../../Aprendiendo-Cplusplus/06_Arrays_y_Vectores/ejemplos/arreglo_notas.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Nota 4: 6`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/arreglo_notas.py#L2) | Guarda `[8, 9, 7, 6]` en `notas`. |
| [3](ejemplos/arreglo_notas.py#L3) | Imprime `f"Nota 1: {notas[0]}"`. |
| [4](ejemplos/arreglo_notas.py#L4) | Imprime `f"Nota 2: {notas[1]}"`. |
| [5](ejemplos/arreglo_notas.py#L5) | Imprime `f"Nota 3: {notas[2]}"`. |
| [6](ejemplos/arreglo_notas.py#L6) | Imprime `f"Nota 4: {notas[3]}"`. |

## [arreglo_y_for.py](ejemplos/arreglo_y_for.py)

Guarda cuatro notas por índice y acumula su suma para obtener el promedio.
[Original C++](../../Aprendiendo-Cplusplus/06_Arrays_y_Vectores/ejemplos/arreglo_y_for.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `70 82 91 100`. Última línea observada: `Promedio: 85.75`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/arreglo_y_for.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](ejemplos/arreglo_y_for.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](ejemplos/arreglo_y_for.py#L7) | Guarda `4` en `TOTAL`. |
| [8](ejemplos/arreglo_y_for.py#L8) | Guarda `[0.0] * TOTAL` en `notas`. |
| [9](ejemplos/arreglo_y_for.py#L9) | Guarda `0.0` en `suma`. |
| [10](ejemplos/arreglo_y_for.py#L10) | Recorre `i in range(TOTAL)`; el límite final de `range` queda fuera del recorrido. |
| [11](ejemplos/arreglo_y_for.py#L11) | Muestra sin cambiar de línea `f"Nota {i + 1}: "`. |
| [12](ejemplos/arreglo_y_for.py#L12) | Lee el siguiente dato y lo convierte a número para `notas[i]`. |
| [13](ejemplos/arreglo_y_for.py#L13) | Añade al valor anterior de `suma` la expresión `notas[i]`. |
| [15](ejemplos/arreglo_y_for.py#L15) | Guarda `suma / TOTAL` en `promedio`. |
| [16](ejemplos/arreglo_y_for.py#L16) | Imprime `"\n--- Notas ---"`. |
| [17](ejemplos/arreglo_y_for.py#L17) | Recorre `i in range(TOTAL)`; el límite final de `range` queda fuera del recorrido. |
| [18](ejemplos/arreglo_y_for.py#L18) | Imprime `f"Nota {i + 1}: {notas[i]:.6g}"`. |
| [19](ejemplos/arreglo_y_for.py#L19) | Imprime `f"Promedio: {promedio:.6g}"`. |

## [vector_intro.py](ejemplos/vector_intro.py)

Una colección de tamaño variable crece al agregar cada nota.
[Original C++](../../Aprendiendo-Cplusplus/06_Arrays_y_Vectores/ejemplos/vector_intro.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Nota 3: 7.5`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/vector_intro.py#L2) | Guarda `[]` en `notas`. |
| [3](ejemplos/vector_intro.py#L3) | Ejecuta `notas.append(8.5)` con los valores disponibles en este punto. |
| [4](ejemplos/vector_intro.py#L4) | Ejecuta `notas.append(9.0)` con los valores disponibles en este punto. |
| [5](ejemplos/vector_intro.py#L5) | Ejecuta `notas.append(7.5)` con los valores disponibles en este punto. |
| [6](ejemplos/vector_intro.py#L6) | Imprime `f"Cantidad de notas: {len(notas)}"`. |
| [7](ejemplos/vector_intro.py#L7) | Toma un elemento por vuelta según `for i, nota in enumerate(notas, start=1)`. |
| [8](ejemplos/vector_intro.py#L8) | Imprime `f"Nota {i}: {nota:.6g}"`. |
| [9](ejemplos/vector_intro.py#L9) | Toma esta rama si `not notas` se cumple. |
| [10](ejemplos/vector_intro.py#L10) | Imprime `"No hay notas"`. |

## [r01_calculadora_semestre.py](retos/r01_calculadora_semestre.py)

Guarda cuatro notas por índice y acumula su suma para obtener el promedio.
[Original C++](../../Aprendiendo-Cplusplus/06_Arrays_y_Vectores/retos/r01_calculadora_semestre.cpp).

**Enunciado original (C++):**

> Reto: "Calculadora de Semestre Universitario"
> Escribe un programa que:
> 1. Declare un arreglo de 4 posiciones para guardar las calificaciones de 4 materias: float notas[4];.
> 2. Use un bucle for para pedirle al usuario cada una de las 4 notas:
> Por ejemplo: Ingrese la calificacion de la materia 1: , ...materia 2: , etc.
> 3. Dentro de ese bucle, acumule la suma de todas las notas en una variable: float suma = 0;.
> 4. Calcule el promedio general dividiendo la suma entre 4: promedio = suma / 4.0;.
> 5. Muestre:
> - La lista de las 4 notas ingresadas.
> - El promedio final del semestre.
> - La letra correspondiente (A, B, C o F) segun ese promedio.

**Comprobación:** salida cotejada con C++. Entrada: `70 82 91 100`. Última línea observada: `Calificacion: B`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r01_calculadora_semestre.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r01_calculadora_semestre.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r01_calculadora_semestre.py#L7) | Guarda `4` en `TOTAL`. |
| [8](retos/r01_calculadora_semestre.py#L8) | Guarda `[0.0] * TOTAL` en `notas`. |
| [9](retos/r01_calculadora_semestre.py#L9) | Guarda `0.0` en `suma`. |
| [10](retos/r01_calculadora_semestre.py#L10) | Recorre `i in range(TOTAL)`; el límite final de `range` queda fuera del recorrido. |
| [11](retos/r01_calculadora_semestre.py#L11) | Muestra sin cambiar de línea `f"Ingrese la calificacion de la materia {i + 1}: "`. |
| [12](retos/r01_calculadora_semestre.py#L12) | Lee el siguiente dato y lo convierte a número para `notas[i]`. |
| [13](retos/r01_calculadora_semestre.py#L13) | Añade al valor anterior de `suma` la expresión `notas[i]`. |
| [15](retos/r01_calculadora_semestre.py#L15) | Guarda `suma / TOTAL` en `promedio`. |
| [16](retos/r01_calculadora_semestre.py#L16) | Imprime `"\n--- Notas del semestre ---"`. |
| [17](retos/r01_calculadora_semestre.py#L17) | Recorre `i in range(TOTAL)`; el límite final de `range` queda fuera del recorrido. |
| [18](retos/r01_calculadora_semestre.py#L18) | Imprime `f"Materia {i + 1}: {notas[i]:.6g}"`. |
| [19](retos/r01_calculadora_semestre.py#L19) | Imprime `f"Promedio final: {promedio:.6g}"`. |
| [20](retos/r01_calculadora_semestre.py#L20) | Toma esta rama si `promedio >= 90` se cumple. |
| [21](retos/r01_calculadora_semestre.py#L21) | Guarda `"A"` en `letra`. |
| [22](retos/r01_calculadora_semestre.py#L22) | Toma esta rama si `promedio >= 80` se cumple. |
| [23](retos/r01_calculadora_semestre.py#L23) | Guarda `"B"` en `letra`. |
| [24](retos/r01_calculadora_semestre.py#L24) | Toma esta rama si `promedio >= 70` se cumple. |
| [25](retos/r01_calculadora_semestre.py#L25) | Guarda `"C"` en `letra`. |
| [26](retos/r01_calculadora_semestre.py#L26) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [27](retos/r01_calculadora_semestre.py#L27) | Guarda `"F"` en `letra`. |
| [28](retos/r01_calculadora_semestre.py#L28) | Imprime `f"Calificacion: {letra}"`. |

## [r02_mayor_menor.py](retos/r02_mayor_menor.py)

Parte del primer dato: usar cero como extremo fallaría en una lista de negativos.
[Original C++](../../Aprendiendo-Cplusplus/06_Arrays_y_Vectores/retos/r02_mayor_menor.cpp).

**Enunciado original (C++):**

> RETO r02 - "Mayor y menor de un arreglo"
> Escribe un programa que:
> 1. Pida 5 numeros y los guarde en un arreglo int numeros[5].
> 2. Con un for recorra el arreglo y encuentre el MAYOR.
> 3. Con otro for encuentre el MENOR.
> 4. Muestre ambos.
> Pistas:
> int mayor = numeros[0];
> for (...) { if (numeros[i] > mayor) mayor = numeros[i]; }
> Haz lo mismo para el menor.

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `-4 -1 -9 -1 -3`. Última línea observada: `Menor: -9`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r02_mayor_menor.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r02_mayor_menor.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r02_mayor_menor.py#L7) | Guarda `[]` en `numeros`. |
| [8](retos/r02_mayor_menor.py#L8) | Recorre `i in range(5)`; el límite final de `range` queda fuera del recorrido. |
| [9](retos/r02_mayor_menor.py#L9) | Muestra sin cambiar de línea `"Numero: "`. |
| [10](retos/r02_mayor_menor.py#L10) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [11](retos/r02_mayor_menor.py#L11) | Ejecuta `numeros.append(numero)` con los valores disponibles en este punto. |
| [12](retos/r02_mayor_menor.py#L12) | Guarda `numeros[0]` en `mayor`. |
| [13](retos/r02_mayor_menor.py#L13) | Toma un elemento por vuelta según `for numero in numeros`. |
| [14](retos/r02_mayor_menor.py#L14) | Toma esta rama si `numero > mayor` se cumple. |
| [15](retos/r02_mayor_menor.py#L15) | Guarda `numero` en `mayor`. |
| [16](retos/r02_mayor_menor.py#L16) | Guarda `numeros[0]` en `menor`. |
| [17](retos/r02_mayor_menor.py#L17) | Toma un elemento por vuelta según `for numero in numeros`. |
| [18](retos/r02_mayor_menor.py#L18) | Toma esta rama si `numero < menor` se cumple. |
| [19](retos/r02_mayor_menor.py#L19) | Guarda `numero` en `menor`. |
| [20](retos/r02_mayor_menor.py#L20) | Imprime `f"Mayor: {mayor}"`. |
| [21](retos/r02_mayor_menor.py#L21) | Imprime `f"Menor: {menor}"`. |

## [r03_cursos_aprobados.py](retos/r03_cursos_aprobados.py)

Cuenta las notas de al menos 70 y calcula la media de todas las materias.
[Original C++](../../Aprendiendo-Cplusplus/06_Arrays_y_Vectores/retos/r03_cursos_aprobados.cpp).

**Enunciado original (C++):**

> RETO r03 - "Cursos aprobados con vector"
> Escribe un programa que:
> 1. Pida cuantas materias curso el semestre (int).
> 2. Use un std::vector para guardarlas (necesita #include <vector>).
> 3. Pida cada nota (float) y guarden en el vector con push_back.
> 4. Con un for cuente cuantas notas son >= 70 (aprobadas).
> 5. Muestre: total de materias, cantidad aprobadas y el promedio.
> Pistas: vector<float> notas; notas.push_back(nota);

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `3 95 70 45`. Última línea observada: `Promedio: 70`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r03_cursos_aprobados.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r03_cursos_aprobados.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r03_cursos_aprobados.py#L7) | Muestra sin cambiar de línea `"Cantidad de materias: "`. |
| [8](retos/r03_cursos_aprobados.py#L8) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [9](retos/r03_cursos_aprobados.py#L9) | Guarda `[]` en `notas`. |
| [10](retos/r03_cursos_aprobados.py#L10) | Recorre `i in range(cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [11](retos/r03_cursos_aprobados.py#L11) | Muestra sin cambiar de línea `"Nota: "`. |
| [12](retos/r03_cursos_aprobados.py#L12) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [13](retos/r03_cursos_aprobados.py#L13) | Ejecuta `notas.append(nota)` con los valores disponibles en este punto. |
| [14](retos/r03_cursos_aprobados.py#L14) | Guarda `0` en `aprobadas`. |
| [15](retos/r03_cursos_aprobados.py#L15) | Toma un elemento por vuelta según `for nota in notas`. |
| [16](retos/r03_cursos_aprobados.py#L16) | Toma esta rama si `nota >= 70` se cumple. |
| [17](retos/r03_cursos_aprobados.py#L17) | Añade al valor anterior de `aprobadas` la expresión `1`. |
| [18](retos/r03_cursos_aprobados.py#L18) | Imprime `f"Materias: {len(notas)}"`. |
| [19](retos/r03_cursos_aprobados.py#L19) | Imprime `f"Aprobadas: {aprobadas}"`. |
| [20](retos/r03_cursos_aprobados.py#L20) | Toma esta rama si `notas` se cumple. |
| [21](retos/r03_cursos_aprobados.py#L21) | Imprime `f"Promedio: {sum(notas) / len(notas):.6g}"`. |
| [22](retos/r03_cursos_aprobados.py#L22) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [23](retos/r03_cursos_aprobados.py#L23) | Imprime `"Sin notas para promediar"`. |
