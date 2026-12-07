# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [plantilla_01_operaciones_0001.py](plantilla_01_operaciones_0001.py)

Enunciado: Leer dos enteros y hacer operaciones basicas. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_01_operaciones_0001.cpp).

**Prueba:** comparación con C++. Entrada: `7 3`.

<a id="plantilla-01-operaciones-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_01_operaciones_0001.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="plantilla-01-operaciones-0001-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](plantilla_01_operaciones_0001.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](plantilla_01_operaciones_0001.py#L5) | Guarda `0` en `primero`. |
| [6](plantilla_01_operaciones_0001.py#L6) | Guarda `0` en `segundo`. |
| [8](plantilla_01_operaciones_0001.py#L8) | Muestra sin cambiar de línea `"Dos enteros: "`. |
| [9](plantilla_01_operaciones_0001.py#L9) | Lee el siguiente dato y lo convierte a número para `primero`. |
| [10](plantilla_01_operaciones_0001.py#L10) | Lee el siguiente dato y lo convierte a número para `segundo`. |
| [11](plantilla_01_operaciones_0001.py#L11) | Imprime `f"Suma: {primero + segundo}"`. |
| [12](plantilla_01_operaciones_0001.py#L12) | Imprime `f"Resta: {primero - segundo}"`. |
| [13](plantilla_01_operaciones_0001.py#L13) | Imprime `f"Producto: {primero * segundo}"`. |
| [15](plantilla_01_operaciones_0001.py#L15) | Toma esta rama si `segundo == 0` se cumple. |
| [16](plantilla_01_operaciones_0001.py#L16) | Imprime `"No se puede dividir entre cero."`. |
| [17](plantilla_01_operaciones_0001.py#L17) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [18](plantilla_01_operaciones_0001.py#L18) | Imprime `f"Division entera: {int(primero / segundo)}"`. |
| [19](plantilla_01_operaciones_0001.py#L19) | Imprime `f"Division decimal: {float(primero) / segundo:.6g}"`. |
| [20](plantilla_01_operaciones_0001.py#L20) | Imprime `f"Residuo: {residuo(primero, segundo)}"`. |
| [21](plantilla_01_operaciones_0001.py#L21) | Termina aquí la función y devuelve `0`. |

<a id="plantilla-01-operaciones-0001-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](plantilla_01_operaciones_0001.py#L23) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [24](plantilla_01_operaciones_0001.py#L24) | Termina aquí la función y devuelve `next(palabras)`. |
| [26](plantilla_01_operaciones_0001.py#L26) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="plantilla-01-operaciones-0001-l28"></a>

| Línea | Qué hace |
|---:|---|
| [28](plantilla_01_operaciones_0001.py#L28) | Define `residuo` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [30](plantilla_01_operaciones_0001.py#L30) | Guarda `abs(a) % abs(b)` en `resto`. |
| [31](plantilla_01_operaciones_0001.py#L31) | Termina aquí la función y devuelve `-resto if a < 0 else resto`. |

<a id="plantilla-01-operaciones-0001-l33"></a>

| Línea | Qué hace |
|---:|---|
| [33](plantilla_01_operaciones_0001.py#L33) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [34](plantilla_01_operaciones_0001.py#L34) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [plantilla_02_comparar_0001.py](plantilla_02_comparar_0001.py)

Enunciado: Comparar dos numeros enteros. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_02_comparar_0001.cpp).

**Prueba:** comparación con C++. Entrada: `7 3`.

<a id="plantilla-02-comparar-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_02_comparar_0001.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="plantilla-02-comparar-0001-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](plantilla_02_comparar_0001.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](plantilla_02_comparar_0001.py#L5) | Guarda `0` en `primero`. |
| [6](plantilla_02_comparar_0001.py#L6) | Guarda `0` en `segundo`. |
| [8](plantilla_02_comparar_0001.py#L8) | Muestra sin cambiar de línea `"Dos enteros: "`. |
| [9](plantilla_02_comparar_0001.py#L9) | Lee el siguiente dato y lo convierte a número para `primero`. |
| [10](plantilla_02_comparar_0001.py#L10) | Lee el siguiente dato y lo convierte a número para `segundo`. |
| [11](plantilla_02_comparar_0001.py#L11) | Toma esta rama si `primero > segundo` se cumple. |
| [12](plantilla_02_comparar_0001.py#L12) | Imprime `"Primero mayor"`. |
| [13](plantilla_02_comparar_0001.py#L13) | Toma esta rama si `primero < segundo` se cumple. |
| [14](plantilla_02_comparar_0001.py#L14) | Imprime `"Primero menor"`. |
| [15](plantilla_02_comparar_0001.py#L15) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [16](plantilla_02_comparar_0001.py#L16) | Imprime `"Iguales"`. |
| [19](plantilla_02_comparar_0001.py#L19) | Termina aquí la función y devuelve `0`. |

<a id="plantilla-02-comparar-0001-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](plantilla_02_comparar_0001.py#L21) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [22](plantilla_02_comparar_0001.py#L22) | Termina aquí la función y devuelve `next(palabras)`. |
| [24](plantilla_02_comparar_0001.py#L24) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="plantilla-02-comparar-0001-l26"></a>

| Línea | Qué hace |
|---:|---|
| [26](plantilla_02_comparar_0001.py#L26) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [27](plantilla_02_comparar_0001.py#L27) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [plantilla_03_intervalo_0001.py](plantilla_03_intervalo_0001.py)

Enunciado: Solicitar un intervalo con inicio estrictamente menor al final. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_03_intervalo_0001.cpp).

**Prueba:** comparación con C++. Entrada: `8 2 3 21`.

<a id="plantilla-03-intervalo-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_03_intervalo_0001.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="plantilla-03-intervalo-0001-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](plantilla_03_intervalo_0001.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](plantilla_03_intervalo_0001.py#L5) | Guarda `0` en `inicio`. |
| [6](plantilla_03_intervalo_0001.py#L6) | Guarda `0` en `final`. |
| [8](plantilla_03_intervalo_0001.py#L8) | Muestra sin cambiar de línea `"Inicio y final: "`. |
| [9](plantilla_03_intervalo_0001.py#L9) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [10](plantilla_03_intervalo_0001.py#L10) | Lee el siguiente dato y lo convierte a número para `final`. |
| [11](plantilla_03_intervalo_0001.py#L11) | Repite el bloque mientras `inicio >= final` se cumple. |
| [13](plantilla_03_intervalo_0001.py#L13) | Muestra sin cambiar de línea `"Intervalo invalido. Escriba ambos otra vez: "`. |
| [14](plantilla_03_intervalo_0001.py#L14) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [15](plantilla_03_intervalo_0001.py#L15) | Lee el siguiente dato y lo convierte a número para `final`. |
| [17](plantilla_03_intervalo_0001.py#L17) | Imprime `f"Intervalo valido: {inicio} {final}"`. |
| [18](plantilla_03_intervalo_0001.py#L18) | Termina aquí la función y devuelve `0`. |

<a id="plantilla-03-intervalo-0001-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](plantilla_03_intervalo_0001.py#L20) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [21](plantilla_03_intervalo_0001.py#L21) | Termina aquí la función y devuelve `next(palabras)`. |
| [23](plantilla_03_intervalo_0001.py#L23) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="plantilla-03-intervalo-0001-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](plantilla_03_intervalo_0001.py#L25) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [26](plantilla_03_intervalo_0001.py#L26) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [plantilla_04_tabla_0001.py](plantilla_04_tabla_0001.py)

Enunciado: Mostrar la tabla de multiplicar del 1 al 10. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_04_tabla_0001.cpp).

**Prueba:** comparación con C++. Entrada: `7`.

<a id="plantilla-04-tabla-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_04_tabla_0001.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="plantilla-04-tabla-0001-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](plantilla_04_tabla_0001.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](plantilla_04_tabla_0001.py#L5) | Guarda `0` en `numero`. |
| [7](plantilla_04_tabla_0001.py#L7) | Muestra sin cambiar de línea `"Numero: "`. |
| [8](plantilla_04_tabla_0001.py#L8) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [10](plantilla_04_tabla_0001.py#L10) | Recorre `factor in range(1, 10 + 1)`; el límite final de `range` queda fuera del recorrido. |
| [11](plantilla_04_tabla_0001.py#L11) | Imprime `f"{numero} x {factor} = {numero * factor}"`. |
| [12](plantilla_04_tabla_0001.py#L12) | Termina aquí la función y devuelve `0`. |

<a id="plantilla-04-tabla-0001-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](plantilla_04_tabla_0001.py#L14) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](plantilla_04_tabla_0001.py#L15) | Termina aquí la función y devuelve `next(palabras)`. |
| [17](plantilla_04_tabla_0001.py#L17) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="plantilla-04-tabla-0001-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](plantilla_04_tabla_0001.py#L19) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [20](plantilla_04_tabla_0001.py#L20) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [plantilla_05_multiplos_0001.py](plantilla_05_multiplos_0001.py)

Enunciado: Calcular promedio de multiplos de 7 en un intervalo. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_05_multiplos_0001.cpp).

**Prueba:** comparación con C++. Entrada: `2 18`.

<a id="plantilla-05-multiplos-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_05_multiplos_0001.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="plantilla-05-multiplos-0001-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](plantilla_05_multiplos_0001.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](plantilla_05_multiplos_0001.py#L5) | Guarda `0` en `inicio`. |
| [7](plantilla_05_multiplos_0001.py#L7) | Guarda `0` en `final`. |
| [9](plantilla_05_multiplos_0001.py#L9) | Muestra sin cambiar de línea `"Inicio y final: "`. |
| [10](plantilla_05_multiplos_0001.py#L10) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [11](plantilla_05_multiplos_0001.py#L11) | Lee el siguiente dato y lo convierte a número para `final`. |
| [13](plantilla_05_multiplos_0001.py#L13) | Repite el bloque mientras `inicio >= final` se cumple. |
| [14](plantilla_05_multiplos_0001.py#L14) | Muestra sin cambiar de línea `"Intervalo invalido. Inicio y final otra vez: "`. |
| [15](plantilla_05_multiplos_0001.py#L15) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [16](plantilla_05_multiplos_0001.py#L16) | Lee el siguiente dato y lo convierte a número para `final`. |
| [17](plantilla_05_multiplos_0001.py#L17) | Guarda `7` en `divisor`. |
| [19](plantilla_05_multiplos_0001.py#L19) | Guarda `0` en `suma`. |
| [21](plantilla_05_multiplos_0001.py#L21) | Guarda `0` en `cantidad`. |
| [24](plantilla_05_multiplos_0001.py#L24) | Guarda `inicio` en `actual`. |
| [26](plantilla_05_multiplos_0001.py#L26) | Repite el bloque mientras `actual <= final` se cumple. |
| [28](plantilla_05_multiplos_0001.py#L28) | Toma esta rama si `True) and (residuo(actual, divisor) == 0` se cumple. |
| [29](plantilla_05_multiplos_0001.py#L29) | Añade al valor anterior de `suma` la expresión `actual`. |
| [31](plantilla_05_multiplos_0001.py#L31) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [34](plantilla_05_multiplos_0001.py#L34) | Toma esta rama si `actual == final` se cumple. |
| [35](plantilla_05_multiplos_0001.py#L35) | Sale del ciclo o de la alternativa actual. |
| [36](plantilla_05_multiplos_0001.py#L36) | Añade al valor anterior de `actual` la expresión `1`. |
| [38](plantilla_05_multiplos_0001.py#L38) | Toma esta rama si `cantidad == 0` se cumple. |
| [39](plantilla_05_multiplos_0001.py#L39) | Imprime `"No hay elementos; no existe promedio."`. |
| [40](plantilla_05_multiplos_0001.py#L40) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [42](plantilla_05_multiplos_0001.py#L42) | Guarda `float(suma) / cantidad` en `promedio`. |
| [43](plantilla_05_multiplos_0001.py#L43) | Imprime `f"Promedio: {promedio:.6g}"`. |
| [44](plantilla_05_multiplos_0001.py#L44) | Termina aquí la función y devuelve `0`. |

<a id="plantilla-05-multiplos-0001-l46"></a>

| Línea | Qué hace |
|---:|---|
| [46](plantilla_05_multiplos_0001.py#L46) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [47](plantilla_05_multiplos_0001.py#L47) | Termina aquí la función y devuelve `next(palabras)`. |
| [49](plantilla_05_multiplos_0001.py#L49) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="plantilla-05-multiplos-0001-l51"></a>

| Línea | Qué hace |
|---:|---|
| [51](plantilla_05_multiplos_0001.py#L51) | Define `residuo` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [53](plantilla_05_multiplos_0001.py#L53) | Guarda `abs(a) % abs(b)` en `resto`. |
| [54](plantilla_05_multiplos_0001.py#L54) | Termina aquí la función y devuelve `-resto if a < 0 else resto`. |

<a id="plantilla-05-multiplos-0001-l56"></a>

| Línea | Qué hace |
|---:|---|
| [56](plantilla_05_multiplos_0001.py#L56) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [57](plantilla_05_multiplos_0001.py#L57) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [plantilla_05_multiplos_0002.py](plantilla_05_multiplos_0002.py)

Enunciado: Calcular cantidad de multiplos de 5 en un intervalo. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_05_multiplos_0002.cpp).

**Prueba:** comparación con C++. Entrada: `2 18`.

<a id="plantilla-05-multiplos-0002-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_05_multiplos_0002.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](plantilla_05_multiplos_0002.py#L3) | Guarda `0` en `inicio`. |
| [5](plantilla_05_multiplos_0002.py#L5) | Guarda `0` en `final`. |
| [7](plantilla_05_multiplos_0002.py#L7) | Guarda `22` en `inicio`. |
| [9](plantilla_05_multiplos_0002.py#L9) | Guarda `234` en `final`. |
| [11](plantilla_05_multiplos_0002.py#L11) | Guarda `5` en `divisor`. |
| [13](plantilla_05_multiplos_0002.py#L13) | Guarda `0` en `cantidad`. |
| [16](plantilla_05_multiplos_0002.py#L16) | Guarda `inicio` en `actual`. |
| [18](plantilla_05_multiplos_0002.py#L18) | Repite el bloque mientras `actual <= final` se cumple. |
| [20](plantilla_05_multiplos_0002.py#L20) | Toma esta rama si `residuo(actual, divisor) == 0` se cumple. |
| [21](plantilla_05_multiplos_0002.py#L21) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [24](plantilla_05_multiplos_0002.py#L24) | Toma esta rama si `actual == final` se cumple. |
| [25](plantilla_05_multiplos_0002.py#L25) | Sale del ciclo o de la alternativa actual. |
| [26](plantilla_05_multiplos_0002.py#L26) | Añade al valor anterior de `actual` la expresión `1`. |
| [28](plantilla_05_multiplos_0002.py#L28) | Imprime `f"Cantidad: {cantidad}"`. |
| [29](plantilla_05_multiplos_0002.py#L29) | Termina aquí la función y devuelve `0`. |

<a id="plantilla-05-multiplos-0002-l31"></a>

| Línea | Qué hace |
|---:|---|
| [31](plantilla_05_multiplos_0002.py#L31) | Define `residuo` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [33](plantilla_05_multiplos_0002.py#L33) | Guarda `abs(a) % abs(b)` en `resto`. |
| [34](plantilla_05_multiplos_0002.py#L34) | Termina aquí la función y devuelve `-resto if a < 0 else resto`. |

<a id="plantilla-05-multiplos-0002-l36"></a>

| Línea | Qué hace |
|---:|---|
| [36](plantilla_05_multiplos_0002.py#L36) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [37](plantilla_05_multiplos_0002.py#L37) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [plantilla_06_paridad_0001.py](plantilla_06_paridad_0001.py)

Enunciado: Calcular promedio de pares en un intervalo. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_06_paridad_0001.cpp).

**Prueba:** comparación con C++. Entrada: `1 9`.

<a id="plantilla-06-paridad-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_06_paridad_0001.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="plantilla-06-paridad-0001-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](plantilla_06_paridad_0001.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](plantilla_06_paridad_0001.py#L5) | Guarda `0` en `inicio`. |
| [7](plantilla_06_paridad_0001.py#L7) | Guarda `0` en `final`. |
| [9](plantilla_06_paridad_0001.py#L9) | Muestra sin cambiar de línea `"Inicio y final: "`. |
| [10](plantilla_06_paridad_0001.py#L10) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [11](plantilla_06_paridad_0001.py#L11) | Lee el siguiente dato y lo convierte a número para `final`. |
| [13](plantilla_06_paridad_0001.py#L13) | Repite el bloque mientras `inicio >= final` se cumple. |
| [14](plantilla_06_paridad_0001.py#L14) | Muestra sin cambiar de línea `"Intervalo invalido. Inicio y final otra vez: "`. |
| [15](plantilla_06_paridad_0001.py#L15) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [16](plantilla_06_paridad_0001.py#L16) | Lee el siguiente dato y lo convierte a número para `final`. |
| [17](plantilla_06_paridad_0001.py#L17) | Guarda `0` en `suma`. |
| [19](plantilla_06_paridad_0001.py#L19) | Guarda `0` en `cantidad`. |
| [22](plantilla_06_paridad_0001.py#L22) | Guarda `inicio` en `actual`. |
| [24](plantilla_06_paridad_0001.py#L24) | Repite el bloque mientras `actual <= final` se cumple. |
| [26](plantilla_06_paridad_0001.py#L26) | Toma esta rama si `True) and (actual % 2 == 0` se cumple. |
| [27](plantilla_06_paridad_0001.py#L27) | Añade al valor anterior de `suma` la expresión `actual`. |
| [29](plantilla_06_paridad_0001.py#L29) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [32](plantilla_06_paridad_0001.py#L32) | Toma esta rama si `actual == final` se cumple. |
| [33](plantilla_06_paridad_0001.py#L33) | Sale del ciclo o de la alternativa actual. |
| [34](plantilla_06_paridad_0001.py#L34) | Añade al valor anterior de `actual` la expresión `1`. |
| [36](plantilla_06_paridad_0001.py#L36) | Toma esta rama si `cantidad == 0` se cumple. |
| [37](plantilla_06_paridad_0001.py#L37) | Imprime `"No hay elementos; no existe promedio."`. |
| [38](plantilla_06_paridad_0001.py#L38) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [40](plantilla_06_paridad_0001.py#L40) | Guarda `float(suma) / cantidad` en `promedio`. |
| [41](plantilla_06_paridad_0001.py#L41) | Imprime `f"Promedio: {promedio:.6g}"`. |
| [42](plantilla_06_paridad_0001.py#L42) | Termina aquí la función y devuelve `0`. |

<a id="plantilla-06-paridad-0001-l44"></a>

| Línea | Qué hace |
|---:|---|
| [44](plantilla_06_paridad_0001.py#L44) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [45](plantilla_06_paridad_0001.py#L45) | Termina aquí la función y devuelve `next(palabras)`. |
| [47](plantilla_06_paridad_0001.py#L47) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="plantilla-06-paridad-0001-l49"></a>

| Línea | Qué hace |
|---:|---|
| [49](plantilla_06_paridad_0001.py#L49) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [50](plantilla_06_paridad_0001.py#L50) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [plantilla_07_clasificar_numeros_0001.py](plantilla_07_clasificar_numeros_0001.py)

Enunciado: Leer N enteros y contar positivos, negativos y ceros. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_07_clasificar_numeros_0001.cpp).

**Prueba:** comparación con C++. Entrada: `3 7 -1 0`.

<a id="plantilla-07-clasificar-numeros-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_07_clasificar_numeros_0001.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="plantilla-07-clasificar-numeros-0001-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](plantilla_07_clasificar_numeros_0001.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](plantilla_07_clasificar_numeros_0001.py#L5) | Guarda `0` en `cantidad`. |
| [7](plantilla_07_clasificar_numeros_0001.py#L7) | Guarda `0` en `positivos`. |
| [8](plantilla_07_clasificar_numeros_0001.py#L8) | Guarda `0` en `negativos`. |
| [9](plantilla_07_clasificar_numeros_0001.py#L9) | Guarda `0` en `ceros`. |
| [11](plantilla_07_clasificar_numeros_0001.py#L11) | Guarda `0` en `suma`. |
| [13](plantilla_07_clasificar_numeros_0001.py#L13) | Muestra sin cambiar de línea `"Cantidad positiva: "`. |
| [14](plantilla_07_clasificar_numeros_0001.py#L14) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [15](plantilla_07_clasificar_numeros_0001.py#L15) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [16](plantilla_07_clasificar_numeros_0001.py#L16) | Muestra sin cambiar de línea `"Debe ser positiva. Otra cantidad: "`. |
| [17](plantilla_07_clasificar_numeros_0001.py#L17) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [18](plantilla_07_clasificar_numeros_0001.py#L18) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [20](plantilla_07_clasificar_numeros_0001.py#L20) | Guarda `0` en `numero`. |
| [22](plantilla_07_clasificar_numeros_0001.py#L22) | Muestra sin cambiar de línea `"Numero: "`. |
| [23](plantilla_07_clasificar_numeros_0001.py#L23) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [24](plantilla_07_clasificar_numeros_0001.py#L24) | Añade al valor anterior de `suma` la expresión `numero`. |
| [26](plantilla_07_clasificar_numeros_0001.py#L26) | Toma esta rama si `numero > 0` se cumple. |
| [27](plantilla_07_clasificar_numeros_0001.py#L27) | Añade al valor anterior de `positivos` la expresión `1`. |
| [28](plantilla_07_clasificar_numeros_0001.py#L28) | Toma esta rama si `numero < 0` se cumple. |
| [29](plantilla_07_clasificar_numeros_0001.py#L29) | Añade al valor anterior de `negativos` la expresión `1`. |
| [30](plantilla_07_clasificar_numeros_0001.py#L30) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [31](plantilla_07_clasificar_numeros_0001.py#L31) | Añade al valor anterior de `ceros` la expresión `1`. |
| [33](plantilla_07_clasificar_numeros_0001.py#L33) | Imprime `f"Positivos: {positivos}, negativos: {negativos}, ceros: {ceros}, suma: {suma}"`. |
| [34](plantilla_07_clasificar_numeros_0001.py#L34) | Termina aquí la función y devuelve `0`. |

<a id="plantilla-07-clasificar-numeros-0001-l36"></a>

| Línea | Qué hace |
|---:|---|
| [36](plantilla_07_clasificar_numeros_0001.py#L36) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [37](plantilla_07_clasificar_numeros_0001.py#L37) | Termina aquí la función y devuelve `next(palabras)`. |
| [39](plantilla_07_clasificar_numeros_0001.py#L39) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="plantilla-07-clasificar-numeros-0001-l41"></a>

| Línea | Qué hace |
|---:|---|
| [41](plantilla_07_clasificar_numeros_0001.py#L41) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [42](plantilla_07_clasificar_numeros_0001.py#L42) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [plantilla_08_notas_0001.py](plantilla_08_notas_0001.py)

Enunciado: Promediar solo notas aprobadas. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_08_notas_0001.cpp).

**Prueba:** comparación con C++. Entrada: `3 90 75 60`.

<a id="plantilla-08-notas-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_08_notas_0001.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="plantilla-08-notas-0001-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](plantilla_08_notas_0001.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](plantilla_08_notas_0001.py#L5) | Guarda `0` en `cantidad`. |
| [7](plantilla_08_notas_0001.py#L7) | Guarda `0` en `suma`. |
| [8](plantilla_08_notas_0001.py#L8) | Guarda `0` en `seleccionadas`. |
| [10](plantilla_08_notas_0001.py#L10) | Muestra sin cambiar de línea `"Cantidad positiva de notas: "`. |
| [11](plantilla_08_notas_0001.py#L11) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [12](plantilla_08_notas_0001.py#L12) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [13](plantilla_08_notas_0001.py#L13) | Muestra sin cambiar de línea `"Debe ser positiva. Otra cantidad: "`. |
| [14](plantilla_08_notas_0001.py#L14) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [15](plantilla_08_notas_0001.py#L15) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [16](plantilla_08_notas_0001.py#L16) | Guarda `0` en `nota`. |
| [18](plantilla_08_notas_0001.py#L18) | Muestra sin cambiar de línea `"Nota: "`. |
| [19](plantilla_08_notas_0001.py#L19) | Lee el siguiente dato y lo convierte a número para `nota`. |
| [20](plantilla_08_notas_0001.py#L20) | Toma esta rama si `nota >= 70` se cumple. |
| [22](plantilla_08_notas_0001.py#L22) | Añade al valor anterior de `suma` la expresión `nota`. |
| [23](plantilla_08_notas_0001.py#L23) | Añade al valor anterior de `seleccionadas` la expresión `1`. |
| [24](plantilla_08_notas_0001.py#L24) | Toma esta rama si `seleccionadas == 0` se cumple. |
| [25](plantilla_08_notas_0001.py#L25) | Imprime `"No hay notas seleccionadas; no existe promedio."`. |
| [26](plantilla_08_notas_0001.py#L26) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [28](plantilla_08_notas_0001.py#L28) | Guarda `float(suma) / seleccionadas` en `promedio`. |
| [29](plantilla_08_notas_0001.py#L29) | Imprime `f"Promedio: {promedio:.6g}"`. |
| [30](plantilla_08_notas_0001.py#L30) | Termina aquí la función y devuelve `0`. |

<a id="plantilla-08-notas-0001-l32"></a>

| Línea | Qué hace |
|---:|---|
| [32](plantilla_08_notas_0001.py#L32) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [33](plantilla_08_notas_0001.py#L33) | Termina aquí la función y devuelve `next(palabras)`. |
| [35](plantilla_08_notas_0001.py#L35) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="plantilla-08-notas-0001-l37"></a>

| Línea | Qué hace |
|---:|---|
| [37](plantilla_08_notas_0001.py#L37) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [38](plantilla_08_notas_0001.py#L38) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [plantilla_09_primos_0001.py](plantilla_09_primos_0001.py)

Enunciado: Mostrar numeros primos en el intervalo elegido. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_09_primos_0001.cpp).

**Prueba:** comparación con C++. Entrada: `1 19`.

<a id="plantilla-09-primos-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_09_primos_0001.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="plantilla-09-primos-0001-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](plantilla_09_primos_0001.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](plantilla_09_primos_0001.py#L5) | Guarda `0` en `inicio`. |
| [7](plantilla_09_primos_0001.py#L7) | Guarda `0` en `final`. |
| [9](plantilla_09_primos_0001.py#L9) | Muestra sin cambiar de línea `"Inicio y final: "`. |
| [10](plantilla_09_primos_0001.py#L10) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [11](plantilla_09_primos_0001.py#L11) | Lee el siguiente dato y lo convierte a número para `final`. |
| [13](plantilla_09_primos_0001.py#L13) | Repite el bloque mientras `inicio >= final` se cumple. |
| [14](plantilla_09_primos_0001.py#L14) | Muestra sin cambiar de línea `"Intervalo invalido. Inicio y final otra vez: "`. |
| [15](plantilla_09_primos_0001.py#L15) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [16](plantilla_09_primos_0001.py#L16) | Lee el siguiente dato y lo convierte a número para `final`. |
| [17](plantilla_09_primos_0001.py#L17) | Muestra sin cambiar de línea `"Primos: "`. |
| [18](plantilla_09_primos_0001.py#L18) | Guarda `inicio` en `actual`. |
| [19](plantilla_09_primos_0001.py#L19) | Repite el bloque mientras `actual <= final` se cumple. |
| [20](plantilla_09_primos_0001.py#L20) | Toma esta rama si `True) and (actual >= 2` se cumple. |
| [21](plantilla_09_primos_0001.py#L21) | Guarda `0` en `divisores`. |
| [24](plantilla_09_primos_0001.py#L24) | Recorre `posible in range(2, int(actual / 2) + 1)`; el límite final de `range` queda fuera del recorrido. |
| [25](plantilla_09_primos_0001.py#L25) | Toma esta rama si `residuo(actual, posible) == 0` se cumple. |
| [26](plantilla_09_primos_0001.py#L26) | Añade al valor anterior de `divisores` la expresión `1`. |
| [27](plantilla_09_primos_0001.py#L27) | Toma esta rama si `divisores == 0` se cumple. |
| [28](plantilla_09_primos_0001.py#L28) | Muestra sin cambiar de línea `f"{actual} "`. |
| [29](plantilla_09_primos_0001.py#L29) | Toma esta rama si `actual == final` se cumple. |
| [30](plantilla_09_primos_0001.py#L30) | Sale del ciclo o de la alternativa actual. |
| [32](plantilla_09_primos_0001.py#L32) | Añade al valor anterior de `actual` la expresión `1`. |
| [33](plantilla_09_primos_0001.py#L33) | Termina la línea de salida. |
| [34](plantilla_09_primos_0001.py#L34) | Termina aquí la función y devuelve `0`. |

<a id="plantilla-09-primos-0001-l36"></a>

| Línea | Qué hace |
|---:|---|
| [36](plantilla_09_primos_0001.py#L36) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [37](plantilla_09_primos_0001.py#L37) | Termina aquí la función y devuelve `next(palabras)`. |
| [39](plantilla_09_primos_0001.py#L39) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="plantilla-09-primos-0001-l41"></a>

| Línea | Qué hace |
|---:|---|
| [41](plantilla_09_primos_0001.py#L41) | Define `residuo` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [43](plantilla_09_primos_0001.py#L43) | Guarda `abs(a) % abs(b)` en `resto`. |
| [44](plantilla_09_primos_0001.py#L44) | Termina aquí la función y devuelve `-resto if a < 0 else resto`. |

<a id="plantilla-09-primos-0001-l46"></a>

| Línea | Qué hace |
|---:|---|
| [46](plantilla_09_primos_0001.py#L46) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [47](plantilla_09_primos_0001.py#L47) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [plantilla_10_potencia_0001.py](plantilla_10_potencia_0001.py)

Enunciado: Calcular potencia con multiplicaciones, sin pow. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_10_potencia_0001.cpp).

**Prueba:** comparación con C++. Entrada: `2 -3`.

<a id="plantilla-10-potencia-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_10_potencia_0001.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="plantilla-10-potencia-0001-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](plantilla_10_potencia_0001.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](plantilla_10_potencia_0001.py#L5) | Guarda `0.0` en `baseNumero`. |
| [7](plantilla_10_potencia_0001.py#L7) | Guarda `0` en `exponente`. |
| [9](plantilla_10_potencia_0001.py#L9) | Guarda `1.0` en `potencia`. |
| [11](plantilla_10_potencia_0001.py#L11) | Muestra sin cambiar de línea `"Base y exponente entero: "`. |
| [12](plantilla_10_potencia_0001.py#L12) | Lee el siguiente dato y lo convierte a número para `baseNumero`. |
| [13](plantilla_10_potencia_0001.py#L13) | Lee el siguiente dato y lo convierte a número para `exponente`. |
| [14](plantilla_10_potencia_0001.py#L14) | Toma esta rama si `baseNumero == 0.0) and (exponente < 0` se cumple. |
| [15](plantilla_10_potencia_0001.py#L15) | Imprime `"No se puede dividir entre cero."`. |
| [16](plantilla_10_potencia_0001.py#L16) | Termina aquí la función y devuelve `0`. |
| [17](plantilla_10_potencia_0001.py#L17) | Guarda `exponente` en `pendientes`. |
| [18](plantilla_10_potencia_0001.py#L18) | Toma esta rama si `exponente >= 0` se cumple. |
| [19](plantilla_10_potencia_0001.py#L19) | Repite el bloque mientras `pendientes > 0` se cumple. |
| [20](plantilla_10_potencia_0001.py#L20) | Multiplica el valor de `potencia` usando `baseNumero`. |
| [22](plantilla_10_potencia_0001.py#L22) | Resta del valor anterior de `pendientes` la expresión `1`. |
| [24](plantilla_10_potencia_0001.py#L24) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [25](plantilla_10_potencia_0001.py#L25) | Guarda `1.0 / baseNumero` en `inversa`. |
| [27](plantilla_10_potencia_0001.py#L27) | Repite el bloque mientras `pendientes < 0` se cumple. |
| [28](plantilla_10_potencia_0001.py#L28) | Multiplica el valor de `potencia` usando `inversa`. |
| [29](plantilla_10_potencia_0001.py#L29) | Añade al valor anterior de `pendientes` la expresión `1`. |
| [31](plantilla_10_potencia_0001.py#L31) | Imprime `f"Resultado: {potencia:.6g}"`. |
| [32](plantilla_10_potencia_0001.py#L32) | Termina aquí la función y devuelve `0`. |

<a id="plantilla-10-potencia-0001-l34"></a>

| Línea | Qué hace |
|---:|---|
| [34](plantilla_10_potencia_0001.py#L34) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [35](plantilla_10_potencia_0001.py#L35) | Termina aquí la función y devuelve `next(palabras)`. |
| [37](plantilla_10_potencia_0001.py#L37) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="plantilla-10-potencia-0001-l39"></a>

| Línea | Qué hace |
|---:|---|
| [39](plantilla_10_potencia_0001.py#L39) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [40](plantilla_10_potencia_0001.py#L40) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [plantilla_11_clasificar_caracteres_0001.py](plantilla_11_clasificar_caracteres_0001.py)

Enunciado: Contar categorias seleccionadas en un texto. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_11_clasificar_caracteres_0001.cpp).

**Prueba:** comparación con C++. Entrada: `Hola 3!`.

<a id="plantilla-11-clasificar-caracteres-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_11_clasificar_caracteres_0001.py#L2) | Carga `import string` para usar sus funciones o tipos en este archivo. |

<a id="plantilla-11-clasificar-caracteres-0001-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](plantilla_11_clasificar_caracteres_0001.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](plantilla_11_clasificar_caracteres_0001.py#L5) | Guarda `""` en `texto`. |
| [7](plantilla_11_clasificar_caracteres_0001.py#L7) | Muestra sin cambiar de línea `"Texto (puede incluir espacios): "`. |
| [8](plantilla_11_clasificar_caracteres_0001.py#L8) | Lee una línea completa para `texto`. |
| [9](plantilla_11_clasificar_caracteres_0001.py#L9) | Guarda `0` en `mayusculas`. |
| [11](plantilla_11_clasificar_caracteres_0001.py#L11) | Guarda `0` en `minusculas`. |
| [13](plantilla_11_clasificar_caracteres_0001.py#L13) | Guarda `0` en `digitos`. |
| [15](plantilla_11_clasificar_caracteres_0001.py#L15) | Guarda `0` en `puntuacion`. |
| [17](plantilla_11_clasificar_caracteres_0001.py#L17) | Guarda `0` en `alfanumericos`. |
| [20](plantilla_11_clasificar_caracteres_0001.py#L20) | Guarda `int(len(texto))` en `longitud`. |
| [21](plantilla_11_clasificar_caracteres_0001.py#L21) | Recorre `i in range(0, longitud)`; el límite final de `range` queda fuera del recorrido. |
| [25](plantilla_11_clasificar_caracteres_0001.py#L25) | Guarda `ord(texto[i])` en `caracter`. |
| [26](plantilla_11_clasificar_caracteres_0001.py#L26) | Toma esta rama si `chr(caracter).isupper()` se cumple. |
| [27](plantilla_11_clasificar_caracteres_0001.py#L27) | Añade al valor anterior de `mayusculas` la expresión `1`. |
| [28](plantilla_11_clasificar_caracteres_0001.py#L28) | Toma esta rama si `chr(caracter).islower()` se cumple. |
| [29](plantilla_11_clasificar_caracteres_0001.py#L29) | Añade al valor anterior de `minusculas` la expresión `1`. |
| [30](plantilla_11_clasificar_caracteres_0001.py#L30) | Toma esta rama si `chr(caracter).isdigit()` se cumple. |
| [31](plantilla_11_clasificar_caracteres_0001.py#L31) | Añade al valor anterior de `digitos` la expresión `1`. |
| [32](plantilla_11_clasificar_caracteres_0001.py#L32) | Toma esta rama si `chr(caracter) in string.punctuation` se cumple. |
| [33](plantilla_11_clasificar_caracteres_0001.py#L33) | Añade al valor anterior de `puntuacion` la expresión `1`. |
| [34](plantilla_11_clasificar_caracteres_0001.py#L34) | Toma esta rama si `chr(caracter).isalnum()` se cumple. |
| [35](plantilla_11_clasificar_caracteres_0001.py#L35) | Añade al valor anterior de `alfanumericos` la expresión `1`. |
| [37](plantilla_11_clasificar_caracteres_0001.py#L37) | Imprime `f"Mayusculas: {mayusculas}"`. |
| [38](plantilla_11_clasificar_caracteres_0001.py#L38) | Imprime `f"Minusculas: {minusculas}"`. |
| [39](plantilla_11_clasificar_caracteres_0001.py#L39) | Imprime `f"Digitos: {digitos}"`. |
| [40](plantilla_11_clasificar_caracteres_0001.py#L40) | Imprime `f"Puntuacion: {puntuacion}"`. |
| [41](plantilla_11_clasificar_caracteres_0001.py#L41) | Imprime `f"Alfanumericos: {alfanumericos}"`. |
| [42](plantilla_11_clasificar_caracteres_0001.py#L42) | Termina aquí la función y devuelve `0`. |

<a id="plantilla-11-clasificar-caracteres-0001-l44"></a>

| Línea | Qué hace |
|---:|---|
| [44](plantilla_11_clasificar_caracteres_0001.py#L44) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [45](plantilla_11_clasificar_caracteres_0001.py#L45) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [plantilla_11_clasificar_caracteres_0002.py](plantilla_11_clasificar_caracteres_0002.py)

Enunciado: Contar categorias seleccionadas en un texto. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_11_clasificar_caracteres_0002.cpp).

**Prueba:** comparación con C++. Entrada: `Hola 3!`.

<a id="plantilla-11-clasificar-caracteres-0002-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_11_clasificar_caracteres_0002.py#L2) | Carga `import string` para usar sus funciones o tipos en este archivo. |

Líneas [4–43](plantilla_11_clasificar_caracteres_0002.py#L4): `def main():`. Las instrucciones se repiten en [plantilla_11_clasificar_caracteres_0001.py, desde la línea 4](plantilla_11_clasificar_caracteres_0001.py#L4); [leer la explicación línea por línea](EXPLICACIONES.md#plantilla-11-clasificar-caracteres-0001-l4).

<a id="plantilla-11-clasificar-caracteres-0002-l44"></a>

| Línea | Qué hace |
|---:|---|
| [44](plantilla_11_clasificar_caracteres_0002.py#L44) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [45](plantilla_11_clasificar_caracteres_0002.py#L45) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [plantilla_12_vocales_0001.py](plantilla_12_vocales_0001.py)

Enunciado: Contar cada vocal a/e/i/o/u sin distinguir mayusculas. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_12_vocales_0001.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Maria`.

<a id="plantilla-12-vocales-0001-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_12_vocales_0001.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](plantilla_12_vocales_0001.py#L3) | Guarda `""` en `texto`. |
| [5](plantilla_12_vocales_0001.py#L5) | Muestra sin cambiar de línea `"Texto (puede incluir espacios): "`. |
| [6](plantilla_12_vocales_0001.py#L6) | Lee una línea completa para `texto`. |
| [7](plantilla_12_vocales_0001.py#L7) | Guarda `0` en `aes`. |
| [8](plantilla_12_vocales_0001.py#L8) | Guarda `0` en `ees`. |
| [9](plantilla_12_vocales_0001.py#L9) | Guarda `0` en `ies`. |
| [10](plantilla_12_vocales_0001.py#L10) | Guarda `0` en `oes`. |
| [11](plantilla_12_vocales_0001.py#L11) | Guarda `0` en `ues`. |
| [14](plantilla_12_vocales_0001.py#L14) | Guarda `int(len(texto))` en `longitud`. |
| [15](plantilla_12_vocales_0001.py#L15) | Recorre `i in range(0, longitud)`; el límite final de `range` queda fuera del recorrido. |
| [18](plantilla_12_vocales_0001.py#L18) | Guarda `ord(texto[i].lower())` en `letra`. |
| [19](plantilla_12_vocales_0001.py#L19) | Toma esta rama si `letra == ord('a')` se cumple. |
| [20](plantilla_12_vocales_0001.py#L20) | Añade al valor anterior de `aes` la expresión `1`. |
| [21](plantilla_12_vocales_0001.py#L21) | Toma esta rama si `letra == ord('e')` se cumple. |
| [22](plantilla_12_vocales_0001.py#L22) | Añade al valor anterior de `ees` la expresión `1`. |
| [23](plantilla_12_vocales_0001.py#L23) | Toma esta rama si `letra == ord('i')` se cumple. |
| [24](plantilla_12_vocales_0001.py#L24) | Añade al valor anterior de `ies` la expresión `1`. |
| [25](plantilla_12_vocales_0001.py#L25) | Toma esta rama si `letra == ord('o')` se cumple. |
| [26](plantilla_12_vocales_0001.py#L26) | Añade al valor anterior de `oes` la expresión `1`. |
| [27](plantilla_12_vocales_0001.py#L27) | Toma esta rama si `letra == ord('u')` se cumple. |
| [28](plantilla_12_vocales_0001.py#L28) | Añade al valor anterior de `ues` la expresión `1`. |
| [29](plantilla_12_vocales_0001.py#L29) | Imprime `f"a: {aes}, e: {ees}, i: {ies}, o: {oes}, u: {ues}"`. |
| [30](plantilla_12_vocales_0001.py#L30) | Termina aquí la función y devuelve `0`. |

<a id="plantilla-12-vocales-0001-l32"></a>

| Línea | Qué hace |
|---:|---|
| [32](plantilla_12_vocales_0001.py#L32) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [33](plantilla_12_vocales_0001.py#L33) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [plantilla_13_buscar_caracter_0001.py](plantilla_13_buscar_caracter_0001.py)

Enunciado: Contar apariciones de un caracter en una cadena. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_13_buscar_caracter_0001.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Maria ↵ a`.

<a id="plantilla-13-buscar-caracter-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_13_buscar_caracter_0001.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="plantilla-13-buscar-caracter-0001-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](plantilla_13_buscar_caracter_0001.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](plantilla_13_buscar_caracter_0001.py#L5) | Guarda `""` en `texto`. |
| [7](plantilla_13_buscar_caracter_0001.py#L7) | Muestra sin cambiar de línea `"Texto (puede incluir espacios): "`. |
| [8](plantilla_13_buscar_caracter_0001.py#L8) | Lee una línea completa para `texto`. |
| [9](plantilla_13_buscar_caracter_0001.py#L9) | Guarda `""` en `buscado`. |
| [11](plantilla_13_buscar_caracter_0001.py#L11) | Muestra sin cambiar de línea `"Caracter a buscar (sin espacios): "`. |
| [12](plantilla_13_buscar_caracter_0001.py#L12) | Lee el siguiente dato para `buscado`. |
| [13](plantilla_13_buscar_caracter_0001.py#L13) | Guarda `0` en `apariciones`. |
| [16](plantilla_13_buscar_caracter_0001.py#L16) | Guarda `int(len(texto))` en `longitud`. |
| [17](plantilla_13_buscar_caracter_0001.py#L17) | Recorre `i in range(0, longitud)`; el límite final de `range` queda fuera del recorrido. |
| [19](plantilla_13_buscar_caracter_0001.py#L19) | Toma esta rama si `texto[i] == buscado` se cumple. |
| [20](plantilla_13_buscar_caracter_0001.py#L20) | Añade al valor anterior de `apariciones` la expresión `1`. |
| [22](plantilla_13_buscar_caracter_0001.py#L22) | Imprime `f"Apariciones: {apariciones}"`. |
| [23](plantilla_13_buscar_caracter_0001.py#L23) | Termina aquí la función y devuelve `0`. |
| [26](plantilla_13_buscar_caracter_0001.py#L26) | Guarda `""` en `pendiente`. |

Líneas [28–34](plantilla_13_buscar_caracter_0001.py#L28): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [35–43](plantilla_13_buscar_caracter_0001.py#L35): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [44–50](plantilla_13_buscar_caracter_0001.py#L44): `def leer_linea_consola():`. Las instrucciones se repiten en [AccMashEtapa5.py, desde la línea 309](../../../ExamenFinal/Versiones/AccMashEtapa5.py#L309); [leer la explicación línea por línea](../../../ExamenFinal/Versiones/EXPLICACIONES.md#accmashetapa5-l309).

<a id="plantilla-13-buscar-caracter-0001-l51"></a>

| Línea | Qué hace |
|---:|---|
| [51](plantilla_13_buscar_caracter_0001.py#L51) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [52](plantilla_13_buscar_caracter_0001.py#L52) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [plantilla_14_cadenas_0001.py](plantilla_14_cadenas_0001.py)

Enunciado: Demostrar insert, erase, push_back, substr, empty y comparar. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_14_cadenas_0001.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="plantilla-14-cadenas-0001-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_14_cadenas_0001.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](plantilla_14_cadenas_0001.py#L3) | Guarda `"Sol"` en `texto`. |
| [5](plantilla_14_cadenas_0001.py#L5) | Imprime `f"Inicial: {texto}"`. |
| [7](plantilla_14_cadenas_0001.py#L7) | Guarda `texto[:len(texto)] + " de" + texto[len(texto):]` en `texto`. |
| [8](plantilla_14_cadenas_0001.py#L8) | Imprime `f"Tras insert: {texto}"`. |
| [10](plantilla_14_cadenas_0001.py#L10) | Guarda `texto[:len(texto) - 3] + texto[len(texto) - 3 + 3:]` en `texto`. |
| [11](plantilla_14_cadenas_0001.py#L11) | Imprime `f"Tras erase: {texto}"`. |
| [12](plantilla_14_cadenas_0001.py#L12) | Añade al valor anterior de `texto` la expresión `'!'`. |
| [14](plantilla_14_cadenas_0001.py#L14) | Imprime `f"Tras push_back: {texto}"`. |
| [16](plantilla_14_cadenas_0001.py#L16) | Imprime `f"Primeros dos: {texto[0:0 + 2]}"`. |
| [17](plantilla_14_cadenas_0001.py#L17) | Toma esta rama si `len(texto) == 0` se cumple. |
| [18](plantilla_14_cadenas_0001.py#L18) | Imprime `"Vacia"`. |
| [19](plantilla_14_cadenas_0001.py#L19) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [20](plantilla_14_cadenas_0001.py#L20) | Imprime `"No vacia"`. |
| [21](plantilla_14_cadenas_0001.py#L21) | Toma esta rama si `texto < "sol"` se cumple. |
| [22](plantilla_14_cadenas_0001.py#L22) | Imprime `"Antes de sol (orden lexicografico)"`. |
| [23](plantilla_14_cadenas_0001.py#L23) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [24](plantilla_14_cadenas_0001.py#L24) | Imprime `"Igual o despues de sol (orden lexicografico)"`. |
| [25](plantilla_14_cadenas_0001.py#L25) | Termina aquí la función y devuelve `0`. |

<a id="plantilla-14-cadenas-0001-l27"></a>

| Línea | Qué hace |
|---:|---|
| [27](plantilla_14_cadenas_0001.py#L27) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [28](plantilla_14_cadenas_0001.py#L28) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [plantilla_15_edad_sexo_vocal_0001.py](plantilla_15_edad_sexo_vocal_0001.py)

Enunciado: Elegir vocal por edad y sexo F/M; contarla en nombre completo. 
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/generados/plantilla_15_edad_sexo_vocal_0001.cpp).

**Prueba:** comparación con C++. Entrada: `21 ↵ Ana ↵ F`.

<a id="plantilla-15-edad-sexo-vocal-0001-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](plantilla_15_edad_sexo_vocal_0001.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="plantilla-15-edad-sexo-vocal-0001-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](plantilla_15_edad_sexo_vocal_0001.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](plantilla_15_edad_sexo_vocal_0001.py#L5) | Guarda `0` en `edad`. |
| [7](plantilla_15_edad_sexo_vocal_0001.py#L7) | Guarda `""` en `nombre`. |
| [9](plantilla_15_edad_sexo_vocal_0001.py#L9) | Guarda `""` en `sexo`. |
| [10](plantilla_15_edad_sexo_vocal_0001.py#L10) | Guarda `' '` en `vocal`. |
| [12](plantilla_15_edad_sexo_vocal_0001.py#L12) | Guarda `0` en `cantidad`. |
| [14](plantilla_15_edad_sexo_vocal_0001.py#L14) | Muestra sin cambiar de línea `"Edad: "`. |
| [15](plantilla_15_edad_sexo_vocal_0001.py#L15) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [16](plantilla_15_edad_sexo_vocal_0001.py#L16) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [18](plantilla_15_edad_sexo_vocal_0001.py#L18) | Muestra sin cambiar de línea `"Nombre completo: "`. |
| [19](plantilla_15_edad_sexo_vocal_0001.py#L19) | Lee una línea completa para `nombre`. |
| [20](plantilla_15_edad_sexo_vocal_0001.py#L20) | Muestra sin cambiar de línea `"Sexo F/M: "`. |
| [21](plantilla_15_edad_sexo_vocal_0001.py#L21) | Lee el siguiente dato para `sexo`. |
| [22](plantilla_15_edad_sexo_vocal_0001.py#L22) | Toma esta rama si `sexo == 'F') or (sexo == 'f'` se cumple. |
| [23](plantilla_15_edad_sexo_vocal_0001.py#L23) | Toma esta rama si `edad >= 18` se cumple. |
| [24](plantilla_15_edad_sexo_vocal_0001.py#L24) | Guarda `'i'` en `vocal`. |
| [25](plantilla_15_edad_sexo_vocal_0001.py#L25) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [26](plantilla_15_edad_sexo_vocal_0001.py#L26) | Guarda `'a'` en `vocal`. |
| [27](plantilla_15_edad_sexo_vocal_0001.py#L27) | Toma esta rama si `sexo == 'M') or (sexo == 'm'` se cumple. |
| [28](plantilla_15_edad_sexo_vocal_0001.py#L28) | Toma esta rama si `edad >= 18` se cumple. |
| [29](plantilla_15_edad_sexo_vocal_0001.py#L29) | Guarda `'e'` en `vocal`. |
| [30](plantilla_15_edad_sexo_vocal_0001.py#L30) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [31](plantilla_15_edad_sexo_vocal_0001.py#L31) | Guarda `'o'` en `vocal`. |
| [32](plantilla_15_edad_sexo_vocal_0001.py#L32) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [33](plantilla_15_edad_sexo_vocal_0001.py#L33) | Imprime `"Sexo invalido."`. |
| [34](plantilla_15_edad_sexo_vocal_0001.py#L34) | Termina aquí la función y devuelve `0`. |
| [36](plantilla_15_edad_sexo_vocal_0001.py#L36) | Guarda `int(len(nombre))` en `longitud`. |
| [37](plantilla_15_edad_sexo_vocal_0001.py#L37) | Recorre `i in range(0, longitud)`; el límite final de `range` queda fuera del recorrido. |
| [39](plantilla_15_edad_sexo_vocal_0001.py#L39) | Guarda `ord(nombre[i].lower())` en `letra`. |
| [40](plantilla_15_edad_sexo_vocal_0001.py#L40) | Toma esta rama si `letra == ord(vocal)` se cumple. |
| [41](plantilla_15_edad_sexo_vocal_0001.py#L41) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [43](plantilla_15_edad_sexo_vocal_0001.py#L43) | Imprime `f"Vocal {vocal}: {cantidad}"`. |
| [44](plantilla_15_edad_sexo_vocal_0001.py#L44) | Termina aquí la función y devuelve `0`. |
| [47](plantilla_15_edad_sexo_vocal_0001.py#L47) | Guarda `""` en `pendiente`. |

Líneas [49–55](plantilla_15_edad_sexo_vocal_0001.py#L49): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [56–63](plantilla_15_edad_sexo_vocal_0001.py#L56): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [64–73](plantilla_15_edad_sexo_vocal_0001.py#L64): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [74–80](plantilla_15_edad_sexo_vocal_0001.py#L74): `def leer_linea_consola():`. Las instrucciones se repiten en [AccMashEtapa5.py, desde la línea 309](../../../ExamenFinal/Versiones/AccMashEtapa5.py#L309); [leer la explicación línea por línea](../../../ExamenFinal/Versiones/EXPLICACIONES.md#accmashetapa5-l309).

<a id="plantilla-15-edad-sexo-vocal-0001-l81"></a>

| Línea | Qué hace |
|---:|---|
| [81](plantilla_15_edad_sexo_vocal_0001.py#L81) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [82](plantilla_15_edad_sexo_vocal_0001.py#L82) | Ejecuta el programa principal y entrega su código de salida al sistema. |
