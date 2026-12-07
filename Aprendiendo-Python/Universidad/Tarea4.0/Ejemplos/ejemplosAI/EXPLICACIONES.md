# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [ej1.py](ej1.py)

Sigue los datos desde el mensaje «Ingrese la nota» hasta «Promedio».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/ejemplosAI/ej1.cpp).

**Prueba:** comparación con C++. Entrada: `75 80 90 50`.

<a id="ej1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ej1.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="ej1-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](ej1.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](ej1.py#L5) | Guarda `4` en `TAMANO`. |
| [6](ej1.py#L6) | Guarda `[0.0] * TAMANO` en `notas`. |
| [7](ej1.py#L7) | Guarda `0` en `suma`. |
| [8](ej1.py#L8) | Guarda `0` en `i`. |
| [9](ej1.py#L9) | Guarda `0` en `i`. |
| [10](ej1.py#L10) | Repite el bloque mientras `i < TAMANO` se cumple. |
| [11](ej1.py#L11) | Muestra sin cambiar de línea `f"Ingrese la nota {i + 1}: "`. |
| [12](ej1.py#L12) | Lee el siguiente dato y lo convierte a número para `notas[i]`. |
| [13](ej1.py#L13) | Añade al valor anterior de `i` la expresión `1`. |
| [14](ej1.py#L14) | Imprime `"\nNotas ingresadas:"`. |
| [15](ej1.py#L15) | Guarda `0` en `i`. |
| [16](ej1.py#L16) | Repite el bloque mientras `i < TAMANO` se cumple. |
| [17](ej1.py#L17) | Imprime `f"{notas[i]:.6g}"`. |
| [18](ej1.py#L18) | Añade al valor anterior de `suma` la expresión `notas[i]`. |
| [19](ej1.py#L19) | Añade al valor anterior de `i` la expresión `1`. |
| [20](ej1.py#L20) | Imprime `f"Promedio: {suma / TAMANO:.6g}"`. |
| [21](ej1.py#L21) | Termina aquí la función y devuelve `0`. |

<a id="ej1-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](ej1.py#L23) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [24](ej1.py#L24) | Termina aquí la función y devuelve `next(palabras)`. |
| [26](ej1.py#L26) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="ej1-l28"></a>

| Línea | Qué hace |
|---:|---|
| [28](ej1.py#L28) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [29](ej1.py#L29) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [ej2.py](ej2.py)

Sigue los datos desde el mensaje «Cantidad de numeros» hasta «El numero mayor es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/ejemplosAI/ej2.cpp).

**Prueba:** comparación con C++. Entrada: `3 4 9 5`.

<a id="ej2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ej2.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="ej2-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](ej2.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](ej2.py#L5) | Guarda `[]` en `numeros`. |
| [6](ej2.py#L6) | Guarda `0` en `cantidad`. |
| [7](ej2.py#L7) | Guarda `0` en `numero`. |
| [8](ej2.py#L8) | Guarda `0` en `mayor`. |
| [9](ej2.py#L9) | Guarda `0` en `contador`. |
| [10](ej2.py#L10) | Guarda `0` en `i`. |
| [11](ej2.py#L11) | Muestra sin cambiar de línea `"Cantidad de numeros: "`. |
| [12](ej2.py#L12) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [13](ej2.py#L13) | Repite el bloque mientras `cantidad < 0` se cumple. |
| [14](ej2.py#L14) | Muestra sin cambiar de línea `"La cantidad no puede ser negativa: "`. |
| [15](ej2.py#L15) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [16](ej2.py#L16) | Guarda `0` en `contador`. |
| [17](ej2.py#L17) | Repite el bloque mientras `contador < cantidad` se cumple. |
| [18](ej2.py#L18) | Muestra sin cambiar de línea `f"Numero {contador + 1}: "`. |
| [19](ej2.py#L19) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [20](ej2.py#L20) | Ejecuta `numeros.append(numero)` con los valores disponibles en este punto. |
| [21](ej2.py#L21) | Añade al valor anterior de `contador` la expresión `1`. |
| [22](ej2.py#L22) | Toma esta rama si `len(numeros) == 0` se cumple. |
| [23](ej2.py#L23) | Imprime `"No se ingresaron numeros."`. |
| [24](ej2.py#L24) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [25](ej2.py#L25) | Guarda `numeros[0]` en `mayor`. |
| [26](ej2.py#L26) | Guarda `1` en `i`. |
| [27](ej2.py#L27) | Repite el bloque mientras `i < len(numeros)` se cumple. |
| [28](ej2.py#L28) | Toma esta rama si `numeros[i] > mayor` se cumple. |
| [29](ej2.py#L29) | Guarda `numeros[i]` en `mayor`. |
| [30](ej2.py#L30) | Añade al valor anterior de `i` la expresión `1`. |
| [31](ej2.py#L31) | Imprime `f"El numero mayor es: {mayor}"`. |
| [32](ej2.py#L32) | Termina aquí la función y devuelve `0`. |

<a id="ej2-l34"></a>

| Línea | Qué hace |
|---:|---|
| [34](ej2.py#L34) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [35](ej2.py#L35) | Termina aquí la función y devuelve `next(palabras)`. |
| [37](ej2.py#L37) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="ej2-l39"></a>

| Línea | Qué hace |
|---:|---|
| [39](ej2.py#L39) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [40](ej2.py#L40) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [ej3.py](ej3.py)

Sigue los datos desde el mensaje «Contenido final» hasta «Cantidad despues de clear».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/ejemplosAI/ej3.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ej3-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](ej3.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](ej3.py#L3) | Guarda `[]` en `numeros`. |
| [4](ej3.py#L4) | Guarda `0` en `i`. |
| [5](ej3.py#L5) | Ejecuta `numeros.append(10)` con los valores disponibles en este punto. |
| [6](ej3.py#L6) | Ejecuta `numeros.append(20)` con los valores disponibles en este punto. |
| [7](ej3.py#L7) | Ejecuta `numeros.append(30)` con los valores disponibles en este punto. |
| [9](ej3.py#L9) | Ejecuta `numeros.insert(0 + 1, 15)` con los valores disponibles en este punto. |
| [12](ej3.py#L12) | Retira `numeros[0 + 2]` de la colección. |
| [15](ej3.py#L15) | Ejecuta `numeros.pop()` con los valores disponibles en este punto. |
| [18](ej3.py#L18) | Retira `numeros[4:]` de la colección. |
| [19](ej3.py#L19) | Ejecuta `numeros.extend([99] * max(0, 4 - len(numeros)))` con los valores disponibles en este punto. |
| [22](ej3.py#L22) | Imprime `"Contenido final:"`. |
| [23](ej3.py#L23) | Guarda `0` en `i`. |
| [24](ej3.py#L24) | Repite el bloque mientras `i < len(numeros)` se cumple. |
| [25](ej3.py#L25) | Muestra sin cambiar de línea `f"{numeros[i]} "`. |
| [26](ej3.py#L26) | Añade al valor anterior de `i` la expresión `1`. |
| [27](ej3.py#L27) | Imprime `f"\nPrimero: {numeros[0]}"`. |
| [28](ej3.py#L28) | Imprime `f"Ultimo: {numeros[-1]}"`. |
| [29](ej3.py#L29) | Imprime `f"Cantidad: {len(numeros)}"`. |
| [30](ej3.py#L30) | Ejecuta `numeros.clear()` con los valores disponibles en este punto. |
| [31](ej3.py#L31) | Imprime `f"Cantidad despues de clear: {len(numeros)}"`. |
| [32](ej3.py#L32) | Termina aquí la función y devuelve `0`. |

<a id="ej3-l34"></a>

| Línea | Qué hace |
|---:|---|
| [34](ej3.py#L34) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [35](ej3.py#L35) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [ej4.py](ej4.py)

Sigue los datos desde el mensaje «Numeros multiplicados por dos».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/ejemplosAI/ej4.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ej4-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](ej4.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](ej4.py#L3) | Guarda `[]` en `numeros`. |
| [4](ej4.py#L4) | Guarda `0` en `iter`. |
| [5](ej4.py#L5) | Ejecuta `numeros.append(5)` con los valores disponibles en este punto. |
| [6](ej4.py#L6) | Ejecuta `numeros.append(10)` con los valores disponibles en este punto. |
| [7](ej4.py#L7) | Ejecuta `numeros.append(15)` con los valores disponibles en este punto. |
| [8](ej4.py#L8) | Guarda `0` en `iter`. |
| [9](ej4.py#L9) | Repite el bloque mientras `iter != len(numeros)` se cumple. |
| [10](ej4.py#L10) | Guarda `numeros[iter] * 2` en `numeros[iter]`. |
| [11](ej4.py#L11) | Añade al valor anterior de `iter` la expresión `1`. |
| [12](ej4.py#L12) | Imprime `"Numeros multiplicados por dos:"`. |
| [13](ej4.py#L13) | Guarda `0` en `iter`. |
| [14](ej4.py#L14) | Repite el bloque mientras `iter != len(numeros)` se cumple. |
| [15](ej4.py#L15) | Imprime `f"{numeros[iter]}"`. |
| [16](ej4.py#L16) | Añade al valor anterior de `iter` la expresión `1`. |
| [17](ej4.py#L17) | Termina aquí la función y devuelve `0`. |

<a id="ej4-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](ej4.py#L19) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [20](ej4.py#L20) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [ej5.py](ej5.py)

Sigue los datos desde el mensaje «Estudiante» hasta «Estudiante con la nota mayor».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/ejemplosAI/ej5.cpp).

**Prueba:** comparación con C++. Entrada: `10 ↵ Ana Ruiz ↵ 80 ↵ 20 ↵ Luis Paz ↵ 60 ↵ 30 ↵ Sol Gil ↵ 100`.

<a id="ej5-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ej5.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](ej5.py#L3) | Carga `import copy` para usar sus funciones o tipos en este archivo. |
| [4](ej5.py#L4) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [6](ej5.py#L6) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="ej5-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](ej5.py#L7) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](ej5.py#L8) | Guarda `""` en `str`. |
| [9](ej5.py#L9) | Guarda `""` en `str`. |
| [10](ej5.py#L10) | Guarda `0.0` en `float`. |

<a id="ej5-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](ej5.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](ej5.py#L13) | Guarda `[]` en `estudiantes`. |
| [14](ej5.py#L14) | Guarda `Estudiante()` en `estudiante`. |
| [15](ej5.py#L15) | Guarda `3` en `CANTIDAD`. |
| [16](ej5.py#L16) | Guarda `0` en `i`. |
| [17](ej5.py#L17) | Guarda `0` en `posicionMayor`. |
| [18](ej5.py#L18) | Guarda `0` en `i`. |
| [19](ej5.py#L19) | Repite el bloque mientras `i < CANTIDAD` se cumple. |
| [20](ej5.py#L20) | Imprime `f"\nEstudiante {i + 1}"`. |
| [21](ej5.py#L21) | Muestra sin cambiar de línea `"Matricula: "`. |
| [22](ej5.py#L22) | Lee una línea completa para `estudiante.matricula`. |
| [23](ej5.py#L23) | Muestra sin cambiar de línea `"Nombre: "`. |
| [24](ej5.py#L24) | Lee una línea completa para `estudiante.nombre`. |
| [25](ej5.py#L25) | Muestra sin cambiar de línea `"Nota: "`. |
| [26](ej5.py#L26) | Lee el siguiente dato y lo convierte a número para `estudiante.nota`. |
| [27](ej5.py#L27) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [28](ej5.py#L28) | Ejecuta `estudiantes.append(copy.deepcopy(estudiante))` con los valores disponibles en este punto. |
| [29](ej5.py#L29) | Añade al valor anterior de `i` la expresión `1`. |
| [30](ej5.py#L30) | Imprime `"\nMatricula \| Nombre \| Nota"`. |
| [31](ej5.py#L31) | Guarda `0` en `i`. |
| [32](ej5.py#L32) | Repite el bloque mientras `i < len(estudiantes)` se cumple. |
| [33](ej5.py#L33) | Imprime `f"{estudiantes[i].matricula} \| {estudiantes[i].nombre} \| {estudiantes[i].nota:.6g}"`. |
| [34](ej5.py#L34) | Toma esta rama si `estudiantes[i].nota > estudiantes[posicionMayor].nota` se cumple. |
| [35](ej5.py#L35) | Guarda `i` en `posicionMayor`. |
| [36](ej5.py#L36) | Añade al valor anterior de `i` la expresión `1`. |
| [37](ej5.py#L37) | Imprime `"\nEstudiante con la nota mayor:"`. |
| [38](ej5.py#L38) | Imprime `f"{estudiantes[posicionMayor].nombre}"`. |
| [39](ej5.py#L39) | Imprime `f"Nota: {estudiantes[posicionMayor].nota:.6g}"`. |
| [40](ej5.py#L40) | Termina aquí la función y devuelve `0`. |
| [43](ej5.py#L43) | Guarda `""` en `pendiente`. |

Líneas [45–51](ej5.py#L45): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [52–59](ej5.py#L52): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [60–69](ej5.py#L60): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [70–76](ej5.py#L70): `def leer_linea_consola():`. Las instrucciones se repiten en [vect9.py, desde la línea 135](../Ejemplos-Vectores/vect9.py#L135); [leer la explicación línea por línea](../Ejemplos-Vectores/EXPLICACIONES.md#vect9-l135).

<a id="ej5-l77"></a>

| Línea | Qué hace |
|---:|---|
| [77](ej5.py#L77) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [78](ej5.py#L78) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [ej6.py](ej6.py)

Sigue los datos desde el mensaje «Valor de fila» hasta «| Suma».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/ejemplosAI/ej6.cpp).

**Prueba:** comparación con C++. Entrada: `1 2 3 4 5 6`.

<a id="ej6-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ej6.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="ej6-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](ej6.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](ej6.py#L5) | Guarda `2` en `FILAS`. |
| [6](ej6.py#L6) | Guarda `3` en `COLUMNAS`. |
| [7](ej6.py#L7) | Guarda `[[0.0] * COLUMNAS for _ in range(FILAS)]` en `tabla`. |
| [8](ej6.py#L8) | Guarda `0.0` en `sumaFila`. |
| [9](ej6.py#L9) | Guarda `0` en `fila`. |
| [10](ej6.py#L10) | Guarda `0` en `columna`. |
| [11](ej6.py#L11) | Guarda `0` en `fila`. |
| [12](ej6.py#L12) | Repite el bloque mientras `fila < FILAS` se cumple. |
| [13](ej6.py#L13) | Guarda `0` en `columna`. |
| [14](ej6.py#L14) | Repite el bloque mientras `columna < COLUMNAS` se cumple. |
| [15](ej6.py#L15) | Muestra sin cambiar de línea `f"Valor de fila {fila + 1}, columna {columna + 1}: "`. |
| [16](ej6.py#L16) | Lee el siguiente dato y lo convierte a número para `tabla[fila][columna]`. |
| [17](ej6.py#L17) | Añade al valor anterior de `columna` la expresión `1`. |
| [18](ej6.py#L18) | Añade al valor anterior de `fila` la expresión `1`. |
| [19](ej6.py#L19) | Imprime `"\nTabla y suma de cada fila:"`. |
| [20](ej6.py#L20) | Guarda `0` en `fila`. |
| [21](ej6.py#L21) | Repite el bloque mientras `fila < FILAS` se cumple. |
| [22](ej6.py#L22) | Guarda `0` en `sumaFila`. |
| [23](ej6.py#L23) | Guarda `0` en `columna`. |
| [24](ej6.py#L24) | Repite el bloque mientras `columna < COLUMNAS` se cumple. |
| [25](ej6.py#L25) | Muestra sin cambiar de línea `f"{tabla[fila][columna]:.6g} "`. |
| [26](ej6.py#L26) | Añade al valor anterior de `sumaFila` la expresión `tabla[fila][columna]`. |
| [27](ej6.py#L27) | Añade al valor anterior de `columna` la expresión `1`. |
| [28](ej6.py#L28) | Imprime `f"\| Suma: {sumaFila:.6g}"`. |
| [29](ej6.py#L29) | Añade al valor anterior de `fila` la expresión `1`. |
| [30](ej6.py#L30) | Termina aquí la función y devuelve `0`. |

<a id="ej6-l32"></a>

| Línea | Qué hace |
|---:|---|
| [32](ej6.py#L32) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [33](ej6.py#L33) | Termina aquí la función y devuelve `next(palabras)`. |
| [35](ej6.py#L35) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="ej6-l37"></a>

| Línea | Qué hace |
|---:|---|
| [37](ej6.py#L37) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [38](ej6.py#L38) | Ejecuta el programa principal y entrega su código de salida al sistema. |
