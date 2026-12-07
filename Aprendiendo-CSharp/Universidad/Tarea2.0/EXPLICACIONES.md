# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [tarea1.cs](tarea1.cs)

Sigue los datos desde el mensaje «Ingrese el numero desde» hasta «No hay multiplos de 7 en ese intervalo».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/tarea1.cpp).

**Prueba:** comparación con C++. Entrada: `9 2 1 18`.

<a id="tarea1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](tarea1.cs#L2) | Habilita los tipos de `System`. |
| [4](tarea1.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="tarea1-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](tarea1.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](tarea1.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](tarea1.cs#L9) | Guarda `0` en `numDesde`. |
| [10](tarea1.cs#L10) | Guarda `0` en `numHasta`. |
| [11](tarea1.cs#L11) | Muestra sin cambiar de línea `"Ingrese el numero desde: "`. |
| [12](tarea1.cs#L12) | Lee el siguiente dato y lo convierte a número para `numDesde`. |
| [13](tarea1.cs#L13) | Muestra sin cambiar de línea `"Ingrese el numero hasta: "`. |
| [14](tarea1.cs#L14) | Lee el siguiente dato y lo convierte a número para `numHasta`. |
| [15](tarea1.cs#L15) | Repite el bloque mientras `numDesde >= numHasta` se cumple. |
| [17](tarea1.cs#L17) | Imprime `"El primer numero debe ser menor que el segundo."`. |
| [18](tarea1.cs#L18) | Muestra sin cambiar de línea `"Ingrese el numero desde: "`. |
| [19](tarea1.cs#L19) | Lee el siguiente dato y lo convierte a número para `numDesde`. |
| [20](tarea1.cs#L20) | Muestra sin cambiar de línea `"Ingrese el numero hasta: "`. |
| [21](tarea1.cs#L21) | Lee el siguiente dato y lo convierte a número para `numHasta`. |
| [23](tarea1.cs#L23) | Guarda `0` en `suma`. |
| [24](tarea1.cs#L24) | Guarda `0` en `cantidad`. |
| [25](tarea1.cs#L25) | Guarda `numDesde` en `numero`. |
| [26](tarea1.cs#L26) | Repite el bloque mientras `numero <= numHasta` se cumple. |
| [28](tarea1.cs#L28) | Toma esta rama si `numero % 7 == 0` se cumple. |
| [30](tarea1.cs#L30) | Añade al valor anterior de `suma` la expresión `numero`. |
| [31](tarea1.cs#L31) | Incrementa `cantidad` en una unidad. |
| [33](tarea1.cs#L33) | Incrementa `numero` en una unidad. |
| [35](tarea1.cs#L35) | Toma esta rama si `cantidad > 0` se cumple. |
| [37](tarea1.cs#L37) | Imprime `$"Promedio: {suma / cantidad:g6}"`. |
| [39](tarea1.cs#L39) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [41](tarea1.cs#L41) | Imprime `"No hay multiplos de 7 en ese intervalo."`. |
| [43](tarea1.cs#L43) | Termina aquí la función y devuelve `0`. |

Líneas [46–56](tarea1.cs#L46): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [tarea2.cs](tarea2.cs)

Práctica tarea2: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/tarea2.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="tarea2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](tarea2.cs#L2) | Habilita los tipos de `System`. |
| [4](tarea2.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="tarea2-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](tarea2.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](tarea2.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](tarea2.cs#L9) | Controla el índice con inicialización, condición de continuación y actualización: `int numero = 30; numero <= 300; numero++`. |
| [11](tarea2.cs#L11) | Guarda `true` en `esPrimo`. |
| [12](tarea2.cs#L12) | Guarda `2` en `divisor`. |
| [13](tarea2.cs#L13) | Repite el bloque mientras `divisor <= numero / divisor` se cumple. |
| [15](tarea2.cs#L15) | Toma esta rama si `numero % divisor == 0` se cumple. |
| [17](tarea2.cs#L17) | Guarda `false` en `esPrimo`. |
| [18](tarea2.cs#L18) | Sale del ciclo o de la alternativa actual. |
| [20](tarea2.cs#L20) | Incrementa `divisor` en una unidad. |
| [22](tarea2.cs#L22) | Toma esta rama si `esPrimo` se cumple. |
| [24](tarea2.cs#L24) | Muestra sin cambiar de línea `$"{numero} "`. |
| [27](tarea2.cs#L27) | Termina la línea de salida. |
| [28](tarea2.cs#L28) | Termina aquí la función y devuelve `0`. |

## [tarea3.cs](tarea3.cs)

Escriba un programa que lea dos números: double base y int exponente. El programa debe calcular la potencia de base elevado a exponente, considere además que el exponente puede ser negativo. Si exponente < 0; entonces potencia = 1 / base elevado al exponente positivo. La idea es no usar la función pow de la librería <cmath>, el objetivo es escribir un algoritmo que calcule la potencia.
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/tarea3.cpp).

**Prueba:** comparación con C++. Entrada: `2 -3`.

<a id="tarea3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](tarea3.cs#L2) | Habilita los tipos de `System`. |
| [4](tarea3.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="tarea3-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](tarea3.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](tarea3.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](tarea3.cs#L9) | Guarda `0` en `baseNumero`. |
| [10](tarea3.cs#L10) | Guarda `0` en `exponente`. |
| [11](tarea3.cs#L11) | Muestra sin cambiar de línea `"Ingrese la base: "`. |
| [12](tarea3.cs#L12) | Lee el siguiente dato y lo convierte a número para `baseNumero`. |
| [13](tarea3.cs#L13) | Muestra sin cambiar de línea `"Ingrese el exponente: "`. |
| [14](tarea3.cs#L14) | Lee el siguiente dato y lo convierte a número para `exponente`. |
| [15](tarea3.cs#L15) | Toma esta rama si `(baseNumero == 0) && (exponente < 0)` se cumple. |
| [17](tarea3.cs#L17) | Imprime `"No se puede dividir entre cero."`. |
| [18](tarea3.cs#L18) | Termina aquí la función y devuelve `0`. |
| [20](tarea3.cs#L20) | Guarda `1` en `potencia`. |
| [21](tarea3.cs#L21) | Guarda `exponente` en `repeticiones`. |
| [22](tarea3.cs#L22) | Toma esta rama si `repeticiones < 0` se cumple. |
| [24](tarea3.cs#L24) | Guarda `-repeticiones` en `repeticiones`. |
| [26](tarea3.cs#L26) | Controla el índice con inicialización, condición de continuación y actualización: `long i = 0; i < repeticiones; i++`. |
| [28](tarea3.cs#L28) | Multiplica el valor de `potencia` usando `baseNumero`. |
| [30](tarea3.cs#L30) | Toma esta rama si `exponente < 0` se cumple. |
| [32](tarea3.cs#L32) | Guarda `1 / potencia` en `potencia`. |
| [34](tarea3.cs#L34) | Imprime `$"Resultado: {potencia:g6}"`. |
| [35](tarea3.cs#L35) | Termina aquí la función y devuelve `0`. |

Líneas [38–48](tarea3.cs#L38): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).
