# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [tarea1.py](tarea1.py)

Sigue los datos desde el mensaje «Ingrese el numero desde» hasta «No hay multiplos de 7 en ese intervalo».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/tarea1.cpp).

**Prueba:** comparación con C++. Entrada: `9 2 1 18`.

<a id="tarea1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](tarea1.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="tarea1-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](tarea1.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](tarea1.py#L5) | Guarda `0` en `numDesde`. |
| [6](tarea1.py#L6) | Guarda `0` en `numHasta`. |
| [7](tarea1.py#L7) | Muestra sin cambiar de línea `"Ingrese el numero desde: "`. |
| [8](tarea1.py#L8) | Lee el siguiente dato y lo convierte a número para `numDesde`. |
| [9](tarea1.py#L9) | Muestra sin cambiar de línea `"Ingrese el numero hasta: "`. |
| [10](tarea1.py#L10) | Lee el siguiente dato y lo convierte a número para `numHasta`. |
| [11](tarea1.py#L11) | Repite el bloque mientras `numDesde >= numHasta` se cumple. |
| [12](tarea1.py#L12) | Imprime `"El primer numero debe ser menor que el segundo."`. |
| [13](tarea1.py#L13) | Muestra sin cambiar de línea `"Ingrese el numero desde: "`. |
| [14](tarea1.py#L14) | Lee el siguiente dato y lo convierte a número para `numDesde`. |
| [15](tarea1.py#L15) | Muestra sin cambiar de línea `"Ingrese el numero hasta: "`. |
| [16](tarea1.py#L16) | Lee el siguiente dato y lo convierte a número para `numHasta`. |
| [17](tarea1.py#L17) | Guarda `0` en `suma`. |
| [18](tarea1.py#L18) | Guarda `0` en `cantidad`. |
| [19](tarea1.py#L19) | Guarda `numDesde` en `numero`. |
| [20](tarea1.py#L20) | Repite el bloque mientras `numero <= numHasta` se cumple. |
| [21](tarea1.py#L21) | Toma esta rama si `numero % 7 == 0` se cumple. |
| [22](tarea1.py#L22) | Añade al valor anterior de `suma` la expresión `numero`. |
| [23](tarea1.py#L23) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [24](tarea1.py#L24) | Añade al valor anterior de `numero` la expresión `1`. |
| [25](tarea1.py#L25) | Toma esta rama si `cantidad > 0` se cumple. |
| [26](tarea1.py#L26) | Imprime `f"Promedio: {suma / cantidad:.6g}"`. |
| [27](tarea1.py#L27) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [28](tarea1.py#L28) | Imprime `"No hay multiplos de 7 en ese intervalo."`. |
| [29](tarea1.py#L29) | Termina aquí la función y devuelve `0`. |

<a id="tarea1-l31"></a>

| Línea | Qué hace |
|---:|---|
| [31](tarea1.py#L31) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [32](tarea1.py#L32) | Termina aquí la función y devuelve `next(palabras)`. |
| [34](tarea1.py#L34) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="tarea1-l36"></a>

| Línea | Qué hace |
|---:|---|
| [36](tarea1.py#L36) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [37](tarea1.py#L37) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [tarea2.py](tarea2.py)

Práctica tarea2: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/tarea2.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="tarea2-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](tarea2.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](tarea2.py#L3) | Recorre `numero in range(30, 300 + 1)`; el límite final de `range` queda fuera del recorrido. |
| [4](tarea2.py#L4) | Guarda `True` en `esPrimo`. |
| [5](tarea2.py#L5) | Guarda `2` en `divisor`. |
| [6](tarea2.py#L6) | Repite el bloque mientras `divisor <= int(numero / divisor)` se cumple. |
| [7](tarea2.py#L7) | Toma esta rama si `residuo(numero, divisor) == 0` se cumple. |
| [8](tarea2.py#L8) | Guarda `False` en `esPrimo`. |
| [9](tarea2.py#L9) | Sale del ciclo o de la alternativa actual. |
| [10](tarea2.py#L10) | Añade al valor anterior de `divisor` la expresión `1`. |
| [11](tarea2.py#L11) | Toma esta rama si `esPrimo` se cumple. |
| [12](tarea2.py#L12) | Muestra sin cambiar de línea `f"{numero} "`. |
| [13](tarea2.py#L13) | Termina la línea de salida. |
| [14](tarea2.py#L14) | Termina aquí la función y devuelve `0`. |

<a id="tarea2-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](tarea2.py#L16) | Define `residuo` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [18](tarea2.py#L18) | Guarda `abs(a) % abs(b)` en `resto`. |
| [19](tarea2.py#L19) | Termina aquí la función y devuelve `-resto if a < 0 else resto`. |

<a id="tarea2-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](tarea2.py#L21) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [22](tarea2.py#L22) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [tarea3.py](tarea3.py)

Escriba un programa que lea dos números: double base y int exponente. El programa debe calcular la potencia de base elevado a exponente, considere además que el exponente puede ser negativo. Si exponente < 0; entonces potencia = 1 / base elevado al exponente positivo. La idea es no usar la función pow de la librería <cmath>, el objetivo es escribir un algoritmo que calcule la potencia.
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/tarea3.cpp).

**Prueba:** comparación con C++. Entrada: `2 -3`.

<a id="tarea3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](tarea3.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="tarea3-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](tarea3.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](tarea3.py#L5) | Guarda `0.0` en `baseNumero`. |
| [6](tarea3.py#L6) | Guarda `0` en `exponente`. |
| [7](tarea3.py#L7) | Muestra sin cambiar de línea `"Ingrese la base: "`. |
| [8](tarea3.py#L8) | Lee el siguiente dato y lo convierte a número para `baseNumero`. |
| [9](tarea3.py#L9) | Muestra sin cambiar de línea `"Ingrese el exponente: "`. |
| [10](tarea3.py#L10) | Lee el siguiente dato y lo convierte a número para `exponente`. |
| [11](tarea3.py#L11) | Toma esta rama si `baseNumero == 0) and (exponente < 0` se cumple. |
| [12](tarea3.py#L12) | Imprime `"No se puede dividir entre cero."`. |
| [13](tarea3.py#L13) | Termina aquí la función y devuelve `0`. |
| [14](tarea3.py#L14) | Guarda `1` en `potencia`. |
| [15](tarea3.py#L15) | Guarda `exponente` en `repeticiones`. |
| [16](tarea3.py#L16) | Toma esta rama si `repeticiones < 0` se cumple. |
| [17](tarea3.py#L17) | Guarda `-repeticiones` en `repeticiones`. |
| [18](tarea3.py#L18) | Recorre `i in range(0, repeticiones)`; el límite final de `range` queda fuera del recorrido. |
| [19](tarea3.py#L19) | Multiplica el valor de `potencia` usando `baseNumero`. |
| [20](tarea3.py#L20) | Toma esta rama si `exponente < 0` se cumple. |
| [21](tarea3.py#L21) | Guarda `1 / potencia` en `potencia`. |
| [22](tarea3.py#L22) | Imprime `f"Resultado: {potencia:.6g}"`. |
| [23](tarea3.py#L23) | Termina aquí la función y devuelve `0`. |

<a id="tarea3-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](tarea3.py#L25) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [26](tarea3.py#L26) | Termina aquí la función y devuelve `next(palabras)`. |
| [28](tarea3.py#L28) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="tarea3-l30"></a>

| Línea | Qué hace |
|---:|---|
| [30](tarea3.py#L30) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [31](tarea3.py#L31) | Ejecuta el programa principal y entrega su código de salida al sistema. |
