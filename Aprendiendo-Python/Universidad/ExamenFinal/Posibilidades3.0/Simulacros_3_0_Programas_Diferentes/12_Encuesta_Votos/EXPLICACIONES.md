# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [12_Encuesta_Votos.py](12_Encuesta_Votos.py)

SIMULACRO 12 - ENCUESTA DE PREFERENCIAS Registrar respuestas, mostrar porcentajes y la opcion mas elegida. Practica: arreglo contador, funciones, switch, ciclos y archivos. Encuesta ficticia sobre metodos de transporte, no un sistema electoral.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/12_Encuesta_Votos/12_Encuesta_Votos.cpp).

**Prueba:** comparación con C++. Entrada: `1 1 1 3 1 3 2 0`.

<a id="12-encuesta-votos-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](12_Encuesta_Votos.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [4](12_Encuesta_Votos.py#L4) | Guarda `4` en `OPCIONES`. |
| [5](12_Encuesta_Votos.py#L5) | Guarda `[0, 0, 0, 0]` en `votos`. |
| [6](12_Encuesta_Votos.py#L6) | Guarda `["Autobus", "Motor", "Carro", "Bicicleta"]` en `nombres`. |

<a id="12-encuesta-votos-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](12_Encuesta_Votos.py#L8) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](12_Encuesta_Votos.py#L9) | Guarda `abrir_r("encuesta.txt")` en `archivo`. |
| [10](12_Encuesta_Votos.py#L10) | Toma esta rama si `archivo is None` se cumple. |
| [11](12_Encuesta_Votos.py#L11) | Termina aquí la función. |
| [12](12_Encuesta_Votos.py#L12) | Recorre `i in range(0, OPCIONES)`; el límite final de `range` queda fuera del recorrido. |
| [13](12_Encuesta_Votos.py#L13) | Guarda `True` en `datoValido1`. |
| [14](12_Encuesta_Votos.py#L14) | Intenta la operación que puede fallar. |
| [15](12_Encuesta_Votos.py#L15) | Guarda `int(palabra_archivo(archivo))` en `votos[i]`. |
| [16](12_Encuesta_Votos.py#L16) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [17](12_Encuesta_Votos.py#L17) | Guarda `False` en `datoValido1`. |
| [18](12_Encuesta_Votos.py#L18) | Toma esta rama si `not datoValido1` se cumple. |
| [19](12_Encuesta_Votos.py#L19) | Guarda `0` en `votos[i]`. |
| [20](12_Encuesta_Votos.py#L20) | Toma esta rama si `archivo is not None` se cumple. |
| [21](12_Encuesta_Votos.py#L21) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="12-encuesta-votos-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](12_Encuesta_Votos.py#L23) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [24](12_Encuesta_Votos.py#L24) | Guarda `abrir_w("encuesta.txt")` en `archivo`. |
| [25](12_Encuesta_Votos.py#L25) | Toma esta rama si `archivo is None` se cumple. |
| [26](12_Encuesta_Votos.py#L26) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [27](12_Encuesta_Votos.py#L27) | Termina aquí la función. |
| [28](12_Encuesta_Votos.py#L28) | Recorre `i in range(0, OPCIONES)`; el límite final de `range` queda fuera del recorrido. |
| [29](12_Encuesta_Votos.py#L29) | Ejecuta `archivo.write(f"{votos[i]}\n")` con los valores disponibles en este punto. |
| [30](12_Encuesta_Votos.py#L30) | Toma esta rama si `archivo is not None` se cumple. |
| [31](12_Encuesta_Votos.py#L31) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="12-encuesta-votos-l33"></a>

| Línea | Qué hace |
|---:|---|
| [33](12_Encuesta_Votos.py#L33) | Define `registrar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [34](12_Encuesta_Votos.py#L34) | Guarda `0` en `opcion`. |
| [35](12_Encuesta_Votos.py#L35) | Muestra sin cambiar de línea `"\n¿Que transporte utilizas mas?\n"`. |
| [36](12_Encuesta_Votos.py#L36) | Recorre `i in range(0, OPCIONES)`; el límite final de `range` queda fuera del recorrido. |
| [37](12_Encuesta_Votos.py#L37) | Imprime `f"{i + 1}. {nombres[i]}"`. |
| [38](12_Encuesta_Votos.py#L38) | Muestra sin cambiar de línea `"Respuesta (1-4): "`. |
| [39](12_Encuesta_Votos.py#L39) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [40](12_Encuesta_Votos.py#L40) | Toma esta rama si `opcion < 1) or (opcion > OPCIONES` se cumple. |
| [41](12_Encuesta_Votos.py#L41) | Muestra sin cambiar de línea `"Respuesta invalida.\n"`. |
| [42](12_Encuesta_Votos.py#L42) | Termina aquí la función. |
| [43](12_Encuesta_Votos.py#L43) | Añade al valor anterior de `1]` la expresión `1`. |
| [44](12_Encuesta_Votos.py#L44) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [45](12_Encuesta_Votos.py#L45) | Muestra sin cambiar de línea `"Respuesta registrada.\n"`. |

<a id="12-encuesta-votos-l47"></a>

| Línea | Qué hace |
|---:|---|
| [47](12_Encuesta_Votos.py#L47) | Define `reporte` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [48](12_Encuesta_Votos.py#L48) | Guarda `0` en `total`. |
| [49](12_Encuesta_Votos.py#L49) | Guarda `0` en `mayor`. |
| [50](12_Encuesta_Votos.py#L50) | Guarda `0` en `ganador`. |
| [51](12_Encuesta_Votos.py#L51) | Recorre `i in range(0, OPCIONES)`; el límite final de `range` queda fuera del recorrido. |
| [52](12_Encuesta_Votos.py#L52) | Añade al valor anterior de `total` la expresión `votos[i]`. |
| [53](12_Encuesta_Votos.py#L53) | Toma esta rama si `total == 0` se cumple. |
| [54](12_Encuesta_Votos.py#L54) | Muestra sin cambiar de línea `"Todavia no hay respuestas.\n"`. |
| [55](12_Encuesta_Votos.py#L55) | Termina aquí la función. |
| [56](12_Encuesta_Votos.py#L56) | Recorre `i in range(0, OPCIONES)`; el límite final de `range` queda fuera del recorrido. |
| [57](12_Encuesta_Votos.py#L57) | Guarda `votos[i] * 100.0 / total` en `porcentaje`. |
| [58](12_Encuesta_Votos.py#L58) | Muestra sin cambiar de línea `f"{nombres[i]}: {votos[i]} respuestas ({porcentaje:.2f}%)\n"`. |
| [59](12_Encuesta_Votos.py#L59) | Toma esta rama si `votos[i] > mayor` se cumple. |
| [60](12_Encuesta_Votos.py#L60) | Guarda `votos[i]` en `mayor`. |
| [61](12_Encuesta_Votos.py#L61) | Guarda `i` en `ganador`. |
| [62](12_Encuesta_Votos.py#L62) | Imprime `f"Total: {total} \| Mas elegido: {nombres[ganador]}"`. |

<a id="12-encuesta-votos-l64"></a>

| Línea | Qué hace |
|---:|---|
| [64](12_Encuesta_Votos.py#L64) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [65](12_Encuesta_Votos.py#L65) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [66](12_Encuesta_Votos.py#L66) | Guarda `0` en `opcion`. |
| [67](12_Encuesta_Votos.py#L67) | Repite el bloque mientras `True` se cumple. |
| [68](12_Encuesta_Votos.py#L68) | Muestra sin cambiar de línea `"\n=== ENCUESTA ===\n1. Registrar respuesta\n2. Ver resultados\n0. Salir\nOpcion: "`. |
| [69](12_Encuesta_Votos.py#L69) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [70](12_Encuesta_Votos.py#L70) | Toma esta rama si `opcion == 1` se cumple. |
| [71](12_Encuesta_Votos.py#L71) | Ejecuta `registrar()` con los valores disponibles en este punto. |
| [72](12_Encuesta_Votos.py#L72) | Toma esta rama si `opcion == 2` se cumple. |
| [73](12_Encuesta_Votos.py#L73) | Ejecuta `reporte()` con los valores disponibles en este punto. |
| [74](12_Encuesta_Votos.py#L74) | Toma esta rama si `opcion == 0` se cumple. |
| [75](12_Encuesta_Votos.py#L75) | El bloque no necesita otra operación. |
| [76](12_Encuesta_Votos.py#L76) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [77](12_Encuesta_Votos.py#L77) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [78](12_Encuesta_Votos.py#L78) | Toma esta rama si `opcion == 0` se cumple. |
| [79](12_Encuesta_Votos.py#L79) | Sale del ciclo o de la alternativa actual. |
| [80](12_Encuesta_Votos.py#L80) | Termina aquí la función y devuelve `0`. |

<a id="12-encuesta-votos-l82"></a>

| Línea | Qué hace |
|---:|---|
| [82](12_Encuesta_Votos.py#L82) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [83](12_Encuesta_Votos.py#L83) | Termina aquí la función y devuelve `next(palabras)`. |
| [85](12_Encuesta_Votos.py#L85) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

Líneas [87–101](12_Encuesta_Votos.py#L87): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="12-encuesta-votos-l102"></a>

| Línea | Qué hace |
|---:|---|
| [102](12_Encuesta_Votos.py#L102) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [103](12_Encuesta_Votos.py#L103) | Intenta la operación que puede fallar. |
| [104](12_Encuesta_Votos.py#L104) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [105](12_Encuesta_Votos.py#L105) | Define qué ocurre en la ruta `except OSError`. |
| [106](12_Encuesta_Votos.py#L106) | Termina aquí la función y devuelve `None`. |

<a id="12-encuesta-votos-l108"></a>

| Línea | Qué hace |
|---:|---|
| [108](12_Encuesta_Votos.py#L108) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [109](12_Encuesta_Votos.py#L109) | Intenta la operación que puede fallar. |
| [110](12_Encuesta_Votos.py#L110) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [111](12_Encuesta_Votos.py#L111) | Define qué ocurre en la ruta `except OSError`. |
| [112](12_Encuesta_Votos.py#L112) | Termina aquí la función y devuelve `None`. |

<a id="12-encuesta-votos-l114"></a>

| Línea | Qué hace |
|---:|---|
| [114](12_Encuesta_Votos.py#L114) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [115](12_Encuesta_Votos.py#L115) | Ejecuta el programa principal y entrega su código de salida al sistema. |
