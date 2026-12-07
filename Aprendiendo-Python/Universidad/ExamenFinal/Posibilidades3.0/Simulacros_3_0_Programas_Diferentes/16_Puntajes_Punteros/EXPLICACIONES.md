# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [16_Puntajes_Punteros.py](16_Puntajes_Punteros.py)

SIMULACRO 16 - ANALISIS DE PUNTAJES CON MEMORIA DINAMICA Pedir N notas, mostrarlas, calcular promedio, mayor, menor y ordenar. Practica: int*, new[], delete[], aritmetica de punteros, funciones, switch.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/16_Puntajes_Punteros/16_Puntajes_Punteros.cpp).

**Prueba:** comparación con C++. Entrada: `3 9 25 4 1 2 3 4 5 0`.

<a id="16-puntajes-punteros-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](16_Puntajes_Punteros.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="16-puntajes-punteros-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](16_Puntajes_Punteros.py#L4) | Define `leerPuntajes` con los parámetros `p, cantidad`. El cuerpo se ejecuta al invocarla. |
| [5](16_Puntajes_Punteros.py#L5) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [6](16_Puntajes_Punteros.py#L6) | Guarda `0` en `valor`. |
| [7](16_Puntajes_Punteros.py#L7) | Muestra sin cambiar de línea `f"Puntaje {i + 1} (0-100): "`. |
| [8](16_Puntajes_Punteros.py#L8) | Lee el siguiente dato y lo convierte a número para `valor`. |
| [9](16_Puntajes_Punteros.py#L9) | Repite el bloque mientras `valor < 0) or (valor > 100` se cumple. |
| [10](16_Puntajes_Punteros.py#L10) | Muestra sin cambiar de línea `"Introduzca un valor entre 0 y 100: "`. |
| [11](16_Puntajes_Punteros.py#L11) | Lee el siguiente dato y lo convierte a número para `valor`. |
| [12](16_Puntajes_Punteros.py#L12) | Guarda `valor` en `p[i]`. |

<a id="16-puntajes-punteros-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](16_Puntajes_Punteros.py#L15) | Define `mostrar` con los parámetros `p, cantidad`. El cuerpo se ejecuta al invocarla. |
| [16](16_Puntajes_Punteros.py#L16) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [17](16_Puntajes_Punteros.py#L17) | Muestra sin cambiar de línea `f"{p[i]} "`. |
| [18](16_Puntajes_Punteros.py#L18) | Termina la línea de salida. |

<a id="16-puntajes-punteros-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](16_Puntajes_Punteros.py#L20) | Define `promedio` con los parámetros `p, cantidad`. El cuerpo se ejecuta al invocarla. |
| [21](16_Puntajes_Punteros.py#L21) | Guarda `0` en `suma`. |
| [22](16_Puntajes_Punteros.py#L22) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [23](16_Puntajes_Punteros.py#L23) | Añade al valor anterior de `suma` la expresión `p[i]`. |
| [24](16_Puntajes_Punteros.py#L24) | Termina aquí la función y devuelve `float(suma) / cantidad`. |

<a id="16-puntajes-punteros-l26"></a>

| Línea | Qué hace |
|---:|---|
| [26](16_Puntajes_Punteros.py#L26) | Define `extremos` con los parámetros `p, cantidad`. El cuerpo se ejecuta al invocarla. |
| [27](16_Puntajes_Punteros.py#L27) | Guarda `p[0]` en `mayor`. |
| [28](16_Puntajes_Punteros.py#L28) | Guarda `p[0]` en `menor`. |
| [29](16_Puntajes_Punteros.py#L29) | Recorre `i in range(1, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [30](16_Puntajes_Punteros.py#L30) | Toma esta rama si `p[i] > mayor` se cumple. |
| [31](16_Puntajes_Punteros.py#L31) | Guarda `p[i]` en `mayor`. |
| [32](16_Puntajes_Punteros.py#L32) | Toma esta rama si `p[i] < menor` se cumple. |
| [33](16_Puntajes_Punteros.py#L33) | Guarda `p[i]` en `menor`. |
| [34](16_Puntajes_Punteros.py#L34) | Imprime `f"Mayor: {mayor} \| Menor: {menor}"`. |

<a id="16-puntajes-punteros-l36"></a>

| Línea | Qué hace |
|---:|---|
| [36](16_Puntajes_Punteros.py#L36) | Define `ordenar` con los parámetros `p, cantidad`. El cuerpo se ejecuta al invocarla. |
| [38](16_Puntajes_Punteros.py#L38) | Recorre `i in range(0, cantidad - 1)`; el límite final de `range` queda fuera del recorrido. |
| [39](16_Puntajes_Punteros.py#L39) | Recorre `j in range(0, cantidad - 1 - i)`; el límite final de `range` queda fuera del recorrido. |
| [40](16_Puntajes_Punteros.py#L40) | Toma esta rama si `p[j] > p[j + 1]` se cumple. |
| [41](16_Puntajes_Punteros.py#L41) | Guarda `p[j]` en `temporal`. |
| [42](16_Puntajes_Punteros.py#L42) | Guarda `p[j + 1]` en `p[j]`. |
| [43](16_Puntajes_Punteros.py#L43) | Guarda `temporal` en `1]`. |
| [44](16_Puntajes_Punteros.py#L44) | Muestra sin cambiar de línea `"Arreglo ordenado.\n"`. |

<a id="16-puntajes-punteros-l46"></a>

| Línea | Qué hace |
|---:|---|
| [46](16_Puntajes_Punteros.py#L46) | Define `guardar` con los parámetros `p, cantidad`. El cuerpo se ejecuta al invocarla. |
| [47](16_Puntajes_Punteros.py#L47) | Guarda `abrir_w("puntajes.txt")` en `archivo`. |
| [48](16_Puntajes_Punteros.py#L48) | Toma esta rama si `archivo is None` se cumple. |
| [49](16_Puntajes_Punteros.py#L49) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [50](16_Puntajes_Punteros.py#L50) | Termina aquí la función. |
| [51](16_Puntajes_Punteros.py#L51) | Ejecuta `archivo.write(f"Cantidad: {cantidad}\n")` con los valores disponibles en este punto. |
| [52](16_Puntajes_Punteros.py#L52) | Recorre `i in range(0, cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [53](16_Puntajes_Punteros.py#L53) | Ejecuta `archivo.write(f"{p[i]}\n")` con los valores disponibles en este punto. |
| [54](16_Puntajes_Punteros.py#L54) | Ejecuta `archivo.write(f"Promedio: {promedio(p, cantidad):.2f}\n")` con los valores disponibles en este punto. |
| [55](16_Puntajes_Punteros.py#L55) | Toma esta rama si `archivo is not None` se cumple. |
| [56](16_Puntajes_Punteros.py#L56) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [57](16_Puntajes_Punteros.py#L57) | Muestra sin cambiar de línea `"Resultados guardados.\n"`. |

<a id="16-puntajes-punteros-l59"></a>

| Línea | Qué hace |
|---:|---|
| [59](16_Puntajes_Punteros.py#L59) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [60](16_Puntajes_Punteros.py#L60) | Guarda `0` en `cantidad`. |
| [61](16_Puntajes_Punteros.py#L61) | Muestra sin cambiar de línea `"¿Cuantos puntajes (1-100)? "`. |
| [62](16_Puntajes_Punteros.py#L62) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [63](16_Puntajes_Punteros.py#L63) | Repite el bloque mientras `cantidad < 1) or (cantidad > 100` se cumple. |
| [64](16_Puntajes_Punteros.py#L64) | Muestra sin cambiar de línea `"Introduzca una cantidad entre 1 y 100: "`. |
| [65](16_Puntajes_Punteros.py#L65) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [66](16_Puntajes_Punteros.py#L66) | Guarda `[0] * (cantidad)` en `puntajes`. |
| [68](16_Puntajes_Punteros.py#L68) | Ejecuta `leerPuntajes(puntajes, cantidad)` con los valores disponibles en este punto. |
| [69](16_Puntajes_Punteros.py#L69) | Guarda `0` en `opcion`. |
| [70](16_Puntajes_Punteros.py#L70) | Repite el bloque mientras `True` se cumple. |
| [71](16_Puntajes_Punteros.py#L71) | Muestra sin cambiar de línea `"\n=== PUNTAJES ===\n1. Mostrar\n2. Promedio\n3. Mayor y menor\n4. Ordenar\n5. Guardar en archivo\n0. Sal…`. |
| [72](16_Puntajes_Punteros.py#L72) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [73](16_Puntajes_Punteros.py#L73) | Toma esta rama si `opcion == 1` se cumple. |
| [74](16_Puntajes_Punteros.py#L74) | Ejecuta `mostrar(puntajes, cantidad)` con los valores disponibles en este punto. |
| [75](16_Puntajes_Punteros.py#L75) | Toma esta rama si `opcion == 2` se cumple. |
| [76](16_Puntajes_Punteros.py#L76) | Imprime `f"Promedio: {promedio(puntajes, cantidad):.2f}"`. |
| [77](16_Puntajes_Punteros.py#L77) | Toma esta rama si `opcion == 3` se cumple. |
| [78](16_Puntajes_Punteros.py#L78) | Ejecuta `extremos(puntajes, cantidad)` con los valores disponibles en este punto. |
| [79](16_Puntajes_Punteros.py#L79) | Toma esta rama si `opcion == 4` se cumple. |
| [80](16_Puntajes_Punteros.py#L80) | Ejecuta `ordenar(puntajes, cantidad)` con los valores disponibles en este punto. |
| [81](16_Puntajes_Punteros.py#L81) | Toma esta rama si `opcion == 5` se cumple. |
| [82](16_Puntajes_Punteros.py#L82) | Ejecuta `guardar(puntajes, cantidad)` con los valores disponibles en este punto. |
| [83](16_Puntajes_Punteros.py#L83) | Toma esta rama si `opcion == 0` se cumple. |
| [84](16_Puntajes_Punteros.py#L84) | El bloque no necesita otra operación. |
| [85](16_Puntajes_Punteros.py#L85) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [86](16_Puntajes_Punteros.py#L86) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [87](16_Puntajes_Punteros.py#L87) | Toma esta rama si `opcion == 0` se cumple. |
| [88](16_Puntajes_Punteros.py#L88) | Sale del ciclo o de la alternativa actual. |
| [91](16_Puntajes_Punteros.py#L91) | Guarda `[]` en `puntajes`. |
| [92](16_Puntajes_Punteros.py#L92) | Termina aquí la función y devuelve `0`. |

<a id="16-puntajes-punteros-l94"></a>

| Línea | Qué hace |
|---:|---|
| [94](16_Puntajes_Punteros.py#L94) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [95](16_Puntajes_Punteros.py#L95) | Termina aquí la función y devuelve `next(palabras)`. |
| [97](16_Puntajes_Punteros.py#L97) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="16-puntajes-punteros-l99"></a>

| Línea | Qué hace |
|---:|---|
| [99](16_Puntajes_Punteros.py#L99) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [100](16_Puntajes_Punteros.py#L100) | Intenta la operación que puede fallar. |
| [101](16_Puntajes_Punteros.py#L101) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [102](16_Puntajes_Punteros.py#L102) | Define qué ocurre en la ruta `except OSError`. |
| [103](16_Puntajes_Punteros.py#L103) | Termina aquí la función y devuelve `None`. |

<a id="16-puntajes-punteros-l105"></a>

| Línea | Qué hace |
|---:|---|
| [105](16_Puntajes_Punteros.py#L105) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [106](16_Puntajes_Punteros.py#L106) | Ejecuta el programa principal y entrega su código de salida al sistema. |
