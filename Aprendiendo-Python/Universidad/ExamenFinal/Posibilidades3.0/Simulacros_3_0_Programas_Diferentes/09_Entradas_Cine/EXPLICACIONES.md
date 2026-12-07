# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [09_Entradas_Cine.py](09_Entradas_Cine.py)

SIMULACRO 09 - VENTA DE ENTRADAS DE CINE Seleccionar asientos, mostrar sala, cancelar entradas y total recaudado. Practica: matriz int[5][6], for anidados, funciones, switch y fstream.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/09_Entradas_Cine/09_Entradas_Cine.cpp).

**Prueba:** comparación con C++. Entrada: `2 2 4 4 0`.

<a id="09-entradas-cine-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](09_Entradas_Cine.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [4](09_Entradas_Cine.py#L4) | Guarda `5` en `FILAS`. |
| [5](09_Entradas_Cine.py#L5) | Guarda `6` en `COLUMNAS`. |
| [6](09_Entradas_Cine.py#L6) | Guarda `350.00` en `PRECIO`. |
| [7](09_Entradas_Cine.py#L7) | Guarda `[[0] * COLUMNAS for _ in range(FILAS)]` en `asientos`. |

<a id="09-entradas-cine-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](09_Entradas_Cine.py#L9) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](09_Entradas_Cine.py#L10) | Guarda `abrir_r("asientos.txt")` en `archivo`. |
| [11](09_Entradas_Cine.py#L11) | Toma esta rama si `archivo is None` se cumple. |
| [12](09_Entradas_Cine.py#L12) | Termina aquí la función. |
| [13](09_Entradas_Cine.py#L13) | Recorre `i in range(0, FILAS)`; el límite final de `range` queda fuera del recorrido. |
| [14](09_Entradas_Cine.py#L14) | Recorre `j in range(0, COLUMNAS)`; el límite final de `range` queda fuera del recorrido. |
| [15](09_Entradas_Cine.py#L15) | Guarda `True` en `datoValido1`. |
| [16](09_Entradas_Cine.py#L16) | Intenta la operación que puede fallar. |
| [17](09_Entradas_Cine.py#L17) | Guarda `int(palabra_archivo(archivo))` en `asientos[i][j]`. |
| [18](09_Entradas_Cine.py#L18) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [19](09_Entradas_Cine.py#L19) | Guarda `False` en `datoValido1`. |
| [20](09_Entradas_Cine.py#L20) | Toma esta rama si `not datoValido1` se cumple. |
| [21](09_Entradas_Cine.py#L21) | Guarda `0` en `asientos[i][j]`. |
| [22](09_Entradas_Cine.py#L22) | Toma esta rama si `archivo is not None` se cumple. |
| [23](09_Entradas_Cine.py#L23) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="09-entradas-cine-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](09_Entradas_Cine.py#L25) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [26](09_Entradas_Cine.py#L26) | Guarda `abrir_w("asientos.txt")` en `archivo`. |
| [27](09_Entradas_Cine.py#L27) | Toma esta rama si `archivo is None` se cumple. |
| [28](09_Entradas_Cine.py#L28) | Muestra sin cambiar de línea `"No se pudo guardar la sala.\n"`. |
| [29](09_Entradas_Cine.py#L29) | Termina aquí la función. |
| [30](09_Entradas_Cine.py#L30) | Recorre `i in range(0, FILAS)`; el límite final de `range` queda fuera del recorrido. |
| [31](09_Entradas_Cine.py#L31) | Recorre `j in range(0, COLUMNAS)`; el límite final de `range` queda fuera del recorrido. |
| [32](09_Entradas_Cine.py#L32) | Ejecuta `archivo.write(f"{asientos[i][j]} ")` con los valores disponibles en este punto. |
| [33](09_Entradas_Cine.py#L33) | Ejecuta `archivo.write("\n")` con los valores disponibles en este punto. |
| [34](09_Entradas_Cine.py#L34) | Toma esta rama si `archivo is not None` se cumple. |
| [35](09_Entradas_Cine.py#L35) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="09-entradas-cine-l37"></a>

| Línea | Qué hace |
|---:|---|
| [37](09_Entradas_Cine.py#L37) | Define `mostrarSala` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [38](09_Entradas_Cine.py#L38) | Muestra sin cambiar de línea `"\n=== PANTALLA ===\n    1 2 3 4 5 6\n"`. |
| [39](09_Entradas_Cine.py#L39) | Recorre `i in range(0, FILAS)`; el límite final de `range` queda fuera del recorrido. |
| [40](09_Entradas_Cine.py#L40) | Muestra sin cambiar de línea `f"F{i + 1}  "`. |
| [41](09_Entradas_Cine.py#L41) | Recorre `j in range(0, COLUMNAS)`; el límite final de `range` queda fuera del recorrido. |
| [42](09_Entradas_Cine.py#L42) | Muestra sin cambiar de línea `f"{(('L' if asientos[i][j] == 0 else 'X'))} "`. |
| [43](09_Entradas_Cine.py#L43) | Termina la línea de salida. |
| [44](09_Entradas_Cine.py#L44) | Muestra sin cambiar de línea `f"L = libre, X = ocupado \| RD$ {PRECIO:.2f} por entrada\n"`. |

<a id="09-entradas-cine-l46"></a>

| Línea | Qué hace |
|---:|---|
| [46](09_Entradas_Cine.py#L46) | Define `cambiarAsiento` con los parámetros `comprar`. El cuerpo se ejecuta al invocarla. |
| [47](09_Entradas_Cine.py#L47) | Guarda `0` en `fila`. |
| [48](09_Entradas_Cine.py#L48) | Guarda `0` en `columna`. |
| [49](09_Entradas_Cine.py#L49) | Ejecuta `mostrarSala()` con los valores disponibles en este punto. |
| [50](09_Entradas_Cine.py#L50) | Muestra sin cambiar de línea `"Fila (1-5): "`. |
| [51](09_Entradas_Cine.py#L51) | Lee el siguiente dato y lo convierte a número para `fila`. |
| [52](09_Entradas_Cine.py#L52) | Muestra sin cambiar de línea `"Asiento (1-6): "`. |
| [53](09_Entradas_Cine.py#L53) | Lee el siguiente dato y lo convierte a número para `columna`. |
| [54](09_Entradas_Cine.py#L54) | Toma esta rama si `((fila < 1) or (fila > FILAS)) or (columna < 1)) or (columna > COLUMNAS` se cumple. |
| [55](09_Entradas_Cine.py#L55) | Muestra sin cambiar de línea `"Asiento invalido.\n"`. |
| [56](09_Entradas_Cine.py#L56) | Termina aquí la función. |
| [57](09_Entradas_Cine.py#L57) | Resta del valor anterior de `fila` la expresión `1`. |
| [58](09_Entradas_Cine.py#L58) | Resta del valor anterior de `columna` la expresión `1`. |
| [59](09_Entradas_Cine.py#L59) | Toma esta rama si `comprar` se cumple. |
| [60](09_Entradas_Cine.py#L60) | Toma esta rama si `asientos[fila][columna] == 1` se cumple. |
| [61](09_Entradas_Cine.py#L61) | Muestra sin cambiar de línea `"Asiento ocupado.\n"`. |
| [62](09_Entradas_Cine.py#L62) | Termina aquí la función. |
| [63](09_Entradas_Cine.py#L63) | Guarda `1` en `asientos[fila][columna]`. |
| [64](09_Entradas_Cine.py#L64) | Imprime `f"Entrada vendida: RD$ {PRECIO:.2f}"`. |
| [65](09_Entradas_Cine.py#L65) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [66](09_Entradas_Cine.py#L66) | Toma esta rama si `asientos[fila][columna] == 0` se cumple. |
| [67](09_Entradas_Cine.py#L67) | Muestra sin cambiar de línea `"Ese asiento ya esta libre.\n"`. |
| [68](09_Entradas_Cine.py#L68) | Termina aquí la función. |
| [69](09_Entradas_Cine.py#L69) | Guarda `0` en `asientos[fila][columna]`. |
| [70](09_Entradas_Cine.py#L70) | Muestra sin cambiar de línea `"Entrada cancelada.\n"`. |
| [71](09_Entradas_Cine.py#L71) | Ejecuta `guardar()` con los valores disponibles en este punto. |

<a id="09-entradas-cine-l73"></a>

| Línea | Qué hace |
|---:|---|
| [73](09_Entradas_Cine.py#L73) | Define `reporte` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [74](09_Entradas_Cine.py#L74) | Guarda `0` en `ocupados`. |
| [75](09_Entradas_Cine.py#L75) | Recorre `i in range(0, FILAS)`; el límite final de `range` queda fuera del recorrido. |
| [76](09_Entradas_Cine.py#L76) | Recorre `j in range(0, COLUMNAS)`; el límite final de `range` queda fuera del recorrido. |
| [77](09_Entradas_Cine.py#L77) | Toma esta rama si `asientos[i][j] == 1` se cumple. |
| [78](09_Entradas_Cine.py#L78) | Añade al valor anterior de `ocupados` la expresión `1`. |
| [79](09_Entradas_Cine.py#L79) | Imprime `f"Ocupados: {ocupados} \| Libres: {FILAS * COLUMNAS - ocupados}"`. |
| [80](09_Entradas_Cine.py#L80) | Imprime `f"Valor de los boletos ocupados: RD$ {ocupados * PRECIO:.2f}"`. |

<a id="09-entradas-cine-l82"></a>

| Línea | Qué hace |
|---:|---|
| [82](09_Entradas_Cine.py#L82) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [83](09_Entradas_Cine.py#L83) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [84](09_Entradas_Cine.py#L84) | Guarda `0` en `opcion`. |
| [85](09_Entradas_Cine.py#L85) | Repite el bloque mientras `True` se cumple. |
| [86](09_Entradas_Cine.py#L86) | Muestra sin cambiar de línea `"\n=== CINE ===\n1. Mostrar asientos\n2. Comprar entrada\n3. Cancelar entrada\n4. Reporte de sala\n0. Sal…`. |
| [87](09_Entradas_Cine.py#L87) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [88](09_Entradas_Cine.py#L88) | Toma esta rama si `opcion == 1` se cumple. |
| [89](09_Entradas_Cine.py#L89) | Ejecuta `mostrarSala()` con los valores disponibles en este punto. |
| [90](09_Entradas_Cine.py#L90) | Toma esta rama si `opcion == 2` se cumple. |
| [91](09_Entradas_Cine.py#L91) | Ejecuta `cambiarAsiento(True)` con los valores disponibles en este punto. |
| [92](09_Entradas_Cine.py#L92) | Toma esta rama si `opcion == 3` se cumple. |
| [93](09_Entradas_Cine.py#L93) | Ejecuta `cambiarAsiento(False)` con los valores disponibles en este punto. |
| [94](09_Entradas_Cine.py#L94) | Toma esta rama si `opcion == 4` se cumple. |
| [95](09_Entradas_Cine.py#L95) | Ejecuta `reporte()` con los valores disponibles en este punto. |
| [96](09_Entradas_Cine.py#L96) | Toma esta rama si `opcion == 0` se cumple. |
| [97](09_Entradas_Cine.py#L97) | El bloque no necesita otra operación. |
| [98](09_Entradas_Cine.py#L98) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [99](09_Entradas_Cine.py#L99) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [100](09_Entradas_Cine.py#L100) | Toma esta rama si `opcion == 0` se cumple. |
| [101](09_Entradas_Cine.py#L101) | Sale del ciclo o de la alternativa actual. |
| [102](09_Entradas_Cine.py#L102) | Termina aquí la función y devuelve `0`. |

<a id="09-entradas-cine-l104"></a>

| Línea | Qué hace |
|---:|---|
| [104](09_Entradas_Cine.py#L104) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [105](09_Entradas_Cine.py#L105) | Termina aquí la función y devuelve `next(palabras)`. |
| [107](09_Entradas_Cine.py#L107) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

Líneas [109–123](09_Entradas_Cine.py#L109): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="09-entradas-cine-l124"></a>

| Línea | Qué hace |
|---:|---|
| [124](09_Entradas_Cine.py#L124) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [125](09_Entradas_Cine.py#L125) | Intenta la operación que puede fallar. |
| [126](09_Entradas_Cine.py#L126) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [127](09_Entradas_Cine.py#L127) | Define qué ocurre en la ruta `except OSError`. |
| [128](09_Entradas_Cine.py#L128) | Termina aquí la función y devuelve `None`. |

<a id="09-entradas-cine-l130"></a>

| Línea | Qué hace |
|---:|---|
| [130](09_Entradas_Cine.py#L130) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [131](09_Entradas_Cine.py#L131) | Intenta la operación que puede fallar. |
| [132](09_Entradas_Cine.py#L132) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [133](09_Entradas_Cine.py#L133) | Define qué ocurre en la ruta `except OSError`. |
| [134](09_Entradas_Cine.py#L134) | Termina aquí la función y devuelve `None`. |

<a id="09-entradas-cine-l136"></a>

| Línea | Qué hace |
|---:|---|
| [136](09_Entradas_Cine.py#L136) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [137](09_Entradas_Cine.py#L137) | Ejecuta el programa principal y entrega su código de salida al sistema. |
