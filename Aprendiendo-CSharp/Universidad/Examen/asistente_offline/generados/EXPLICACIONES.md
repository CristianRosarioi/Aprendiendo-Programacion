# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [plantilla_01_operaciones_0001.cs](plantilla_01_operaciones_0001.cs)

Enunciado: Leer dos enteros y hacer operaciones basicas. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_01_operaciones_0001.cpp).

**Prueba:** comparación con C++. Entrada: `7 3`.

<a id="plantilla-01-operaciones-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_01_operaciones_0001.cs#L2) | Habilita los tipos de `System`. |
| [4](plantilla_01_operaciones_0001.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="plantilla-01-operaciones-0001-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](plantilla_01_operaciones_0001.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](plantilla_01_operaciones_0001.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](plantilla_01_operaciones_0001.cs#L9) | Guarda `0` en `primero`. |
| [10](plantilla_01_operaciones_0001.cs#L10) | Guarda `0` en `segundo`. |
| [12](plantilla_01_operaciones_0001.cs#L12) | Muestra sin cambiar de línea `"Dos enteros: "`. |
| [13](plantilla_01_operaciones_0001.cs#L13) | Lee el siguiente dato y lo convierte a número para `primero`. |
| [14](plantilla_01_operaciones_0001.cs#L14) | Lee el siguiente dato y lo convierte a número para `segundo`. |
| [15](plantilla_01_operaciones_0001.cs#L15) | Imprime `$"Suma: {primero + segundo}"`. |
| [16](plantilla_01_operaciones_0001.cs#L16) | Imprime `$"Resta: {primero - segundo}"`. |
| [17](plantilla_01_operaciones_0001.cs#L17) | Imprime `$"Producto: {primero * segundo}"`. |
| [19](plantilla_01_operaciones_0001.cs#L19) | Toma esta rama si `segundo == 0` se cumple. |
| [21](plantilla_01_operaciones_0001.cs#L21) | Imprime `"No se puede dividir entre cero."`. |
| [23](plantilla_01_operaciones_0001.cs#L23) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [25](plantilla_01_operaciones_0001.cs#L25) | Imprime `$"Division entera: {primero / segundo}"`. |
| [26](plantilla_01_operaciones_0001.cs#L26) | Imprime `$"Division decimal: {(double)(primero) / segundo:g6}"`. |
| [27](plantilla_01_operaciones_0001.cs#L27) | Imprime `$"Residuo: {primero % segundo}"`. |
| [29](plantilla_01_operaciones_0001.cs#L29) | Termina aquí la función y devuelve `0`. |

Líneas [32–42](plantilla_01_operaciones_0001.cs#L32): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [plantilla_02_comparar_0001.cs](plantilla_02_comparar_0001.cs)

Enunciado: Comparar dos numeros enteros. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_02_comparar_0001.cpp).

**Prueba:** comparación con C++. Entrada: `7 3`.

<a id="plantilla-02-comparar-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_02_comparar_0001.cs#L2) | Habilita los tipos de `System`. |
| [4](plantilla_02_comparar_0001.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="plantilla-02-comparar-0001-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](plantilla_02_comparar_0001.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](plantilla_02_comparar_0001.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](plantilla_02_comparar_0001.cs#L9) | Guarda `0` en `primero`. |
| [10](plantilla_02_comparar_0001.cs#L10) | Guarda `0` en `segundo`. |
| [12](plantilla_02_comparar_0001.cs#L12) | Muestra sin cambiar de línea `"Dos enteros: "`. |
| [13](plantilla_02_comparar_0001.cs#L13) | Lee el siguiente dato y lo convierte a número para `primero`. |
| [14](plantilla_02_comparar_0001.cs#L14) | Lee el siguiente dato y lo convierte a número para `segundo`. |
| [15](plantilla_02_comparar_0001.cs#L15) | Toma esta rama si `primero > segundo` se cumple. |
| [17](plantilla_02_comparar_0001.cs#L17) | Imprime `"Primero mayor"`. |
| [19](plantilla_02_comparar_0001.cs#L19) | Toma esta rama si `if (primero < segundo)` se cumple. |
| [21](plantilla_02_comparar_0001.cs#L21) | Imprime `"Primero menor"`. |
| [23](plantilla_02_comparar_0001.cs#L23) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [25](plantilla_02_comparar_0001.cs#L25) | Imprime `"Iguales"`. |
| [29](plantilla_02_comparar_0001.cs#L29) | Termina aquí la función y devuelve `0`. |

Líneas [32–42](plantilla_02_comparar_0001.cs#L32): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [plantilla_03_intervalo_0001.cs](plantilla_03_intervalo_0001.cs)

Enunciado: Solicitar un intervalo con inicio estrictamente menor al final. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_03_intervalo_0001.cpp).

**Prueba:** comparación con C++. Entrada: `8 2 3 21`.

<a id="plantilla-03-intervalo-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_03_intervalo_0001.cs#L2) | Habilita los tipos de `System`. |
| [4](plantilla_03_intervalo_0001.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="plantilla-03-intervalo-0001-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](plantilla_03_intervalo_0001.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](plantilla_03_intervalo_0001.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](plantilla_03_intervalo_0001.cs#L9) | Guarda `0` en `inicio`. |
| [10](plantilla_03_intervalo_0001.cs#L10) | Guarda `0` en `final`. |
| [12](plantilla_03_intervalo_0001.cs#L12) | Muestra sin cambiar de línea `"Inicio y final: "`. |
| [13](plantilla_03_intervalo_0001.cs#L13) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [14](plantilla_03_intervalo_0001.cs#L14) | Lee el siguiente dato y lo convierte a número para `final`. |
| [15](plantilla_03_intervalo_0001.cs#L15) | Repite el bloque mientras `inicio >= final` se cumple. |
| [18](plantilla_03_intervalo_0001.cs#L18) | Muestra sin cambiar de línea `"Intervalo invalido. Escriba ambos otra vez: "`. |
| [19](plantilla_03_intervalo_0001.cs#L19) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [20](plantilla_03_intervalo_0001.cs#L20) | Lee el siguiente dato y lo convierte a número para `final`. |
| [23](plantilla_03_intervalo_0001.cs#L23) | Imprime `$"Intervalo valido: {inicio} {final}"`. |
| [24](plantilla_03_intervalo_0001.cs#L24) | Termina aquí la función y devuelve `0`. |

Líneas [27–37](plantilla_03_intervalo_0001.cs#L27): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [plantilla_04_tabla_0001.cs](plantilla_04_tabla_0001.cs)

Enunciado: Mostrar la tabla de multiplicar del 1 al 10. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_04_tabla_0001.cpp).

**Prueba:** comparación con C++. Entrada: `7`.

<a id="plantilla-04-tabla-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_04_tabla_0001.cs#L2) | Habilita los tipos de `System`. |
| [4](plantilla_04_tabla_0001.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="plantilla-04-tabla-0001-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](plantilla_04_tabla_0001.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](plantilla_04_tabla_0001.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](plantilla_04_tabla_0001.cs#L9) | Guarda `0` en `numero`. |
| [11](plantilla_04_tabla_0001.cs#L11) | Muestra sin cambiar de línea `"Numero: "`. |
| [12](plantilla_04_tabla_0001.cs#L12) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [14](plantilla_04_tabla_0001.cs#L14) | Controla el índice con inicialización, condición de continuación y actualización: `int factor = 1; factor <= 10; factor++`. |
| [16](plantilla_04_tabla_0001.cs#L16) | Imprime `$"{numero} x {factor} = {numero * factor}"`. |
| [18](plantilla_04_tabla_0001.cs#L18) | Termina aquí la función y devuelve `0`. |

Líneas [21–31](plantilla_04_tabla_0001.cs#L21): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [plantilla_05_multiplos_0001.cs](plantilla_05_multiplos_0001.cs)

Enunciado: Calcular promedio de multiplos de 7 en un intervalo. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_05_multiplos_0001.cpp).

**Prueba:** comparación con C++. Entrada: `2 18`.

<a id="plantilla-05-multiplos-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_05_multiplos_0001.cs#L2) | Habilita los tipos de `System`. |
| [4](plantilla_05_multiplos_0001.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="plantilla-05-multiplos-0001-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](plantilla_05_multiplos_0001.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](plantilla_05_multiplos_0001.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](plantilla_05_multiplos_0001.cs#L9) | Guarda `0` en `inicio`. |
| [11](plantilla_05_multiplos_0001.cs#L11) | Guarda `0` en `final`. |
| [13](plantilla_05_multiplos_0001.cs#L13) | Muestra sin cambiar de línea `"Inicio y final: "`. |
| [14](plantilla_05_multiplos_0001.cs#L14) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [15](plantilla_05_multiplos_0001.cs#L15) | Lee el siguiente dato y lo convierte a número para `final`. |
| [17](plantilla_05_multiplos_0001.cs#L17) | Repite el bloque mientras `inicio >= final` se cumple. |
| [19](plantilla_05_multiplos_0001.cs#L19) | Muestra sin cambiar de línea `"Intervalo invalido. Inicio y final otra vez: "`. |
| [20](plantilla_05_multiplos_0001.cs#L20) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [21](plantilla_05_multiplos_0001.cs#L21) | Lee el siguiente dato y lo convierte a número para `final`. |
| [23](plantilla_05_multiplos_0001.cs#L23) | Guarda `7` en `divisor`. |
| [25](plantilla_05_multiplos_0001.cs#L25) | Guarda `0` en `suma`. |
| [27](plantilla_05_multiplos_0001.cs#L27) | Guarda `0` en `cantidad`. |
| [30](plantilla_05_multiplos_0001.cs#L30) | Guarda `inicio` en `actual`. |
| [32](plantilla_05_multiplos_0001.cs#L32) | Repite el bloque mientras `actual <= final` se cumple. |
| [35](plantilla_05_multiplos_0001.cs#L35) | Toma esta rama si `(true) && (actual % divisor == 0)` se cumple. |
| [37](plantilla_05_multiplos_0001.cs#L37) | Añade al valor anterior de `suma` la expresión `actual`. |
| [39](plantilla_05_multiplos_0001.cs#L39) | Incrementa `cantidad` en una unidad. |
| [43](plantilla_05_multiplos_0001.cs#L43) | Toma esta rama si `actual == final` se cumple. |
| [45](plantilla_05_multiplos_0001.cs#L45) | Sale del ciclo o de la alternativa actual. |
| [47](plantilla_05_multiplos_0001.cs#L47) | Incrementa `actual` en una unidad. |
| [50](plantilla_05_multiplos_0001.cs#L50) | Toma esta rama si `cantidad == 0` se cumple. |
| [52](plantilla_05_multiplos_0001.cs#L52) | Imprime `"No hay elementos; no existe promedio."`. |
| [54](plantilla_05_multiplos_0001.cs#L54) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [57](plantilla_05_multiplos_0001.cs#L57) | Guarda `(double)(suma) / cantidad` en `promedio`. |
| [58](plantilla_05_multiplos_0001.cs#L58) | Imprime `$"Promedio: {promedio:g6}"`. |
| [60](plantilla_05_multiplos_0001.cs#L60) | Termina aquí la función y devuelve `0`. |

Líneas [63–73](plantilla_05_multiplos_0001.cs#L63): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [plantilla_05_multiplos_0002.cs](plantilla_05_multiplos_0002.cs)

Enunciado: Calcular cantidad de multiplos de 5 en un intervalo. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_05_multiplos_0002.cpp).

**Prueba:** comparación con C++. Entrada: `2 18`.

<a id="plantilla-05-multiplos-0002-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_05_multiplos_0002.cs#L2) | Habilita los tipos de `System`. |
| [4](plantilla_05_multiplos_0002.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="plantilla-05-multiplos-0002-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](plantilla_05_multiplos_0002.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](plantilla_05_multiplos_0002.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](plantilla_05_multiplos_0002.cs#L9) | Guarda `0` en `inicio`. |
| [11](plantilla_05_multiplos_0002.cs#L11) | Guarda `0` en `final`. |
| [13](plantilla_05_multiplos_0002.cs#L13) | Guarda `22` en `inicio`. |
| [15](plantilla_05_multiplos_0002.cs#L15) | Guarda `234` en `final`. |
| [17](plantilla_05_multiplos_0002.cs#L17) | Guarda `5` en `divisor`. |
| [19](plantilla_05_multiplos_0002.cs#L19) | Guarda `0` en `cantidad`. |
| [22](plantilla_05_multiplos_0002.cs#L22) | Guarda `inicio` en `actual`. |
| [24](plantilla_05_multiplos_0002.cs#L24) | Repite el bloque mientras `actual <= final` se cumple. |
| [27](plantilla_05_multiplos_0002.cs#L27) | Toma esta rama si `actual % divisor == 0` se cumple. |
| [29](plantilla_05_multiplos_0002.cs#L29) | Incrementa `cantidad` en una unidad. |
| [33](plantilla_05_multiplos_0002.cs#L33) | Toma esta rama si `actual == final` se cumple. |
| [35](plantilla_05_multiplos_0002.cs#L35) | Sale del ciclo o de la alternativa actual. |
| [37](plantilla_05_multiplos_0002.cs#L37) | Incrementa `actual` en una unidad. |
| [40](plantilla_05_multiplos_0002.cs#L40) | Imprime `$"Cantidad: {cantidad}"`. |
| [41](plantilla_05_multiplos_0002.cs#L41) | Termina aquí la función y devuelve `0`. |

## [plantilla_06_paridad_0001.cs](plantilla_06_paridad_0001.cs)

Enunciado: Calcular promedio de pares en un intervalo. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_06_paridad_0001.cpp).

**Prueba:** comparación con C++. Entrada: `1 9`.

<a id="plantilla-06-paridad-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_06_paridad_0001.cs#L2) | Habilita los tipos de `System`. |
| [4](plantilla_06_paridad_0001.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="plantilla-06-paridad-0001-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](plantilla_06_paridad_0001.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](plantilla_06_paridad_0001.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](plantilla_06_paridad_0001.cs#L9) | Guarda `0` en `inicio`. |
| [11](plantilla_06_paridad_0001.cs#L11) | Guarda `0` en `final`. |
| [13](plantilla_06_paridad_0001.cs#L13) | Muestra sin cambiar de línea `"Inicio y final: "`. |
| [14](plantilla_06_paridad_0001.cs#L14) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [15](plantilla_06_paridad_0001.cs#L15) | Lee el siguiente dato y lo convierte a número para `final`. |
| [17](plantilla_06_paridad_0001.cs#L17) | Repite el bloque mientras `inicio >= final` se cumple. |
| [19](plantilla_06_paridad_0001.cs#L19) | Muestra sin cambiar de línea `"Intervalo invalido. Inicio y final otra vez: "`. |
| [20](plantilla_06_paridad_0001.cs#L20) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [21](plantilla_06_paridad_0001.cs#L21) | Lee el siguiente dato y lo convierte a número para `final`. |
| [23](plantilla_06_paridad_0001.cs#L23) | Guarda `0` en `suma`. |
| [25](plantilla_06_paridad_0001.cs#L25) | Guarda `0` en `cantidad`. |
| [28](plantilla_06_paridad_0001.cs#L28) | Guarda `inicio` en `actual`. |
| [30](plantilla_06_paridad_0001.cs#L30) | Repite el bloque mientras `actual <= final` se cumple. |
| [33](plantilla_06_paridad_0001.cs#L33) | Toma esta rama si `(true) && (actual % 2 == 0)` se cumple. |
| [35](plantilla_06_paridad_0001.cs#L35) | Añade al valor anterior de `suma` la expresión `actual`. |
| [37](plantilla_06_paridad_0001.cs#L37) | Incrementa `cantidad` en una unidad. |
| [41](plantilla_06_paridad_0001.cs#L41) | Toma esta rama si `actual == final` se cumple. |
| [43](plantilla_06_paridad_0001.cs#L43) | Sale del ciclo o de la alternativa actual. |
| [45](plantilla_06_paridad_0001.cs#L45) | Incrementa `actual` en una unidad. |
| [48](plantilla_06_paridad_0001.cs#L48) | Toma esta rama si `cantidad == 0` se cumple. |
| [50](plantilla_06_paridad_0001.cs#L50) | Imprime `"No hay elementos; no existe promedio."`. |
| [52](plantilla_06_paridad_0001.cs#L52) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [55](plantilla_06_paridad_0001.cs#L55) | Guarda `(double)(suma) / cantidad` en `promedio`. |
| [56](plantilla_06_paridad_0001.cs#L56) | Imprime `$"Promedio: {promedio:g6}"`. |
| [58](plantilla_06_paridad_0001.cs#L58) | Termina aquí la función y devuelve `0`. |

Líneas [61–71](plantilla_06_paridad_0001.cs#L61): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [plantilla_07_clasificar_numeros_0001.cs](plantilla_07_clasificar_numeros_0001.cs)

Enunciado: Leer N enteros y contar positivos, negativos y ceros. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_07_clasificar_numeros_0001.cpp).

**Prueba:** comparación con C++. Entrada: `3 7 -1 0`.

<a id="plantilla-07-clasificar-numeros-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_07_clasificar_numeros_0001.cs#L2) | Habilita los tipos de `System`. |
| [4](plantilla_07_clasificar_numeros_0001.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="plantilla-07-clasificar-numeros-0001-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](plantilla_07_clasificar_numeros_0001.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](plantilla_07_clasificar_numeros_0001.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](plantilla_07_clasificar_numeros_0001.cs#L9) | Guarda `0` en `cantidad`. |
| [11](plantilla_07_clasificar_numeros_0001.cs#L11) | Guarda `0` en `positivos`. |
| [12](plantilla_07_clasificar_numeros_0001.cs#L12) | Guarda `0` en `negativos`. |
| [13](plantilla_07_clasificar_numeros_0001.cs#L13) | Guarda `0` en `ceros`. |
| [15](plantilla_07_clasificar_numeros_0001.cs#L15) | Guarda `0` en `suma`. |
| [17](plantilla_07_clasificar_numeros_0001.cs#L17) | Muestra sin cambiar de línea `"Cantidad positiva: "`. |
| [18](plantilla_07_clasificar_numeros_0001.cs#L18) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [19](plantilla_07_clasificar_numeros_0001.cs#L19) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [21](plantilla_07_clasificar_numeros_0001.cs#L21) | Muestra sin cambiar de línea `"Debe ser positiva. Otra cantidad: "`. |
| [22](plantilla_07_clasificar_numeros_0001.cs#L22) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [24](plantilla_07_clasificar_numeros_0001.cs#L24) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [27](plantilla_07_clasificar_numeros_0001.cs#L27) | Guarda `0` en `numero`. |
| [29](plantilla_07_clasificar_numeros_0001.cs#L29) | Muestra sin cambiar de línea `"Numero: "`. |
| [30](plantilla_07_clasificar_numeros_0001.cs#L30) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [31](plantilla_07_clasificar_numeros_0001.cs#L31) | Añade al valor anterior de `suma` la expresión `numero`. |
| [33](plantilla_07_clasificar_numeros_0001.cs#L33) | Toma esta rama si `numero > 0` se cumple. |
| [35](plantilla_07_clasificar_numeros_0001.cs#L35) | Incrementa `positivos` en una unidad. |
| [37](plantilla_07_clasificar_numeros_0001.cs#L37) | Toma esta rama si `if (numero < 0)` se cumple. |
| [39](plantilla_07_clasificar_numeros_0001.cs#L39) | Incrementa `negativos` en una unidad. |
| [41](plantilla_07_clasificar_numeros_0001.cs#L41) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [43](plantilla_07_clasificar_numeros_0001.cs#L43) | Incrementa `ceros` en una unidad. |
| [47](plantilla_07_clasificar_numeros_0001.cs#L47) | Imprime `$"Positivos: {positivos}, negativos: {negativos}, ceros: {ceros}, suma: {suma}"`. |
| [48](plantilla_07_clasificar_numeros_0001.cs#L48) | Termina aquí la función y devuelve `0`. |

Líneas [51–61](plantilla_07_clasificar_numeros_0001.cs#L51): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [plantilla_08_notas_0001.cs](plantilla_08_notas_0001.cs)

Enunciado: Promediar solo notas aprobadas. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_08_notas_0001.cpp).

**Prueba:** comparación con C++. Entrada: `3 90 75 60`.

<a id="plantilla-08-notas-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_08_notas_0001.cs#L2) | Habilita los tipos de `System`. |
| [4](plantilla_08_notas_0001.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="plantilla-08-notas-0001-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](plantilla_08_notas_0001.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](plantilla_08_notas_0001.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](plantilla_08_notas_0001.cs#L9) | Guarda `0` en `cantidad`. |
| [11](plantilla_08_notas_0001.cs#L11) | Guarda `0` en `suma`. |
| [12](plantilla_08_notas_0001.cs#L12) | Guarda `0` en `seleccionadas`. |
| [14](plantilla_08_notas_0001.cs#L14) | Muestra sin cambiar de línea `"Cantidad positiva de notas: "`. |
| [15](plantilla_08_notas_0001.cs#L15) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [16](plantilla_08_notas_0001.cs#L16) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [18](plantilla_08_notas_0001.cs#L18) | Muestra sin cambiar de línea `"Debe ser positiva. Otra cantidad: "`. |
| [19](plantilla_08_notas_0001.cs#L19) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [21](plantilla_08_notas_0001.cs#L21) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [23](plantilla_08_notas_0001.cs#L23) | Guarda `0` en `nota`. |
| [25](plantilla_08_notas_0001.cs#L25) | Muestra sin cambiar de línea `"Nota: "`. |
| [26](plantilla_08_notas_0001.cs#L26) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [27](plantilla_08_notas_0001.cs#L27) | Toma esta rama si `nota >= 70` se cumple. |
| [30](plantilla_08_notas_0001.cs#L30) | Añade al valor anterior de `suma` la expresión `nota`. |
| [31](plantilla_08_notas_0001.cs#L31) | Incrementa `seleccionadas` en una unidad. |
| [34](plantilla_08_notas_0001.cs#L34) | Toma esta rama si `seleccionadas == 0` se cumple. |
| [36](plantilla_08_notas_0001.cs#L36) | Imprime `"No hay notas seleccionadas; no existe promedio."`. |
| [38](plantilla_08_notas_0001.cs#L38) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [41](plantilla_08_notas_0001.cs#L41) | Guarda `(double)(suma) / seleccionadas` en `promedio`. |
| [42](plantilla_08_notas_0001.cs#L42) | Imprime `$"Promedio: {promedio:g6}"`. |
| [44](plantilla_08_notas_0001.cs#L44) | Termina aquí la función y devuelve `0`. |

Líneas [47–57](plantilla_08_notas_0001.cs#L47): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [plantilla_09_primos_0001.cs](plantilla_09_primos_0001.cs)

Enunciado: Mostrar numeros primos en el intervalo elegido. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_09_primos_0001.cpp).

**Prueba:** comparación con C++. Entrada: `1 19`.

<a id="plantilla-09-primos-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_09_primos_0001.cs#L2) | Habilita los tipos de `System`. |
| [4](plantilla_09_primos_0001.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="plantilla-09-primos-0001-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](plantilla_09_primos_0001.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](plantilla_09_primos_0001.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](plantilla_09_primos_0001.cs#L9) | Guarda `0` en `inicio`. |
| [11](plantilla_09_primos_0001.cs#L11) | Guarda `0` en `final`. |
| [13](plantilla_09_primos_0001.cs#L13) | Muestra sin cambiar de línea `"Inicio y final: "`. |
| [14](plantilla_09_primos_0001.cs#L14) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [15](plantilla_09_primos_0001.cs#L15) | Lee el siguiente dato y lo convierte a número para `final`. |
| [17](plantilla_09_primos_0001.cs#L17) | Repite el bloque mientras `inicio >= final` se cumple. |
| [19](plantilla_09_primos_0001.cs#L19) | Muestra sin cambiar de línea `"Intervalo invalido. Inicio y final otra vez: "`. |
| [20](plantilla_09_primos_0001.cs#L20) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [21](plantilla_09_primos_0001.cs#L21) | Lee el siguiente dato y lo convierte a número para `final`. |
| [23](plantilla_09_primos_0001.cs#L23) | Muestra sin cambiar de línea `"Primos: "`. |
| [24](plantilla_09_primos_0001.cs#L24) | Guarda `inicio` en `actual`. |
| [25](plantilla_09_primos_0001.cs#L25) | Repite el bloque mientras `actual <= final` se cumple. |
| [27](plantilla_09_primos_0001.cs#L27) | Toma esta rama si `(true) && (actual >= 2)` se cumple. |
| [29](plantilla_09_primos_0001.cs#L29) | Guarda `0` en `divisores`. |
| [32](plantilla_09_primos_0001.cs#L32) | Controla el índice con inicialización, condición de continuación y actualización: `int posible = 2; posible <= actual / 2; posible++`. |
| [34](plantilla_09_primos_0001.cs#L34) | Toma esta rama si `actual % posible == 0` se cumple. |
| [36](plantilla_09_primos_0001.cs#L36) | Incrementa `divisores` en una unidad. |
| [39](plantilla_09_primos_0001.cs#L39) | Toma esta rama si `divisores == 0` se cumple. |
| [41](plantilla_09_primos_0001.cs#L41) | Muestra sin cambiar de línea `$"{actual} "`. |
| [44](plantilla_09_primos_0001.cs#L44) | Toma esta rama si `actual == final` se cumple. |
| [46](plantilla_09_primos_0001.cs#L46) | Sale del ciclo o de la alternativa actual. |
| [49](plantilla_09_primos_0001.cs#L49) | Incrementa `actual` en una unidad. |
| [51](plantilla_09_primos_0001.cs#L51) | Termina la línea de salida. |
| [52](plantilla_09_primos_0001.cs#L52) | Termina aquí la función y devuelve `0`. |

Líneas [55–65](plantilla_09_primos_0001.cs#L55): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [plantilla_10_potencia_0001.cs](plantilla_10_potencia_0001.cs)

Enunciado: Calcular potencia con multiplicaciones, sin pow. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_10_potencia_0001.cpp).

**Prueba:** comparación con C++. Entrada: `2 -3`.

<a id="plantilla-10-potencia-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_10_potencia_0001.cs#L2) | Habilita los tipos de `System`. |
| [4](plantilla_10_potencia_0001.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="plantilla-10-potencia-0001-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](plantilla_10_potencia_0001.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](plantilla_10_potencia_0001.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](plantilla_10_potencia_0001.cs#L9) | Guarda `0` en `baseNumero`. |
| [11](plantilla_10_potencia_0001.cs#L11) | Guarda `0` en `exponente`. |
| [13](plantilla_10_potencia_0001.cs#L13) | Guarda `1.0` en `potencia`. |
| [15](plantilla_10_potencia_0001.cs#L15) | Muestra sin cambiar de línea `"Base y exponente entero: "`. |
| [16](plantilla_10_potencia_0001.cs#L16) | Lee el siguiente dato y lo convierte a número para `baseNumero`. |
| [17](plantilla_10_potencia_0001.cs#L17) | Lee el siguiente dato y lo convierte a número para `exponente`. |
| [18](plantilla_10_potencia_0001.cs#L18) | Toma esta rama si `(baseNumero == 0.0) && (exponente < 0)` se cumple. |
| [20](plantilla_10_potencia_0001.cs#L20) | Imprime `"No se puede dividir entre cero."`. |
| [21](plantilla_10_potencia_0001.cs#L21) | Termina aquí la función y devuelve `0`. |
| [23](plantilla_10_potencia_0001.cs#L23) | Guarda `exponente` en `pendientes`. |
| [24](plantilla_10_potencia_0001.cs#L24) | Toma esta rama si `exponente >= 0` se cumple. |
| [26](plantilla_10_potencia_0001.cs#L26) | Repite el bloque mientras `pendientes > 0` se cumple. |
| [28](plantilla_10_potencia_0001.cs#L28) | Multiplica el valor de `potencia` usando `baseNumero`. |
| [30](plantilla_10_potencia_0001.cs#L30) | Decrementa `pendientes` en una unidad. |
| [34](plantilla_10_potencia_0001.cs#L34) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [36](plantilla_10_potencia_0001.cs#L36) | Guarda `1.0 / baseNumero` en `inversa`. |
| [38](plantilla_10_potencia_0001.cs#L38) | Repite el bloque mientras `pendientes < 0` se cumple. |
| [40](plantilla_10_potencia_0001.cs#L40) | Multiplica el valor de `potencia` usando `inversa`. |
| [41](plantilla_10_potencia_0001.cs#L41) | Incrementa `pendientes` en una unidad. |
| [45](plantilla_10_potencia_0001.cs#L45) | Imprime `$"Resultado: {potencia:g6}"`. |
| [46](plantilla_10_potencia_0001.cs#L46) | Termina aquí la función y devuelve `0`. |

Líneas [49–59](plantilla_10_potencia_0001.cs#L49): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [plantilla_11_clasificar_caracteres_0001.cs](plantilla_11_clasificar_caracteres_0001.cs)

Enunciado: Contar categorias seleccionadas en un texto. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_11_clasificar_caracteres_0001.cpp).

**Prueba:** comparación con C++. Entrada: `Hola 3!`.

<a id="plantilla-11-clasificar-caracteres-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_11_clasificar_caracteres_0001.cs#L2) | Habilita los tipos de `System`. |
| [4](plantilla_11_clasificar_caracteres_0001.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="plantilla-11-clasificar-caracteres-0001-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](plantilla_11_clasificar_caracteres_0001.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](plantilla_11_clasificar_caracteres_0001.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](plantilla_11_clasificar_caracteres_0001.cs#L9) | Guarda `""` en `texto`. |
| [11](plantilla_11_clasificar_caracteres_0001.cs#L11) | Muestra sin cambiar de línea `"Texto (puede incluir espacios): "`. |
| [12](plantilla_11_clasificar_caracteres_0001.cs#L12) | Lee una línea completa para `texto`. |
| [13](plantilla_11_clasificar_caracteres_0001.cs#L13) | Guarda `0` en `mayusculas`. |
| [15](plantilla_11_clasificar_caracteres_0001.cs#L15) | Guarda `0` en `minusculas`. |
| [17](plantilla_11_clasificar_caracteres_0001.cs#L17) | Guarda `0` en `digitos`. |
| [19](plantilla_11_clasificar_caracteres_0001.cs#L19) | Guarda `0` en `puntuacion`. |
| [21](plantilla_11_clasificar_caracteres_0001.cs#L21) | Guarda `0` en `alfanumericos`. |
| [24](plantilla_11_clasificar_caracteres_0001.cs#L24) | Guarda `(int)(texto.Length)` en `longitud`. |
| [25](plantilla_11_clasificar_caracteres_0001.cs#L25) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < longitud; i++`. |
| [30](plantilla_11_clasificar_caracteres_0001.cs#L30) | Guarda `texto[i]` en `caracter`. |
| [31](plantilla_11_clasificar_caracteres_0001.cs#L31) | Toma esta rama si `char.IsUpper((char)(caracter))` se cumple. |
| [33](plantilla_11_clasificar_caracteres_0001.cs#L33) | Incrementa `mayusculas` en una unidad. |
| [35](plantilla_11_clasificar_caracteres_0001.cs#L35) | Toma esta rama si `char.IsLower((char)(caracter))` se cumple. |
| [37](plantilla_11_clasificar_caracteres_0001.cs#L37) | Incrementa `minusculas` en una unidad. |
| [39](plantilla_11_clasificar_caracteres_0001.cs#L39) | Toma esta rama si `char.IsAsciiDigit((char)(caracter))` se cumple. |
| [41](plantilla_11_clasificar_caracteres_0001.cs#L41) | Incrementa `digitos` en una unidad. |
| [43](plantilla_11_clasificar_caracteres_0001.cs#L43) | Toma esta rama si `(!char.IsAsciiLetterOrDigit((char)(caracter)) && !char.IsWhiteSpace((char)(caracter)) && !char.IsControl((char)(caracter)))` se cumple. |
| [45](plantilla_11_clasificar_caracteres_0001.cs#L45) | Incrementa `puntuacion` en una unidad. |
| [47](plantilla_11_clasificar_caracteres_0001.cs#L47) | Toma esta rama si `char.IsAsciiLetterOrDigit((char)(caracter))` se cumple. |
| [49](plantilla_11_clasificar_caracteres_0001.cs#L49) | Incrementa `alfanumericos` en una unidad. |
| [53](plantilla_11_clasificar_caracteres_0001.cs#L53) | Imprime `$"Mayusculas: {mayusculas}"`. |
| [54](plantilla_11_clasificar_caracteres_0001.cs#L54) | Imprime `$"Minusculas: {minusculas}"`. |
| [55](plantilla_11_clasificar_caracteres_0001.cs#L55) | Imprime `$"Digitos: {digitos}"`. |
| [56](plantilla_11_clasificar_caracteres_0001.cs#L56) | Imprime `$"Puntuacion: {puntuacion}"`. |
| [57](plantilla_11_clasificar_caracteres_0001.cs#L57) | Imprime `$"Alfanumericos: {alfanumericos}"`. |
| [58](plantilla_11_clasificar_caracteres_0001.cs#L58) | Termina aquí la función y devuelve `0`. |

## [plantilla_11_clasificar_caracteres_0002.cs](plantilla_11_clasificar_caracteres_0002.cs)

Enunciado: Contar categorias seleccionadas en un texto. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_11_clasificar_caracteres_0002.cpp).

**Prueba:** comparación con C++. Entrada: `Hola 3!`.

<a id="plantilla-11-clasificar-caracteres-0002-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_11_clasificar_caracteres_0002.cs#L2) | Habilita los tipos de `System`. |
| [4](plantilla_11_clasificar_caracteres_0002.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

Líneas [6–61](plantilla_11_clasificar_caracteres_0002.cs#L6): `static int Main()`. Las instrucciones se repiten en [plantilla_11_clasificar_caracteres_0001.cs, desde la línea 6](plantilla_11_clasificar_caracteres_0001.cs#L6); [leer la explicación línea por línea](EXPLICACIONES.md#plantilla-11-clasificar-caracteres-0001-l6).

## [plantilla_12_vocales_0001.cs](plantilla_12_vocales_0001.cs)

Enunciado: Contar cada vocal a/e/i/o/u sin distinguir mayusculas. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_12_vocales_0001.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Maria`.

<a id="plantilla-12-vocales-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_12_vocales_0001.cs#L2) | Habilita los tipos de `System`. |
| [4](plantilla_12_vocales_0001.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="plantilla-12-vocales-0001-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](plantilla_12_vocales_0001.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](plantilla_12_vocales_0001.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](plantilla_12_vocales_0001.cs#L9) | Guarda `""` en `texto`. |
| [11](plantilla_12_vocales_0001.cs#L11) | Muestra sin cambiar de línea `"Texto (puede incluir espacios): "`. |
| [12](plantilla_12_vocales_0001.cs#L12) | Lee una línea completa para `texto`. |
| [13](plantilla_12_vocales_0001.cs#L13) | Guarda `0` en `aes`. |
| [14](plantilla_12_vocales_0001.cs#L14) | Guarda `0` en `ees`. |
| [15](plantilla_12_vocales_0001.cs#L15) | Guarda `0` en `ies`. |
| [16](plantilla_12_vocales_0001.cs#L16) | Guarda `0` en `oes`. |
| [17](plantilla_12_vocales_0001.cs#L17) | Guarda `0` en `ues`. |
| [20](plantilla_12_vocales_0001.cs#L20) | Guarda `(int)(texto.Length)` en `longitud`. |
| [21](plantilla_12_vocales_0001.cs#L21) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < longitud; i++`. |
| [25](plantilla_12_vocales_0001.cs#L25) | Guarda `char.ToLowerInvariant(texto[i])` en `letra`. |
| [26](plantilla_12_vocales_0001.cs#L26) | Toma esta rama si `letra == 'a'` se cumple. |
| [28](plantilla_12_vocales_0001.cs#L28) | Incrementa `aes` en una unidad. |
| [30](plantilla_12_vocales_0001.cs#L30) | Toma esta rama si `if (letra == 'e')` se cumple. |
| [32](plantilla_12_vocales_0001.cs#L32) | Incrementa `ees` en una unidad. |
| [34](plantilla_12_vocales_0001.cs#L34) | Toma esta rama si `if (letra == 'i')` se cumple. |
| [36](plantilla_12_vocales_0001.cs#L36) | Incrementa `ies` en una unidad. |
| [38](plantilla_12_vocales_0001.cs#L38) | Toma esta rama si `if (letra == 'o')` se cumple. |
| [40](plantilla_12_vocales_0001.cs#L40) | Incrementa `oes` en una unidad. |
| [42](plantilla_12_vocales_0001.cs#L42) | Toma esta rama si `if (letra == 'u')` se cumple. |
| [44](plantilla_12_vocales_0001.cs#L44) | Incrementa `ues` en una unidad. |
| [47](plantilla_12_vocales_0001.cs#L47) | Imprime `$"a: {aes}, e: {ees}, i: {ies}, o: {oes}, u: {ues}"`. |
| [48](plantilla_12_vocales_0001.cs#L48) | Termina aquí la función y devuelve `0`. |

## [plantilla_13_buscar_caracter_0001.cs](plantilla_13_buscar_caracter_0001.cs)

Enunciado: Contar apariciones de un caracter en una cadena. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_13_buscar_caracter_0001.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Maria ↵ a`.

<a id="plantilla-13-buscar-caracter-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_13_buscar_caracter_0001.cs#L2) | Habilita los tipos de `System`. |
| [4](plantilla_13_buscar_caracter_0001.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="plantilla-13-buscar-caracter-0001-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](plantilla_13_buscar_caracter_0001.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](plantilla_13_buscar_caracter_0001.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](plantilla_13_buscar_caracter_0001.cs#L9) | Guarda `""` en `texto`. |
| [11](plantilla_13_buscar_caracter_0001.cs#L11) | Muestra sin cambiar de línea `"Texto (puede incluir espacios): "`. |
| [12](plantilla_13_buscar_caracter_0001.cs#L12) | Lee una línea completa para `texto`. |
| [13](plantilla_13_buscar_caracter_0001.cs#L13) | Guarda `'\0'` en `buscado`. |
| [15](plantilla_13_buscar_caracter_0001.cs#L15) | Muestra sin cambiar de línea `"Caracter a buscar (sin espacios): "`. |
| [16](plantilla_13_buscar_caracter_0001.cs#L16) | Guarda `LeerLetra()` en `buscado`. |
| [17](plantilla_13_buscar_caracter_0001.cs#L17) | Guarda `0` en `apariciones`. |
| [20](plantilla_13_buscar_caracter_0001.cs#L20) | Guarda `(int)(texto.Length)` en `longitud`. |
| [21](plantilla_13_buscar_caracter_0001.cs#L21) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < longitud; i++`. |
| [24](plantilla_13_buscar_caracter_0001.cs#L24) | Toma esta rama si `texto[i] == buscado` se cumple. |
| [26](plantilla_13_buscar_caracter_0001.cs#L26) | Incrementa `apariciones` en una unidad. |
| [30](plantilla_13_buscar_caracter_0001.cs#L30) | Imprime `$"Apariciones: {apariciones}"`. |
| [31](plantilla_13_buscar_caracter_0001.cs#L31) | Termina aquí la función y devuelve `0`. |

Líneas [34–43](plantilla_13_buscar_caracter_0001.cs#L34): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="plantilla-13-buscar-caracter-0001-l44"></a>

| Línea | Qué hace |
|---:|---|
| [44](plantilla_13_buscar_caracter_0001.cs#L44) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [46](plantilla_13_buscar_caracter_0001.cs#L46) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [47](plantilla_13_buscar_caracter_0001.cs#L47) | Termina aquí la función y devuelve `(char)Console.Read()`. |

## [plantilla_14_cadenas_0001.cs](plantilla_14_cadenas_0001.cs)

Enunciado: Demostrar insert, erase, push_back, substr, empty y comparar. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_14_cadenas_0001.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="plantilla-14-cadenas-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_14_cadenas_0001.cs#L2) | Habilita los tipos de `System`. |
| [4](plantilla_14_cadenas_0001.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="plantilla-14-cadenas-0001-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](plantilla_14_cadenas_0001.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](plantilla_14_cadenas_0001.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](plantilla_14_cadenas_0001.cs#L9) | Guarda `"Sol"` en `texto`. |
| [11](plantilla_14_cadenas_0001.cs#L11) | Imprime `$"Inicial: {texto}"`. |
| [13](plantilla_14_cadenas_0001.cs#L13) | Guarda `texto.Insert(texto.Length, " de")` en `texto`. |
| [14](plantilla_14_cadenas_0001.cs#L14) | Imprime `$"Tras insert: {texto}"`. |
| [16](plantilla_14_cadenas_0001.cs#L16) | Guarda `texto.Remove(texto.Length - 3, 3)` en `texto`. |
| [17](plantilla_14_cadenas_0001.cs#L17) | Imprime `$"Tras erase: {texto}"`. |
| [18](plantilla_14_cadenas_0001.cs#L18) | Añade al valor anterior de `texto` la expresión `'!'`. |
| [20](plantilla_14_cadenas_0001.cs#L20) | Imprime `$"Tras push_back: {texto}"`. |
| [22](plantilla_14_cadenas_0001.cs#L22) | Imprime `$"Primeros dos: {texto.Substring(0, 2)}"`. |
| [23](plantilla_14_cadenas_0001.cs#L23) | Toma esta rama si `texto.Length == 0` se cumple. |
| [25](plantilla_14_cadenas_0001.cs#L25) | Imprime `"Vacia"`. |
| [27](plantilla_14_cadenas_0001.cs#L27) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [29](plantilla_14_cadenas_0001.cs#L29) | Imprime `"No vacia"`. |
| [31](plantilla_14_cadenas_0001.cs#L31) | Toma esta rama si `string.CompareOrdinal(texto, "sol") < 0` se cumple. |
| [33](plantilla_14_cadenas_0001.cs#L33) | Imprime `"Antes de sol (orden lexicografico)"`. |
| [35](plantilla_14_cadenas_0001.cs#L35) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [37](plantilla_14_cadenas_0001.cs#L37) | Imprime `"Igual o despues de sol (orden lexicografico)"`. |
| [39](plantilla_14_cadenas_0001.cs#L39) | Termina aquí la función y devuelve `0`. |

## [plantilla_15_edad_sexo_vocal_0001.cs](plantilla_15_edad_sexo_vocal_0001.cs)

Enunciado: Elegir vocal por edad y sexo F/M; contarla en nombre completo. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_15_edad_sexo_vocal_0001.cpp).

**Prueba:** comparación con C++. Entrada: `21 ↵ Ana ↵ F`.

<a id="plantilla-15-edad-sexo-vocal-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_15_edad_sexo_vocal_0001.cs#L2) | Habilita los tipos de `System`. |
| [4](plantilla_15_edad_sexo_vocal_0001.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="plantilla-15-edad-sexo-vocal-0001-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](plantilla_15_edad_sexo_vocal_0001.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](plantilla_15_edad_sexo_vocal_0001.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](plantilla_15_edad_sexo_vocal_0001.cs#L9) | Guarda `0` en `edad`. |
| [11](plantilla_15_edad_sexo_vocal_0001.cs#L11) | Guarda `""` en `nombre`. |
| [13](plantilla_15_edad_sexo_vocal_0001.cs#L13) | Guarda `'\0'` en `sexo`. |
| [14](plantilla_15_edad_sexo_vocal_0001.cs#L14) | Guarda `' '` en `vocal`. |
| [16](plantilla_15_edad_sexo_vocal_0001.cs#L16) | Guarda `0` en `cantidad`. |
| [18](plantilla_15_edad_sexo_vocal_0001.cs#L18) | Muestra sin cambiar de línea `"Edad: "`. |
| [19](plantilla_15_edad_sexo_vocal_0001.cs#L19) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [20](plantilla_15_edad_sexo_vocal_0001.cs#L20) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [22](plantilla_15_edad_sexo_vocal_0001.cs#L22) | Muestra sin cambiar de línea `"Nombre completo: "`. |
| [23](plantilla_15_edad_sexo_vocal_0001.cs#L23) | Lee una línea completa para `nombre`. |
| [24](plantilla_15_edad_sexo_vocal_0001.cs#L24) | Muestra sin cambiar de línea `"Sexo F/M: "`. |
| [25](plantilla_15_edad_sexo_vocal_0001.cs#L25) | Guarda `LeerLetra()` en `sexo`. |
| [26](plantilla_15_edad_sexo_vocal_0001.cs#L26) | Toma esta rama si `(sexo == 'F') \|\| (sexo == 'f')` se cumple. |
| [28](plantilla_15_edad_sexo_vocal_0001.cs#L28) | Toma esta rama si `edad >= 18` se cumple. |
| [30](plantilla_15_edad_sexo_vocal_0001.cs#L30) | Guarda `'i'` en `vocal`. |
| [32](plantilla_15_edad_sexo_vocal_0001.cs#L32) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [34](plantilla_15_edad_sexo_vocal_0001.cs#L34) | Guarda `'a'` en `vocal`. |
| [37](plantilla_15_edad_sexo_vocal_0001.cs#L37) | Toma esta rama si `if ((sexo == 'M') \|\| (sexo == 'm'))` se cumple. |
| [39](plantilla_15_edad_sexo_vocal_0001.cs#L39) | Toma esta rama si `edad >= 18` se cumple. |
| [41](plantilla_15_edad_sexo_vocal_0001.cs#L41) | Guarda `'e'` en `vocal`. |
| [43](plantilla_15_edad_sexo_vocal_0001.cs#L43) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [45](plantilla_15_edad_sexo_vocal_0001.cs#L45) | Guarda `'o'` en `vocal`. |
| [48](plantilla_15_edad_sexo_vocal_0001.cs#L48) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [50](plantilla_15_edad_sexo_vocal_0001.cs#L50) | Imprime `"Sexo invalido."`. |
| [51](plantilla_15_edad_sexo_vocal_0001.cs#L51) | Termina aquí la función y devuelve `0`. |
| [54](plantilla_15_edad_sexo_vocal_0001.cs#L54) | Guarda `(int)(nombre.Length)` en `longitud`. |
| [55](plantilla_15_edad_sexo_vocal_0001.cs#L55) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < longitud; i++`. |
| [58](plantilla_15_edad_sexo_vocal_0001.cs#L58) | Guarda `char.ToLowerInvariant(nombre[i])` en `letra`. |
| [59](plantilla_15_edad_sexo_vocal_0001.cs#L59) | Toma esta rama si `letra == vocal` se cumple. |
| [61](plantilla_15_edad_sexo_vocal_0001.cs#L61) | Incrementa `cantidad` en una unidad. |
| [65](plantilla_15_edad_sexo_vocal_0001.cs#L65) | Imprime `$"Vocal {vocal}: {cantidad}"`. |
| [66](plantilla_15_edad_sexo_vocal_0001.cs#L66) | Termina aquí la función y devuelve `0`. |

Líneas [69–78](plantilla_15_edad_sexo_vocal_0001.cs#L69): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="plantilla-15-edad-sexo-vocal-0001-l79"></a>

| Línea | Qué hace |
|---:|---|
| [79](plantilla_15_edad_sexo_vocal_0001.cs#L79) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [81](plantilla_15_edad_sexo_vocal_0001.cs#L81) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [82](plantilla_15_edad_sexo_vocal_0001.cs#L82) | Termina aquí la función y devuelve `(char)Console.Read()`. |
