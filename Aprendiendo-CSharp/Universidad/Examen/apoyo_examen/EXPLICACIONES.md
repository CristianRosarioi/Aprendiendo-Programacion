# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [01_operaciones_basicas.cs](01_operaciones_basicas.cs)

Enunciado: Leer dos enteros y mostrar suma, resta, producto, cocientes y residuo. Conceptos: int, double, operadores + - * / %, cin, cout, if y división. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/01_operaciones_basicas.cpp).

**Prueba:** comparación con C++. Entrada: `7 3`.

<a id="01-operaciones-basicas-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](01_operaciones_basicas.cs#L2) | Habilita los tipos de `System`. |
| [4](01_operaciones_basicas.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="01-operaciones-basicas-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](01_operaciones_basicas.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](01_operaciones_basicas.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](01_operaciones_basicas.cs#L9) | Guarda `0` en `primero`. |
| [11](01_operaciones_basicas.cs#L11) | Guarda `0` en `segundo`. |
| [13](01_operaciones_basicas.cs#L13) | Muestra sin cambiar de línea `"Primer entero: "`. |
| [14](01_operaciones_basicas.cs#L14) | Lee el siguiente dato y lo convierte a número para `primero`. |
| [15](01_operaciones_basicas.cs#L15) | Muestra sin cambiar de línea `"Segundo entero: "`. |
| [16](01_operaciones_basicas.cs#L16) | Lee el siguiente dato y lo convierte a número para `segundo`. |
| [17](01_operaciones_basicas.cs#L17) | Imprime `$"Suma: {primero + segundo}"`. |
| [18](01_operaciones_basicas.cs#L18) | Imprime `$"Resta: {primero - segundo}"`. |
| [19](01_operaciones_basicas.cs#L19) | Imprime `$"Producto: {primero * segundo}"`. |
| [21](01_operaciones_basicas.cs#L21) | Toma esta rama si `segundo != 0` se cumple. |
| [23](01_operaciones_basicas.cs#L23) | Imprime `$"Division entera: {primero / segundo}"`. |
| [25](01_operaciones_basicas.cs#L25) | Guarda `(double)(primero) / segundo` en `cocienteDecimal`. |
| [26](01_operaciones_basicas.cs#L26) | Imprime `$"Division decimal: {cocienteDecimal:g6}"`. |
| [28](01_operaciones_basicas.cs#L28) | Imprime `$"Residuo: {primero % segundo}"`. |
| [30](01_operaciones_basicas.cs#L30) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [32](01_operaciones_basicas.cs#L32) | Imprime `"No se puede dividir ni obtener residuo entre cero."`. |
| [35](01_operaciones_basicas.cs#L35) | Termina aquí la función y devuelve `0`. |

Líneas [38–48](01_operaciones_basicas.cs#L38): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [02_condiciones.cs](02_condiciones.cs)

Enunciado: Comparar dos enteros y decir si el primero es mayor, menor o igual. Conceptos: if, else if, else; relaciones >, <, ==. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/02_condiciones.cpp).

**Prueba:** comparación con C++. Entrada: `7 3`.

<a id="02-condiciones-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](02_condiciones.cs#L2) | Habilita los tipos de `System`. |
| [4](02_condiciones.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="02-condiciones-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](02_condiciones.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](02_condiciones.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](02_condiciones.cs#L9) | Guarda `0` en `primero`. |
| [11](02_condiciones.cs#L11) | Guarda `0` en `segundo`. |
| [13](02_condiciones.cs#L13) | Muestra sin cambiar de línea `"Primer entero: "`. |
| [14](02_condiciones.cs#L14) | Lee el siguiente dato y lo convierte a número para `primero`. |
| [15](02_condiciones.cs#L15) | Muestra sin cambiar de línea `"Segundo entero: "`. |
| [16](02_condiciones.cs#L16) | Lee el siguiente dato y lo convierte a número para `segundo`. |
| [18](02_condiciones.cs#L18) | Toma esta rama si `primero > segundo` se cumple. |
| [20](02_condiciones.cs#L20) | Imprime `"El primero es mayor que el segundo."`. |
| [22](02_condiciones.cs#L22) | Toma esta rama si `if (primero < segundo)` se cumple. |
| [24](02_condiciones.cs#L24) | Imprime `"El primero es menor que el segundo."`. |
| [26](02_condiciones.cs#L26) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [29](02_condiciones.cs#L29) | Imprime `"Son iguales."`. |
| [32](02_condiciones.cs#L32) | Termina aquí la función y devuelve `0`. |

Líneas [35–45](02_condiciones.cs#L35): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [03_validacion_intervalo.cs](03_validacion_intervalo.cs)

Enunciado: Leer dos enteros hasta que el primero sea menor que el segundo. Conceptos: while, comparación >= y validación antes de continuar. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/03_validacion_intervalo.cpp).

**Prueba:** comparación con C++. Entrada: `6 1 2 18`.

<a id="03-validacion-intervalo-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](03_validacion_intervalo.cs#L2) | Habilita los tipos de `System`. |
| [4](03_validacion_intervalo.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="03-validacion-intervalo-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](03_validacion_intervalo.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](03_validacion_intervalo.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](03_validacion_intervalo.cs#L9) | Guarda `0` en `inicio`. |
| [11](03_validacion_intervalo.cs#L11) | Guarda `0` en `final`. |
| [13](03_validacion_intervalo.cs#L13) | Muestra sin cambiar de línea `"Inicio y final: "`. |
| [14](03_validacion_intervalo.cs#L14) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [15](03_validacion_intervalo.cs#L15) | Lee el siguiente dato y lo convierte a número para `final`. |
| [17](03_validacion_intervalo.cs#L17) | Repite el bloque mientras `inicio >= final` se cumple. |
| [19](03_validacion_intervalo.cs#L19) | Muestra sin cambiar de línea `"Intervalo invalido; escriba inicio < final: "`. |
| [20](03_validacion_intervalo.cs#L20) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [21](03_validacion_intervalo.cs#L21) | Lee el siguiente dato y lo convierte a número para `final`. |
| [25](03_validacion_intervalo.cs#L25) | Imprime `$"Intervalo valido: [{inicio}, {final}]"`. |
| [26](03_validacion_intervalo.cs#L26) | Termina aquí la función y devuelve `0`. |

Líneas [29–39](03_validacion_intervalo.cs#L29): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [04_tabla_multiplicar.cs](04_tabla_multiplicar.cs)

Enunciado: Mostrar la tabla del número leído desde 1 hasta 10. Conceptos: for, variable de control, multiplicación. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/04_tabla_multiplicar.cpp).

**Prueba:** comparación con C++. Entrada: `7`.

<a id="04-tabla-multiplicar-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](04_tabla_multiplicar.cs#L2) | Habilita los tipos de `System`. |
| [4](04_tabla_multiplicar.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="04-tabla-multiplicar-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](04_tabla_multiplicar.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](04_tabla_multiplicar.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](04_tabla_multiplicar.cs#L9) | Guarda `0` en `numero`. |
| [11](04_tabla_multiplicar.cs#L11) | Muestra sin cambiar de línea `"Numero para la tabla: "`. |
| [12](04_tabla_multiplicar.cs#L12) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [14](04_tabla_multiplicar.cs#L14) | Controla el índice con inicialización, condición de continuación y actualización: `int factor = 1; factor <= 10; factor++`. |
| [16](04_tabla_multiplicar.cs#L16) | Imprime `$"{numero} x {factor} = {numero * factor}"`. |
| [19](04_tabla_multiplicar.cs#L19) | Termina aquí la función y devuelve `0`. |

Líneas [22–32](04_tabla_multiplicar.cs#L22): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [05_contadores_acumuladores.cs](05_contadores_acumuladores.cs)

Enunciado: Leer una cantidad de enteros, clasificarlos y sumar sus valores. Conceptos: for, contadores, acumulador, if / else if / else. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/05_contadores_acumuladores.cpp).

**Prueba:** comparación con C++. Entrada: `3 7 -1 0`.

<a id="05-contadores-acumuladores-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](05_contadores_acumuladores.cs#L2) | Habilita los tipos de `System`. |
| [4](05_contadores_acumuladores.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="05-contadores-acumuladores-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](05_contadores_acumuladores.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](05_contadores_acumuladores.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](05_contadores_acumuladores.cs#L9) | Guarda `0` en `cantidad`. |
| [11](05_contadores_acumuladores.cs#L11) | Guarda `0` en `numero`. |
| [13](05_contadores_acumuladores.cs#L13) | Guarda `0` en `positivos`. |
| [15](05_contadores_acumuladores.cs#L15) | Guarda `0` en `negativos`. |
| [16](05_contadores_acumuladores.cs#L16) | Guarda `0` en `ceros`. |
| [17](05_contadores_acumuladores.cs#L17) | Guarda `0` en `suma`. |
| [19](05_contadores_acumuladores.cs#L19) | Muestra sin cambiar de línea `"Cantidad positiva de numeros: "`. |
| [20](05_contadores_acumuladores.cs#L20) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [21](05_contadores_acumuladores.cs#L21) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [23](05_contadores_acumuladores.cs#L23) | Muestra sin cambiar de línea `"Debe ser positiva. Cantidad: "`. |
| [24](05_contadores_acumuladores.cs#L24) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [27](05_contadores_acumuladores.cs#L27) | Controla el índice con inicialización, condición de continuación y actualización: `int posicion = 1; posicion <= cantidad; posicion++`. |
| [29](05_contadores_acumuladores.cs#L29) | Muestra sin cambiar de línea `$"Numero {posicion}: "`. |
| [30](05_contadores_acumuladores.cs#L30) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [31](05_contadores_acumuladores.cs#L31) | Añade al valor anterior de `suma` la expresión `numero`. |
| [33](05_contadores_acumuladores.cs#L33) | Toma esta rama si `numero > 0` se cumple. |
| [35](05_contadores_acumuladores.cs#L35) | Incrementa `positivos` en una unidad. |
| [38](05_contadores_acumuladores.cs#L38) | Toma esta rama si `if (numero < 0)` se cumple. |
| [40](05_contadores_acumuladores.cs#L40) | Incrementa `negativos` en una unidad. |
| [42](05_contadores_acumuladores.cs#L42) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [44](05_contadores_acumuladores.cs#L44) | Incrementa `ceros` en una unidad. |
| [48](05_contadores_acumuladores.cs#L48) | Imprime `$"Positivos: {positivos}, negativos: {negativos}, ceros: {ceros}, suma: {suma}"`. |
| [49](05_contadores_acumuladores.cs#L49) | Termina aquí la función y devuelve `0`. |

Líneas [52–62](05_contadores_acumuladores.cs#L52): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [06_promedio_multiplos_7.cs](06_promedio_multiplos_7.cs)

Enunciado: Promediar los múltiplos de 7 de [inicio, final], con inicio < final. Conceptos: validación, while, %, contador, acumulador, promedio decimal. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/06_promedio_multiplos_7.cpp).

**Prueba:** comparación con C++. Entrada: `2 18`.

<a id="06-promedio-multiplos-7-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](06_promedio_multiplos_7.cs#L2) | Habilita los tipos de `System`. |
| [4](06_promedio_multiplos_7.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="06-promedio-multiplos-7-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](06_promedio_multiplos_7.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](06_promedio_multiplos_7.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](06_promedio_multiplos_7.cs#L9) | Guarda `0` en `inicio`. |
| [11](06_promedio_multiplos_7.cs#L11) | Guarda `0` en `final`. |
| [13](06_promedio_multiplos_7.cs#L13) | Guarda `0` en `actual`. |
| [15](06_promedio_multiplos_7.cs#L15) | Guarda `0` en `cantidad`. |
| [17](06_promedio_multiplos_7.cs#L17) | Guarda `0` en `suma`. |
| [19](06_promedio_multiplos_7.cs#L19) | Muestra sin cambiar de línea `"Inicio y final (inicio < final): "`. |
| [20](06_promedio_multiplos_7.cs#L20) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [21](06_promedio_multiplos_7.cs#L21) | Lee el siguiente dato y lo convierte a número para `final`. |
| [22](06_promedio_multiplos_7.cs#L22) | Repite el bloque mientras `inicio >= final` se cumple. |
| [24](06_promedio_multiplos_7.cs#L24) | Muestra sin cambiar de línea `"Intervalo invalido. Escriba ambos otra vez: "`. |
| [25](06_promedio_multiplos_7.cs#L25) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [26](06_promedio_multiplos_7.cs#L26) | Lee el siguiente dato y lo convierte a número para `final`. |
| [28](06_promedio_multiplos_7.cs#L28) | Guarda `inicio` en `actual`. |
| [30](06_promedio_multiplos_7.cs#L30) | Repite el bloque mientras `actual <= final` se cumple. |
| [33](06_promedio_multiplos_7.cs#L33) | Toma esta rama si `actual % 7 == 0` se cumple. |
| [36](06_promedio_multiplos_7.cs#L36) | Añade al valor anterior de `suma` la expresión `actual`. |
| [38](06_promedio_multiplos_7.cs#L38) | Incrementa `cantidad` en una unidad. |
| [42](06_promedio_multiplos_7.cs#L42) | Toma esta rama si `actual == final` se cumple. |
| [44](06_promedio_multiplos_7.cs#L44) | Sale del ciclo o de la alternativa actual. |
| [46](06_promedio_multiplos_7.cs#L46) | Incrementa `actual` en una unidad. |
| [49](06_promedio_multiplos_7.cs#L49) | Toma esta rama si `cantidad == 0` se cumple. |
| [51](06_promedio_multiplos_7.cs#L51) | Imprime `"No hay multiplos de 7; no existe promedio."`. |
| [53](06_promedio_multiplos_7.cs#L53) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [56](06_promedio_multiplos_7.cs#L56) | Guarda `(double)(suma) / cantidad` en `promedio`. |
| [57](06_promedio_multiplos_7.cs#L57) | Imprime `$"Cantidad: {cantidad}, suma: {suma}, promedio: {promedio:g6}"`. |
| [59](06_promedio_multiplos_7.cs#L59) | Termina aquí la función y devuelve `0`. |

Líneas [62–72](06_promedio_multiplos_7.cs#L62): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [07_numeros_primos.cs](07_numeros_primos.cs)

Enunciado: Mostrar todos los números primos desde 30 hasta 300. Conceptos: ciclos for anidados, %, divisibilidad, contador de divisores. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/07_numeros_primos.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="07-numeros-primos-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](07_numeros_primos.cs#L2) | Habilita los tipos de `System`. |
| [4](07_numeros_primos.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="07-numeros-primos-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](07_numeros_primos.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](07_numeros_primos.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](07_numeros_primos.cs#L9) | Controla el índice con inicialización, condición de continuación y actualización: `int numero = 30; numero <= 300; numero++`. |
| [11](07_numeros_primos.cs#L11) | Guarda `0` en `divisores`. |
| [13](07_numeros_primos.cs#L13) | Controla el índice con inicialización, condición de continuación y actualización: `int posible = 1; posible <= numero; posible++`. |
| [16](07_numeros_primos.cs#L16) | Toma esta rama si `numero % posible == 0` se cumple. |
| [18](07_numeros_primos.cs#L18) | Incrementa `divisores` en una unidad. |
| [23](07_numeros_primos.cs#L23) | Toma esta rama si `divisores == 2` se cumple. |
| [26](07_numeros_primos.cs#L26) | Muestra sin cambiar de línea `$"{numero} "`. |
| [30](07_numeros_primos.cs#L30) | Termina la línea de salida. |
| [31](07_numeros_primos.cs#L31) | Termina aquí la función y devuelve `0`. |

## [08_potencia_sin_pow.cs](08_potencia_sin_pow.cs)

Enunciado: Calcular base^exponente por multiplicaciones, sin pow. Conceptos: double, int, while, *=, exponentes positivos, cero y negativos. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/08_potencia_sin_pow.cpp).

**Prueba:** comparación con C++. Entrada: `2 -3`.

<a id="08-potencia-sin-pow-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](08_potencia_sin_pow.cs#L2) | Habilita los tipos de `System`. |
| [4](08_potencia_sin_pow.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="08-potencia-sin-pow-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](08_potencia_sin_pow.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](08_potencia_sin_pow.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](08_potencia_sin_pow.cs#L9) | Guarda `0` en `baseNumero`. |
| [11](08_potencia_sin_pow.cs#L11) | Guarda `0` en `exponente`. |
| [13](08_potencia_sin_pow.cs#L13) | Guarda `1.0` en `potencia`. |
| [15](08_potencia_sin_pow.cs#L15) | Muestra sin cambiar de línea `"Base: "`. |
| [16](08_potencia_sin_pow.cs#L16) | Lee el siguiente dato y lo convierte a número para `baseNumero`. |
| [17](08_potencia_sin_pow.cs#L17) | Muestra sin cambiar de línea `"Exponente entero: "`. |
| [18](08_potencia_sin_pow.cs#L18) | Lee el siguiente dato y lo convierte a número para `exponente`. |
| [19](08_potencia_sin_pow.cs#L19) | Toma esta rama si `(baseNumero == 0.0) && (exponente < 0)` se cumple. |
| [21](08_potencia_sin_pow.cs#L21) | Imprime `"No existe: requeriria dividir entre cero."`. |
| [22](08_potencia_sin_pow.cs#L22) | Termina aquí la función y devuelve `0`. |
| [24](08_potencia_sin_pow.cs#L24) | Toma esta rama si `exponente >= 0` se cumple. |
| [26](08_potencia_sin_pow.cs#L26) | Guarda `exponente` en `pendientes`. |
| [28](08_potencia_sin_pow.cs#L28) | Repite el bloque mientras `pendientes > 0` se cumple. |
| [30](08_potencia_sin_pow.cs#L30) | Multiplica el valor de `potencia` usando `baseNumero`. |
| [32](08_potencia_sin_pow.cs#L32) | Decrementa `pendientes` en una unidad. |
| [37](08_potencia_sin_pow.cs#L37) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [39](08_potencia_sin_pow.cs#L39) | Guarda `exponente` en `pendientes`. |
| [41](08_potencia_sin_pow.cs#L41) | Guarda `1.0 / baseNumero` en `inversa`. |
| [43](08_potencia_sin_pow.cs#L43) | Repite el bloque mientras `pendientes < 0` se cumple. |
| [45](08_potencia_sin_pow.cs#L45) | Multiplica el valor de `potencia` usando `inversa`. |
| [47](08_potencia_sin_pow.cs#L47) | Incrementa `pendientes` en una unidad. |
| [51](08_potencia_sin_pow.cs#L51) | Imprime `$"Resultado: {potencia:g6}"`. |
| [52](08_potencia_sin_pow.cs#L52) | Termina aquí la función y devuelve `0`. |

Líneas [55–65](08_potencia_sin_pow.cs#L55): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [09_lectura_texto.cs](09_lectura_texto.cs)

Enunciado: Leer edad y nombre completo, mostrar longitud y primer carácter. Conceptos: string, getline, cin.ignore, size, at e índices desde cero. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/09_lectura_texto.cpp).

**Prueba:** comparación con C++. Entrada: `20 ↵ Ana Ruiz`.

<a id="09-lectura-texto-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](09_lectura_texto.cs#L2) | Habilita los tipos de `System`. |
| [4](09_lectura_texto.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="09-lectura-texto-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](09_lectura_texto.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](09_lectura_texto.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](09_lectura_texto.cs#L9) | Guarda `0` en `edad`. |
| [11](09_lectura_texto.cs#L11) | Guarda `""` en `nombre`. |
| [13](09_lectura_texto.cs#L13) | Muestra sin cambiar de línea `"Edad: "`. |
| [14](09_lectura_texto.cs#L14) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [17](09_lectura_texto.cs#L17) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [18](09_lectura_texto.cs#L18) | Muestra sin cambiar de línea `"Nombre completo: "`. |
| [19](09_lectura_texto.cs#L19) | Lee una línea completa para `nombre`. |
| [21](09_lectura_texto.cs#L21) | Imprime `$"Edad: {edad}, longitud: {nombre.Length}"`. |
| [23](09_lectura_texto.cs#L23) | Toma esta rama si `!(nombre.Length == 0)` se cumple. |
| [25](09_lectura_texto.cs#L25) | Imprime `$"Primer caracter: {nombre[0]}"`. |
| [27](09_lectura_texto.cs#L27) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [29](09_lectura_texto.cs#L29) | Imprime `"El nombre esta vacio; no tiene primer caracter."`. |
| [32](09_lectura_texto.cs#L32) | Termina aquí la función y devuelve `0`. |

Líneas [35–45](09_lectura_texto.cs#L35): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [10_clasificar_caracteres.cs](10_clasificar_caracteres.cs)

Enunciado: Contar mayúsculas, minúsculas, dígitos, puntuación y alfanuméricos. Conceptos: string, getline, at, size, for y funciones de <cctype>. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/10_clasificar_caracteres.cpp).

**Prueba:** comparación con C++. Entrada: `Hola 2!`.

<a id="10-clasificar-caracteres-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](10_clasificar_caracteres.cs#L2) | Habilita los tipos de `System`. |
| [4](10_clasificar_caracteres.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="10-clasificar-caracteres-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](10_clasificar_caracteres.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](10_clasificar_caracteres.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](10_clasificar_caracteres.cs#L9) | Guarda `""` en `texto`. |
| [11](10_clasificar_caracteres.cs#L11) | Guarda `0` en `mayusculas`. |
| [13](10_clasificar_caracteres.cs#L13) | Guarda `0` en `minusculas`. |
| [14](10_clasificar_caracteres.cs#L14) | Guarda `0` en `digitos`. |
| [15](10_clasificar_caracteres.cs#L15) | Guarda `0` en `puntuacion`. |
| [16](10_clasificar_caracteres.cs#L16) | Guarda `0` en `alfanumericos`. |
| [17](10_clasificar_caracteres.cs#L17) | Muestra sin cambiar de línea `"Texto: "`. |
| [18](10_clasificar_caracteres.cs#L18) | Lee una línea completa para `texto`. |
| [20](10_clasificar_caracteres.cs#L20) | Guarda `(int)(texto.Length)` en `longitud`. |
| [21](10_clasificar_caracteres.cs#L21) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < longitud; i++`. |
| [26](10_clasificar_caracteres.cs#L26) | Guarda `texto[i]` en `caracter`. |
| [27](10_clasificar_caracteres.cs#L27) | Toma esta rama si `char.IsUpper((char)(caracter))` se cumple. |
| [29](10_clasificar_caracteres.cs#L29) | Incrementa `mayusculas` en una unidad. |
| [32](10_clasificar_caracteres.cs#L32) | Toma esta rama si `char.IsLower((char)(caracter))` se cumple. |
| [34](10_clasificar_caracteres.cs#L34) | Incrementa `minusculas` en una unidad. |
| [37](10_clasificar_caracteres.cs#L37) | Toma esta rama si `char.IsAsciiDigit((char)(caracter))` se cumple. |
| [39](10_clasificar_caracteres.cs#L39) | Incrementa `digitos` en una unidad. |
| [42](10_clasificar_caracteres.cs#L42) | Toma esta rama si `(!char.IsAsciiLetterOrDigit((char)(caracter)) && !char.IsWhiteSpace((char)(caracter)) && !char.IsControl((char)(caracter)))` se cumple. |
| [44](10_clasificar_caracteres.cs#L44) | Incrementa `puntuacion` en una unidad. |
| [47](10_clasificar_caracteres.cs#L47) | Toma esta rama si `char.IsAsciiLetterOrDigit((char)(caracter))` se cumple. |
| [49](10_clasificar_caracteres.cs#L49) | Incrementa `alfanumericos` en una unidad. |
| [55](10_clasificar_caracteres.cs#L55) | Imprime `$"Mayusculas: {mayusculas}"`. |
| [56](10_clasificar_caracteres.cs#L56) | Imprime `$"Minusculas: {minusculas}"`. |
| [57](10_clasificar_caracteres.cs#L57) | Imprime `$"Digitos: {digitos}"`. |
| [58](10_clasificar_caracteres.cs#L58) | Imprime `$"Puntuacion: {puntuacion}"`. |
| [59](10_clasificar_caracteres.cs#L59) | Imprime `$"Alfanumericos: {alfanumericos}"`. |
| [60](10_clasificar_caracteres.cs#L60) | Termina aquí la función y devuelve `0`. |

## [11_contar_vocales.cs](11_contar_vocales.cs)

Enunciado: Contar por separado a, e, i, o, u sin distinguir mayúsculas. Conceptos: string, recorrido por posición, contadores, tolower de <cctype>. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/11_contar_vocales.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz`.

<a id="11-contar-vocales-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](11_contar_vocales.cs#L2) | Habilita los tipos de `System`. |
| [4](11_contar_vocales.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="11-contar-vocales-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](11_contar_vocales.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](11_contar_vocales.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](11_contar_vocales.cs#L9) | Guarda `""` en `texto`. |
| [11](11_contar_vocales.cs#L11) | Guarda `0` en `aes`. |
| [12](11_contar_vocales.cs#L12) | Guarda `0` en `ees`. |
| [13](11_contar_vocales.cs#L13) | Guarda `0` en `ies`. |
| [14](11_contar_vocales.cs#L14) | Guarda `0` en `oes`. |
| [15](11_contar_vocales.cs#L15) | Guarda `0` en `ues`. |
| [17](11_contar_vocales.cs#L17) | Muestra sin cambiar de línea `"Texto: "`. |
| [18](11_contar_vocales.cs#L18) | Lee una línea completa para `texto`. |
| [19](11_contar_vocales.cs#L19) | Guarda `(int)(texto.Length)` en `longitud`. |
| [21](11_contar_vocales.cs#L21) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < longitud; i++`. |
| [25](11_contar_vocales.cs#L25) | Guarda `char.ToLowerInvariant(texto[i])` en `letra`. |
| [26](11_contar_vocales.cs#L26) | Toma esta rama si `letra == 'a'` se cumple. |
| [28](11_contar_vocales.cs#L28) | Incrementa `aes` en una unidad. |
| [30](11_contar_vocales.cs#L30) | Toma esta rama si `if (letra == 'e')` se cumple. |
| [32](11_contar_vocales.cs#L32) | Incrementa `ees` en una unidad. |
| [34](11_contar_vocales.cs#L34) | Toma esta rama si `if (letra == 'i')` se cumple. |
| [36](11_contar_vocales.cs#L36) | Incrementa `ies` en una unidad. |
| [38](11_contar_vocales.cs#L38) | Toma esta rama si `if (letra == 'o')` se cumple. |
| [40](11_contar_vocales.cs#L40) | Incrementa `oes` en una unidad. |
| [42](11_contar_vocales.cs#L42) | Toma esta rama si `if (letra == 'u')` se cumple. |
| [44](11_contar_vocales.cs#L44) | Incrementa `ues` en una unidad. |
| [48](11_contar_vocales.cs#L48) | Imprime `$"a: {aes}, e: {ees}, i: {ies}, o: {oes}, u: {ues}"`. |
| [49](11_contar_vocales.cs#L49) | Termina aquí la función y devuelve `0`. |

## [12_buscar_caracter.cs](12_buscar_caracter.cs)

Enunciado: Leer un texto y un carácter; contar cuántas veces aparece. Conceptos: char frente a string, getline, for, at, comparación ==. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/12_buscar_caracter.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Maria ↵ a`.

<a id="12-buscar-caracter-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](12_buscar_caracter.cs#L2) | Habilita los tipos de `System`. |
| [4](12_buscar_caracter.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="12-buscar-caracter-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](12_buscar_caracter.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](12_buscar_caracter.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](12_buscar_caracter.cs#L9) | Guarda `""` en `texto`. |
| [11](12_buscar_caracter.cs#L11) | Guarda `'\0'` en `buscado`. |
| [13](12_buscar_caracter.cs#L13) | Guarda `0` en `apariciones`. |
| [15](12_buscar_caracter.cs#L15) | Muestra sin cambiar de línea `"Texto: "`. |
| [16](12_buscar_caracter.cs#L16) | Lee una línea completa para `texto`. |
| [17](12_buscar_caracter.cs#L17) | Muestra sin cambiar de línea `"Caracter a buscar (sin espacios): "`. |
| [18](12_buscar_caracter.cs#L18) | Guarda `LeerLetra()` en `buscado`. |
| [19](12_buscar_caracter.cs#L19) | Guarda `(int)(texto.Length)` en `longitud`. |
| [21](12_buscar_caracter.cs#L21) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < longitud; i++`. |
| [24](12_buscar_caracter.cs#L24) | Toma esta rama si `texto[i] == buscado` se cumple. |
| [27](12_buscar_caracter.cs#L27) | Incrementa `apariciones` en una unidad. |
| [31](12_buscar_caracter.cs#L31) | Imprime `$"Apariciones de '{buscado}': {apariciones}"`. |
| [32](12_buscar_caracter.cs#L32) | Termina aquí la función y devuelve `0`. |

Líneas [35–44](12_buscar_caracter.cs#L35): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="12-buscar-caracter-l45"></a>

| Línea | Qué hace |
|---:|---|
| [45](12_buscar_caracter.cs#L45) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [47](12_buscar_caracter.cs#L47) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [48](12_buscar_caracter.cs#L48) | Termina aquí la función y devuelve `(char)Console.Read()`. |

## [13_modificar_cadena.cs](13_modificar_cadena.cs)

Enunciado: Demostrar insert, erase y push_back en una misma cadena. Conceptos: string, índices desde cero, modificación acumulativa. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/13_modificar_cadena.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="13-modificar-cadena-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](13_modificar_cadena.cs#L2) | Habilita los tipos de `System`. |
| [4](13_modificar_cadena.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="13-modificar-cadena-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](13_modificar_cadena.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](13_modificar_cadena.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](13_modificar_cadena.cs#L9) | Guarda `"Sol"` en `texto`. |
| [11](13_modificar_cadena.cs#L11) | Imprime `$"Inicial: {texto}"`. |
| [13](13_modificar_cadena.cs#L13) | Guarda `texto.Insert(3, " de")` en `texto`. |
| [14](13_modificar_cadena.cs#L14) | Imprime `$"Tras insert(3, \" de\"): {texto}"`. |
| [17](13_modificar_cadena.cs#L17) | Guarda `texto.Remove(3, 3)` en `texto`. |
| [18](13_modificar_cadena.cs#L18) | Imprime `$"Tras erase(3, 3): {texto}"`. |
| [19](13_modificar_cadena.cs#L19) | Añade al valor anterior de `texto` la expresión `'!'`. |
| [21](13_modificar_cadena.cs#L21) | Imprime `$"Tras push_back('!'): {texto}"`. |
| [22](13_modificar_cadena.cs#L22) | Termina aquí la función y devuelve `0`. |

## [14_subcadenas_comparaciones.cs](14_subcadenas_comparaciones.cs)

Enunciado: Mostrar substr, empty y comparaciones lexicográficas de string. Conceptos: índices desde cero, subcadena (inicio, cantidad), < y ==. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/14_subcadenas_comparaciones.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="14-subcadenas-comparaciones-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](14_subcadenas_comparaciones.cs#L2) | Habilita los tipos de `System`. |
| [4](14_subcadenas_comparaciones.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="14-subcadenas-comparaciones-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](14_subcadenas_comparaciones.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](14_subcadenas_comparaciones.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](14_subcadenas_comparaciones.cs#L9) | Guarda `"casa"` en `palabra`. |
| [11](14_subcadenas_comparaciones.cs#L11) | Guarda `"caso"` en `otra`. |
| [13](14_subcadenas_comparaciones.cs#L13) | Guarda `""` en `vacia`. |
| [15](14_subcadenas_comparaciones.cs#L15) | Imprime `$"Subcadena: {palabra.Substring(1, 2)}"`. |
| [17](14_subcadenas_comparaciones.cs#L17) | Toma esta rama si `vacia.Length == 0` se cumple. |
| [19](14_subcadenas_comparaciones.cs#L19) | Imprime `"La tercera cadena esta vacia."`. |
| [21](14_subcadenas_comparaciones.cs#L21) | Toma esta rama si `string.CompareOrdinal(palabra, otra) < 0` se cumple. |
| [24](14_subcadenas_comparaciones.cs#L24) | Imprime `"casa va antes que caso."`. |
| [26](14_subcadenas_comparaciones.cs#L26) | Toma esta rama si `palabra == otra` se cumple. |
| [28](14_subcadenas_comparaciones.cs#L28) | Imprime `"Las palabras son iguales."`. |
| [30](14_subcadenas_comparaciones.cs#L30) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [32](14_subcadenas_comparaciones.cs#L32) | Imprime `"Las palabras son distintas."`. |
| [35](14_subcadenas_comparaciones.cs#L35) | Termina aquí la función y devuelve `0`. |

## [15_ejercicio_integrador.cs](15_ejercicio_integrador.cs)

Enunciado: Leer edad, nombre completo y sexo F/M; elegir y contar vocal. Mujer adulta: i; mujer menor: a; hombre adulto: e; hombre menor: o. Conceptos: cin.ignore, getline, if anidados, for, tolower y contador. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/15_ejercicio_integrador.cpp).

**Prueba:** comparación con C++. Entrada: `21 ↵ Ana ↵ F`.

<a id="15-ejercicio-integrador-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](15_ejercicio_integrador.cs#L2) | Habilita los tipos de `System`. |
| [4](15_ejercicio_integrador.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="15-ejercicio-integrador-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](15_ejercicio_integrador.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](15_ejercicio_integrador.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](15_ejercicio_integrador.cs#L9) | Guarda `0` en `edad`. |
| [11](15_ejercicio_integrador.cs#L11) | Guarda `""` en `nombre`. |
| [13](15_ejercicio_integrador.cs#L13) | Guarda `'\0'` en `sexo`. |
| [15](15_ejercicio_integrador.cs#L15) | Guarda `' '` en `vocal`. |
| [17](15_ejercicio_integrador.cs#L17) | Guarda `0` en `cantidad`. |
| [19](15_ejercicio_integrador.cs#L19) | Muestra sin cambiar de línea `"Edad: "`. |
| [20](15_ejercicio_integrador.cs#L20) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [21](15_ejercicio_integrador.cs#L21) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [23](15_ejercicio_integrador.cs#L23) | Muestra sin cambiar de línea `"Nombre completo: "`. |
| [24](15_ejercicio_integrador.cs#L24) | Lee una línea completa para `nombre`. |
| [25](15_ejercicio_integrador.cs#L25) | Muestra sin cambiar de línea `"Sexo (F/M): "`. |
| [26](15_ejercicio_integrador.cs#L26) | Guarda `LeerLetra()` en `sexo`. |
| [28](15_ejercicio_integrador.cs#L28) | Toma esta rama si `(sexo == 'F') \|\| (sexo == 'f')` se cumple. |
| [30](15_ejercicio_integrador.cs#L30) | Toma esta rama si `edad >= 18` se cumple. |
| [32](15_ejercicio_integrador.cs#L32) | Guarda `'i'` en `vocal`. |
| [34](15_ejercicio_integrador.cs#L34) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [36](15_ejercicio_integrador.cs#L36) | Guarda `'a'` en `vocal`. |
| [39](15_ejercicio_integrador.cs#L39) | Toma esta rama si `if ((sexo == 'M') \|\| (sexo == 'm'))` se cumple. |
| [41](15_ejercicio_integrador.cs#L41) | Toma esta rama si `edad >= 18` se cumple. |
| [43](15_ejercicio_integrador.cs#L43) | Guarda `'e'` en `vocal`. |
| [45](15_ejercicio_integrador.cs#L45) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [47](15_ejercicio_integrador.cs#L47) | Guarda `'o'` en `vocal`. |
| [50](15_ejercicio_integrador.cs#L50) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [52](15_ejercicio_integrador.cs#L52) | Imprime `"Sexo invalido: escriba F o M."`. |
| [53](15_ejercicio_integrador.cs#L53) | Termina aquí la función y devuelve `0`. |
| [56](15_ejercicio_integrador.cs#L56) | Guarda `(int)(nombre.Length)` en `longitud`. |
| [58](15_ejercicio_integrador.cs#L58) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < longitud; i++`. |
| [62](15_ejercicio_integrador.cs#L62) | Guarda `char.ToLowerInvariant(nombre[i])` en `letra`. |
| [63](15_ejercicio_integrador.cs#L63) | Toma esta rama si `letra == vocal` se cumple. |
| [66](15_ejercicio_integrador.cs#L66) | Incrementa `cantidad` en una unidad. |
| [70](15_ejercicio_integrador.cs#L70) | Imprime `$"La vocal '{vocal}' aparece {cantidad} veces en el nombre."`. |
| [71](15_ejercicio_integrador.cs#L71) | Termina aquí la función y devuelve `0`. |

Líneas [74–83](15_ejercicio_integrador.cs#L74): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="15-ejercicio-integrador-l84"></a>

| Línea | Qué hace |
|---:|---|
| [84](15_ejercicio_integrador.cs#L84) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [86](15_ejercicio_integrador.cs#L86) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [87](15_ejercicio_integrador.cs#L87) | Termina aquí la función y devuelve `(char)Console.Read()`. |
