# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Tarea1.cs](Tarea1.cs)

Sigue leePuntuaciones, ordena, calculaPromedio en el programa y observa la salida «Cuantas puntuaciones desea introducir?».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Tarea1.cpp).

**Prueba:** comparación con C++. Entrada: `0 5 5 4 3 2 1`.

<a id="tarea1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea1.cs#L2) | Habilita los tipos de `System`. |
| [4](Tarea1.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="tarea1-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Tarea1.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Tarea1.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Tarea1.cs#L9) | Guarda `0` en `cantidad`. |
| [10](Tarea1.cs#L10) | Guarda `Array.Empty<double>()` en `puntuaciones`. |
| [11](Tarea1.cs#L11) | Guarda `0` en `promedio`. |
| [13](Tarea1.cs#L13) | Muestra sin cambiar de línea `"Cuantas puntuaciones desea introducir? "`. |
| [14](Tarea1.cs#L14) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [16](Tarea1.cs#L16) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [18](Tarea1.cs#L18) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca otra: "`. |
| [19](Tarea1.cs#L19) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [22](Tarea1.cs#L22) | Guarda `creaArreglo(cantidad)` en `puntuaciones`. |
| [24](Tarea1.cs#L24) | Ejecuta `leePuntuaciones(puntuaciones, cantidad)` con los valores disponibles en este punto. |
| [26](Tarea1.cs#L26) | Ejecuta `ordena(puntuaciones, cantidad)` con los valores disponibles en este punto. |
| [28](Tarea1.cs#L28) | Guarda `calculaPromedio(puntuaciones, cantidad)` en `promedio`. |
| [30](Tarea1.cs#L30) | Imprime `"\nPUNTUACIONES ORDENADAS"`. |
| [31](Tarea1.cs#L31) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [33](Tarea1.cs#L33) | Imprime `$"{puntuaciones[i]:g6}"`. |
| [36](Tarea1.cs#L36) | Imprime `$"\nPromedio de las puntuaciones: {promedio:F2}"`. |
| [39](Tarea1.cs#L39) | Guarda `Array.Empty<double>()` en `puntuaciones`. |
| [40](Tarea1.cs#L40) | Termina aquí la función y devuelve `0`. |

<a id="tarea1-l43"></a>

| Línea | Qué hace |
|---:|---|
| [43](Tarea1.cs#L43) | Define `creaArreglo` con los parámetros `int cantidad`. El cuerpo se ejecuta al invocarla. |
| [45](Tarea1.cs#L45) | Guarda `Array.Empty<double>()` en `arreglo`. |
| [46](Tarea1.cs#L46) | Guarda `new double[cantidad]` en `arreglo`. |
| [47](Tarea1.cs#L47) | Termina aquí la función y devuelve `arreglo`. |

<a id="tarea1-l50"></a>

| Línea | Qué hace |
|---:|---|
| [50](Tarea1.cs#L50) | Define `leePuntuaciones` con los parámetros `double[] arreglo, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [52](Tarea1.cs#L52) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [54](Tarea1.cs#L54) | Muestra sin cambiar de línea `$"Introduzca la puntuacion {i + 1}: "`. |
| [55](Tarea1.cs#L55) | Lee el siguiente dato y lo convierte a número para `arreglo[i]`. |

<a id="tarea1-l59"></a>

| Línea | Qué hace |
|---:|---|
| [59](Tarea1.cs#L59) | Define `ordena` con los parámetros `double[] arreglo, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [61](Tarea1.cs#L61) | Guarda `false` en `swap`. |
| [62](Tarea1.cs#L62) | Guarda `0` en `temp`. |
| [63](Tarea1.cs#L63) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [65](Tarea1.cs#L65) | Guarda `false` en `swap`. |
| [66](Tarea1.cs#L66) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad - 1; i++`. |
| [68](Tarea1.cs#L68) | Toma esta rama si `arreglo[i] > arreglo[i + 1]` se cumple. |
| [70](Tarea1.cs#L70) | Guarda `arreglo[i]` en `temp`. |
| [71](Tarea1.cs#L71) | Guarda `arreglo[i + 1]` en `arreglo[i]`. |
| [72](Tarea1.cs#L72) | Guarda `temp` en `1]`. |
| [73](Tarea1.cs#L73) | Guarda `true` en `swap`. |
| [77](Tarea1.cs#L77) | Repite el bloque mientras `swap` se cumple. |

<a id="tarea1-l80"></a>

| Línea | Qué hace |
|---:|---|
| [80](Tarea1.cs#L80) | Define `calculaPromedio` con los parámetros `double[] arreglo, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [82](Tarea1.cs#L82) | Guarda `0` en `suma`. |
| [83](Tarea1.cs#L83) | Guarda `0` en `promedio`. |
| [84](Tarea1.cs#L84) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [86](Tarea1.cs#L86) | Añade al valor anterior de `suma` la expresión `arreglo[i]`. |
| [88](Tarea1.cs#L88) | Guarda `suma / cantidad` en `promedio`. |
| [89](Tarea1.cs#L89) | Termina aquí la función y devuelve `promedio`. |

Líneas [92–102](Tarea1.cs#L92): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Tarea2.cs](Tarea2.cs)

Sigue mostrarArreglo en el programa y observa la salida «Introduzca el tamano del arreglo».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Tarea2.cpp).

**Prueba:** comparación con C++. Entrada: `3 2 5 1 5`.

<a id="tarea2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea2.cs#L2) | Habilita los tipos de `System`. |
| [4](Tarea2.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="tarea2-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Tarea2.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Tarea2.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Tarea2.cs#L9) | Guarda `0` en `tamanoActual`. |
| [10](Tarea2.cs#L10) | Guarda `0` en `nuevoTamano`. |
| [11](Tarea2.cs#L11) | Guarda `Array.Empty<int>()` en `numeros`. |
| [12](Tarea2.cs#L12) | Guarda `Array.Empty<int>()` en `nuevoArreglo`. |
| [14](Tarea2.cs#L14) | Muestra sin cambiar de línea `"Introduzca el tamano del arreglo: "`. |
| [15](Tarea2.cs#L15) | Lee el siguiente dato y lo convierte a número para `tamanoActual`. |
| [17](Tarea2.cs#L17) | Repite el bloque mientras `tamanoActual <= 0` se cumple. |
| [19](Tarea2.cs#L19) | Muestra sin cambiar de línea `"Tamano invalido. Introduzca otro: "`. |
| [20](Tarea2.cs#L20) | Lee el siguiente dato y lo convierte a número para `tamanoActual`. |
| [23](Tarea2.cs#L23) | Guarda `new int[tamanoActual]` en `numeros`. |
| [25](Tarea2.cs#L25) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < tamanoActual; i++`. |
| [27](Tarea2.cs#L27) | Muestra sin cambiar de línea `$"Introduzca el numero {i + 1}: "`. |
| [28](Tarea2.cs#L28) | Lee el siguiente dato y lo convierte a número para `numeros[i]`. |
| [31](Tarea2.cs#L31) | Imprime `"\nARREGLO ORIGINAL"`. |
| [32](Tarea2.cs#L32) | Ejecuta `mostrarArreglo(numeros, tamanoActual)` con los valores disponibles en este punto. |
| [34](Tarea2.cs#L34) | Muestra sin cambiar de línea `"\nIntroduzca el nuevo tamano del arreglo: "`. |
| [35](Tarea2.cs#L35) | Lee el siguiente dato y lo convierte a número para `nuevoTamano`. |
| [37](Tarea2.cs#L37) | Repite el bloque mientras `nuevoTamano <= 0` se cumple. |
| [39](Tarea2.cs#L39) | Muestra sin cambiar de línea `"Tamano invalido. Introduzca otro: "`. |
| [40](Tarea2.cs#L40) | Lee el siguiente dato y lo convierte a número para `nuevoTamano`. |
| [43](Tarea2.cs#L43) | Guarda `redimensionarArreglo(numeros, tamanoActual, nuevoTamano)` en `nuevoArreglo`. |
| [45](Tarea2.cs#L45) | Imprime `"\nARREGLO REDIMENSIONADO"`. |
| [46](Tarea2.cs#L46) | Ejecuta `mostrarArreglo(nuevoArreglo, nuevoTamano)` con los valores disponibles en este punto. |
| [50](Tarea2.cs#L50) | Guarda `Array.Empty<int>()` en `numeros`. |
| [51](Tarea2.cs#L51) | Guarda `Array.Empty<int>()` en `nuevoArreglo`. |
| [52](Tarea2.cs#L52) | Termina aquí la función y devuelve `0`. |

<a id="tarea2-l55"></a>

| Línea | Qué hace |
|---:|---|
| [55](Tarea2.cs#L55) | Define `redimensionarArreglo` con los parámetros `int[] arreglo, int tamanoActual, int nuevoTamano`. El cuerpo se ejecuta al invocarla. |
| [58](Tarea2.cs#L58) | Guarda `new int[nuevoTamano]` en `nuevo`. |
| [60](Tarea2.cs#L60) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < nuevoTamano; i++`. |
| [62](Tarea2.cs#L62) | Guarda `0` en `nuevo[i]`. |
| [65](Tarea2.cs#L65) | Guarda `0` en `cantidadCopiar`. |
| [66](Tarea2.cs#L66) | Toma esta rama si `nuevoTamano < tamanoActual` se cumple. |
| [68](Tarea2.cs#L68) | Guarda `nuevoTamano` en `cantidadCopiar`. |
| [70](Tarea2.cs#L70) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [72](Tarea2.cs#L72) | Guarda `tamanoActual` en `cantidadCopiar`. |
| [75](Tarea2.cs#L75) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidadCopiar; i++`. |
| [77](Tarea2.cs#L77) | Guarda `arreglo[i]` en `nuevo[i]`. |
| [80](Tarea2.cs#L80) | Termina aquí la función y devuelve `nuevo`. |

<a id="tarea2-l83"></a>

| Línea | Qué hace |
|---:|---|
| [83](Tarea2.cs#L83) | Define `mostrarArreglo` con los parámetros `int[] arreglo, int tamano`. El cuerpo se ejecuta al invocarla. |
| [85](Tarea2.cs#L85) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < tamano; i++`. |
| [87](Tarea2.cs#L87) | Muestra sin cambiar de línea `$"{arreglo[i]} "`. |
| [89](Tarea2.cs#L89) | Termina la línea de salida. |

Líneas [92–102](Tarea2.cs#L92): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Tarea3.cs](Tarea3.cs)

Sigue leerNumeros, calcularModa en el programa y observa la salida «Cuantos numeros desea introducir?».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Tarea3.cpp).

**Prueba:** comparación con C++. Entrada: `5 1 2 2 3 4`.

<a id="tarea3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea3.cs#L2) | Habilita los tipos de `System`. |
| [4](Tarea3.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="tarea3-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Tarea3.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Tarea3.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Tarea3.cs#L9) | Guarda `0` en `cantidad`. |
| [10](Tarea3.cs#L10) | Guarda `0` en `moda`. |
| [11](Tarea3.cs#L11) | Guarda `Array.Empty<int>()` en `numeros`. |
| [13](Tarea3.cs#L13) | Muestra sin cambiar de línea `"Cuantos numeros desea introducir? "`. |
| [14](Tarea3.cs#L14) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [16](Tarea3.cs#L16) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [18](Tarea3.cs#L18) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca otra: "`. |
| [19](Tarea3.cs#L19) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [22](Tarea3.cs#L22) | Guarda `new int[cantidad]` en `numeros`. |
| [24](Tarea3.cs#L24) | Ejecuta `leerNumeros(numeros, cantidad)` con los valores disponibles en este punto. |
| [26](Tarea3.cs#L26) | Guarda `calcularModa(numeros, cantidad)` en `moda`. |
| [28](Tarea3.cs#L28) | Imprime `"\nNUMEROS INTRODUCIDOS"`. |
| [29](Tarea3.cs#L29) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [31](Tarea3.cs#L31) | Muestra sin cambiar de línea `$"{numeros[i]} "`. |
| [33](Tarea3.cs#L33) | Termina la línea de salida. |
| [35](Tarea3.cs#L35) | Toma esta rama si `moda == -1` se cumple. |
| [37](Tarea3.cs#L37) | Imprime `"\nEl arreglo no tiene moda."`. |
| [39](Tarea3.cs#L39) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [41](Tarea3.cs#L41) | Imprime `$"\nLa moda del arreglo es: {moda}"`. |
| [45](Tarea3.cs#L45) | Guarda `Array.Empty<int>()` en `numeros`. |
| [46](Tarea3.cs#L46) | Termina aquí la función y devuelve `0`. |

<a id="tarea3-l49"></a>

| Línea | Qué hace |
|---:|---|
| [49](Tarea3.cs#L49) | Define `leerNumeros` con los parámetros `int[] arreglo, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [51](Tarea3.cs#L51) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [53](Tarea3.cs#L53) | Muestra sin cambiar de línea `$"Introduzca el numero {i + 1}: "`. |
| [54](Tarea3.cs#L54) | Lee el siguiente dato y lo convierte a número para `arreglo[i]`. |
| [56](Tarea3.cs#L56) | Repite el bloque mientras `arreglo[i] <= 0` se cumple. |
| [58](Tarea3.cs#L58) | Muestra sin cambiar de línea `"Numero invalido. Introduzca uno positivo: "`. |
| [59](Tarea3.cs#L59) | Lee el siguiente dato y lo convierte a número para `arreglo[i]`. |

<a id="tarea3-l64"></a>

| Línea | Qué hace |
|---:|---|
| [64](Tarea3.cs#L64) | Define `calcularModa` con los parámetros `int[] arreglo, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [66](Tarea3.cs#L66) | Guarda `-1` en `moda`. |
| [67](Tarea3.cs#L67) | Guarda `1` en `mayorFrecuencia`. |
| [68](Tarea3.cs#L68) | Guarda `0` en `frecuencia`. |
| [70](Tarea3.cs#L70) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [72](Tarea3.cs#L72) | Guarda `0` en `frecuencia`. |
| [74](Tarea3.cs#L74) | Controla el índice con inicialización, condición de continuación y actualización: `int j = 0; j < cantidad; j++`. |
| [76](Tarea3.cs#L76) | Toma esta rama si `arreglo[i] == arreglo[j]` se cumple. |
| [78](Tarea3.cs#L78) | Incrementa `frecuencia` en una unidad. |
| [83](Tarea3.cs#L83) | Toma esta rama si `frecuencia > mayorFrecuencia` se cumple. |
| [85](Tarea3.cs#L85) | Guarda `frecuencia` en `mayorFrecuencia`. |
| [86](Tarea3.cs#L86) | Guarda `arreglo[i]` en `moda`. |
| [89](Tarea3.cs#L89) | Termina aquí la función y devuelve `moda`. |

Líneas [92–102](Tarea3.cs#L92): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Tarea4.cs](Tarea4.cs)

Sigue leerNumeros, mostrarArreglo en el programa y observa la salida «Cuantos numeros desea introducir?».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Tarea4.cpp).

**Prueba:** comparación con C++. Entrada: `4 1 2 3 4`.

<a id="tarea4-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea4.cs#L2) | Habilita los tipos de `System`. |
| [4](Tarea4.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="tarea4-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Tarea4.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Tarea4.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Tarea4.cs#L9) | Guarda `0` en `cantidad`. |
| [10](Tarea4.cs#L10) | Guarda `Array.Empty<int>()` en `numeros`. |
| [11](Tarea4.cs#L11) | Guarda `Array.Empty<int>()` en `invertido`. |
| [13](Tarea4.cs#L13) | Muestra sin cambiar de línea `"Cuantos numeros desea introducir? "`. |
| [14](Tarea4.cs#L14) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [16](Tarea4.cs#L16) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [18](Tarea4.cs#L18) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca otra: "`. |
| [19](Tarea4.cs#L19) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [22](Tarea4.cs#L22) | Guarda `new int[cantidad]` en `numeros`. |
| [24](Tarea4.cs#L24) | Ejecuta `leerNumeros(numeros, cantidad)` con los valores disponibles en este punto. |
| [26](Tarea4.cs#L26) | Guarda `invertirArreglo(numeros, cantidad)` en `invertido`. |
| [28](Tarea4.cs#L28) | Imprime `"\nARREGLO ORIGINAL"`. |
| [29](Tarea4.cs#L29) | Ejecuta `mostrarArreglo(numeros, cantidad)` con los valores disponibles en este punto. |
| [31](Tarea4.cs#L31) | Imprime `"\nARREGLO INVERTIDO"`. |
| [32](Tarea4.cs#L32) | Ejecuta `mostrarArreglo(invertido, cantidad)` con los valores disponibles en este punto. |
| [36](Tarea4.cs#L36) | Guarda `Array.Empty<int>()` en `numeros`. |
| [37](Tarea4.cs#L37) | Guarda `Array.Empty<int>()` en `invertido`. |
| [38](Tarea4.cs#L38) | Termina aquí la función y devuelve `0`. |

<a id="tarea4-l41"></a>

| Línea | Qué hace |
|---:|---|
| [41](Tarea4.cs#L41) | Define `leerNumeros` con los parámetros `int[] arreglo, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [43](Tarea4.cs#L43) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [45](Tarea4.cs#L45) | Muestra sin cambiar de línea `$"Introduzca el numero {i + 1}: "`. |
| [46](Tarea4.cs#L46) | Lee el siguiente dato y lo convierte a número para `arreglo[i]`. |

<a id="tarea4-l50"></a>

| Línea | Qué hace |
|---:|---|
| [50](Tarea4.cs#L50) | Define `invertirArreglo` con los parámetros `int[] arreglo, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [53](Tarea4.cs#L53) | Guarda `new int[cantidad]` en `nuevo`. |
| [55](Tarea4.cs#L55) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [57](Tarea4.cs#L57) | Guarda `arreglo[cantidad - 1 - i]` en `nuevo[i]`. |
| [60](Tarea4.cs#L60) | Termina aquí la función y devuelve `nuevo`. |

<a id="tarea4-l63"></a>

| Línea | Qué hace |
|---:|---|
| [63](Tarea4.cs#L63) | Define `mostrarArreglo` con los parámetros `int[] arreglo, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [65](Tarea4.cs#L65) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [67](Tarea4.cs#L67) | Muestra sin cambiar de línea `$"{arreglo[i]} "`. |
| [69](Tarea4.cs#L69) | Termina la línea de salida. |

Líneas [72–82](Tarea4.cs#L72): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).
