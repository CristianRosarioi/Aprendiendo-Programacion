# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [u6ej01.py](u6ej01.py)

Sigue los datos desde el mensaje «El valor de x es» hasta «Ahora el valor de x es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej01.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej01-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej01.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u6ej01.py#L3) | Guarda `[25]` en `x`. |
| [4](u6ej01.py#L4) | Guarda `[]` en `ptr`. |
| [5](u6ej01.py#L5) | Guarda `x` en `ptr`. |
| [6](u6ej01.py#L6) | Imprime `f"El valor de x es: {x[0]}\nLa direccion de memoria de x es: x[{0}]\nEl valor al que apunta ptr es: {ptr[0]}"`. |
| [7](u6ej01.py#L7) | Guarda `1974` en `ptr[0]`. |
| [8](u6ej01.py#L8) | Imprime `f"\nAhora el valor de x es: {x[0]}\nEl valor al que apunta ptr es: {ptr[0]}\nY la direccion es: x[{0}]"`. |
| [9](u6ej01.py#L9) | Termina aquí la función y devuelve `0`. |

<a id="u6ej01-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u6ej01.py#L11) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [12](u6ej01.py#L12) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej02.py](u6ej02.py)

Sigue los datos desde el mensaje «umeros[».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej02.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej02-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej02.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u6ej02.py#L3) | Guarda `[10, 20, 30, 40, 50]` en `numeros`. |
| [4](u6ej02.py#L4) | Recorre `i in range(0, 5)`; el límite final de `range` queda fuera del recorrido. |
| [6](u6ej02.py#L6) | Imprime `f"numeros[{i}]  {numeros[i]}  ==> [numeros[{i}]]"`. |
| [7](u6ej02.py#L7) | Termina aquí la función y devuelve `0`. |

<a id="u6ej02-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](u6ej02.py#L9) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [10](u6ej02.py#L10) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej03.py](u6ej03.py)

Sigue los datos desde el mensaje «Contenido del arreglo -numeros» hasta «Despliega el contenido del arreglo desde».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej03.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej03-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej03.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u6ej03.py#L3) | Guarda `8` en `SIZE`. |
| [4](u6ej03.py#L4) | Guarda `[5, 10, 15, 20, 25, 30, 35, 40]` en `numeros`. |
| [5](u6ej03.py#L5) | Guarda `[]` en `numPtr`. |
| [6](u6ej03.py#L6) | Guarda `0` en `indiceNumPtr`. |
| [7](u6ej03.py#L7) | Guarda `0` en `contador`. |
| [8](u6ej03.py#L8) | Guarda `0` en `indiceNumPtr`. |
| [9](u6ej03.py#L9) | Guarda `numeros` en `numPtr`. |
| [10](u6ej03.py#L10) | Muestra sin cambiar de línea `"Contenido del arreglo -numeros-\n"`. |
| [11](u6ej03.py#L11) | Guarda `0` en `contador`. |
| [12](u6ej03.py#L12) | Repite el bloque mientras `contador < SIZE` se cumple. |
| [13](u6ej03.py#L13) | Muestra sin cambiar de línea `f"{numPtr[indiceNumPtr]}  "`. |
| [14](u6ej03.py#L14) | Añade al valor anterior de `indiceNumPtr` la expresión `1`. |
| [15](u6ej03.py#L15) | Añade al valor anterior de `contador` la expresión `1`. |
| [16](u6ej03.py#L16) | Muestra sin cambiar de línea `"\n\nDespliega el contenido del arreglo desde\nel ultimo elemento hasta el primero:\n"`. |
| [17](u6ej03.py#L17) | Guarda `0` en `contador`. |
| [18](u6ej03.py#L18) | Repite el bloque mientras `contador < SIZE` se cumple. |
| [19](u6ej03.py#L19) | Resta del valor anterior de `indiceNumPtr` la expresión `1`. |
| [20](u6ej03.py#L20) | Muestra sin cambiar de línea `f"{numPtr[indiceNumPtr]}  "`. |
| [21](u6ej03.py#L21) | Añade al valor anterior de `contador` la expresión `1`. |
| [22](u6ej03.py#L22) | Termina aquí la función y devuelve `0`. |

<a id="u6ej03-l24"></a>

| Línea | Qué hace |
|---:|---|
| [24](u6ej03.py#L24) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [25](u6ej03.py#L25) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej04.py](u6ej04.py)

Sigue los datos desde el mensaje «Direccion de memoria en ptrNum1» hasta «El valor al que apunta ptrNum1 es». Las ubicaciones se muestran como etiquetas de variable e índice.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej04.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej04-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej04.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u6ej04.py#L3) | Guarda `[-10, 38, 95, 1, -17, 22, 33, 85]` en `numeros`. |
| [4](u6ej04.py#L4) | Guarda `numeros` en `ptrNum1`. |
| [5](u6ej04.py#L5) | Guarda `4` en `indicePtrNum1`. |
| [7](u6ej04.py#L7) | Guarda `numeros` en `ptrNum2`. |
| [8](u6ej04.py#L8) | Guarda `2` en `indicePtrNum2`. |
| [10](u6ej04.py#L10) | Imprime `f"\nDireccion de memoria en ptrNum1: numeros[{indicePtrNum1}]\nDireccion de memoria en ptrNum2: numeros[{…`. |
| [11](u6ej04.py#L11) | Toma esta rama si `indicePtrNum1 > indicePtrNum2` se cumple. |
| [12](u6ej04.py#L12) | Imprime `"ptrNum1 es mayor que ptrNum2"`. |
| [13](u6ej04.py#L13) | Toma esta rama si `indicePtrNum1 < indicePtrNum2` se cumple. |
| [14](u6ej04.py#L14) | Imprime `"ptrNum1 es menor que ptrNum2"`. |
| [15](u6ej04.py#L15) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [16](u6ej04.py#L16) | Imprime `"ptrNum1 es igual que ptrNum2"`. |
| [17](u6ej04.py#L17) | Imprime `f"\nEl valor al que apunta ptrNum1 es: {ptrNum1[indicePtrNum1]}\nEl valor al que apunta ptrNum2 es: {ptrN…`. |
| [18](u6ej04.py#L18) | Termina aquí la función y devuelve `0`. |

<a id="u6ej04-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](u6ej04.py#L20) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [21](u6ej04.py#L21) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej05.py](u6ej05.py)

Sigue leeNumero, duplicaValor en el programa y observa la salida «Ese valor duplicado es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej05.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej05-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej05.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u6ej05-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u6ej05.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u6ej05.py#L5) | Guarda `[0]` en `numero`. |
| [7](u6ej05.py#L7) | Ejecuta `leeNumero(numero)` con los valores disponibles en este punto. |
| [9](u6ej05.py#L9) | Ejecuta `duplicaValor(numero)` con los valores disponibles en este punto. |
| [11](u6ej05.py#L11) | Imprime `f"Ese valor duplicado es {numero[0]}"`. |
| [12](u6ej05.py#L12) | Termina aquí la función y devuelve `0`. |

<a id="u6ej05-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](u6ej05.py#L14) | Define `leeNumero` con los parámetros `pedir`. El cuerpo se ejecuta al invocarla. |
| [15](u6ej05.py#L15) | Muestra sin cambiar de línea `"Entre un numero entero: "`. |
| [16](u6ej05.py#L16) | Lee el siguiente dato y lo convierte a número para `pedir[0]`. |

<a id="u6ej05-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](u6ej05.py#L18) | Define `duplicaValor` con los parámetros `val`. El cuerpo se ejecuta al invocarla. |
| [19](u6ej05.py#L19) | Multiplica el valor de `val[0]` usando `2`. |

<a id="u6ej05-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](u6ej05.py#L21) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [22](u6ej05.py#L22) | Termina aquí la función y devuelve `next(palabras)`. |
| [24](u6ej05.py#L24) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u6ej05-l26"></a>

| Línea | Qué hace |
|---:|---|
| [26](u6ej05.py#L26) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [27](u6ej05.py#L27) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej06.py](u6ej06.py)

Sigue leeVentas, totalVentas en el programa y observa la salida «Las ventas totales del ano so».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej06.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej06-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej06.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u6ej06-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u6ej06.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u6ej06.py#L5) | Guarda `4` en `CANTIDAD`. |
| [6](u6ej06.py#L6) | Guarda `[0.0] * CANTIDAD` en `ventas`. |
| [7](u6ej06.py#L7) | Ejecuta `leeVentas(ventas, CANTIDAD)` con los valores disponibles en este punto. |
| [8](u6ej06.py#L8) | Imprime `f"Las ventas totales del ano son: {totalVentas(ventas, CANTIDAD):.2f}"`. |
| [9](u6ej06.py#L9) | Termina aquí la función y devuelve `0`. |

<a id="u6ej06-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u6ej06.py#L11) | Define `leeVentas` con los parámetros `arr, size`. El cuerpo se ejecuta al invocarla. |
| [12](u6ej06.py#L12) | Guarda `0` en `indiceArr`. |
| [13](u6ej06.py#L13) | Recorre `i in range(0, size)`; el límite final de `range` queda fuera del recorrido. |
| [14](u6ej06.py#L14) | Muestra sin cambiar de línea `f"Entre las ventas para el Q{(i + 1)}: "`. |
| [15](u6ej06.py#L15) | Lee el siguiente dato y lo convierte a número para `i]`. |

<a id="u6ej06-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](u6ej06.py#L18) | Define `totalVentas` con los parámetros `arr, size`. El cuerpo se ejecuta al invocarla. |
| [19](u6ej06.py#L19) | Guarda `0` en `indiceArr`. |
| [20](u6ej06.py#L20) | Guarda `0.0` en `sumaAcumulada`. |
| [21](u6ej06.py#L21) | Recorre `i in range(0, size)`; el límite final de `range` queda fuera del recorrido. |
| [22](u6ej06.py#L22) | Añade al valor anterior de `sumaAcumulada` la expresión `arr[indiceArr]`. |
| [23](u6ej06.py#L23) | Añade al valor anterior de `indiceArr` la expresión `1`. |
| [24](u6ej06.py#L24) | Termina aquí la función y devuelve `sumaAcumulada`. |

<a id="u6ej06-l26"></a>

| Línea | Qué hace |
|---:|---|
| [26](u6ej06.py#L26) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [27](u6ej06.py#L27) | Termina aquí la función y devuelve `next(palabras)`. |
| [29](u6ej06.py#L29) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u6ej06-l31"></a>

| Línea | Qué hace |
|---:|---|
| [31](u6ej06.py#L31) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [32](u6ej06.py#L32) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej07.py](u6ej07.py)

Sigue los datos desde el mensaje «*ptr2» hasta «*ptr3».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej07.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej07-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej07.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u6ej07.py#L3) | Guarda `[22]` en `valor`. |
| [4](u6ej07.py#L4) | Guarda `[33]` en `valor2`. |
| [5](u6ej07.py#L5) | Guarda `[44]` en `valor3`. |
| [6](u6ej07.py#L6) | Guarda `valor2` en `ptr`. |
| [12](u6ej07.py#L12) | Guarda `valor[0]` en `ptr[0]`. |
| [13](u6ej07.py#L13) | Guarda `valor2` en `ptr2`. |
| [19](u6ej07.py#L19) | Guarda `valor` en `ptr2`. |
| [20](u6ej07.py#L20) | Guarda `valor3` en `ptr3`. |
| [26](u6ej07.py#L26) | Imprime `f"ptr = valor2[{0}]"`. |
| [27](u6ej07.py#L27) | Imprime `f"*ptr = {ptr[0]}"`. |
| [28](u6ej07.py#L28) | Imprime `f"ptr2 = valor[{0}]"`. |
| [29](u6ej07.py#L29) | Imprime `f"*ptr2 = {ptr2[0]}"`. |
| [30](u6ej07.py#L30) | Imprime `f"ptr3 = valor3[{0}]"`. |
| [31](u6ej07.py#L31) | Imprime `f"*ptr3 = {ptr3[0]}"`. |
| [32](u6ej07.py#L32) | Guarda `[2, 4, 5]` en `arreglo`. |
| [33](u6ej07.py#L33) | Imprime `f"arreglo[{0}]"`. |
| [34](u6ej07.py#L34) | Imprime `f"{arreglo[0]}"`. |
| [35](u6ej07.py#L35) | Imprime `f"{arreglo[0]}"`. |
| [36](u6ej07.py#L36) | Imprime `f"{arreglo[1]}"`. |
| [37](u6ej07.py#L37) | Imprime `f"{arreglo[0] + 1}"`. |
| [38](u6ej07.py#L38) | Termina aquí la función y devuelve `0`. |

<a id="u6ej07-l40"></a>

| Línea | Qué hace |
|---:|---|
| [40](u6ej07.py#L40) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [41](u6ej07.py#L41) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej08.py](u6ej08.py)

Sigue los datos desde el mensaje «Cuantos dias de venta desea procesar?» hasta «Venta promedio: RD$».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej08.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej08-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej08.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u6ej08-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u6ej08.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u6ej08.py#L5) | Guarda `[]` en `ventas`. |
| [6](u6ej08.py#L6) | Guarda `0` en `indiceVentas`. |
| [7](u6ej08.py#L7) | Guarda `0.0` en `total`. |
| [8](u6ej08.py#L8) | Guarda `0.0` en `promedio`. |
| [10](u6ej08.py#L10) | Guarda `0` en `numDias`. |
| [11](u6ej08.py#L11) | Guarda `0` en `contador`. |
| [14](u6ej08.py#L14) | Muestra sin cambiar de línea `"Cuantos dias de venta desea procesar? "`. |
| [15](u6ej08.py#L15) | Lee el siguiente dato y lo convierte a número para `numDias`. |
| [18](u6ej08.py#L18) | Guarda `[0.0] * (numDias)` en `ventas`. |
| [20](u6ej08.py#L20) | Guarda `0` en `contador`. |
| [21](u6ej08.py#L21) | Repite el bloque mientras `contador < numDias` se cumple. |
| [22](u6ej08.py#L22) | Muestra sin cambiar de línea `f"Dia {(contador + 1)}: "`. |
| [23](u6ej08.py#L23) | Lee el siguiente dato y lo convierte a número para `contador]`. |
| [24](u6ej08.py#L24) | Añade al valor anterior de `contador` la expresión `1`. |
| [26](u6ej08.py#L26) | Guarda `0` en `contador`. |
| [27](u6ej08.py#L27) | Repite el bloque mientras `contador < numDias` se cumple. |
| [28](u6ej08.py#L28) | Añade al valor anterior de `total` la expresión `ventas[indiceVentas + contador]`. |
| [31](u6ej08.py#L31) | Añade al valor anterior de `contador` la expresión `1`. |
| [33](u6ej08.py#L33) | Guarda `total / numDias` en `promedio`. |
| [35](u6ej08.py#L35) | Imprime `f"\n\nVentas totales: RD${total:.2f}"`. |
| [36](u6ej08.py#L36) | Imprime `f"Venta promedio: RD${promedio:.2f}"`. |
| [39](u6ej08.py#L39) | Guarda `[]` en `ventas`. |
| [41](u6ej08.py#L41) | Termina aquí la función y devuelve `0`. |

<a id="u6ej08-l43"></a>

| Línea | Qué hace |
|---:|---|
| [43](u6ej08.py#L43) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [44](u6ej08.py#L44) | Termina aquí la función y devuelve `next(palabras)`. |
| [46](u6ej08.py#L46) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u6ej08-l48"></a>

| Línea | Qué hace |
|---:|---|
| [48](u6ej08.py#L48) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [49](u6ej08.py#L49) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej09.py](u6ej09.py)

Sigue imprimeArreglo en el programa y observa la salida «Aqui esta el contenido de los arreglos originales».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej09.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej09-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej09.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [4](u6ej09.py#L4) | Guarda `5` en `SIZE1`. |
| [5](u6ej09.py#L5) | Guarda `7` en `SIZE2`. |
| [6](u6ej09.py#L6) | Guarda `10` en `SIZE3`. |
| [8](u6ej09.py#L8) | Guarda `[100, 200, 300, 400, 500]` en `array1`. |
| [9](u6ej09.py#L9) | Guarda `[10, 20, 30, 40, 50, 60, 70]` en `array2`. |
| [10](u6ej09.py#L10) | Guarda `[1, 2, 3, 4, 5, 6, 7, 8, 9, 10]` en `array3`. |
| [12](u6ej09.py#L12) | Guarda `[]` en `dup1`. |
| [13](u6ej09.py#L13) | Guarda `[]` en `dup2`. |
| [14](u6ej09.py#L14) | Guarda `[]` en `dup3`. |
| [16](u6ej09.py#L16) | Guarda `duplicaArreglo(array1, SIZE1)` en `dup1`. |
| [17](u6ej09.py#L17) | Guarda `duplicaArreglo(array2, SIZE2)` en `dup2`. |
| [18](u6ej09.py#L18) | Guarda `duplicaArreglo(array3, SIZE3)` en `dup3`. |
| [20](u6ej09.py#L20) | Muestra sin cambiar de línea `"Aqui esta el contenido de los arreglos originales:\n"`. |
| [21](u6ej09.py#L21) | Ejecuta `imprimeArreglo(array1, SIZE1)` con los valores disponibles en este punto. |
| [22](u6ej09.py#L22) | Ejecuta `imprimeArreglo(array2, SIZE2)` con los valores disponibles en este punto. |
| [23](u6ej09.py#L23) | Ejecuta `imprimeArreglo(array3, SIZE3)` con los valores disponibles en este punto. |
| [25](u6ej09.py#L25) | Muestra sin cambiar de línea `"\nAqui esta el contenido de los nuevos arreglos:\n"`. |
| [26](u6ej09.py#L26) | Ejecuta `imprimeArreglo(dup1, SIZE1)` con los valores disponibles en este punto. |
| [27](u6ej09.py#L27) | Ejecuta `imprimeArreglo(dup2, SIZE2)` con los valores disponibles en este punto. |
| [28](u6ej09.py#L28) | Ejecuta `imprimeArreglo(dup3, SIZE3)` con los valores disponibles en este punto. |
| [33](u6ej09.py#L33) | Guarda `[]` en `dup1`. |
| [34](u6ej09.py#L34) | Guarda `[]` en `dup2`. |
| [35](u6ej09.py#L35) | Guarda `[]` en `dup3`. |
| [36](u6ej09.py#L36) | Termina aquí la función y devuelve `0`. |

<a id="u6ej09-l38"></a>

| Línea | Qué hace |
|---:|---|
| [38](u6ej09.py#L38) | Define `duplicaArreglo` con los parámetros `arr, size`. El cuerpo se ejecuta al invocarla. |
| [39](u6ej09.py#L39) | Guarda `0` en `indiceArr`. |
| [40](u6ej09.py#L40) | Guarda `[]` en `newArray`. |
| [41](u6ej09.py#L41) | Guarda `0` en `indiceNewArray`. |
| [43](u6ej09.py#L43) | Toma esta rama si `size <= 0` se cumple. |
| [44](u6ej09.py#L44) | Termina aquí la función y devuelve `None`. |
| [46](u6ej09.py#L46) | Guarda `[0] * (size)` en `newArray`. |
| [48](u6ej09.py#L48) | Recorre `index in range(0, size)`; el límite final de `range` queda fuera del recorrido. |
| [49](u6ej09.py#L49) | Guarda `arr[indiceArr + index]` en `index]`. |
| [52](u6ej09.py#L52) | Termina aquí la función y devuelve `newArray`. |

<a id="u6ej09-l54"></a>

| Línea | Qué hace |
|---:|---|
| [54](u6ej09.py#L54) | Define `imprimeArreglo` con los parámetros `arr, size`. El cuerpo se ejecuta al invocarla. |
| [55](u6ej09.py#L55) | Recorre `index in range(0, size)`; el límite final de `range` queda fuera del recorrido. |
| [56](u6ej09.py#L56) | Muestra sin cambiar de línea `f"{arr[index]} "`. |
| [57](u6ej09.py#L57) | Termina la línea de salida. |

<a id="u6ej09-l59"></a>

| Línea | Qué hace |
|---:|---|
| [59](u6ej09.py#L59) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [60](u6ej09.py#L60) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej10.py](u6ej10.py)

Sigue leeArreglo, imprimeArreglo en el programa y observa la salida «Entre cuatro numeros enteros positivos».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej10.cpp).

**Prueba:** comparación con C++. Entrada: `1 1 1 1`.

<a id="u6ej10-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej10.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](u6ej10.py#L3) | Carga `import random` para usar sus funciones o tipos en este archivo. |

<a id="u6ej10-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](u6ej10.py#L5) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](u6ej10.py#L6) | Guarda `4` en `SIZE`. |
| [7](u6ej10.py#L7) | Guarda `[0] * SIZE` en `numeros`. |
| [8](u6ej10.py#L8) | Ejecuta `leeArreglo(numeros, SIZE)` con los valores disponibles en este punto. |
| [9](u6ej10.py#L9) | Guarda `[]` en `newArr1`. |
| [10](u6ej10.py#L10) | Guarda `[]` en `newArr2`. |
| [11](u6ej10.py#L11) | Guarda `[]` en `newArr3`. |
| [12](u6ej10.py#L12) | Guarda `[]` en `newArr4`. |
| [13](u6ej10.py#L13) | Guarda `creaArreglo(numeros[0])` en `newArr1`. |
| [14](u6ej10.py#L14) | Guarda `creaArreglo(numeros[1])` en `newArr2`. |
| [15](u6ej10.py#L15) | Guarda `creaArreglo(numeros[2])` en `newArr3`. |
| [16](u6ej10.py#L16) | Guarda `creaArreglo(numeros[3])` en `newArr4`. |
| [17](u6ej10.py#L17) | Ejecuta `imprimeArreglo(newArr1, numeros[0])` con los valores disponibles en este punto. |
| [18](u6ej10.py#L18) | Ejecuta `imprimeArreglo(newArr2, numeros[1])` con los valores disponibles en este punto. |
| [19](u6ej10.py#L19) | Ejecuta `imprimeArreglo(newArr3, numeros[2])` con los valores disponibles en este punto. |
| [20](u6ej10.py#L20) | Ejecuta `imprimeArreglo(newArr4, numeros[3])` con los valores disponibles en este punto. |
| [25](u6ej10.py#L25) | Guarda `[]` en `newArr1`. |
| [26](u6ej10.py#L26) | Guarda `[]` en `newArr2`. |
| [27](u6ej10.py#L27) | Guarda `[]` en `newArr3`. |
| [28](u6ej10.py#L28) | Guarda `[]` en `newArr4`. |
| [29](u6ej10.py#L29) | Termina aquí la función y devuelve `0`. |

<a id="u6ej10-l31"></a>

| Línea | Qué hace |
|---:|---|
| [31](u6ej10.py#L31) | Define `leeArreglo` con los parámetros `arr, size`. El cuerpo se ejecuta al invocarla. |
| [32](u6ej10.py#L32) | Muestra sin cambiar de línea `"Entre cuatro numeros enteros positivos.\n\n"`. |
| [33](u6ej10.py#L33) | Recorre `contador in range(0, size)`; el límite final de `range` queda fuera del recorrido. |
| [34](u6ej10.py#L34) | Repite el bloque mientras `True` se cumple. |
| [35](u6ej10.py#L35) | Muestra sin cambiar de línea `f"Entre el elemento {(contador + 1)}: "`. |
| [36](u6ej10.py#L36) | Lee el siguiente dato y lo convierte a número para `arr[contador]`. |
| [37](u6ej10.py#L37) | Toma esta rama si `not (arr[contador] <= 0)` se cumple. |
| [38](u6ej10.py#L38) | Sale del ciclo o de la alternativa actual. |

<a id="u6ej10-l40"></a>

| Línea | Qué hace |
|---:|---|
| [40](u6ej10.py#L40) | Define `imprimeArreglo` con los parámetros `arr, size`. El cuerpo se ejecuta al invocarla. |
| [41](u6ej10.py#L41) | Muestra sin cambiar de línea `f"\n\nArreglo de <{size}> elementos:\n "`. |
| [42](u6ej10.py#L42) | Recorre `contador in range(0, size)`; el límite final de `range` queda fuera del recorrido. |
| [43](u6ej10.py#L43) | Muestra sin cambiar de línea `f"{arr[contador]}   "`. |

<a id="u6ej10-l45"></a>

| Línea | Qué hace |
|---:|---|
| [45](u6ej10.py#L45) | Define `creaArreglo` con los parámetros `size`. El cuerpo se ejecuta al invocarla. |
| [46](u6ej10.py#L46) | Guarda `[]` en `arr`. |
| [49](u6ej10.py#L49) | Toma esta rama si `size <= 0` se cumple. |
| [50](u6ej10.py#L50) | Termina aquí la función y devuelve `None`. |
| [52](u6ej10.py#L52) | Guarda `[0] * (size)` en `arr`. |
| [53](u6ej10.py#L53) | Toma esta rama si `arr != None` se cumple. |
| [58](u6ej10.py#L58) | Recorre `contador in range(0, size)`; el límite final de `range` queda fuera del recorrido. |
| [59](u6ej10.py#L59) | Guarda `1 + residuo(random.randrange(2147483648), size)` en `arr[contador]`. |
| [61](u6ej10.py#L61) | Termina aquí la función y devuelve `arr`. |

<a id="u6ej10-l63"></a>

| Línea | Qué hace |
|---:|---|
| [63](u6ej10.py#L63) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [64](u6ej10.py#L64) | Termina aquí la función y devuelve `next(palabras)`. |
| [66](u6ej10.py#L66) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u6ej10-l68"></a>

| Línea | Qué hace |
|---:|---|
| [68](u6ej10.py#L68) | Define `residuo` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [70](u6ej10.py#L70) | Guarda `abs(a) % abs(b)` en `resto`. |
| [71](u6ej10.py#L71) | Termina aquí la función y devuelve `-resto if a < 0 else resto`. |

<a id="u6ej10-l73"></a>

| Línea | Qué hace |
|---:|---|
| [73](u6ej10.py#L73) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [74](u6ej10.py#L74) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej11.py](u6ej11.py)

Práctica u6ej11: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej11.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej11-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej11.py#L2) | Carga `import random` para usar sus funciones o tipos en este archivo. |

<a id="u6ej11-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u6ej11.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u6ej11.py#L5) | Guarda `[]` en `numeros`. |
| [7](u6ej11.py#L7) | Guarda `getRandomNums(5, 10)` en `numeros`. |
| [9](u6ej11.py#L9) | Recorre `contador in range(0, 5)`; el límite final de `range` queda fuera del recorrido. |
| [10](u6ej11.py#L10) | Imprime `f"{numeros[contador]}"`. |
| [13](u6ej11.py#L13) | Guarda `[]` en `numeros`. |
| [14](u6ej11.py#L14) | Termina aquí la función y devuelve `0`. |

<a id="u6ej11-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](u6ej11.py#L16) | Define `getRandomNums` con los parámetros `num, divisor`. El cuerpo se ejecuta al invocarla. |
| [17](u6ej11.py#L17) | Guarda `[]` en `arr`. |
| [20](u6ej11.py#L20) | Toma esta rama si `num <= 0` se cumple. |
| [21](u6ej11.py#L21) | Termina aquí la función y devuelve `None`. |
| [23](u6ej11.py#L23) | Guarda `[0] * (num)` en `arr`. |
| [27](u6ej11.py#L27) | Recorre `contador in range(0, num)`; el límite final de `range` queda fuera del recorrido. |
| [28](u6ej11.py#L28) | Guarda `residuo(random.randrange(2147483648), divisor) + 1` en `arr[contador]`. |
| [30](u6ej11.py#L30) | Termina aquí la función y devuelve `arr`. |

<a id="u6ej11-l32"></a>

| Línea | Qué hace |
|---:|---|
| [32](u6ej11.py#L32) | Define `residuo` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [34](u6ej11.py#L34) | Guarda `abs(a) % abs(b)` en `resto`. |
| [35](u6ej11.py#L35) | Termina aquí la función y devuelve `-resto if a < 0 else resto`. |

<a id="u6ej11-l37"></a>

| Línea | Qué hace |
|---:|---|
| [37](u6ej11.py#L37) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [38](u6ej11.py#L38) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej12.py](u6ej12.py)

Sigue los datos desde el mensaje «Contenido del vector».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej12.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej12-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej12.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u6ej12.py#L3) | Guarda `[""] * 5` en `entradas`. |
| [4](u6ej12.py#L4) | Guarda `entradas` en `p`. |
| [5](u6ej12.py#L5) | Guarda `0` en `indiceP`. |
| [6](u6ej12.py#L6) | Guarda `"Alitas Picantes Deshuesadas"` en `p[indiceP]`. |
| [7](u6ej12.py#L7) | Añade al valor anterior de `indiceP` la expresión `1`. |
| [9](u6ej12.py#L9) | Guarda `"Palitos Mozarella"` en `p[indiceP]`. |
| [10](u6ej12.py#L10) | Guarda `"Bastoncitos de Camarones"` en `2]`. |
| [12](u6ej12.py#L12) | Muestra sin cambiar de línea `"Contenido del vector:\n\n"`. |
| [13](u6ej12.py#L13) | Recorre `i in range(0, 5)`; el límite final de `range` queda fuera del recorrido. |
| [14](u6ej12.py#L14) | Imprime `f"[{i}]: {entradas[i]}"`. |
| [15](u6ej12.py#L15) | Termina la línea de salida. |
| [16](u6ej12.py#L16) | Termina aquí la función y devuelve `0`. |

<a id="u6ej12-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](u6ej12.py#L18) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [19](u6ej12.py#L19) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej13.py](u6ej13.py)

Sigue los datos desde el mensaje «El valor de a es» hasta «La direccion de a es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej13.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej13-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej13.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u6ej13.py#L3) | Guarda `[45]` en `a`. |
| [4](u6ej13.py#L4) | Imprime `f"El valor de a es: {a[0]}"`. |
| [5](u6ej13.py#L5) | Imprime `f"La direccion de a es: a[{0}]"`. |
| [6](u6ej13.py#L6) | Termina aquí la función y devuelve `0`. |

<a id="u6ej13-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](u6ej13.py#L8) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [9](u6ej13.py#L9) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej14.py](u6ej14.py)

El tamaño aleatorio está entre 10 y 30. Aquí las posiciones comienzan en cero; leerlas sin inicializar en C++ no produce un valor previsto.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej14.cpp).

**Prueba:** comprobación de la adaptación; sin datos por teclado.

<a id="u6ej14-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej14.py#L2) | Carga `import random` para usar sus funciones o tipos en este archivo. |

<a id="u6ej14-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u6ej14.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](u6ej14.py#L6) | Guarda `random.randrange(2147483648) % 21 + 10` en `tamano`. |
| [8](u6ej14.py#L8) | Imprime `f"Tamano del arreglo: {tamano}\n"`. |
| [9](u6ej14.py#L9) | Guarda `[0] * (tamano)` en `arreglo`. |
| [10](u6ej14.py#L10) | Muestra sin cambiar de línea `"Imprimiendo el arreglo\n"`. |
| [11](u6ej14.py#L11) | Recorre `i in range(0, tamano)`; el límite final de `range` queda fuera del recorrido. |
| [12](u6ej14.py#L12) | Imprime `f"{i}: {arreglo[i]}"`. |
| [13](u6ej14.py#L13) | Termina aquí la función y devuelve `0`. |

<a id="u6ej14-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](u6ej14.py#L15) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [16](u6ej14.py#L16) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej15.py](u6ej15.py)

Amplía la colección conservando los cinco valores y rellenando los cinco nuevos con cero. El ciclo del original deja esas posiciones sin inicializar.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej15.cpp).

**Prueba:** comprobación de la adaptación; sin datos por teclado.

<a id="u6ej15-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej15.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u6ej15.py#L3) | Guarda `[23, 45, 98, 78, 69]` en `arreglo`. |
| [4](u6ej15.py#L4) | Guarda `redim(arreglo, 5, 5)` en `arr`. |
| [5](u6ej15.py#L5) | Ejecuta `mostrar(arr, 10)` con los valores disponibles en este punto. |
| [6](u6ej15.py#L6) | Termina aquí la función y devuelve `0`. |

<a id="u6ej15-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](u6ej15.py#L8) | Define `redim` con los parámetros `arr, longitud, more`. El cuerpo se ejecuta al invocarla. |
| [9](u6ej15.py#L9) | Guarda `[0.0] * (longitud + more)` en `new_array`. |
| [10](u6ej15.py#L10) | Recorre `i in range(0, longitud)`; el límite final de `range` queda fuera del recorrido. |
| [11](u6ej15.py#L11) | Guarda `arr[i]` en `new_array[i]`. |
| [12](u6ej15.py#L12) | Recorre `i in range(longitud, longitud + more)`; el límite final de `range` queda fuera del recorrido. |
| [13](u6ej15.py#L13) | Guarda `0` en `new_array[i]`. |
| [14](u6ej15.py#L14) | Termina aquí la función y devuelve `new_array`. |

<a id="u6ej15-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](u6ej15.py#L16) | Define `mostrar` con los parámetros `arr, longitud`. El cuerpo se ejecuta al invocarla. |
| [17](u6ej15.py#L17) | Guarda `0` en `indiceArr`. |
| [18](u6ej15.py#L18) | Recorre `i in range(0, longitud)`; el límite final de `range` queda fuera del recorrido. |
| [20](u6ej15.py#L20) | Muestra sin cambiar de línea `f"{i}: {arr[indiceArr + i]:.6g} ==> "`. |
| [21](u6ej15.py#L21) | Imprime `f"arr[{indiceArr + i}]"`. |

<a id="u6ej15-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](u6ej15.py#L23) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [24](u6ej15.py#L24) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej16.py](u6ej16.py)

Sigue los datos desde el mensaje «La direccion de numero es» hasta «El valor de numero es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej16.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej16-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej16.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u6ej16.py#L3) | Guarda `[19]` en `numero`. |
| [4](u6ej16.py#L4) | Guarda `numero` en `puntero`. |
| [5](u6ej16.py#L5) | Imprime `f"La direccion de numero es  : numero[{0}]\nEl contenido de puntero es : numero[{0}]\nLo que apunta el pu…`. |
| [7](u6ej16.py#L7) | Añade al valor anterior de `puntero[0]` la expresión `3`. |
| [8](u6ej16.py#L8) | Imprime `f"El valor de numero es: {numero[0]}"`. |
| [9](u6ej16.py#L9) | Termina aquí la función y devuelve `0`. |

<a id="u6ej16-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u6ej16.py#L11) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [12](u6ej16.py#L12) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej17.py](u6ej17.py)

Práctica u6ej17: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej17.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej17-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej17.py#L2) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [4](u6ej17.py#L4) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u6ej17-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](u6ej17.py#L5) | Define `class Hotel`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](u6ej17.py#L6) | Guarda `""` en `str`. |
| [7](u6ej17.py#L7) | Guarda `0` en `int`. |

<a id="u6ej17-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](u6ej17.py#L9) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](u6ej17.py#L10) | Guarda `[]` en `puntero`. |
| [11](u6ej17.py#L11) | Guarda `Hotel("Royalton", 5)` en `hotel`. |
| [12](u6ej17.py#L12) | Guarda `["Interstellar"]` en `pelicula`. |
| [13](u6ej17.py#L13) | Guarda `1991` en `valor`. |
| [14](u6ej17.py#L14) | Guarda `pelicula` en `puntero`. |
| [17](u6ej17.py#L17) | Guarda `puntero` en `textoPtr`. |
| [18](u6ej17.py#L18) | Imprime `f"{textoPtr[0]}"`. |
| [19](u6ej17.py#L19) | Termina aquí la función y devuelve `0`. |

<a id="u6ej17-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](u6ej17.py#L21) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [22](u6ej17.py#L22) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej18.py](u6ej18.py)

Sigue los datos desde el mensaje «Address (» hasta «Es mayor?».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej18.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej18-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej18.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u6ej18.py#L3) | Guarda `[10, 80, 30, 40, 50]` en `numeros`. |
| [4](u6ej18.py#L4) | Recorre `i in range(0, 5)`; el límite final de `range` queda fuera del recorrido. |
| [5](u6ej18.py#L5) | Imprime `f"Address (numeros[{i}]) - {i} : {numeros[i]}"`. |
| [6](u6ej18.py#L6) | Imprime `f"Es mayor? {int((1 > 3))}"`. |
| [7](u6ej18.py#L7) | Termina aquí la función y devuelve `0`. |

<a id="u6ej18-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](u6ej18.py#L9) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [10](u6ej18.py#L10) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej19.py](u6ej19.py)

Sigue los datos desde el mensaje «Cuantos numeros?».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej19.cpp).

**Prueba:** comparación con C++. Entrada: `4`.

<a id="u6ej19-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej19.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](u6ej19.py#L3) | Carga `import random` para usar sus funciones o tipos en este archivo. |

<a id="u6ej19-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](u6ej19.py#L5) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](u6ej19.py#L6) | Guarda `[]` en `numeros`. |
| [7](u6ej19.py#L7) | Guarda `0` en `cantidad`. |
| [8](u6ej19.py#L8) | Repite el bloque mientras `True` se cumple. |
| [9](u6ej19.py#L9) | Muestra sin cambiar de línea `"Cuantos numeros? "`. |
| [10](u6ej19.py#L10) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [11](u6ej19.py#L11) | Toma esta rama si `cantidad == 0` se cumple. |
| [12](u6ej19.py#L12) | Sale del ciclo o de la alternativa actual. |
| [13](u6ej19.py#L13) | Toma esta rama si `not (cantidad < 0)` se cumple. |
| [14](u6ej19.py#L14) | Sale del ciclo o de la alternativa actual. |
| [15](u6ej19.py#L15) | Guarda `[0] * (cantidad)` en `numeros`. |
| [17](u6ej19.py#L17) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [18](u6ej19.py#L18) | Guarda `random.randrange(2147483648) % 100 + 1` en `numeros[i]`. |
| [19](u6ej19.py#L19) | Termina la línea de salida. |
| [20](u6ej19.py#L20) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [21](u6ej19.py#L21) | Imprime `f"{numeros[i]}"`. |
| [23](u6ej19.py#L23) | Guarda `[]` en `numeros`. |
| [24](u6ej19.py#L24) | Termina aquí la función y devuelve `0`. |

<a id="u6ej19-l26"></a>

| Línea | Qué hace |
|---:|---|
| [26](u6ej19.py#L26) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [27](u6ej19.py#L27) | Termina aquí la función y devuelve `next(palabras)`. |
| [29](u6ej19.py#L29) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u6ej19-l31"></a>

| Línea | Qué hace |
|---:|---|
| [31](u6ej19.py#L31) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [32](u6ej19.py#L32) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej20.py](u6ej20.py)

Sigue getSize, print en el programa y observa la salida «Cuantos numeros?».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej20.cpp).

**Prueba:** comparación con C++. Entrada: `4`.

<a id="u6ej20-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej20.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](u6ej20.py#L3) | Carga `import random` para usar sus funciones o tipos en este archivo. |

<a id="u6ej20-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](u6ej20.py#L5) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](u6ej20.py#L6) | Guarda `getSize()` en `cantidad`. |
| [7](u6ej20.py#L7) | Toma esta rama si `cantidad > 0` se cumple. |
| [8](u6ej20.py#L8) | Guarda `create(cantidad)` en `numeros`. |
| [9](u6ej20.py#L9) | Ejecuta `mostrar(numeros, cantidad)` con los valores disponibles en este punto. |
| [10](u6ej20.py#L10) | Termina aquí la función y devuelve `0`. |

<a id="u6ej20-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](u6ej20.py#L12) | Define `getSize` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](u6ej20.py#L13) | Guarda `0` en `cantidad`. |
| [14](u6ej20.py#L14) | Repite el bloque mientras `True` se cumple. |
| [15](u6ej20.py#L15) | Muestra sin cambiar de línea `"Cuantos numeros? "`. |
| [16](u6ej20.py#L16) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [17](u6ej20.py#L17) | Toma esta rama si `cantidad == 0` se cumple. |
| [18](u6ej20.py#L18) | Sale del ciclo o de la alternativa actual. |
| [19](u6ej20.py#L19) | Toma esta rama si `not (cantidad < 0)` se cumple. |
| [20](u6ej20.py#L20) | Sale del ciclo o de la alternativa actual. |
| [21](u6ej20.py#L21) | Termina aquí la función y devuelve `cantidad`. |

<a id="u6ej20-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](u6ej20.py#L23) | Define `create` con los parámetros `qty`. El cuerpo se ejecuta al invocarla. |
| [24](u6ej20.py#L24) | Guarda `[]` en `numeros`. |
| [25](u6ej20.py#L25) | Guarda `[0] * (qty)` en `numeros`. |
| [27](u6ej20.py#L27) | Recorre `i in range(0, qty)`; el límite final de `range` queda fuera del recorrido. |
| [28](u6ej20.py#L28) | Guarda `random.randrange(2147483648) % 100 + 1` en `numeros[i]`. |
| [29](u6ej20.py#L29) | Termina aquí la función y devuelve `numeros`. |

<a id="u6ej20-l31"></a>

| Línea | Qué hace |
|---:|---|
| [31](u6ej20.py#L31) | Define `mostrar` con los parámetros `nums, qty`. El cuerpo se ejecuta al invocarla. |
| [32](u6ej20.py#L32) | Termina la línea de salida. |
| [33](u6ej20.py#L33) | Recorre `i in range(0, qty)`; el límite final de `range` queda fuera del recorrido. |
| [34](u6ej20.py#L34) | Imprime `f"{nums[i]}"`. |

<a id="u6ej20-l36"></a>

| Línea | Qué hace |
|---:|---|
| [36](u6ej20.py#L36) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [37](u6ej20.py#L37) | Termina aquí la función y devuelve `next(palabras)`. |
| [39](u6ej20.py#L39) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u6ej20-l41"></a>

| Línea | Qué hace |
|---:|---|
| [41](u6ej20.py#L41) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [42](u6ej20.py#L42) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej21.py](u6ej21.py)

Un puntero constante de C++ puede modificar el dato pero no cambiar de destino. Se deja comentada la reasignación que impediría compilar.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej21.cpp).

**Prueba:** comprobación de la adaptación; sin datos por teclado.

<a id="u6ej21-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej21.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u6ej21.py#L3) | Guarda `['M']` en `letra`. |
| [4](u6ej21.py#L4) | Guarda `'A'` en `vocal`. |
| [5](u6ej21.py#L5) | Guarda `letra` en `ptrChr`. |
| [6](u6ej21.py#L6) | Guarda `'Z'` en `ptrChr[0]`. |
| [9](u6ej21.py#L9) | Termina aquí la función y devuelve `0`. |

<a id="u6ej21-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u6ej21.py#L11) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [12](u6ej21.py#L12) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej22.py](u6ej22.py)

Una referencia de solo lectura no permite escribir en el dato. Se deja comentada la escritura que impediría compilar el original.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej22.cpp).

**Prueba:** comprobación de la adaptación; sin datos por teclado.

<a id="u6ej22-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej22.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u6ej22.py#L3) | Guarda `['M']` en `letra`. |
| [4](u6ej22.py#L4) | Guarda `['A']` en `vocal`. |
| [5](u6ej22.py#L5) | Guarda `letra` en `ptrChr`. |
| [7](u6ej22.py#L7) | Guarda `vocal` en `ptrChr`. |
| [9](u6ej22.py#L9) | Termina aquí la función y devuelve `0`. |

<a id="u6ej22-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u6ej22.py#L11) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [12](u6ej22.py#L12) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej23.py](u6ej23.py)

Práctica u6ej23: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej23.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej23-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej23.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u6ej23.py#L3) | Guarda `[31, 19, 14, 74, 9]` en `numeros`. |
| [4](u6ej23.py#L4) | Guarda `numeros` en `numerosPtr`. |
| [5](u6ej23.py#L5) | Guarda `0` en `indice`. |
| [6](u6ej23.py#L6) | Repite el bloque mientras `indice < 5` se cumple. |
| [7](u6ej23.py#L7) | Imprime `f"{indice}: {numerosPtr[indice]}"`. |
| [8](u6ej23.py#L8) | Añade al valor anterior de `indice` la expresión `1`. |
| [9](u6ej23.py#L9) | Termina aquí la función y devuelve `0`. |

<a id="u6ej23-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u6ej23.py#L11) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [12](u6ej23.py#L12) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej24.py](u6ej24.py)

Práctica u6ej24: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej24.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej24-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej24.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u6ej24.py#L3) | Guarda `[31, 19, 14, 74, 9]` en `numeros`. |
| [4](u6ej24.py#L4) | Guarda `numeros` en `numerosPtr`. |
| [5](u6ej24.py#L5) | Guarda `0` en `indice`. |
| [6](u6ej24.py#L6) | Repite el bloque mientras `indice < 5` se cumple. |
| [7](u6ej24.py#L7) | Multiplica el valor de `numerosPtr[indice]` usando `2`. |
| [8](u6ej24.py#L8) | Imprime `f"{indice}: {numerosPtr[indice]}"`. |
| [9](u6ej24.py#L9) | Añade al valor anterior de `indice` la expresión `1`. |
| [10](u6ej24.py#L10) | Termina aquí la función y devuelve `0`. |

<a id="u6ej24-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](u6ej24.py#L12) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [13](u6ej24.py#L13) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej25.py](u6ej25.py)

Sigue los datos desde el mensaje «Direccion punteroA» hasta «punteroA es MENOR que punteroB». Las ubicaciones se muestran como etiquetas de variable e índice.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej25.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej25-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej25.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u6ej25.py#L3) | Guarda `5` en `SIZE`. |
| [4](u6ej25.py#L4) | Guarda `[31, 19, 14, 74, 9]` en `numeros`. |
| [5](u6ej25.py#L5) | Guarda `numeros` en `numerosPtr`. |
| [6](u6ej25.py#L6) | Guarda `numerosPtr` en `punteroA`. |
| [7](u6ej25.py#L7) | Guarda `1` en `indicePunteroA`. |
| [8](u6ej25.py#L8) | Guarda `numerosPtr` en `punteroB`. |
| [9](u6ej25.py#L9) | Guarda `4` en `indicePunteroB`. |
| [10](u6ej25.py#L10) | Imprime `f"Direccion punteroA: numeros[{indicePunteroA}]"`. |
| [11](u6ej25.py#L11) | Imprime `f"Direccion punteroB: numeros[{indicePunteroB}]"`. |
| [12](u6ej25.py#L12) | Termina la línea de salida. |
| [13](u6ej25.py#L13) | Toma esta rama si `indicePunteroA > indicePunteroB` se cumple. |
| [14](u6ej25.py#L14) | Muestra sin cambiar de línea `"punteroA es MAYOR que punteroB"`. |
| [15](u6ej25.py#L15) | Toma esta rama si `indicePunteroA == indicePunteroB` se cumple. |
| [16](u6ej25.py#L16) | Muestra sin cambiar de línea `"puntero es IGUAL que punteroB"`. |
| [17](u6ej25.py#L17) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [18](u6ej25.py#L18) | Muestra sin cambiar de línea `"punteroA es MENOR que punteroB"`. |
| [19](u6ej25.py#L19) | Termina la línea de salida. |
| [20](u6ej25.py#L20) | Termina aquí la función y devuelve `0`. |

<a id="u6ej25-l22"></a>

| Línea | Qué hace |
|---:|---|
| [22](u6ej25.py#L22) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [23](u6ej25.py#L23) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej26.py](u6ej26.py)

Sigue los datos desde el mensaje «Cantidad de elementos».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej26.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej26-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej26.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u6ej26-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u6ej26.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u6ej26.py#L5) | Guarda `0` en `cantidad`. |
| [6](u6ej26.py#L6) | Guarda `[]` en `arreglo`. |
| [7](u6ej26.py#L7) | Muestra sin cambiar de línea `"Cantidad de elementos: "`. |
| [8](u6ej26.py#L8) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [9](u6ej26.py#L9) | Guarda `[0] * (cantidad)` en `arreglo`. |
| [11](u6ej26.py#L11) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [12](u6ej26.py#L12) | Guarda `0` en `arreglo[i]`. |
| [15](u6ej26.py#L15) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [16](u6ej26.py#L16) | Imprime `f"[{i}]: {arreglo[i]}"`. |
| [18](u6ej26.py#L18) | Guarda `[]` en `arreglo`. |
| [20](u6ej26.py#L20) | Termina aquí la función y devuelve `0`. |

<a id="u6ej26-l22"></a>

| Línea | Qué hace |
|---:|---|
| [22](u6ej26.py#L22) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [23](u6ej26.py#L23) | Termina aquí la función y devuelve `next(palabras)`. |
| [25](u6ej26.py#L25) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u6ej26-l27"></a>

| Línea | Qué hace |
|---:|---|
| [27](u6ej26.py#L27) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [28](u6ej26.py#L28) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u6ej27.py](u6ej27.py)

Sigue los datos desde el mensaje «Imprimiendo arreglo del primero al ultimo» hasta «Imprimiendo arreglo del ultimo al primero».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej27.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej27-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej27.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u6ej27.py#L3) | Guarda `5` en `SIZE`. |
| [4](u6ej27.py#L4) | Guarda `[31, 19, 14, 74, 9]` en `numeros`. |
| [5](u6ej27.py#L5) | Guarda `numeros` en `numerosPtr`. |
| [6](u6ej27.py#L6) | Guarda `0` en `indiceNumerosPtr`. |
| [7](u6ej27.py#L7) | Muestra sin cambiar de línea `"Imprimiendo arreglo del primero al ultimo\n"`. |
| [8](u6ej27.py#L8) | Guarda `0` en `indice`. |
| [9](u6ej27.py#L9) | Repite el bloque mientras `indice < SIZE` se cumple. |
| [10](u6ej27.py#L10) | Imprime `f"[{indice}] (numeros[{indiceNumerosPtr}]): {numerosPtr[indiceNumerosPtr]}"`. |
| [11](u6ej27.py#L11) | Añade al valor anterior de `indice` la expresión `1`. |
| [12](u6ej27.py#L12) | Añade al valor anterior de `indiceNumerosPtr` la expresión `1`. |
| [13](u6ej27.py#L13) | Muestra sin cambiar de línea `"\nImprimiendo arreglo del ultimo al primero\n"`. |
| [14](u6ej27.py#L14) | Guarda `SIZE - 1` en `indice`. |
| [15](u6ej27.py#L15) | Resta del valor anterior de `indiceNumerosPtr` la expresión `1`. |
| [16](u6ej27.py#L16) | Repite el bloque mientras `indice >= 0` se cumple. |
| [17](u6ej27.py#L17) | Imprime `f"[{indice}] (numeros[{indiceNumerosPtr}]): {numerosPtr[indiceNumerosPtr]}"`. |
| [18](u6ej27.py#L18) | Resta del valor anterior de `indice` la expresión `1`. |
| [19](u6ej27.py#L19) | Resta del valor anterior de `indiceNumerosPtr` la expresión `1`. |
| [20](u6ej27.py#L20) | Termina aquí la función y devuelve `0`. |

<a id="u6ej27-l22"></a>

| Línea | Qué hace |
|---:|---|
| [22](u6ej27.py#L22) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [23](u6ej27.py#L23) | Ejecuta el programa principal y entrega su código de salida al sistema. |
