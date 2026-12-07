# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [u6ej01.cs](u6ej01.cs)

Sigue los datos desde el mensaje «El valor de x es» hasta «Ahora el valor de x es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej01.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej01-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej01.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej01.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej01-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej01.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej01.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej01.cs#L9) | Guarda `new int[] { 25 }` en `x`. |
| [10](u6ej01.cs#L10) | Guarda `Array.Empty<int>()` en `ptr`. |
| [11](u6ej01.cs#L11) | Guarda `x` en `ptr`. |
| [12](u6ej01.cs#L12) | Imprime `$"El valor de x es: {x[0]}\nLa direccion de memoria de x es: x[{0}]\nEl valor al que apunta ptr es: {ptr[0]}"`. |
| [13](u6ej01.cs#L13) | Guarda `1974` en `ptr[0]`. |
| [14](u6ej01.cs#L14) | Imprime `$"\nAhora el valor de x es: {x[0]}\nEl valor al que apunta ptr es: {ptr[0]}\nY la direccion es: x[{0}]"`. |
| [15](u6ej01.cs#L15) | Termina aquí la función y devuelve `0`. |

## [u6ej02.cs](u6ej02.cs)

Sigue los datos desde el mensaje «umeros[».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej02.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej02-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej02.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej02.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej02-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej02.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej02.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej02.cs#L9) | Guarda `{ 10, 20, 30, 40, 50 }` en `numeros`. |
| [10](u6ej02.cs#L10) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 5; i++`. |
| [13](u6ej02.cs#L13) | Imprime `$"numeros[{i}]  {numeros[i]}  ==> [numeros[{i}]]"`. |
| [15](u6ej02.cs#L15) | Termina aquí la función y devuelve `0`. |

## [u6ej03.cs](u6ej03.cs)

Sigue los datos desde el mensaje «Contenido del arreglo -numeros» hasta «Despliega el contenido del arreglo desde».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej03.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej03-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej03.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej03.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej03-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej03.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej03.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej03.cs#L9) | Guarda `8` en `SIZE`. |
| [10](u6ej03.cs#L10) | Guarda `{ 5, 10, 15, 20, 25, 30, 35, 40 }` en `numeros`. |
| [11](u6ej03.cs#L11) | Guarda `Array.Empty<int>()` en `numPtr`. |
| [12](u6ej03.cs#L12) | Guarda `0` en `indiceNumPtr`. |
| [13](u6ej03.cs#L13) | Guarda `0` en `contador`. |
| [14](u6ej03.cs#L14) | Guarda `0` en `indiceNumPtr`. |
| [15](u6ej03.cs#L15) | Guarda `numeros` en `numPtr`. |
| [16](u6ej03.cs#L16) | Muestra sin cambiar de línea `"Contenido del arreglo -numeros-\n"`. |
| [17](u6ej03.cs#L17) | Guarda `0` en `contador`. |
| [18](u6ej03.cs#L18) | Repite el bloque mientras `contador < SIZE` se cumple. |
| [20](u6ej03.cs#L20) | Muestra sin cambiar de línea `$"{numPtr[indiceNumPtr]}  "`. |
| [21](u6ej03.cs#L21) | Incrementa `indiceNumPtr` en una unidad. |
| [22](u6ej03.cs#L22) | Incrementa `contador` en una unidad. |
| [24](u6ej03.cs#L24) | Muestra sin cambiar de línea `"\n\nDespliega el contenido del arreglo desde\nel ultimo elemento hasta el primero:\n"`. |
| [25](u6ej03.cs#L25) | Guarda `0` en `contador`. |
| [26](u6ej03.cs#L26) | Repite el bloque mientras `contador < SIZE` se cumple. |
| [28](u6ej03.cs#L28) | Decrementa `indiceNumPtr` en una unidad. |
| [29](u6ej03.cs#L29) | Muestra sin cambiar de línea `$"{numPtr[indiceNumPtr]}  "`. |
| [30](u6ej03.cs#L30) | Incrementa `contador` en una unidad. |
| [32](u6ej03.cs#L32) | Termina aquí la función y devuelve `0`. |

## [u6ej04.cs](u6ej04.cs)

Sigue los datos desde el mensaje «Direccion de memoria en ptrNum1» hasta «El valor al que apunta ptrNum1 es». Las ubicaciones se muestran como etiquetas de variable e índice.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej04.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej04-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej04.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej04.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej04-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej04.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej04.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej04.cs#L9) | Guarda `{ -10, 38, 95, 1, -17, 22, 33, 85 }` en `numeros`. |
| [10](u6ej04.cs#L10) | Guarda `numeros` en `ptrNum1`. |
| [11](u6ej04.cs#L11) | Guarda `4` en `indicePtrNum1`. |
| [13](u6ej04.cs#L13) | Guarda `numeros` en `ptrNum2`. |
| [14](u6ej04.cs#L14) | Guarda `2` en `indicePtrNum2`. |
| [16](u6ej04.cs#L16) | Imprime `$"\nDireccion de memoria en ptrNum1: numeros[{indicePtrNum1}]\nDireccion de memoria en ptrNum2: numeros[{…`. |
| [17](u6ej04.cs#L17) | Toma esta rama si `indicePtrNum1 > indicePtrNum2` se cumple. |
| [19](u6ej04.cs#L19) | Imprime `"ptrNum1 es mayor que ptrNum2"`. |
| [21](u6ej04.cs#L21) | Toma esta rama si `if (indicePtrNum1 < indicePtrNum2)` se cumple. |
| [23](u6ej04.cs#L23) | Imprime `"ptrNum1 es menor que ptrNum2"`. |
| [25](u6ej04.cs#L25) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [27](u6ej04.cs#L27) | Imprime `"ptrNum1 es igual que ptrNum2"`. |
| [29](u6ej04.cs#L29) | Imprime `$"\nEl valor al que apunta ptrNum1 es: {ptrNum1[indicePtrNum1]}\nEl valor al que apunta ptrNum2 es: {ptrN…`. |
| [30](u6ej04.cs#L30) | Termina aquí la función y devuelve `0`. |

## [u6ej05.cs](u6ej05.cs)

Sigue leeNumero, duplicaValor en el programa y observa la salida «Ese valor duplicado es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej05.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej05-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej05.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej05.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej05-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej05.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej05.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej05.cs#L9) | Guarda `new int[] { 0 }` en `numero`. |
| [11](u6ej05.cs#L11) | Ejecuta `leeNumero(numero)` con los valores disponibles en este punto. |
| [13](u6ej05.cs#L13) | Ejecuta `duplicaValor(numero)` con los valores disponibles en este punto. |
| [15](u6ej05.cs#L15) | Imprime `$"Ese valor duplicado es {numero[0]}"`. |
| [16](u6ej05.cs#L16) | Termina aquí la función y devuelve `0`. |

<a id="u6ej05-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](u6ej05.cs#L19) | Define `leeNumero` con los parámetros `int[] pedir`. El cuerpo se ejecuta al invocarla. |
| [21](u6ej05.cs#L21) | Muestra sin cambiar de línea `"Entre un numero entero: "`. |
| [22](u6ej05.cs#L22) | Lee el siguiente dato y lo convierte a número para `pedir[0]`. |

<a id="u6ej05-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](u6ej05.cs#L25) | Define `duplicaValor` con los parámetros `int[] val`. El cuerpo se ejecuta al invocarla. |
| [27](u6ej05.cs#L27) | Multiplica el valor de `val[0]` usando `2`. |

Líneas [30–40](u6ej05.cs#L30): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u6ej06.cs](u6ej06.cs)

Sigue leeVentas, totalVentas en el programa y observa la salida «Las ventas totales del ano so».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej06.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej06-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej06.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej06.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej06-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej06.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej06.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej06.cs#L9) | Guarda `4` en `CANTIDAD`. |
| [10](u6ej06.cs#L10) | Guarda `new double[CANTIDAD]` en `ventas`. |
| [11](u6ej06.cs#L11) | Ejecuta `leeVentas(ventas, CANTIDAD)` con los valores disponibles en este punto. |
| [12](u6ej06.cs#L12) | Imprime `$"Las ventas totales del ano son: {totalVentas(ventas, CANTIDAD):F2}"`. |
| [13](u6ej06.cs#L13) | Termina aquí la función y devuelve `0`. |

<a id="u6ej06-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](u6ej06.cs#L16) | Define `leeVentas` con los parámetros `double[] arr, int size`. El cuerpo se ejecuta al invocarla. |
| [18](u6ej06.cs#L18) | Guarda `0` en `indiceArr`. |
| [19](u6ej06.cs#L19) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < size; i++`. |
| [21](u6ej06.cs#L21) | Muestra sin cambiar de línea `$"Entre las ventas para el Q{(i + 1)}: "`. |
| [22](u6ej06.cs#L22) | Lee el siguiente dato y lo convierte a número para `i]`. |

<a id="u6ej06-l27"></a>

| Línea | Qué hace |
|---:|---|
| [27](u6ej06.cs#L27) | Define `totalVentas` con los parámetros `double[] arr, int size`. El cuerpo se ejecuta al invocarla. |
| [29](u6ej06.cs#L29) | Guarda `0` en `indiceArr`. |
| [30](u6ej06.cs#L30) | Guarda `0.0` en `sumaAcumulada`. |
| [31](u6ej06.cs#L31) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < size; i++`. |
| [33](u6ej06.cs#L33) | Añade al valor anterior de `sumaAcumulada` la expresión `arr[indiceArr]`. |
| [34](u6ej06.cs#L34) | Incrementa `indiceArr` en una unidad. |
| [36](u6ej06.cs#L36) | Termina aquí la función y devuelve `sumaAcumulada`. |

Líneas [39–49](u6ej06.cs#L39): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u6ej07.cs](u6ej07.cs)

Sigue los datos desde el mensaje «*ptr2» hasta «*ptr3».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej07.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej07-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej07.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej07.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej07-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej07.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej07.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej07.cs#L9) | Guarda `new int[] { 22 }` en `valor`. |
| [10](u6ej07.cs#L10) | Guarda `new int[] { 33 }` en `valor2`. |
| [11](u6ej07.cs#L11) | Guarda `new int[] { 44 }` en `valor3`. |
| [12](u6ej07.cs#L12) | Guarda `valor2` en `ptr`. |
| [18](u6ej07.cs#L18) | Guarda `valor[0]` en `ptr[0]`. |
| [19](u6ej07.cs#L19) | Guarda `valor2` en `ptr2`. |
| [25](u6ej07.cs#L25) | Guarda `valor` en `ptr2`. |
| [26](u6ej07.cs#L26) | Guarda `valor3` en `ptr3`. |
| [32](u6ej07.cs#L32) | Imprime `$"ptr = valor2[{0}]"`. |
| [33](u6ej07.cs#L33) | Imprime `$"*ptr = {ptr[0]}"`. |
| [34](u6ej07.cs#L34) | Imprime `$"ptr2 = valor[{0}]"`. |
| [35](u6ej07.cs#L35) | Imprime `$"*ptr2 = {ptr2[0]}"`. |
| [36](u6ej07.cs#L36) | Imprime `$"ptr3 = valor3[{0}]"`. |
| [37](u6ej07.cs#L37) | Imprime `$"*ptr3 = {ptr3[0]}"`. |
| [38](u6ej07.cs#L38) | Guarda `{ 2, 4, 5 }` en `arreglo`. |
| [39](u6ej07.cs#L39) | Imprime `$"arreglo[{0}]"`. |
| [40](u6ej07.cs#L40) | Imprime `$"{arreglo[0]}"`. |
| [41](u6ej07.cs#L41) | Imprime `$"{arreglo[0]}"`. |
| [42](u6ej07.cs#L42) | Imprime `$"{arreglo[1]}"`. |
| [43](u6ej07.cs#L43) | Imprime `$"{arreglo[0] + 1}"`. |
| [44](u6ej07.cs#L44) | Termina aquí la función y devuelve `0`. |

## [u6ej08.cs](u6ej08.cs)

Sigue los datos desde el mensaje «Cuantos dias de venta desea procesar?» hasta «Venta promedio: RD$».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej08.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej08-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej08.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej08.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej08-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej08.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej08.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej08.cs#L9) | Guarda `Array.Empty<double>()` en `ventas`. |
| [10](u6ej08.cs#L10) | Guarda `0` en `indiceVentas`. |
| [11](u6ej08.cs#L11) | Guarda `0.0` en `total`. |
| [12](u6ej08.cs#L12) | Guarda `0` en `promedio`. |
| [14](u6ej08.cs#L14) | Guarda `0` en `numDias`. |
| [15](u6ej08.cs#L15) | Guarda `0` en `contador`. |
| [18](u6ej08.cs#L18) | Muestra sin cambiar de línea `"Cuantos dias de venta desea procesar? "`. |
| [19](u6ej08.cs#L19) | Lee el siguiente dato y lo convierte a número para `numDias`. |
| [22](u6ej08.cs#L22) | Guarda `new double[numDias]` en `ventas`. |
| [24](u6ej08.cs#L24) | Guarda `0` en `contador`. |
| [25](u6ej08.cs#L25) | Repite el bloque mientras `contador < numDias` se cumple. |
| [27](u6ej08.cs#L27) | Muestra sin cambiar de línea `$"Dia {(contador + 1)}: "`. |
| [28](u6ej08.cs#L28) | Lee el siguiente dato y lo convierte a número para `contador]`. |
| [29](u6ej08.cs#L29) | Incrementa `contador` en una unidad. |
| [32](u6ej08.cs#L32) | Guarda `0` en `contador`. |
| [33](u6ej08.cs#L33) | Repite el bloque mientras `contador < numDias` se cumple. |
| [35](u6ej08.cs#L35) | Añade al valor anterior de `total` la expresión `ventas[indiceVentas + contador]`. |
| [38](u6ej08.cs#L38) | Incrementa `contador` en una unidad. |
| [41](u6ej08.cs#L41) | Guarda `total / numDias` en `promedio`. |
| [43](u6ej08.cs#L43) | Imprime `$"\n\nVentas totales: RD${total:F2}"`. |
| [44](u6ej08.cs#L44) | Imprime `$"Venta promedio: RD${promedio:F2}"`. |
| [47](u6ej08.cs#L47) | Guarda `Array.Empty<double>()` en `ventas`. |
| [49](u6ej08.cs#L49) | Termina aquí la función y devuelve `0`. |

Líneas [52–62](u6ej08.cs#L52): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u6ej09.cs](u6ej09.cs)

Sigue imprimeArreglo en el programa y observa la salida «Aqui esta el contenido de los arreglos originales».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej09.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej09-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej09.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej09.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej09-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej09.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej09.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](u6ej09.cs#L10) | Guarda `5` en `SIZE1`. |
| [11](u6ej09.cs#L11) | Guarda `7` en `SIZE2`. |
| [12](u6ej09.cs#L12) | Guarda `10` en `SIZE3`. |
| [14](u6ej09.cs#L14) | Guarda `{ 100, 200, 300, 400, 500 }` en `array1`. |
| [15](u6ej09.cs#L15) | Guarda `{ 10, 20, 30, 40, 50, 60, 70 }` en `array2`. |
| [16](u6ej09.cs#L16) | Guarda `{ 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }` en `array3`. |
| [18](u6ej09.cs#L18) | Guarda `Array.Empty<int>()` en `dup1`. |
| [19](u6ej09.cs#L19) | Guarda `Array.Empty<int>()` en `dup2`. |
| [20](u6ej09.cs#L20) | Guarda `Array.Empty<int>()` en `dup3`. |
| [22](u6ej09.cs#L22) | Guarda `duplicaArreglo(array1, SIZE1)` en `dup1`. |
| [23](u6ej09.cs#L23) | Guarda `duplicaArreglo(array2, SIZE2)` en `dup2`. |
| [24](u6ej09.cs#L24) | Guarda `duplicaArreglo(array3, SIZE3)` en `dup3`. |
| [26](u6ej09.cs#L26) | Muestra sin cambiar de línea `"Aqui esta el contenido de los arreglos originales:\n"`. |
| [27](u6ej09.cs#L27) | Ejecuta `imprimeArreglo(array1, SIZE1)` con los valores disponibles en este punto. |
| [28](u6ej09.cs#L28) | Ejecuta `imprimeArreglo(array2, SIZE2)` con los valores disponibles en este punto. |
| [29](u6ej09.cs#L29) | Ejecuta `imprimeArreglo(array3, SIZE3)` con los valores disponibles en este punto. |
| [31](u6ej09.cs#L31) | Muestra sin cambiar de línea `"\nAqui esta el contenido de los nuevos arreglos:\n"`. |
| [32](u6ej09.cs#L32) | Ejecuta `imprimeArreglo(dup1, SIZE1)` con los valores disponibles en este punto. |
| [33](u6ej09.cs#L33) | Ejecuta `imprimeArreglo(dup2, SIZE2)` con los valores disponibles en este punto. |
| [34](u6ej09.cs#L34) | Ejecuta `imprimeArreglo(dup3, SIZE3)` con los valores disponibles en este punto. |
| [39](u6ej09.cs#L39) | Guarda `Array.Empty<int>()` en `dup1`. |
| [40](u6ej09.cs#L40) | Guarda `Array.Empty<int>()` en `dup2`. |
| [41](u6ej09.cs#L41) | Guarda `Array.Empty<int>()` en `dup3`. |
| [42](u6ej09.cs#L42) | Termina aquí la función y devuelve `0`. |

<a id="u6ej09-l45"></a>

| Línea | Qué hace |
|---:|---|
| [45](u6ej09.cs#L45) | Define `duplicaArreglo` con los parámetros `int[] arr, int size`. El cuerpo se ejecuta al invocarla. |
| [47](u6ej09.cs#L47) | Guarda `0` en `indiceArr`. |
| [48](u6ej09.cs#L48) | Guarda `Array.Empty<int>()` en `newArray`. |
| [49](u6ej09.cs#L49) | Guarda `0` en `indiceNewArray`. |
| [51](u6ej09.cs#L51) | Toma esta rama si `size <= 0` se cumple. |
| [53](u6ej09.cs#L53) | Termina aquí la función y devuelve `null`. |
| [56](u6ej09.cs#L56) | Guarda `new int[size]` en `newArray`. |
| [58](u6ej09.cs#L58) | Controla el índice con inicialización, condición de continuación y actualización: `int index = 0; index < size; index++`. |
| [60](u6ej09.cs#L60) | Guarda `arr[indiceArr + index]` en `index]`. |
| [64](u6ej09.cs#L64) | Termina aquí la función y devuelve `newArray`. |

<a id="u6ej09-l67"></a>

| Línea | Qué hace |
|---:|---|
| [67](u6ej09.cs#L67) | Define `imprimeArreglo` con los parámetros `int[] arr, int size`. El cuerpo se ejecuta al invocarla. |
| [69](u6ej09.cs#L69) | Controla el índice con inicialización, condición de continuación y actualización: `int index = 0; index < size; index++`. |
| [71](u6ej09.cs#L71) | Muestra sin cambiar de línea `$"{arr[index]} "`. |
| [73](u6ej09.cs#L73) | Termina la línea de salida. |

## [u6ej10.cs](u6ej10.cs)

Sigue leeArreglo, imprimeArreglo en el programa y observa la salida «Entre cuatro numeros enteros positivos».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej10.cpp).

**Prueba:** comparación con C++. Entrada: `1 1 1 1`.

<a id="u6ej10-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej10.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej10.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej10-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej10.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej10.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej10.cs#L9) | Guarda `4` en `SIZE`. |
| [10](u6ej10.cs#L10) | Guarda `new int[SIZE]` en `numeros`. |
| [11](u6ej10.cs#L11) | Ejecuta `leeArreglo(numeros, SIZE)` con los valores disponibles en este punto. |
| [12](u6ej10.cs#L12) | Guarda `Array.Empty<int>()` en `newArr1`. |
| [13](u6ej10.cs#L13) | Guarda `Array.Empty<int>()` en `newArr2`. |
| [14](u6ej10.cs#L14) | Guarda `Array.Empty<int>()` en `newArr3`. |
| [15](u6ej10.cs#L15) | Guarda `Array.Empty<int>()` en `newArr4`. |
| [16](u6ej10.cs#L16) | Guarda `creaArreglo(numeros[0])` en `newArr1`. |
| [17](u6ej10.cs#L17) | Guarda `creaArreglo(numeros[1])` en `newArr2`. |
| [18](u6ej10.cs#L18) | Guarda `creaArreglo(numeros[2])` en `newArr3`. |
| [19](u6ej10.cs#L19) | Guarda `creaArreglo(numeros[3])` en `newArr4`. |
| [20](u6ej10.cs#L20) | Ejecuta `imprimeArreglo(newArr1, numeros[0])` con los valores disponibles en este punto. |
| [21](u6ej10.cs#L21) | Ejecuta `imprimeArreglo(newArr2, numeros[1])` con los valores disponibles en este punto. |
| [22](u6ej10.cs#L22) | Ejecuta `imprimeArreglo(newArr3, numeros[2])` con los valores disponibles en este punto. |
| [23](u6ej10.cs#L23) | Ejecuta `imprimeArreglo(newArr4, numeros[3])` con los valores disponibles en este punto. |
| [28](u6ej10.cs#L28) | Guarda `Array.Empty<int>()` en `newArr1`. |
| [29](u6ej10.cs#L29) | Guarda `Array.Empty<int>()` en `newArr2`. |
| [30](u6ej10.cs#L30) | Guarda `Array.Empty<int>()` en `newArr3`. |
| [31](u6ej10.cs#L31) | Guarda `Array.Empty<int>()` en `newArr4`. |
| [32](u6ej10.cs#L32) | Termina aquí la función y devuelve `0`. |

<a id="u6ej10-l35"></a>

| Línea | Qué hace |
|---:|---|
| [35](u6ej10.cs#L35) | Define `leeArreglo` con los parámetros `int[] arr, int size`. El cuerpo se ejecuta al invocarla. |
| [37](u6ej10.cs#L37) | Muestra sin cambiar de línea `"Entre cuatro numeros enteros positivos.\n\n"`. |
| [38](u6ej10.cs#L38) | Controla el índice con inicialización, condición de continuación y actualización: `int contador = 0; contador < size; contador++`. |
| [40](u6ej10.cs#L40) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [42](u6ej10.cs#L42) | Muestra sin cambiar de línea `$"Entre el elemento {(contador + 1)}: "`. |
| [43](u6ej10.cs#L43) | Lee el siguiente dato y lo convierte a número para `arr[contador]`. |
| [45](u6ej10.cs#L45) | Repite el bloque mientras `arr[contador] <= 0` se cumple. |

<a id="u6ej10-l49"></a>

| Línea | Qué hace |
|---:|---|
| [49](u6ej10.cs#L49) | Define `imprimeArreglo` con los parámetros `int[] arr, int size`. El cuerpo se ejecuta al invocarla. |
| [51](u6ej10.cs#L51) | Muestra sin cambiar de línea `$"\n\nArreglo de <{size}> elementos:\n "`. |
| [52](u6ej10.cs#L52) | Controla el índice con inicialización, condición de continuación y actualización: `int contador = 0; contador < size; contador++`. |
| [54](u6ej10.cs#L54) | Muestra sin cambiar de línea `$"{arr[contador]}   "`. |

<a id="u6ej10-l58"></a>

| Línea | Qué hace |
|---:|---|
| [58](u6ej10.cs#L58) | Define `creaArreglo` con los parámetros `int size`. El cuerpo se ejecuta al invocarla. |
| [60](u6ej10.cs#L60) | Guarda `Array.Empty<int>()` en `arr`. |
| [63](u6ej10.cs#L63) | Toma esta rama si `size <= 0` se cumple. |
| [65](u6ej10.cs#L65) | Termina aquí la función y devuelve `null`. |
| [68](u6ej10.cs#L68) | Guarda `new int[size]` en `arr`. |
| [69](u6ej10.cs#L69) | Toma esta rama si `arr != null` se cumple. |
| [75](u6ej10.cs#L75) | Controla el índice con inicialización, condición de continuación y actualización: `int contador = 0; contador < size; contador++`. |
| [77](u6ej10.cs#L77) | Guarda `1 + Random.Shared.Next() % size` en `arr[contador]`. |
| [81](u6ej10.cs#L81) | Termina aquí la función y devuelve `arr`. |

Líneas [84–94](u6ej10.cs#L84): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u6ej11.cs](u6ej11.cs)

Práctica u6ej11: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej11.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej11-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej11.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej11.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej11-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej11.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej11.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej11.cs#L9) | Guarda `Array.Empty<int>()` en `numeros`. |
| [11](u6ej11.cs#L11) | Guarda `getRandomNums(5, 10)` en `numeros`. |
| [13](u6ej11.cs#L13) | Controla el índice con inicialización, condición de continuación y actualización: `int contador = 0; contador < 5; contador++`. |
| [15](u6ej11.cs#L15) | Imprime `$"{numeros[contador]}"`. |
| [19](u6ej11.cs#L19) | Guarda `Array.Empty<int>()` en `numeros`. |
| [20](u6ej11.cs#L20) | Termina aquí la función y devuelve `0`. |

<a id="u6ej11-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](u6ej11.cs#L23) | Define `getRandomNums` con los parámetros `int num, int divisor`. El cuerpo se ejecuta al invocarla. |
| [25](u6ej11.cs#L25) | Guarda `Array.Empty<int>()` en `arr`. |
| [28](u6ej11.cs#L28) | Toma esta rama si `num <= 0` se cumple. |
| [30](u6ej11.cs#L30) | Termina aquí la función y devuelve `null`. |
| [33](u6ej11.cs#L33) | Guarda `new int[num]` en `arr`. |
| [37](u6ej11.cs#L37) | Controla el índice con inicialización, condición de continuación y actualización: `int contador = 0; contador < num; contador++`. |
| [39](u6ej11.cs#L39) | Guarda `Random.Shared.Next() % divisor + 1` en `arr[contador]`. |
| [42](u6ej11.cs#L42) | Termina aquí la función y devuelve `arr`. |

## [u6ej12.cs](u6ej12.cs)

Sigue los datos desde el mensaje «Contenido del vector».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej12.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej12-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej12.cs#L2) | Habilita los tipos de `System`. |
| [3](u6ej12.cs#L3) | Habilita los tipos de `System.Linq`. |
| [5](u6ej12.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej12-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u6ej12.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](u6ej12.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](u6ej12.cs#L10) | Guarda `Enumerable.Repeat("", 5).ToArray()` en `entradas`. |
| [11](u6ej12.cs#L11) | Guarda `entradas` en `p`. |
| [12](u6ej12.cs#L12) | Guarda `0` en `indiceP`. |
| [13](u6ej12.cs#L13) | Guarda `"Alitas Picantes Deshuesadas"` en `p[indiceP]`. |
| [14](u6ej12.cs#L14) | Incrementa `indiceP` en una unidad. |
| [16](u6ej12.cs#L16) | Guarda `"Palitos Mozarella"` en `p[indiceP]`. |
| [17](u6ej12.cs#L17) | Guarda `"Bastoncitos de Camarones"` en `2]`. |
| [19](u6ej12.cs#L19) | Muestra sin cambiar de línea `"Contenido del vector:\n\n"`. |
| [20](u6ej12.cs#L20) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 5; i++`. |
| [22](u6ej12.cs#L22) | Imprime `$"[{i}]: {entradas[i]}"`. |
| [24](u6ej12.cs#L24) | Termina la línea de salida. |
| [25](u6ej12.cs#L25) | Termina aquí la función y devuelve `0`. |

## [u6ej13.cs](u6ej13.cs)

Sigue los datos desde el mensaje «El valor de a es» hasta «La direccion de a es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej13.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej13-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej13.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej13.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej13-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej13.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej13.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej13.cs#L9) | Guarda `new int[] { 45 }` en `a`. |
| [10](u6ej13.cs#L10) | Imprime `$"El valor de a es: {a[0]}"`. |
| [11](u6ej13.cs#L11) | Imprime `$"La direccion de a es: a[{0}]"`. |
| [12](u6ej13.cs#L12) | Termina aquí la función y devuelve `0`. |

## [u6ej14.cs](u6ej14.cs)

El tamaño aleatorio está entre 10 y 30. Aquí las posiciones comienzan en cero; leerlas sin inicializar en C++ no produce un valor previsto.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej14.cpp).

**Prueba:** comprobación de la adaptación; sin datos por teclado.

<a id="u6ej14-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej14.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej14.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej14-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej14.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej14.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](u6ej14.cs#L10) | Guarda `Random.Shared.Next() % 21 + 10` en `tamano`. |
| [12](u6ej14.cs#L12) | Imprime `$"Tamano del arreglo: {tamano}\n"`. |
| [13](u6ej14.cs#L13) | Guarda `new int[tamano]` en `arreglo`. |
| [14](u6ej14.cs#L14) | Muestra sin cambiar de línea `"Imprimiendo el arreglo\n"`. |
| [15](u6ej14.cs#L15) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < tamano; i++`. |
| [17](u6ej14.cs#L17) | Imprime `$"{i}: {arreglo[i]}"`. |
| [19](u6ej14.cs#L19) | Termina aquí la función y devuelve `0`. |

## [u6ej15.cs](u6ej15.cs)

Amplía la colección conservando los cinco valores y rellenando los cinco nuevos con cero. El ciclo del original deja esas posiciones sin inicializar.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej15.cpp).

**Prueba:** comprobación de la adaptación; sin datos por teclado.

<a id="u6ej15-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej15.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej15.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej15-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej15.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej15.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej15.cs#L9) | Guarda `{ 23, 45, 98, 78, 69 }` en `arreglo`. |
| [10](u6ej15.cs#L10) | Guarda `redim(arreglo, 5, 5)` en `arr`. |
| [11](u6ej15.cs#L11) | Ejecuta `mostrar(arr, 10)` con los valores disponibles en este punto. |
| [12](u6ej15.cs#L12) | Termina aquí la función y devuelve `0`. |

<a id="u6ej15-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](u6ej15.cs#L15) | Define `redim` con los parámetros `double[] arr, int longitud, int more`. El cuerpo se ejecuta al invocarla. |
| [17](u6ej15.cs#L17) | Guarda `new double[longitud + more]` en `new_array`. |
| [18](u6ej15.cs#L18) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < longitud; i++`. |
| [20](u6ej15.cs#L20) | Guarda `arr[i]` en `new_array[i]`. |
| [22](u6ej15.cs#L22) | Controla el índice con inicialización, condición de continuación y actualización: `int i = longitud; i < longitud + more; i++`. |
| [24](u6ej15.cs#L24) | Guarda `0` en `new_array[i]`. |
| [26](u6ej15.cs#L26) | Termina aquí la función y devuelve `new_array`. |

<a id="u6ej15-l29"></a>

| Línea | Qué hace |
|---:|---|
| [29](u6ej15.cs#L29) | Define `mostrar` con los parámetros `double[] arr, int longitud`. El cuerpo se ejecuta al invocarla. |
| [31](u6ej15.cs#L31) | Guarda `0` en `indiceArr`. |
| [32](u6ej15.cs#L32) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < longitud; i++`. |
| [35](u6ej15.cs#L35) | Muestra sin cambiar de línea `$"{i}: {arr[indiceArr + i]:g6} ==> "`. |
| [36](u6ej15.cs#L36) | Imprime `$"arr[{indiceArr + i}]"`. |

## [u6ej16.cs](u6ej16.cs)

Sigue los datos desde el mensaje «La direccion de numero es» hasta «El valor de numero es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej16.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej16-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej16.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej16.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej16-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej16.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej16.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej16.cs#L9) | Guarda `new int[] { 19 }` en `numero`. |
| [10](u6ej16.cs#L10) | Guarda `numero` en `puntero`. |
| [11](u6ej16.cs#L11) | Imprime `$"La direccion de numero es  : numero[{0}]\nEl contenido de puntero es : numero[{0}]\nLo que apunta el pu…`. |
| [13](u6ej16.cs#L13) | Añade al valor anterior de `puntero[0]` la expresión `3`. |
| [14](u6ej16.cs#L14) | Imprime `$"El valor de numero es: {numero[0]}"`. |
| [15](u6ej16.cs#L15) | Termina aquí la función y devuelve `0`. |

## [u6ej17.cs](u6ej17.cs)

Práctica u6ej17: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej17.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej17-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej17.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej17.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](u6ej17.cs#L6) | Define `class Hotel`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](u6ej17.cs#L8) | Guarda `""` en `nombre`. |
| [9](u6ej17.cs#L9) | Guarda `0` en `estrellas`. |

<a id="u6ej17-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](u6ej17.cs#L12) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](u6ej17.cs#L14) | Fija el punto como separador decimal en la lectura y la impresión. |
| [15](u6ej17.cs#L15) | Guarda `Array.Empty<string>()` en `puntero`. |
| [16](u6ej17.cs#L16) | Guarda `new Hotel { nombre = "Royalton", estrellas = 5 }` en `hotel`. |
| [17](u6ej17.cs#L17) | Guarda `new string[] { "Interstellar" }` en `pelicula`. |
| [18](u6ej17.cs#L18) | Guarda `1991` en `valor`. |
| [19](u6ej17.cs#L19) | Guarda `pelicula` en `puntero`. |
| [22](u6ej17.cs#L22) | Guarda `puntero` en `textoPtr`. |
| [23](u6ej17.cs#L23) | Imprime `$"{textoPtr[0]}"`. |
| [24](u6ej17.cs#L24) | Termina aquí la función y devuelve `0`. |

## [u6ej18.cs](u6ej18.cs)

Sigue los datos desde el mensaje «Address (» hasta «Es mayor?».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej18.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej18-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej18.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej18.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej18-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej18.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej18.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej18.cs#L9) | Guarda `{ 10, 80, 30, 40, 50 }` en `numeros`. |
| [10](u6ej18.cs#L10) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 5; i++`. |
| [12](u6ej18.cs#L12) | Imprime `$"Address (numeros[{i}]) - {i} : {numeros[i]}"`. |
| [14](u6ej18.cs#L14) | Imprime `$"Es mayor? {((((1 > 3)) ? 1 : 0))}"`. |
| [15](u6ej18.cs#L15) | Termina aquí la función y devuelve `0`. |

## [u6ej19.cs](u6ej19.cs)

Sigue los datos desde el mensaje «Cuantos numeros?».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej19.cpp).

**Prueba:** comparación con C++. Entrada: `4`.

<a id="u6ej19-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej19.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej19.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej19-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej19.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej19.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej19.cs#L9) | Guarda `Array.Empty<int>()` en `numeros`. |
| [10](u6ej19.cs#L10) | Guarda `0` en `cantidad`. |
| [11](u6ej19.cs#L11) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [13](u6ej19.cs#L13) | Muestra sin cambiar de línea `"Cuantos numeros? "`. |
| [14](u6ej19.cs#L14) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [15](u6ej19.cs#L15) | Toma esta rama si `cantidad == 0` se cumple. |
| [17](u6ej19.cs#L17) | Sale del ciclo o de la alternativa actual. |
| [20](u6ej19.cs#L20) | Repite el bloque mientras `cantidad < 0` se cumple. |
| [21](u6ej19.cs#L21) | Guarda `new int[cantidad]` en `numeros`. |
| [23](u6ej19.cs#L23) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [25](u6ej19.cs#L25) | Guarda `Random.Shared.Next() % 100 + 1` en `numeros[i]`. |
| [27](u6ej19.cs#L27) | Termina la línea de salida. |
| [28](u6ej19.cs#L28) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [30](u6ej19.cs#L30) | Imprime `$"{numeros[i]}"`. |
| [33](u6ej19.cs#L33) | Guarda `Array.Empty<int>()` en `numeros`. |
| [34](u6ej19.cs#L34) | Termina aquí la función y devuelve `0`. |

Líneas [37–47](u6ej19.cs#L37): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u6ej20.cs](u6ej20.cs)

Sigue getSize, print en el programa y observa la salida «Cuantos numeros?».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej20.cpp).

**Prueba:** comparación con C++. Entrada: `4`.

<a id="u6ej20-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej20.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej20.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej20-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej20.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej20.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej20.cs#L9) | Guarda `getSize()` en `cantidad`. |
| [10](u6ej20.cs#L10) | Toma esta rama si `cantidad > 0` se cumple. |
| [12](u6ej20.cs#L12) | Guarda `create(cantidad)` en `numeros`. |
| [13](u6ej20.cs#L13) | Ejecuta `mostrar(numeros, cantidad)` con los valores disponibles en este punto. |
| [15](u6ej20.cs#L15) | Termina aquí la función y devuelve `0`. |

<a id="u6ej20-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](u6ej20.cs#L18) | Define `getSize` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [20](u6ej20.cs#L20) | Guarda `0` en `cantidad`. |
| [21](u6ej20.cs#L21) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [23](u6ej20.cs#L23) | Muestra sin cambiar de línea `"Cuantos numeros? "`. |
| [24](u6ej20.cs#L24) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [25](u6ej20.cs#L25) | Toma esta rama si `cantidad == 0` se cumple. |
| [27](u6ej20.cs#L27) | Sale del ciclo o de la alternativa actual. |
| [30](u6ej20.cs#L30) | Repite el bloque mientras `cantidad < 0` se cumple. |
| [31](u6ej20.cs#L31) | Termina aquí la función y devuelve `cantidad`. |

<a id="u6ej20-l34"></a>

| Línea | Qué hace |
|---:|---|
| [34](u6ej20.cs#L34) | Define `create` con los parámetros `int qty`. El cuerpo se ejecuta al invocarla. |
| [36](u6ej20.cs#L36) | Guarda `Array.Empty<int>()` en `numeros`. |
| [37](u6ej20.cs#L37) | Guarda `new int[qty]` en `numeros`. |
| [39](u6ej20.cs#L39) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < qty; i++`. |
| [41](u6ej20.cs#L41) | Guarda `Random.Shared.Next() % 100 + 1` en `numeros[i]`. |
| [43](u6ej20.cs#L43) | Termina aquí la función y devuelve `numeros`. |

<a id="u6ej20-l46"></a>

| Línea | Qué hace |
|---:|---|
| [46](u6ej20.cs#L46) | Define `mostrar` con los parámetros `int[] nums, int qty`. El cuerpo se ejecuta al invocarla. |
| [48](u6ej20.cs#L48) | Termina la línea de salida. |
| [49](u6ej20.cs#L49) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < qty; i++`. |
| [51](u6ej20.cs#L51) | Imprime `$"{nums[i]}"`. |

Líneas [55–65](u6ej20.cs#L55): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u6ej21.cs](u6ej21.cs)

Un puntero constante de C++ puede modificar el dato pero no cambiar de destino. Se deja comentada la reasignación que impediría compilar.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej21.cpp).

**Prueba:** comprobación de la adaptación; sin datos por teclado.

<a id="u6ej21-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej21.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej21.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej21-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej21.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej21.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej21.cs#L9) | Guarda `new char[] { 'M' }` en `letra`. |
| [10](u6ej21.cs#L10) | Guarda `'A'` en `vocal`. |
| [11](u6ej21.cs#L11) | Guarda `letra` en `ptrChr`. |
| [12](u6ej21.cs#L12) | Guarda `'Z'` en `ptrChr[0]`. |
| [15](u6ej21.cs#L15) | Termina aquí la función y devuelve `0`. |

## [u6ej22.cs](u6ej22.cs)

Una referencia de solo lectura no permite escribir en el dato. Se deja comentada la escritura que impediría compilar el original.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej22.cpp).

**Prueba:** comprobación de la adaptación; sin datos por teclado.

<a id="u6ej22-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej22.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej22.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej22-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej22.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej22.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej22.cs#L9) | Guarda `new char[] { 'M' }` en `letra`. |
| [10](u6ej22.cs#L10) | Guarda `new char[] { 'A' }` en `vocal`. |
| [11](u6ej22.cs#L11) | Guarda `letra` en `ptrChr`. |
| [13](u6ej22.cs#L13) | Guarda `vocal` en `ptrChr`. |
| [15](u6ej22.cs#L15) | Termina aquí la función y devuelve `0`. |

## [u6ej23.cs](u6ej23.cs)

Práctica u6ej23: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej23.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej23-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej23.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej23.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej23-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej23.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej23.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej23.cs#L9) | Guarda `{ 31, 19, 14, 74, 9 }` en `numeros`. |
| [10](u6ej23.cs#L10) | Guarda `numeros` en `numerosPtr`. |
| [11](u6ej23.cs#L11) | Guarda `0` en `indice`. |
| [12](u6ej23.cs#L12) | Repite el bloque mientras `indice < 5` se cumple. |
| [14](u6ej23.cs#L14) | Imprime `$"{indice}: {numerosPtr[indice]}"`. |
| [15](u6ej23.cs#L15) | Incrementa `indice` en una unidad. |
| [17](u6ej23.cs#L17) | Termina aquí la función y devuelve `0`. |

## [u6ej24.cs](u6ej24.cs)

Práctica u6ej24: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej24.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej24-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej24.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej24.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej24-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej24.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej24.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej24.cs#L9) | Guarda `{ 31, 19, 14, 74, 9 }` en `numeros`. |
| [10](u6ej24.cs#L10) | Guarda `numeros` en `numerosPtr`. |
| [11](u6ej24.cs#L11) | Guarda `0` en `indice`. |
| [12](u6ej24.cs#L12) | Repite el bloque mientras `indice < 5` se cumple. |
| [14](u6ej24.cs#L14) | Multiplica el valor de `numerosPtr[indice]` usando `2`. |
| [15](u6ej24.cs#L15) | Imprime `$"{indice}: {numerosPtr[indice]}"`. |
| [16](u6ej24.cs#L16) | Incrementa `indice` en una unidad. |
| [18](u6ej24.cs#L18) | Termina aquí la función y devuelve `0`. |

## [u6ej25.cs](u6ej25.cs)

Sigue los datos desde el mensaje «Direccion punteroA» hasta «punteroA es MENOR que punteroB». Las ubicaciones se muestran como etiquetas de variable e índice.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej25.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej25-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej25.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej25.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej25-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej25.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej25.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej25.cs#L9) | Guarda `5` en `SIZE`. |
| [10](u6ej25.cs#L10) | Guarda `{ 31, 19, 14, 74, 9 }` en `numeros`. |
| [11](u6ej25.cs#L11) | Guarda `numeros` en `numerosPtr`. |
| [12](u6ej25.cs#L12) | Guarda `numerosPtr` en `punteroA`. |
| [13](u6ej25.cs#L13) | Guarda `1` en `indicePunteroA`. |
| [14](u6ej25.cs#L14) | Guarda `numerosPtr` en `punteroB`. |
| [15](u6ej25.cs#L15) | Guarda `4` en `indicePunteroB`. |
| [16](u6ej25.cs#L16) | Imprime `$"Direccion punteroA: numeros[{indicePunteroA}]"`. |
| [17](u6ej25.cs#L17) | Imprime `$"Direccion punteroB: numeros[{indicePunteroB}]"`. |
| [18](u6ej25.cs#L18) | Termina la línea de salida. |
| [19](u6ej25.cs#L19) | Toma esta rama si `indicePunteroA > indicePunteroB` se cumple. |
| [21](u6ej25.cs#L21) | Muestra sin cambiar de línea `"punteroA es MAYOR que punteroB"`. |
| [23](u6ej25.cs#L23) | Toma esta rama si `if (indicePunteroA == indicePunteroB)` se cumple. |
| [25](u6ej25.cs#L25) | Muestra sin cambiar de línea `"puntero es IGUAL que punteroB"`. |
| [27](u6ej25.cs#L27) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [29](u6ej25.cs#L29) | Muestra sin cambiar de línea `"punteroA es MENOR que punteroB"`. |
| [31](u6ej25.cs#L31) | Termina la línea de salida. |
| [32](u6ej25.cs#L32) | Termina aquí la función y devuelve `0`. |

## [u6ej26.cs](u6ej26.cs)

Sigue los datos desde el mensaje «Cantidad de elementos».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej26.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="u6ej26-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej26.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej26.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej26-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej26.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej26.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej26.cs#L9) | Guarda `0` en `cantidad`. |
| [10](u6ej26.cs#L10) | Guarda `Array.Empty<int>()` en `arreglo`. |
| [11](u6ej26.cs#L11) | Muestra sin cambiar de línea `"Cantidad de elementos: "`. |
| [12](u6ej26.cs#L12) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [13](u6ej26.cs#L13) | Guarda `new int[cantidad]` en `arreglo`. |
| [15](u6ej26.cs#L15) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [17](u6ej26.cs#L17) | Guarda `0` en `arreglo[i]`. |
| [21](u6ej26.cs#L21) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [23](u6ej26.cs#L23) | Imprime `$"[{i}]: {arreglo[i]}"`. |
| [26](u6ej26.cs#L26) | Guarda `Array.Empty<int>()` en `arreglo`. |
| [28](u6ej26.cs#L28) | Termina aquí la función y devuelve `0`. |

Líneas [31–41](u6ej26.cs#L31): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u6ej27.cs](u6ej27.cs)

Sigue los datos desde el mensaje «Imprimiendo arreglo del primero al ultimo» hasta «Imprimiendo arreglo del ultimo al primero».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/UNIDAD_6_-_EjemplosV2/u6ej27.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u6ej27-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u6ej27.cs#L2) | Habilita los tipos de `System`. |
| [4](u6ej27.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u6ej27-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u6ej27.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u6ej27.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u6ej27.cs#L9) | Guarda `5` en `SIZE`. |
| [10](u6ej27.cs#L10) | Guarda `{ 31, 19, 14, 74, 9 }` en `numeros`. |
| [11](u6ej27.cs#L11) | Guarda `numeros` en `numerosPtr`. |
| [12](u6ej27.cs#L12) | Guarda `0` en `indiceNumerosPtr`. |
| [13](u6ej27.cs#L13) | Muestra sin cambiar de línea `"Imprimiendo arreglo del primero al ultimo\n"`. |
| [14](u6ej27.cs#L14) | Guarda `0` en `indice`. |
| [15](u6ej27.cs#L15) | Repite el bloque mientras `indice < SIZE` se cumple. |
| [17](u6ej27.cs#L17) | Imprime `$"[{indice}] (numeros[{indiceNumerosPtr}]): {numerosPtr[indiceNumerosPtr]}"`. |
| [18](u6ej27.cs#L18) | Incrementa `indice` en una unidad. |
| [19](u6ej27.cs#L19) | Incrementa `indiceNumerosPtr` en una unidad. |
| [21](u6ej27.cs#L21) | Muestra sin cambiar de línea `"\nImprimiendo arreglo del ultimo al primero\n"`. |
| [22](u6ej27.cs#L22) | Guarda `SIZE - 1` en `indice`. |
| [23](u6ej27.cs#L23) | Decrementa `indiceNumerosPtr` en una unidad. |
| [24](u6ej27.cs#L24) | Repite el bloque mientras `indice >= 0` se cumple. |
| [26](u6ej27.cs#L26) | Imprime `$"[{indice}] (numeros[{indiceNumerosPtr}]): {numerosPtr[indiceNumerosPtr]}"`. |
| [27](u6ej27.cs#L27) | Decrementa `indice` en una unidad. |
| [28](u6ej27.cs#L28) | Decrementa `indiceNumerosPtr` en una unidad. |
| [30](u6ej27.cs#L30) | Termina aquí la función y devuelve `0`. |
