# Arreglos y vectores: lectura de los programas en C#

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [arreglo_notas.cs](ejemplos/arreglo_notas.cs)

La posición cero contiene la primera nota.
[Original C++](../../Aprendiendo-Cplusplus/06_Arrays_y_Vectores/ejemplos/arreglo_notas.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Nota 4: 6`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/arreglo_notas.cs#L2) | Habilita los tipos de `System`. |
| [4](ejemplos/arreglo_notas.cs#L4) | Guarda `{ 8, 9, 7, 6 }` en `notas`. |
| [5](ejemplos/arreglo_notas.cs#L5) | Imprime `$"Nota 1: {notas[0]}"`. |
| [6](ejemplos/arreglo_notas.cs#L6) | Imprime `$"Nota 2: {notas[1]}"`. |
| [7](ejemplos/arreglo_notas.cs#L7) | Imprime `$"Nota 3: {notas[2]}"`. |
| [8](ejemplos/arreglo_notas.cs#L8) | Imprime `$"Nota 4: {notas[3]}"`. |

## [arreglo_y_for.cs](ejemplos/arreglo_y_for.cs)

Guarda cuatro notas por índice y acumula su suma para obtener el promedio.
[Original C++](../../Aprendiendo-Cplusplus/06_Arrays_y_Vectores/ejemplos/arreglo_y_for.cpp).

**Comprobación:** salida cotejada con C++. Entrada: `70 82 91 100`. Última línea observada: `Promedio: 85.75`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/arreglo_y_for.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/arreglo_y_for.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](ejemplos/arreglo_y_for.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](ejemplos/arreglo_y_for.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](ejemplos/arreglo_y_for.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](ejemplos/arreglo_y_for.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](ejemplos/arreglo_y_for.cs#L12) | Lee una línea completa para `linea`. |
| [13](ejemplos/arreglo_y_for.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](ejemplos/arreglo_y_for.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](ejemplos/arreglo_y_for.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](ejemplos/arreglo_y_for.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](ejemplos/arreglo_y_for.cs#L21) | Guarda `4` en `TOTAL`. |
| [22](ejemplos/arreglo_y_for.cs#L22) | Guarda `new float[TOTAL]` en `notas`. |
| [23](ejemplos/arreglo_y_for.cs#L23) | Guarda `0` en `suma`. |
| [24](ejemplos/arreglo_y_for.cs#L24) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < TOTAL; i++`. |
| [26](ejemplos/arreglo_y_for.cs#L26) | Muestra sin cambiar de línea `$"Nota {i + 1}: "`. |
| [27](ejemplos/arreglo_y_for.cs#L27) | Lee el siguiente dato y lo convierte a número para `notas[i]`. |
| [28](ejemplos/arreglo_y_for.cs#L28) | Añade al valor anterior de `suma` la expresión `notas[i]`. |
| [31](ejemplos/arreglo_y_for.cs#L31) | Guarda `suma / TOTAL` en `promedio`. |
| [32](ejemplos/arreglo_y_for.cs#L32) | Imprime `"\n--- Notas ---"`. |
| [33](ejemplos/arreglo_y_for.cs#L33) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < TOTAL; i++`. |
| [35](ejemplos/arreglo_y_for.cs#L35) | Imprime `$"Nota {i + 1}: {notas[i]:g6}"`. |
| [37](ejemplos/arreglo_y_for.cs#L37) | Imprime `$"Promedio: {promedio:g6}"`. |

## [vector_intro.cs](ejemplos/vector_intro.cs)

Una colección de tamaño variable crece al agregar cada nota.
[Original C++](../../Aprendiendo-Cplusplus/06_Arrays_y_Vectores/ejemplos/vector_intro.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Nota 3: 7.5`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/vector_intro.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/vector_intro.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](ejemplos/vector_intro.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [6](ejemplos/vector_intro.cs#L6) | Fija el punto como separador decimal en la lectura y la impresión. |
| [8](ejemplos/vector_intro.cs#L8) | Guarda `new List<float>()` en `notas`. |
| [9](ejemplos/vector_intro.cs#L9) | Ejecuta `notas.Add(8.5f)` con los valores disponibles en este punto. |
| [10](ejemplos/vector_intro.cs#L10) | Ejecuta `notas.Add(9.0f)` con los valores disponibles en este punto. |
| [11](ejemplos/vector_intro.cs#L11) | Ejecuta `notas.Add(7.5f)` con los valores disponibles en este punto. |
| [12](ejemplos/vector_intro.cs#L12) | Imprime `$"Cantidad de notas: {notas.Count}"`. |
| [13](ejemplos/vector_intro.cs#L13) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < notas.Count; i++`. |
| [14](ejemplos/vector_intro.cs#L14) | Imprime `$"Nota {i + 1}: {notas[i]:g6}"`. |
| [15](ejemplos/vector_intro.cs#L15) | Toma esta rama si `notas.Count == 0` se cumple. |
| [16](ejemplos/vector_intro.cs#L16) | Imprime `"No hay notas"`. |

## [r01_calculadora_semestre.cs](retos/r01_calculadora_semestre.cs)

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
| [2](retos/r01_calculadora_semestre.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r01_calculadora_semestre.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](retos/r01_calculadora_semestre.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](retos/r01_calculadora_semestre.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](retos/r01_calculadora_semestre.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](retos/r01_calculadora_semestre.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](retos/r01_calculadora_semestre.cs#L12) | Lee una línea completa para `linea`. |
| [13](retos/r01_calculadora_semestre.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](retos/r01_calculadora_semestre.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](retos/r01_calculadora_semestre.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](retos/r01_calculadora_semestre.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](retos/r01_calculadora_semestre.cs#L21) | Guarda `4` en `TOTAL`. |
| [22](retos/r01_calculadora_semestre.cs#L22) | Guarda `new float[TOTAL]` en `notas`. |
| [23](retos/r01_calculadora_semestre.cs#L23) | Guarda `0` en `suma`. |
| [24](retos/r01_calculadora_semestre.cs#L24) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < TOTAL; i++`. |
| [26](retos/r01_calculadora_semestre.cs#L26) | Muestra sin cambiar de línea `$"Ingrese la calificacion de la materia {i + 1}: "`. |
| [27](retos/r01_calculadora_semestre.cs#L27) | Lee el siguiente dato y lo convierte a número para `notas[i]`. |
| [28](retos/r01_calculadora_semestre.cs#L28) | Añade al valor anterior de `suma` la expresión `notas[i]`. |
| [31](retos/r01_calculadora_semestre.cs#L31) | Guarda `suma / TOTAL` en `promedio`. |
| [32](retos/r01_calculadora_semestre.cs#L32) | Imprime `"\n--- Notas del semestre ---"`. |
| [33](retos/r01_calculadora_semestre.cs#L33) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < TOTAL; i++`. |
| [35](retos/r01_calculadora_semestre.cs#L35) | Imprime `$"Materia {i + 1}: {notas[i]:g6}"`. |
| [37](retos/r01_calculadora_semestre.cs#L37) | Imprime `$"Promedio final: {promedio:g6}"`. |
| [38](retos/r01_calculadora_semestre.cs#L38) | Declara `char letra` para usar ese dato con el tipo indicado. |
| [39](retos/r01_calculadora_semestre.cs#L39) | Toma esta rama si `(promedio >= 90) letra = 'A'` se cumple. |
| [40](retos/r01_calculadora_semestre.cs#L40) | Toma esta rama si `if (promedio >= 80) letra = 'B'` se cumple. |
| [41](retos/r01_calculadora_semestre.cs#L41) | Toma esta rama si `if (promedio >= 70) letra = 'C'` se cumple. |
| [42](retos/r01_calculadora_semestre.cs#L42) | Guarda `'F'` en `letra`. |
| [43](retos/r01_calculadora_semestre.cs#L43) | Imprime `$"Calificacion: {letra}"`. |

## [r02_mayor_menor.cs](retos/r02_mayor_menor.cs)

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
| [2](retos/r02_mayor_menor.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r02_mayor_menor.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [6](retos/r02_mayor_menor.cs#L6) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [7](retos/r02_mayor_menor.cs#L7) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](retos/r02_mayor_menor.cs#L9) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [11](retos/r02_mayor_menor.cs#L11) | Lee una línea completa para `linea`. |
| [12](retos/r02_mayor_menor.cs#L12) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [13](retos/r02_mayor_menor.cs#L13) | Guarda la palabra al final de la cola para una lectura posterior. |
| [15](retos/r02_mayor_menor.cs#L15) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [18](retos/r02_mayor_menor.cs#L18) | Guarda `new int[5]` en `numeros`. |
| [19](retos/r02_mayor_menor.cs#L19) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < numeros.Length; i++`. |
| [21](retos/r02_mayor_menor.cs#L21) | Muestra sin cambiar de línea `"Numero: "`. |
| [22](retos/r02_mayor_menor.cs#L22) | Lee el siguiente dato y lo convierte a número para `numeros[i]`. |
| [24](retos/r02_mayor_menor.cs#L24) | Guarda `numeros[0]` en `mayor`. |
| [25](retos/r02_mayor_menor.cs#L25) | Toma un elemento por vuelta según `foreach (int numero in numeros)`. |
| [26](retos/r02_mayor_menor.cs#L26) | Toma esta rama si `(numero > mayor) mayor = numero` se cumple. |
| [27](retos/r02_mayor_menor.cs#L27) | Guarda `numeros[0]` en `menor`. |
| [28](retos/r02_mayor_menor.cs#L28) | Toma un elemento por vuelta según `foreach (int numero in numeros)`. |
| [29](retos/r02_mayor_menor.cs#L29) | Toma esta rama si `(numero < menor) menor = numero` se cumple. |
| [30](retos/r02_mayor_menor.cs#L30) | Imprime `$"Mayor: {mayor}"`. |
| [31](retos/r02_mayor_menor.cs#L31) | Imprime `$"Menor: {menor}"`. |

## [r03_cursos_aprobados.cs](retos/r03_cursos_aprobados.cs)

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
| [2](retos/r03_cursos_aprobados.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r03_cursos_aprobados.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [4](retos/r03_cursos_aprobados.cs#L4) | Habilita los tipos de `System.Globalization`. |
| [7](retos/r03_cursos_aprobados.cs#L7) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [8](retos/r03_cursos_aprobados.cs#L8) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](retos/r03_cursos_aprobados.cs#L10) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [12](retos/r03_cursos_aprobados.cs#L12) | Lee una línea completa para `linea`. |
| [13](retos/r03_cursos_aprobados.cs#L13) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [14](retos/r03_cursos_aprobados.cs#L14) | Guarda la palabra al final de la cola para una lectura posterior. |
| [16](retos/r03_cursos_aprobados.cs#L16) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [19](retos/r03_cursos_aprobados.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](retos/r03_cursos_aprobados.cs#L21) | Muestra sin cambiar de línea `"Cantidad de materias: "`. |
| [22](retos/r03_cursos_aprobados.cs#L22) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [23](retos/r03_cursos_aprobados.cs#L23) | Guarda `new List<float>()` en `notas`. |
| [24](retos/r03_cursos_aprobados.cs#L24) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [26](retos/r03_cursos_aprobados.cs#L26) | Muestra sin cambiar de línea `"Nota: "`. |
| [27](retos/r03_cursos_aprobados.cs#L27) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [28](retos/r03_cursos_aprobados.cs#L28) | Ejecuta `notas.Add(nota)` con los valores disponibles en este punto. |
| [30](retos/r03_cursos_aprobados.cs#L30) | Guarda `0` en `aprobadas`. |
| [31](retos/r03_cursos_aprobados.cs#L31) | Guarda `0` en `suma`. |
| [32](retos/r03_cursos_aprobados.cs#L32) | Toma un elemento por vuelta según `foreach (float nota in notas)`. |
| [34](retos/r03_cursos_aprobados.cs#L34) | Añade al valor anterior de `suma` la expresión `nota`. |
| [35](retos/r03_cursos_aprobados.cs#L35) | Toma esta rama si `(nota >= 70) aprobadas++` se cumple. |
| [37](retos/r03_cursos_aprobados.cs#L37) | Imprime `$"Materias: {notas.Count}"`. |
| [38](retos/r03_cursos_aprobados.cs#L38) | Imprime `$"Aprobadas: {aprobadas}"`. |
| [39](retos/r03_cursos_aprobados.cs#L39) | Toma esta rama si `notas.Count > 0` se cumple. |
| [40](retos/r03_cursos_aprobados.cs#L40) | Imprime `$"Promedio: {suma / notas.Count:g6}"`. |
| [41](retos/r03_cursos_aprobados.cs#L41) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [42](retos/r03_cursos_aprobados.cs#L42) | Imprime `"Sin notas para promediar"`. |
