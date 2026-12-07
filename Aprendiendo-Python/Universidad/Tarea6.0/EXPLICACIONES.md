# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Tarea1.py](Tarea1.py)

Sigue leePuntuaciones, ordena, calculaPromedio en el programa y observa la salida «Cuantas puntuaciones desea introducir?».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Tarea1.cpp).

**Prueba:** comparación con C++. Entrada: `0 5 5 4 3 2 1`.

<a id="tarea1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea1.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="tarea1-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Tarea1.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](Tarea1.py#L5) | Guarda `0` en `cantidad`. |
| [6](Tarea1.py#L6) | Guarda `[]` en `puntuaciones`. |
| [7](Tarea1.py#L7) | Guarda `0.0` en `promedio`. |
| [9](Tarea1.py#L9) | Muestra sin cambiar de línea `"Cuantas puntuaciones desea introducir? "`. |
| [10](Tarea1.py#L10) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [12](Tarea1.py#L12) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [13](Tarea1.py#L13) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca otra: "`. |
| [14](Tarea1.py#L14) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [16](Tarea1.py#L16) | Guarda `creaArreglo(cantidad)` en `puntuaciones`. |
| [18](Tarea1.py#L18) | Ejecuta `leePuntuaciones(puntuaciones, cantidad)` con los valores disponibles en este punto. |
| [20](Tarea1.py#L20) | Ejecuta `ordena(puntuaciones, cantidad)` con los valores disponibles en este punto. |
| [22](Tarea1.py#L22) | Guarda `calculaPromedio(puntuaciones, cantidad)` en `promedio`. |
| [24](Tarea1.py#L24) | Imprime `"\nPUNTUACIONES ORDENADAS"`. |
| [25](Tarea1.py#L25) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [26](Tarea1.py#L26) | Imprime `f"{puntuaciones[i]:.6g}"`. |
| [28](Tarea1.py#L28) | Imprime `f"\nPromedio de las puntuaciones: {promedio:.2f}"`. |
| [31](Tarea1.py#L31) | Guarda `[]` en `puntuaciones`. |
| [32](Tarea1.py#L32) | Termina aquí la función y devuelve `0`. |

<a id="tarea1-l34"></a>

| Línea | Qué hace |
|---:|---|
| [34](Tarea1.py#L34) | Define `creaArreglo` con los parámetros `cantidad`. El cuerpo se ejecuta al invocarla. |
| [35](Tarea1.py#L35) | Guarda `[]` en `arreglo`. |
| [36](Tarea1.py#L36) | Guarda `[0.0] * (cantidad)` en `arreglo`. |
| [37](Tarea1.py#L37) | Termina aquí la función y devuelve `arreglo`. |

<a id="tarea1-l39"></a>

| Línea | Qué hace |
|---:|---|
| [39](Tarea1.py#L39) | Define `leePuntuaciones` con los parámetros `arreglo, cantidad`. El cuerpo se ejecuta al invocarla. |
| [40](Tarea1.py#L40) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [41](Tarea1.py#L41) | Muestra sin cambiar de línea `f"Introduzca la puntuacion {i + 1}: "`. |
| [42](Tarea1.py#L42) | Lee el siguiente dato y lo convierte a número para `arreglo[i]`. |

<a id="tarea1-l44"></a>

| Línea | Qué hace |
|---:|---|
| [44](Tarea1.py#L44) | Define `ordena` con los parámetros `arreglo, cantidad`. El cuerpo se ejecuta al invocarla. |
| [45](Tarea1.py#L45) | Guarda `False` en `swap`. |
| [46](Tarea1.py#L46) | Guarda `0.0` en `temp`. |
| [47](Tarea1.py#L47) | Repite el bloque mientras `True` se cumple. |
| [48](Tarea1.py#L48) | Guarda `False` en `swap`. |
| [49](Tarea1.py#L49) | Recorre `i in range(0, cantidad - 1)`; el límite final de `range` queda fuera del recorrido. |
| [50](Tarea1.py#L50) | Toma esta rama si `arreglo[i] > arreglo[i + 1]` se cumple. |
| [51](Tarea1.py#L51) | Guarda `arreglo[i]` en `temp`. |
| [52](Tarea1.py#L52) | Guarda `arreglo[i + 1]` en `arreglo[i]`. |
| [53](Tarea1.py#L53) | Guarda `temp` en `1]`. |
| [54](Tarea1.py#L54) | Guarda `True` en `swap`. |
| [55](Tarea1.py#L55) | Toma esta rama si `not swap` se cumple. |
| [56](Tarea1.py#L56) | Sale del ciclo o de la alternativa actual. |

<a id="tarea1-l58"></a>

| Línea | Qué hace |
|---:|---|
| [58](Tarea1.py#L58) | Define `calculaPromedio` con los parámetros `arreglo, cantidad`. El cuerpo se ejecuta al invocarla. |
| [59](Tarea1.py#L59) | Guarda `0` en `suma`. |
| [60](Tarea1.py#L60) | Guarda `0.0` en `promedio`. |
| [61](Tarea1.py#L61) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [62](Tarea1.py#L62) | Añade al valor anterior de `suma` la expresión `arreglo[i]`. |
| [63](Tarea1.py#L63) | Guarda `suma / cantidad` en `promedio`. |
| [64](Tarea1.py#L64) | Termina aquí la función y devuelve `promedio`. |

<a id="tarea1-l66"></a>

| Línea | Qué hace |
|---:|---|
| [66](Tarea1.py#L66) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [67](Tarea1.py#L67) | Termina aquí la función y devuelve `next(palabras)`. |
| [69](Tarea1.py#L69) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="tarea1-l71"></a>

| Línea | Qué hace |
|---:|---|
| [71](Tarea1.py#L71) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [72](Tarea1.py#L72) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Tarea2.py](Tarea2.py)

Sigue mostrarArreglo en el programa y observa la salida «Introduzca el tamano del arreglo».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Tarea2.cpp).

**Prueba:** comparación con C++. Entrada: `3 2 5 1 5`.

<a id="tarea2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea2.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="tarea2-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Tarea2.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](Tarea2.py#L5) | Guarda `0` en `tamanoActual`. |
| [6](Tarea2.py#L6) | Guarda `0` en `nuevoTamano`. |
| [7](Tarea2.py#L7) | Guarda `[]` en `numeros`. |
| [8](Tarea2.py#L8) | Guarda `[]` en `nuevoArreglo`. |
| [10](Tarea2.py#L10) | Muestra sin cambiar de línea `"Introduzca el tamano del arreglo: "`. |
| [11](Tarea2.py#L11) | Lee el siguiente dato y lo convierte a número para `tamanoActual`. |
| [13](Tarea2.py#L13) | Repite el bloque mientras `tamanoActual <= 0` se cumple. |
| [14](Tarea2.py#L14) | Muestra sin cambiar de línea `"Tamano invalido. Introduzca otro: "`. |
| [15](Tarea2.py#L15) | Lee el siguiente dato y lo convierte a número para `tamanoActual`. |
| [17](Tarea2.py#L17) | Guarda `[0] * (tamanoActual)` en `numeros`. |
| [19](Tarea2.py#L19) | Recorre `i in range(0, tamanoActual)`; el límite final de `range` queda fuera del recorrido. |
| [20](Tarea2.py#L20) | Muestra sin cambiar de línea `f"Introduzca el numero {i + 1}: "`. |
| [21](Tarea2.py#L21) | Lee el siguiente dato y lo convierte a número para `numeros[i]`. |
| [23](Tarea2.py#L23) | Imprime `"\nARREGLO ORIGINAL"`. |
| [24](Tarea2.py#L24) | Ejecuta `mostrarArreglo(numeros, tamanoActual)` con los valores disponibles en este punto. |
| [26](Tarea2.py#L26) | Muestra sin cambiar de línea `"\nIntroduzca el nuevo tamano del arreglo: "`. |
| [27](Tarea2.py#L27) | Lee el siguiente dato y lo convierte a número para `nuevoTamano`. |
| [29](Tarea2.py#L29) | Repite el bloque mientras `nuevoTamano <= 0` se cumple. |
| [30](Tarea2.py#L30) | Muestra sin cambiar de línea `"Tamano invalido. Introduzca otro: "`. |
| [31](Tarea2.py#L31) | Lee el siguiente dato y lo convierte a número para `nuevoTamano`. |
| [33](Tarea2.py#L33) | Guarda `redimensionarArreglo(numeros, tamanoActual, nuevoTamano)` en `nuevoArreglo`. |
| [35](Tarea2.py#L35) | Imprime `"\nARREGLO REDIMENSIONADO"`. |
| [36](Tarea2.py#L36) | Ejecuta `mostrarArreglo(nuevoArreglo, nuevoTamano)` con los valores disponibles en este punto. |
| [40](Tarea2.py#L40) | Guarda `[]` en `numeros`. |
| [41](Tarea2.py#L41) | Guarda `[]` en `nuevoArreglo`. |
| [42](Tarea2.py#L42) | Termina aquí la función y devuelve `0`. |

<a id="tarea2-l44"></a>

| Línea | Qué hace |
|---:|---|
| [44](Tarea2.py#L44) | Define `redimensionarArreglo` con los parámetros `arreglo, tamanoActual, nuevoTamano`. El cuerpo se ejecuta al invocarla. |
| [46](Tarea2.py#L46) | Guarda `[0] * (nuevoTamano)` en `nuevo`. |
| [48](Tarea2.py#L48) | Recorre `i in range(0, nuevoTamano)`; el límite final de `range` queda fuera del recorrido. |
| [49](Tarea2.py#L49) | Guarda `0` en `nuevo[i]`. |
| [51](Tarea2.py#L51) | Guarda `0` en `cantidadCopiar`. |
| [52](Tarea2.py#L52) | Toma esta rama si `nuevoTamano < tamanoActual` se cumple. |
| [53](Tarea2.py#L53) | Guarda `nuevoTamano` en `cantidadCopiar`. |
| [54](Tarea2.py#L54) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [55](Tarea2.py#L55) | Guarda `tamanoActual` en `cantidadCopiar`. |
| [57](Tarea2.py#L57) | Recorre `i in range(0, cantidadCopiar)`; el límite final de `range` queda fuera del recorrido. |
| [58](Tarea2.py#L58) | Guarda `arreglo[i]` en `nuevo[i]`. |
| [60](Tarea2.py#L60) | Termina aquí la función y devuelve `nuevo`. |

<a id="tarea2-l62"></a>

| Línea | Qué hace |
|---:|---|
| [62](Tarea2.py#L62) | Define `mostrarArreglo` con los parámetros `arreglo, tamano`. El cuerpo se ejecuta al invocarla. |
| [63](Tarea2.py#L63) | Recorre `i in range(0, tamano)`; el límite final de `range` queda fuera del recorrido. |
| [64](Tarea2.py#L64) | Muestra sin cambiar de línea `f"{arreglo[i]} "`. |
| [65](Tarea2.py#L65) | Termina la línea de salida. |

<a id="tarea2-l67"></a>

| Línea | Qué hace |
|---:|---|
| [67](Tarea2.py#L67) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [68](Tarea2.py#L68) | Termina aquí la función y devuelve `next(palabras)`. |
| [70](Tarea2.py#L70) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="tarea2-l72"></a>

| Línea | Qué hace |
|---:|---|
| [72](Tarea2.py#L72) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [73](Tarea2.py#L73) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Tarea3.py](Tarea3.py)

Sigue leerNumeros, calcularModa en el programa y observa la salida «Cuantos numeros desea introducir?».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Tarea3.cpp).

**Prueba:** comparación con C++. Entrada: `5 1 2 2 3 4`.

<a id="tarea3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea3.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="tarea3-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Tarea3.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](Tarea3.py#L5) | Guarda `0` en `cantidad`. |
| [6](Tarea3.py#L6) | Guarda `0` en `moda`. |
| [7](Tarea3.py#L7) | Guarda `[]` en `numeros`. |
| [9](Tarea3.py#L9) | Muestra sin cambiar de línea `"Cuantos numeros desea introducir? "`. |
| [10](Tarea3.py#L10) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [12](Tarea3.py#L12) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [13](Tarea3.py#L13) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca otra: "`. |
| [14](Tarea3.py#L14) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [16](Tarea3.py#L16) | Guarda `[0] * (cantidad)` en `numeros`. |
| [18](Tarea3.py#L18) | Ejecuta `leerNumeros(numeros, cantidad)` con los valores disponibles en este punto. |
| [20](Tarea3.py#L20) | Guarda `calcularModa(numeros, cantidad)` en `moda`. |
| [22](Tarea3.py#L22) | Imprime `"\nNUMEROS INTRODUCIDOS"`. |
| [23](Tarea3.py#L23) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [24](Tarea3.py#L24) | Muestra sin cambiar de línea `f"{numeros[i]} "`. |
| [25](Tarea3.py#L25) | Termina la línea de salida. |
| [27](Tarea3.py#L27) | Toma esta rama si `moda == -1` se cumple. |
| [28](Tarea3.py#L28) | Imprime `"\nEl arreglo no tiene moda."`. |
| [29](Tarea3.py#L29) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [30](Tarea3.py#L30) | Imprime `f"\nLa moda del arreglo es: {moda}"`. |
| [33](Tarea3.py#L33) | Guarda `[]` en `numeros`. |
| [34](Tarea3.py#L34) | Termina aquí la función y devuelve `0`. |

<a id="tarea3-l36"></a>

| Línea | Qué hace |
|---:|---|
| [36](Tarea3.py#L36) | Define `leerNumeros` con los parámetros `arreglo, cantidad`. El cuerpo se ejecuta al invocarla. |
| [37](Tarea3.py#L37) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [38](Tarea3.py#L38) | Muestra sin cambiar de línea `f"Introduzca el numero {i + 1}: "`. |
| [39](Tarea3.py#L39) | Lee el siguiente dato y lo convierte a número para `arreglo[i]`. |
| [41](Tarea3.py#L41) | Repite el bloque mientras `arreglo[i] <= 0` se cumple. |
| [42](Tarea3.py#L42) | Muestra sin cambiar de línea `"Numero invalido. Introduzca uno positivo: "`. |
| [43](Tarea3.py#L43) | Lee el siguiente dato y lo convierte a número para `arreglo[i]`. |

<a id="tarea3-l45"></a>

| Línea | Qué hace |
|---:|---|
| [45](Tarea3.py#L45) | Define `calcularModa` con los parámetros `arreglo, cantidad`. El cuerpo se ejecuta al invocarla. |
| [46](Tarea3.py#L46) | Guarda `-1` en `moda`. |
| [47](Tarea3.py#L47) | Guarda `1` en `mayorFrecuencia`. |
| [48](Tarea3.py#L48) | Guarda `0` en `frecuencia`. |
| [50](Tarea3.py#L50) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [51](Tarea3.py#L51) | Guarda `0` en `frecuencia`. |
| [53](Tarea3.py#L53) | Recorre `j in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [54](Tarea3.py#L54) | Toma esta rama si `arreglo[i] == arreglo[j]` se cumple. |
| [55](Tarea3.py#L55) | Añade al valor anterior de `frecuencia` la expresión `1`. |
| [58](Tarea3.py#L58) | Toma esta rama si `frecuencia > mayorFrecuencia` se cumple. |
| [59](Tarea3.py#L59) | Guarda `frecuencia` en `mayorFrecuencia`. |
| [60](Tarea3.py#L60) | Guarda `arreglo[i]` en `moda`. |
| [61](Tarea3.py#L61) | Termina aquí la función y devuelve `moda`. |

<a id="tarea3-l63"></a>

| Línea | Qué hace |
|---:|---|
| [63](Tarea3.py#L63) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [64](Tarea3.py#L64) | Termina aquí la función y devuelve `next(palabras)`. |
| [66](Tarea3.py#L66) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="tarea3-l68"></a>

| Línea | Qué hace |
|---:|---|
| [68](Tarea3.py#L68) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [69](Tarea3.py#L69) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [Tarea4.py](Tarea4.py)

Sigue leerNumeros, mostrarArreglo en el programa y observa la salida «Cuantos numeros desea introducir?».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Tarea4.cpp).

**Prueba:** comparación con C++. Entrada: `4 1 2 3 4`.

<a id="tarea4-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea4.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="tarea4-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Tarea4.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](Tarea4.py#L5) | Guarda `0` en `cantidad`. |
| [6](Tarea4.py#L6) | Guarda `[]` en `numeros`. |
| [7](Tarea4.py#L7) | Guarda `[]` en `invertido`. |
| [9](Tarea4.py#L9) | Muestra sin cambiar de línea `"Cuantos numeros desea introducir? "`. |
| [10](Tarea4.py#L10) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [12](Tarea4.py#L12) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [13](Tarea4.py#L13) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca otra: "`. |
| [14](Tarea4.py#L14) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [16](Tarea4.py#L16) | Guarda `[0] * (cantidad)` en `numeros`. |
| [18](Tarea4.py#L18) | Ejecuta `leerNumeros(numeros, cantidad)` con los valores disponibles en este punto. |
| [20](Tarea4.py#L20) | Guarda `invertirArreglo(numeros, cantidad)` en `invertido`. |
| [22](Tarea4.py#L22) | Imprime `"\nARREGLO ORIGINAL"`. |
| [23](Tarea4.py#L23) | Ejecuta `mostrarArreglo(numeros, cantidad)` con los valores disponibles en este punto. |
| [25](Tarea4.py#L25) | Imprime `"\nARREGLO INVERTIDO"`. |
| [26](Tarea4.py#L26) | Ejecuta `mostrarArreglo(invertido, cantidad)` con los valores disponibles en este punto. |
| [30](Tarea4.py#L30) | Guarda `[]` en `numeros`. |
| [31](Tarea4.py#L31) | Guarda `[]` en `invertido`. |
| [32](Tarea4.py#L32) | Termina aquí la función y devuelve `0`. |

<a id="tarea4-l34"></a>

| Línea | Qué hace |
|---:|---|
| [34](Tarea4.py#L34) | Define `leerNumeros` con los parámetros `arreglo, cantidad`. El cuerpo se ejecuta al invocarla. |
| [35](Tarea4.py#L35) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [36](Tarea4.py#L36) | Muestra sin cambiar de línea `f"Introduzca el numero {i + 1}: "`. |
| [37](Tarea4.py#L37) | Lee el siguiente dato y lo convierte a número para `arreglo[i]`. |

<a id="tarea4-l39"></a>

| Línea | Qué hace |
|---:|---|
| [39](Tarea4.py#L39) | Define `invertirArreglo` con los parámetros `arreglo, cantidad`. El cuerpo se ejecuta al invocarla. |
| [41](Tarea4.py#L41) | Guarda `[0] * (cantidad)` en `nuevo`. |
| [43](Tarea4.py#L43) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [44](Tarea4.py#L44) | Guarda `arreglo[cantidad - 1 - i]` en `nuevo[i]`. |
| [46](Tarea4.py#L46) | Termina aquí la función y devuelve `nuevo`. |

<a id="tarea4-l48"></a>

| Línea | Qué hace |
|---:|---|
| [48](Tarea4.py#L48) | Define `mostrarArreglo` con los parámetros `arreglo, cantidad`. El cuerpo se ejecuta al invocarla. |
| [49](Tarea4.py#L49) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [50](Tarea4.py#L50) | Muestra sin cambiar de línea `f"{arreglo[i]} "`. |
| [51](Tarea4.py#L51) | Termina la línea de salida. |

<a id="tarea4-l53"></a>

| Línea | Qué hace |
|---:|---|
| [53](Tarea4.py#L53) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [54](Tarea4.py#L54) | Termina aquí la función y devuelve `next(palabras)`. |
| [56](Tarea4.py#L56) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="tarea4-l58"></a>

| Línea | Qué hace |
|---:|---|
| [58](Tarea4.py#L58) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [59](Tarea4.py#L59) | Ejecuta el programa principal y entrega su código de salida al sistema. |
