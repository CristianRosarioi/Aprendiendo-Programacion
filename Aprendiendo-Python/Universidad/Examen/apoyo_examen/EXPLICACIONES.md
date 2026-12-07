# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [01_operaciones_basicas.py](01_operaciones_basicas.py)

Enunciado: Leer dos enteros y mostrar suma, resta, producto, cocientes y residuo. Conceptos: int, double, operadores + - * / %, cin, cout, if y división. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/01_operaciones_basicas.cpp).

**Prueba:** comparación con C++. Entrada: `7 3`.

<a id="01-operaciones-basicas-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](01_operaciones_basicas.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="01-operaciones-basicas-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](01_operaciones_basicas.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](01_operaciones_basicas.py#L5) | Guarda `0` en `primero`. |
| [7](01_operaciones_basicas.py#L7) | Guarda `0` en `segundo`. |
| [9](01_operaciones_basicas.py#L9) | Muestra sin cambiar de línea `"Primer entero: "`. |
| [10](01_operaciones_basicas.py#L10) | Lee el siguiente dato y lo convierte a número para `primero`. |
| [11](01_operaciones_basicas.py#L11) | Muestra sin cambiar de línea `"Segundo entero: "`. |
| [12](01_operaciones_basicas.py#L12) | Lee el siguiente dato y lo convierte a número para `segundo`. |
| [13](01_operaciones_basicas.py#L13) | Imprime `f"Suma: {primero + segundo}"`. |
| [14](01_operaciones_basicas.py#L14) | Imprime `f"Resta: {primero - segundo}"`. |
| [15](01_operaciones_basicas.py#L15) | Imprime `f"Producto: {primero * segundo}"`. |
| [17](01_operaciones_basicas.py#L17) | Toma esta rama si `segundo != 0` se cumple. |
| [18](01_operaciones_basicas.py#L18) | Imprime `f"Division entera: {int(primero / segundo)}"`. |
| [20](01_operaciones_basicas.py#L20) | Guarda `float(primero) / segundo` en `cocienteDecimal`. |
| [21](01_operaciones_basicas.py#L21) | Imprime `f"Division decimal: {cocienteDecimal:.6g}"`. |
| [23](01_operaciones_basicas.py#L23) | Imprime `f"Residuo: {residuo(primero, segundo)}"`. |
| [24](01_operaciones_basicas.py#L24) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [25](01_operaciones_basicas.py#L25) | Imprime `"No se puede dividir ni obtener residuo entre cero."`. |
| [27](01_operaciones_basicas.py#L27) | Termina aquí la función y devuelve `0`. |

<a id="01-operaciones-basicas-l29"></a>

| Línea | Qué hace |
|---:|---|
| [29](01_operaciones_basicas.py#L29) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [30](01_operaciones_basicas.py#L30) | Termina aquí la función y devuelve `next(palabras)`. |
| [32](01_operaciones_basicas.py#L32) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="01-operaciones-basicas-l34"></a>

| Línea | Qué hace |
|---:|---|
| [34](01_operaciones_basicas.py#L34) | Define `residuo` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [36](01_operaciones_basicas.py#L36) | Guarda `abs(a) % abs(b)` en `resto`. |
| [37](01_operaciones_basicas.py#L37) | Termina aquí la función y devuelve `-resto if a < 0 else resto`. |

<a id="01-operaciones-basicas-l39"></a>

| Línea | Qué hace |
|---:|---|
| [39](01_operaciones_basicas.py#L39) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [40](01_operaciones_basicas.py#L40) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [02_condiciones.py](02_condiciones.py)

Enunciado: Comparar dos enteros y decir si el primero es mayor, menor o igual. Conceptos: if, else if, else; relaciones >, <, ==. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/02_condiciones.cpp).

**Prueba:** comparación con C++. Entrada: `7 3`.

<a id="02-condiciones-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](02_condiciones.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="02-condiciones-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](02_condiciones.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](02_condiciones.py#L5) | Guarda `0` en `primero`. |
| [7](02_condiciones.py#L7) | Guarda `0` en `segundo`. |
| [9](02_condiciones.py#L9) | Muestra sin cambiar de línea `"Primer entero: "`. |
| [10](02_condiciones.py#L10) | Lee el siguiente dato y lo convierte a número para `primero`. |
| [11](02_condiciones.py#L11) | Muestra sin cambiar de línea `"Segundo entero: "`. |
| [12](02_condiciones.py#L12) | Lee el siguiente dato y lo convierte a número para `segundo`. |
| [14](02_condiciones.py#L14) | Toma esta rama si `primero > segundo` se cumple. |
| [15](02_condiciones.py#L15) | Imprime `"El primero es mayor que el segundo."`. |
| [16](02_condiciones.py#L16) | Toma esta rama si `primero < segundo` se cumple. |
| [17](02_condiciones.py#L17) | Imprime `"El primero es menor que el segundo."`. |
| [18](02_condiciones.py#L18) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [20](02_condiciones.py#L20) | Imprime `"Son iguales."`. |
| [22](02_condiciones.py#L22) | Termina aquí la función y devuelve `0`. |

<a id="02-condiciones-l24"></a>

| Línea | Qué hace |
|---:|---|
| [24](02_condiciones.py#L24) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [25](02_condiciones.py#L25) | Termina aquí la función y devuelve `next(palabras)`. |
| [27](02_condiciones.py#L27) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="02-condiciones-l29"></a>

| Línea | Qué hace |
|---:|---|
| [29](02_condiciones.py#L29) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [30](02_condiciones.py#L30) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [03_validacion_intervalo.py](03_validacion_intervalo.py)

Enunciado: Leer dos enteros hasta que el primero sea menor que el segundo. Conceptos: while, comparación >= y validación antes de continuar. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/03_validacion_intervalo.cpp).

**Prueba:** comparación con C++. Entrada: `6 1 2 18`.

<a id="03-validacion-intervalo-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](03_validacion_intervalo.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="03-validacion-intervalo-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](03_validacion_intervalo.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](03_validacion_intervalo.py#L5) | Guarda `0` en `inicio`. |
| [7](03_validacion_intervalo.py#L7) | Guarda `0` en `final`. |
| [9](03_validacion_intervalo.py#L9) | Muestra sin cambiar de línea `"Inicio y final: "`. |
| [10](03_validacion_intervalo.py#L10) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [11](03_validacion_intervalo.py#L11) | Lee el siguiente dato y lo convierte a número para `final`. |
| [13](03_validacion_intervalo.py#L13) | Repite el bloque mientras `inicio >= final` se cumple. |
| [14](03_validacion_intervalo.py#L14) | Muestra sin cambiar de línea `"Intervalo invalido; escriba inicio < final: "`. |
| [15](03_validacion_intervalo.py#L15) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [16](03_validacion_intervalo.py#L16) | Lee el siguiente dato y lo convierte a número para `final`. |
| [19](03_validacion_intervalo.py#L19) | Imprime `f"Intervalo valido: [{inicio}, {final}]"`. |
| [20](03_validacion_intervalo.py#L20) | Termina aquí la función y devuelve `0`. |

<a id="03-validacion-intervalo-l22"></a>

| Línea | Qué hace |
|---:|---|
| [22](03_validacion_intervalo.py#L22) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [23](03_validacion_intervalo.py#L23) | Termina aquí la función y devuelve `next(palabras)`. |
| [25](03_validacion_intervalo.py#L25) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="03-validacion-intervalo-l27"></a>

| Línea | Qué hace |
|---:|---|
| [27](03_validacion_intervalo.py#L27) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [28](03_validacion_intervalo.py#L28) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [04_tabla_multiplicar.py](04_tabla_multiplicar.py)

Enunciado: Mostrar la tabla del número leído desde 1 hasta 10. Conceptos: for, variable de control, multiplicación. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/04_tabla_multiplicar.cpp).

**Prueba:** comparación con C++. Entrada: `7`.

<a id="04-tabla-multiplicar-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](04_tabla_multiplicar.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="04-tabla-multiplicar-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](04_tabla_multiplicar.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](04_tabla_multiplicar.py#L5) | Guarda `0` en `numero`. |
| [7](04_tabla_multiplicar.py#L7) | Muestra sin cambiar de línea `"Numero para la tabla: "`. |
| [8](04_tabla_multiplicar.py#L8) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [10](04_tabla_multiplicar.py#L10) | Recorre `factor in range(1, 10 + 1)`; el límite final de `range` queda fuera del recorrido. |
| [11](04_tabla_multiplicar.py#L11) | Imprime `f"{numero} x {factor} = {numero * factor}"`. |
| [13](04_tabla_multiplicar.py#L13) | Termina aquí la función y devuelve `0`. |

<a id="04-tabla-multiplicar-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](04_tabla_multiplicar.py#L15) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](04_tabla_multiplicar.py#L16) | Termina aquí la función y devuelve `next(palabras)`. |
| [18](04_tabla_multiplicar.py#L18) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="04-tabla-multiplicar-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](04_tabla_multiplicar.py#L20) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [21](04_tabla_multiplicar.py#L21) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [05_contadores_acumuladores.py](05_contadores_acumuladores.py)

Enunciado: Leer una cantidad de enteros, clasificarlos y sumar sus valores. Conceptos: for, contadores, acumulador, if / else if / else. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/05_contadores_acumuladores.cpp).

**Prueba:** comparación con C++. Entrada: `3 7 -1 0`.

<a id="05-contadores-acumuladores-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](05_contadores_acumuladores.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="05-contadores-acumuladores-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](05_contadores_acumuladores.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](05_contadores_acumuladores.py#L5) | Guarda `0` en `cantidad`. |
| [7](05_contadores_acumuladores.py#L7) | Guarda `0` en `numero`. |
| [9](05_contadores_acumuladores.py#L9) | Guarda `0` en `positivos`. |
| [11](05_contadores_acumuladores.py#L11) | Guarda `0` en `negativos`. |
| [12](05_contadores_acumuladores.py#L12) | Guarda `0` en `ceros`. |
| [13](05_contadores_acumuladores.py#L13) | Guarda `0` en `suma`. |
| [15](05_contadores_acumuladores.py#L15) | Muestra sin cambiar de línea `"Cantidad positiva de numeros: "`. |
| [16](05_contadores_acumuladores.py#L16) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [17](05_contadores_acumuladores.py#L17) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [18](05_contadores_acumuladores.py#L18) | Muestra sin cambiar de línea `"Debe ser positiva. Cantidad: "`. |
| [19](05_contadores_acumuladores.py#L19) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [21](05_contadores_acumuladores.py#L21) | Recorre `posicion in range(1, cantidad + 1)`; el límite final de `range` queda fuera del recorrido. |
| [22](05_contadores_acumuladores.py#L22) | Muestra sin cambiar de línea `f"Numero {posicion}: "`. |
| [23](05_contadores_acumuladores.py#L23) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [24](05_contadores_acumuladores.py#L24) | Añade al valor anterior de `suma` la expresión `numero`. |
| [26](05_contadores_acumuladores.py#L26) | Toma esta rama si `numero > 0` se cumple. |
| [27](05_contadores_acumuladores.py#L27) | Añade al valor anterior de `positivos` la expresión `1`. |
| [29](05_contadores_acumuladores.py#L29) | Toma esta rama si `numero < 0` se cumple. |
| [30](05_contadores_acumuladores.py#L30) | Añade al valor anterior de `negativos` la expresión `1`. |
| [31](05_contadores_acumuladores.py#L31) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [32](05_contadores_acumuladores.py#L32) | Añade al valor anterior de `ceros` la expresión `1`. |
| [34](05_contadores_acumuladores.py#L34) | Imprime `f"Positivos: {positivos}, negativos: {negativos}, ceros: {ceros}, suma: {suma}"`. |
| [35](05_contadores_acumuladores.py#L35) | Termina aquí la función y devuelve `0`. |

<a id="05-contadores-acumuladores-l37"></a>

| Línea | Qué hace |
|---:|---|
| [37](05_contadores_acumuladores.py#L37) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [38](05_contadores_acumuladores.py#L38) | Termina aquí la función y devuelve `next(palabras)`. |
| [40](05_contadores_acumuladores.py#L40) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="05-contadores-acumuladores-l42"></a>

| Línea | Qué hace |
|---:|---|
| [42](05_contadores_acumuladores.py#L42) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [43](05_contadores_acumuladores.py#L43) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [06_promedio_multiplos_7.py](06_promedio_multiplos_7.py)

Enunciado: Promediar los múltiplos de 7 de [inicio, final], con inicio < final. Conceptos: validación, while, %, contador, acumulador, promedio decimal. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/06_promedio_multiplos_7.cpp).

**Prueba:** comparación con C++. Entrada: `2 18`.

<a id="06-promedio-multiplos-7-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](06_promedio_multiplos_7.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="06-promedio-multiplos-7-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](06_promedio_multiplos_7.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](06_promedio_multiplos_7.py#L5) | Guarda `0` en `inicio`. |
| [7](06_promedio_multiplos_7.py#L7) | Guarda `0` en `final`. |
| [9](06_promedio_multiplos_7.py#L9) | Guarda `0` en `actual`. |
| [11](06_promedio_multiplos_7.py#L11) | Guarda `0` en `cantidad`. |
| [13](06_promedio_multiplos_7.py#L13) | Guarda `0` en `suma`. |
| [15](06_promedio_multiplos_7.py#L15) | Muestra sin cambiar de línea `"Inicio y final (inicio < final): "`. |
| [16](06_promedio_multiplos_7.py#L16) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [17](06_promedio_multiplos_7.py#L17) | Lee el siguiente dato y lo convierte a número para `final`. |
| [18](06_promedio_multiplos_7.py#L18) | Repite el bloque mientras `inicio >= final` se cumple. |
| [19](06_promedio_multiplos_7.py#L19) | Muestra sin cambiar de línea `"Intervalo invalido. Escriba ambos otra vez: "`. |
| [20](06_promedio_multiplos_7.py#L20) | Lee el siguiente dato y lo convierte a número para `inicio`. |
| [21](06_promedio_multiplos_7.py#L21) | Lee el siguiente dato y lo convierte a número para `final`. |
| [22](06_promedio_multiplos_7.py#L22) | Guarda `inicio` en `actual`. |
| [24](06_promedio_multiplos_7.py#L24) | Repite el bloque mientras `actual <= final` se cumple. |
| [26](06_promedio_multiplos_7.py#L26) | Toma esta rama si `actual % 7 == 0` se cumple. |
| [28](06_promedio_multiplos_7.py#L28) | Añade al valor anterior de `suma` la expresión `actual`. |
| [30](06_promedio_multiplos_7.py#L30) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [33](06_promedio_multiplos_7.py#L33) | Toma esta rama si `actual == final` se cumple. |
| [34](06_promedio_multiplos_7.py#L34) | Sale del ciclo o de la alternativa actual. |
| [35](06_promedio_multiplos_7.py#L35) | Añade al valor anterior de `actual` la expresión `1`. |
| [37](06_promedio_multiplos_7.py#L37) | Toma esta rama si `cantidad == 0` se cumple. |
| [38](06_promedio_multiplos_7.py#L38) | Imprime `"No hay multiplos de 7; no existe promedio."`. |
| [39](06_promedio_multiplos_7.py#L39) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [41](06_promedio_multiplos_7.py#L41) | Guarda `float(suma) / cantidad` en `promedio`. |
| [42](06_promedio_multiplos_7.py#L42) | Imprime `f"Cantidad: {cantidad}, suma: {suma}, promedio: {promedio:.6g}"`. |
| [43](06_promedio_multiplos_7.py#L43) | Termina aquí la función y devuelve `0`. |

<a id="06-promedio-multiplos-7-l45"></a>

| Línea | Qué hace |
|---:|---|
| [45](06_promedio_multiplos_7.py#L45) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [46](06_promedio_multiplos_7.py#L46) | Termina aquí la función y devuelve `next(palabras)`. |
| [48](06_promedio_multiplos_7.py#L48) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="06-promedio-multiplos-7-l50"></a>

| Línea | Qué hace |
|---:|---|
| [50](06_promedio_multiplos_7.py#L50) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [51](06_promedio_multiplos_7.py#L51) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [07_numeros_primos.py](07_numeros_primos.py)

Enunciado: Mostrar todos los números primos desde 30 hasta 300. Conceptos: ciclos for anidados, %, divisibilidad, contador de divisores. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/07_numeros_primos.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="07-numeros-primos-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](07_numeros_primos.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](07_numeros_primos.py#L3) | Recorre `numero in range(30, 300 + 1)`; el límite final de `range` queda fuera del recorrido. |
| [4](07_numeros_primos.py#L4) | Guarda `0` en `divisores`. |
| [6](07_numeros_primos.py#L6) | Recorre `posible in range(1, numero + 1)`; el límite final de `range` queda fuera del recorrido. |
| [8](07_numeros_primos.py#L8) | Toma esta rama si `residuo(numero, posible) == 0` se cumple. |
| [9](07_numeros_primos.py#L9) | Añade al valor anterior de `divisores` la expresión `1`. |
| [12](07_numeros_primos.py#L12) | Toma esta rama si `divisores == 2` se cumple. |
| [14](07_numeros_primos.py#L14) | Muestra sin cambiar de línea `f"{numero} "`. |
| [16](07_numeros_primos.py#L16) | Termina la línea de salida. |
| [17](07_numeros_primos.py#L17) | Termina aquí la función y devuelve `0`. |

<a id="07-numeros-primos-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](07_numeros_primos.py#L19) | Define `residuo` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [21](07_numeros_primos.py#L21) | Guarda `abs(a) % abs(b)` en `resto`. |
| [22](07_numeros_primos.py#L22) | Termina aquí la función y devuelve `-resto if a < 0 else resto`. |

<a id="07-numeros-primos-l24"></a>

| Línea | Qué hace |
|---:|---|
| [24](07_numeros_primos.py#L24) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [25](07_numeros_primos.py#L25) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [08_potencia_sin_pow.py](08_potencia_sin_pow.py)

Enunciado: Calcular base^exponente por multiplicaciones, sin pow. Conceptos: double, int, while, *=, exponentes positivos, cero y negativos. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/08_potencia_sin_pow.cpp).

**Prueba:** comparación con C++. Entrada: `2 -3`.

<a id="08-potencia-sin-pow-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](08_potencia_sin_pow.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="08-potencia-sin-pow-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](08_potencia_sin_pow.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](08_potencia_sin_pow.py#L5) | Guarda `0.0` en `baseNumero`. |
| [7](08_potencia_sin_pow.py#L7) | Guarda `0` en `exponente`. |
| [9](08_potencia_sin_pow.py#L9) | Guarda `1.0` en `potencia`. |
| [11](08_potencia_sin_pow.py#L11) | Muestra sin cambiar de línea `"Base: "`. |
| [12](08_potencia_sin_pow.py#L12) | Lee el siguiente dato y lo convierte a número para `baseNumero`. |
| [13](08_potencia_sin_pow.py#L13) | Muestra sin cambiar de línea `"Exponente entero: "`. |
| [14](08_potencia_sin_pow.py#L14) | Lee el siguiente dato y lo convierte a número para `exponente`. |
| [15](08_potencia_sin_pow.py#L15) | Toma esta rama si `baseNumero == 0.0) and (exponente < 0` se cumple. |
| [16](08_potencia_sin_pow.py#L16) | Imprime `"No existe: requeriria dividir entre cero."`. |
| [17](08_potencia_sin_pow.py#L17) | Termina aquí la función y devuelve `0`. |
| [18](08_potencia_sin_pow.py#L18) | Toma esta rama si `exponente >= 0` se cumple. |
| [19](08_potencia_sin_pow.py#L19) | Guarda `exponente` en `pendientes`. |
| [21](08_potencia_sin_pow.py#L21) | Repite el bloque mientras `pendientes > 0` se cumple. |
| [22](08_potencia_sin_pow.py#L22) | Multiplica el valor de `potencia` usando `baseNumero`. |
| [24](08_potencia_sin_pow.py#L24) | Resta del valor anterior de `pendientes` la expresión `1`. |
| [27](08_potencia_sin_pow.py#L27) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [28](08_potencia_sin_pow.py#L28) | Guarda `exponente` en `pendientes`. |
| [30](08_potencia_sin_pow.py#L30) | Guarda `1.0 / baseNumero` en `inversa`. |
| [32](08_potencia_sin_pow.py#L32) | Repite el bloque mientras `pendientes < 0` se cumple. |
| [33](08_potencia_sin_pow.py#L33) | Multiplica el valor de `potencia` usando `inversa`. |
| [35](08_potencia_sin_pow.py#L35) | Añade al valor anterior de `pendientes` la expresión `1`. |
| [37](08_potencia_sin_pow.py#L37) | Imprime `f"Resultado: {potencia:.6g}"`. |
| [38](08_potencia_sin_pow.py#L38) | Termina aquí la función y devuelve `0`. |

<a id="08-potencia-sin-pow-l40"></a>

| Línea | Qué hace |
|---:|---|
| [40](08_potencia_sin_pow.py#L40) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [41](08_potencia_sin_pow.py#L41) | Termina aquí la función y devuelve `next(palabras)`. |
| [43](08_potencia_sin_pow.py#L43) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="08-potencia-sin-pow-l45"></a>

| Línea | Qué hace |
|---:|---|
| [45](08_potencia_sin_pow.py#L45) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [46](08_potencia_sin_pow.py#L46) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [09_lectura_texto.py](09_lectura_texto.py)

Enunciado: Leer edad y nombre completo, mostrar longitud y primer carácter. Conceptos: string, getline, cin.ignore, size, at e índices desde cero. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/09_lectura_texto.cpp).

**Prueba:** comparación con C++. Entrada: `20 ↵ Ana Ruiz`.

<a id="09-lectura-texto-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](09_lectura_texto.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="09-lectura-texto-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](09_lectura_texto.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](09_lectura_texto.py#L5) | Guarda `0` en `edad`. |
| [7](09_lectura_texto.py#L7) | Guarda `""` en `nombre`. |
| [9](09_lectura_texto.py#L9) | Muestra sin cambiar de línea `"Edad: "`. |
| [10](09_lectura_texto.py#L10) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [13](09_lectura_texto.py#L13) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [14](09_lectura_texto.py#L14) | Muestra sin cambiar de línea `"Nombre completo: "`. |
| [15](09_lectura_texto.py#L15) | Lee una línea completa para `nombre`. |
| [17](09_lectura_texto.py#L17) | Imprime `f"Edad: {edad}, longitud: {len(nombre)}"`. |
| [19](09_lectura_texto.py#L19) | Toma esta rama si `not (len(nombre) == 0)` se cumple. |
| [20](09_lectura_texto.py#L20) | Imprime `f"Primer caracter: {nombre[0]}"`. |
| [21](09_lectura_texto.py#L21) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [22](09_lectura_texto.py#L22) | Imprime `"El nombre esta vacio; no tiene primer caracter."`. |
| [24](09_lectura_texto.py#L24) | Termina aquí la función y devuelve `0`. |
| [27](09_lectura_texto.py#L27) | Guarda `""` en `pendiente`. |

Líneas [29–35](09_lectura_texto.py#L29): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [36–43](09_lectura_texto.py#L36): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [44–53](09_lectura_texto.py#L44): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [54–60](09_lectura_texto.py#L54): `def leer_linea_consola():`. Las instrucciones se repiten en [ej0.py, desde la línea 236](../../ExamenFinal/ej0.py#L236); [leer la explicación línea por línea](../../ExamenFinal/EXPLICACIONES.md#ej0-l236).

<a id="09-lectura-texto-l61"></a>

| Línea | Qué hace |
|---:|---|
| [61](09_lectura_texto.py#L61) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [62](09_lectura_texto.py#L62) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [10_clasificar_caracteres.py](10_clasificar_caracteres.py)

Enunciado: Contar mayúsculas, minúsculas, dígitos, puntuación y alfanuméricos. Conceptos: string, getline, at, size, for y funciones de <cctype>. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/10_clasificar_caracteres.cpp).

**Prueba:** comparación con C++. Entrada: `Hola 2!`.

<a id="10-clasificar-caracteres-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](10_clasificar_caracteres.py#L2) | Carga `import string` para usar sus funciones o tipos en este archivo. |

<a id="10-clasificar-caracteres-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](10_clasificar_caracteres.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](10_clasificar_caracteres.py#L5) | Guarda `""` en `texto`. |
| [7](10_clasificar_caracteres.py#L7) | Guarda `0` en `mayusculas`. |
| [9](10_clasificar_caracteres.py#L9) | Guarda `0` en `minusculas`. |
| [10](10_clasificar_caracteres.py#L10) | Guarda `0` en `digitos`. |
| [11](10_clasificar_caracteres.py#L11) | Guarda `0` en `puntuacion`. |
| [12](10_clasificar_caracteres.py#L12) | Guarda `0` en `alfanumericos`. |
| [13](10_clasificar_caracteres.py#L13) | Muestra sin cambiar de línea `"Texto: "`. |
| [14](10_clasificar_caracteres.py#L14) | Lee una línea completa para `texto`. |
| [16](10_clasificar_caracteres.py#L16) | Guarda `int(len(texto))` en `longitud`. |
| [17](10_clasificar_caracteres.py#L17) | Recorre `i in range(0, longitud)`; el límite final de `range` queda fuera del recorrido. |
| [21](10_clasificar_caracteres.py#L21) | Guarda `ord(texto[i])` en `caracter`. |
| [22](10_clasificar_caracteres.py#L22) | Toma esta rama si `chr(caracter).isupper()` se cumple. |
| [23](10_clasificar_caracteres.py#L23) | Añade al valor anterior de `mayusculas` la expresión `1`. |
| [25](10_clasificar_caracteres.py#L25) | Toma esta rama si `chr(caracter).islower()` se cumple. |
| [26](10_clasificar_caracteres.py#L26) | Añade al valor anterior de `minusculas` la expresión `1`. |
| [28](10_clasificar_caracteres.py#L28) | Toma esta rama si `chr(caracter).isdigit()` se cumple. |
| [29](10_clasificar_caracteres.py#L29) | Añade al valor anterior de `digitos` la expresión `1`. |
| [31](10_clasificar_caracteres.py#L31) | Toma esta rama si `chr(caracter) in string.punctuation` se cumple. |
| [32](10_clasificar_caracteres.py#L32) | Añade al valor anterior de `puntuacion` la expresión `1`. |
| [34](10_clasificar_caracteres.py#L34) | Toma esta rama si `chr(caracter).isalnum()` se cumple. |
| [35](10_clasificar_caracteres.py#L35) | Añade al valor anterior de `alfanumericos` la expresión `1`. |
| [39](10_clasificar_caracteres.py#L39) | Imprime `f"Mayusculas: {mayusculas}"`. |
| [40](10_clasificar_caracteres.py#L40) | Imprime `f"Minusculas: {minusculas}"`. |
| [41](10_clasificar_caracteres.py#L41) | Imprime `f"Digitos: {digitos}"`. |
| [42](10_clasificar_caracteres.py#L42) | Imprime `f"Puntuacion: {puntuacion}"`. |
| [43](10_clasificar_caracteres.py#L43) | Imprime `f"Alfanumericos: {alfanumericos}"`. |
| [44](10_clasificar_caracteres.py#L44) | Termina aquí la función y devuelve `0`. |

<a id="10-clasificar-caracteres-l46"></a>

| Línea | Qué hace |
|---:|---|
| [46](10_clasificar_caracteres.py#L46) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [47](10_clasificar_caracteres.py#L47) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [11_contar_vocales.py](11_contar_vocales.py)

Enunciado: Contar por separado a, e, i, o, u sin distinguir mayúsculas. Conceptos: string, recorrido por posición, contadores, tolower de <cctype>. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/11_contar_vocales.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz`.

<a id="11-contar-vocales-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](11_contar_vocales.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](11_contar_vocales.py#L3) | Guarda `""` en `texto`. |
| [5](11_contar_vocales.py#L5) | Guarda `0` en `aes`. |
| [6](11_contar_vocales.py#L6) | Guarda `0` en `ees`. |
| [7](11_contar_vocales.py#L7) | Guarda `0` en `ies`. |
| [8](11_contar_vocales.py#L8) | Guarda `0` en `oes`. |
| [9](11_contar_vocales.py#L9) | Guarda `0` en `ues`. |
| [11](11_contar_vocales.py#L11) | Muestra sin cambiar de línea `"Texto: "`. |
| [12](11_contar_vocales.py#L12) | Lee una línea completa para `texto`. |
| [13](11_contar_vocales.py#L13) | Guarda `int(len(texto))` en `longitud`. |
| [15](11_contar_vocales.py#L15) | Recorre `i in range(0, longitud)`; el límite final de `range` queda fuera del recorrido. |
| [18](11_contar_vocales.py#L18) | Guarda `ord(texto[i].lower())` en `letra`. |
| [19](11_contar_vocales.py#L19) | Toma esta rama si `letra == ord('a')` se cumple. |
| [20](11_contar_vocales.py#L20) | Añade al valor anterior de `aes` la expresión `1`. |
| [21](11_contar_vocales.py#L21) | Toma esta rama si `letra == ord('e')` se cumple. |
| [22](11_contar_vocales.py#L22) | Añade al valor anterior de `ees` la expresión `1`. |
| [23](11_contar_vocales.py#L23) | Toma esta rama si `letra == ord('i')` se cumple. |
| [24](11_contar_vocales.py#L24) | Añade al valor anterior de `ies` la expresión `1`. |
| [25](11_contar_vocales.py#L25) | Toma esta rama si `letra == ord('o')` se cumple. |
| [26](11_contar_vocales.py#L26) | Añade al valor anterior de `oes` la expresión `1`. |
| [27](11_contar_vocales.py#L27) | Toma esta rama si `letra == ord('u')` se cumple. |
| [28](11_contar_vocales.py#L28) | Añade al valor anterior de `ues` la expresión `1`. |
| [30](11_contar_vocales.py#L30) | Imprime `f"a: {aes}, e: {ees}, i: {ies}, o: {oes}, u: {ues}"`. |
| [31](11_contar_vocales.py#L31) | Termina aquí la función y devuelve `0`. |

<a id="11-contar-vocales-l33"></a>

| Línea | Qué hace |
|---:|---|
| [33](11_contar_vocales.py#L33) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [34](11_contar_vocales.py#L34) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [12_buscar_caracter.py](12_buscar_caracter.py)

Enunciado: Leer un texto y un carácter; contar cuántas veces aparece. Conceptos: char frente a string, getline, for, at, comparación ==. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/12_buscar_caracter.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Maria ↵ a`.

<a id="12-buscar-caracter-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](12_buscar_caracter.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="12-buscar-caracter-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](12_buscar_caracter.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](12_buscar_caracter.py#L5) | Guarda `""` en `texto`. |
| [7](12_buscar_caracter.py#L7) | Guarda `""` en `buscado`. |
| [9](12_buscar_caracter.py#L9) | Guarda `0` en `apariciones`. |
| [11](12_buscar_caracter.py#L11) | Muestra sin cambiar de línea `"Texto: "`. |
| [12](12_buscar_caracter.py#L12) | Lee una línea completa para `texto`. |
| [13](12_buscar_caracter.py#L13) | Muestra sin cambiar de línea `"Caracter a buscar (sin espacios): "`. |
| [14](12_buscar_caracter.py#L14) | Lee el siguiente dato para `buscado`. |
| [15](12_buscar_caracter.py#L15) | Guarda `int(len(texto))` en `longitud`. |
| [17](12_buscar_caracter.py#L17) | Recorre `i in range(0, longitud)`; el límite final de `range` queda fuera del recorrido. |
| [19](12_buscar_caracter.py#L19) | Toma esta rama si `texto[i] == buscado` se cumple. |
| [21](12_buscar_caracter.py#L21) | Añade al valor anterior de `apariciones` la expresión `1`. |
| [23](12_buscar_caracter.py#L23) | Imprime `f"Apariciones de '{buscado}': {apariciones}"`. |
| [24](12_buscar_caracter.py#L24) | Termina aquí la función y devuelve `0`. |
| [27](12_buscar_caracter.py#L27) | Guarda `""` en `pendiente`. |

Líneas [29–35](12_buscar_caracter.py#L29): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [36–44](12_buscar_caracter.py#L36): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [45–51](12_buscar_caracter.py#L45): `def leer_linea_consola():`. Las instrucciones se repiten en [ej0.py, desde la línea 236](../../ExamenFinal/ej0.py#L236); [leer la explicación línea por línea](../../ExamenFinal/EXPLICACIONES.md#ej0-l236).

<a id="12-buscar-caracter-l52"></a>

| Línea | Qué hace |
|---:|---|
| [52](12_buscar_caracter.py#L52) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [53](12_buscar_caracter.py#L53) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [13_modificar_cadena.py](13_modificar_cadena.py)

Enunciado: Demostrar insert, erase y push_back en una misma cadena. Conceptos: string, índices desde cero, modificación acumulativa. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/13_modificar_cadena.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="13-modificar-cadena-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](13_modificar_cadena.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](13_modificar_cadena.py#L3) | Guarda `"Sol"` en `texto`. |
| [5](13_modificar_cadena.py#L5) | Imprime `f"Inicial: {texto}"`. |
| [7](13_modificar_cadena.py#L7) | Guarda `texto[:3] + " de" + texto[3:]` en `texto`. |
| [8](13_modificar_cadena.py#L8) | Imprime `f"Tras insert(3, \" de\"): {texto}"`. |
| [11](13_modificar_cadena.py#L11) | Guarda `texto[:3] + texto[3 + 3:]` en `texto`. |
| [12](13_modificar_cadena.py#L12) | Imprime `f"Tras erase(3, 3): {texto}"`. |
| [13](13_modificar_cadena.py#L13) | Añade al valor anterior de `texto` la expresión `'!'`. |
| [15](13_modificar_cadena.py#L15) | Imprime `f"Tras push_back('!'): {texto}"`. |
| [16](13_modificar_cadena.py#L16) | Termina aquí la función y devuelve `0`. |

<a id="13-modificar-cadena-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](13_modificar_cadena.py#L18) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [19](13_modificar_cadena.py#L19) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [14_subcadenas_comparaciones.py](14_subcadenas_comparaciones.py)

Enunciado: Mostrar substr, empty y comparaciones lexicográficas de string. Conceptos: índices desde cero, subcadena (inicio, cantidad), < y ==. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/14_subcadenas_comparaciones.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="14-subcadenas-comparaciones-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](14_subcadenas_comparaciones.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](14_subcadenas_comparaciones.py#L3) | Guarda `"casa"` en `palabra`. |
| [5](14_subcadenas_comparaciones.py#L5) | Guarda `"caso"` en `otra`. |
| [7](14_subcadenas_comparaciones.py#L7) | Guarda `""` en `vacia`. |
| [9](14_subcadenas_comparaciones.py#L9) | Imprime `f"Subcadena: {palabra[1:1 + 2]}"`. |
| [11](14_subcadenas_comparaciones.py#L11) | Toma esta rama si `len(vacia) == 0` se cumple. |
| [12](14_subcadenas_comparaciones.py#L12) | Imprime `"La tercera cadena esta vacia."`. |
| [13](14_subcadenas_comparaciones.py#L13) | Toma esta rama si `palabra < otra` se cumple. |
| [15](14_subcadenas_comparaciones.py#L15) | Imprime `"casa va antes que caso."`. |
| [16](14_subcadenas_comparaciones.py#L16) | Toma esta rama si `palabra == otra` se cumple. |
| [17](14_subcadenas_comparaciones.py#L17) | Imprime `"Las palabras son iguales."`. |
| [18](14_subcadenas_comparaciones.py#L18) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [19](14_subcadenas_comparaciones.py#L19) | Imprime `"Las palabras son distintas."`. |
| [21](14_subcadenas_comparaciones.py#L21) | Termina aquí la función y devuelve `0`. |

<a id="14-subcadenas-comparaciones-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](14_subcadenas_comparaciones.py#L23) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [24](14_subcadenas_comparaciones.py#L24) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [15_ejercicio_integrador.py](15_ejercicio_integrador.py)

Enunciado: Leer edad, nombre completo y sexo F/M; elegir y contar vocal. Mujer adulta: i; mujer menor: a; hombre adulto: e; hombre menor: o. Conceptos: cin.ignore, getline, if anidados, for, tolower y contador. 
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/apoyo_examen/15_ejercicio_integrador.cpp).

**Prueba:** comparación con C++. Entrada: `21 ↵ Ana ↵ F`.

<a id="15-ejercicio-integrador-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](15_ejercicio_integrador.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="15-ejercicio-integrador-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](15_ejercicio_integrador.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](15_ejercicio_integrador.py#L5) | Guarda `0` en `edad`. |
| [7](15_ejercicio_integrador.py#L7) | Guarda `""` en `nombre`. |
| [9](15_ejercicio_integrador.py#L9) | Guarda `""` en `sexo`. |
| [11](15_ejercicio_integrador.py#L11) | Guarda `' '` en `vocal`. |
| [13](15_ejercicio_integrador.py#L13) | Guarda `0` en `cantidad`. |
| [15](15_ejercicio_integrador.py#L15) | Muestra sin cambiar de línea `"Edad: "`. |
| [16](15_ejercicio_integrador.py#L16) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [17](15_ejercicio_integrador.py#L17) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [19](15_ejercicio_integrador.py#L19) | Muestra sin cambiar de línea `"Nombre completo: "`. |
| [20](15_ejercicio_integrador.py#L20) | Lee una línea completa para `nombre`. |
| [21](15_ejercicio_integrador.py#L21) | Muestra sin cambiar de línea `"Sexo (F/M): "`. |
| [22](15_ejercicio_integrador.py#L22) | Lee el siguiente dato para `sexo`. |
| [24](15_ejercicio_integrador.py#L24) | Toma esta rama si `sexo == 'F') or (sexo == 'f'` se cumple. |
| [25](15_ejercicio_integrador.py#L25) | Toma esta rama si `edad >= 18` se cumple. |
| [26](15_ejercicio_integrador.py#L26) | Guarda `'i'` en `vocal`. |
| [27](15_ejercicio_integrador.py#L27) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [28](15_ejercicio_integrador.py#L28) | Guarda `'a'` en `vocal`. |
| [29](15_ejercicio_integrador.py#L29) | Toma esta rama si `sexo == 'M') or (sexo == 'm'` se cumple. |
| [30](15_ejercicio_integrador.py#L30) | Toma esta rama si `edad >= 18` se cumple. |
| [31](15_ejercicio_integrador.py#L31) | Guarda `'e'` en `vocal`. |
| [32](15_ejercicio_integrador.py#L32) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [33](15_ejercicio_integrador.py#L33) | Guarda `'o'` en `vocal`. |
| [34](15_ejercicio_integrador.py#L34) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [35](15_ejercicio_integrador.py#L35) | Imprime `"Sexo invalido: escriba F o M."`. |
| [36](15_ejercicio_integrador.py#L36) | Termina aquí la función y devuelve `0`. |
| [38](15_ejercicio_integrador.py#L38) | Guarda `int(len(nombre))` en `longitud`. |
| [40](15_ejercicio_integrador.py#L40) | Recorre `i in range(0, longitud)`; el límite final de `range` queda fuera del recorrido. |
| [43](15_ejercicio_integrador.py#L43) | Guarda `ord(nombre[i].lower())` en `letra`. |
| [44](15_ejercicio_integrador.py#L44) | Toma esta rama si `letra == ord(vocal)` se cumple. |
| [46](15_ejercicio_integrador.py#L46) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [48](15_ejercicio_integrador.py#L48) | Imprime `f"La vocal '{vocal}' aparece {cantidad} veces en el nombre."`. |
| [49](15_ejercicio_integrador.py#L49) | Termina aquí la función y devuelve `0`. |
| [52](15_ejercicio_integrador.py#L52) | Guarda `""` en `pendiente`. |

Líneas [54–60](15_ejercicio_integrador.py#L54): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [61–68](15_ejercicio_integrador.py#L61): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [69–78](15_ejercicio_integrador.py#L69): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [79–85](15_ejercicio_integrador.py#L79): `def leer_linea_consola():`. Las instrucciones se repiten en [ej0.py, desde la línea 236](../../ExamenFinal/ej0.py#L236); [leer la explicación línea por línea](../../ExamenFinal/EXPLICACIONES.md#ej0-l236).

<a id="15-ejercicio-integrador-l86"></a>

| Línea | Qué hace |
|---:|---|
| [86](15_ejercicio_integrador.py#L86) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [87](15_ejercicio_integrador.py#L87) | Ejecuta el programa principal y entrega su código de salida al sistema. |
