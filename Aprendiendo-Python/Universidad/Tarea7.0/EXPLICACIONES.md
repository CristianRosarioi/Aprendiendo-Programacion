# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Tarea1.py](Tarea1.py)

Sigue mostrarArchivo en el programa y observa la salida «Introduzca el nombre del archivo».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Tarea1.cpp).

**Prueba:** comparación con C++. Entrada: `ejemplo.txt`.

<a id="tarea1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea1.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="tarea1-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](Tarea1.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](Tarea1.py#L5) | Guarda `""` en `nombreArchivo`. |
| [7](Tarea1.py#L7) | Muestra sin cambiar de línea `"Introduzca el nombre del archivo: "`. |
| [8](Tarea1.py#L8) | Lee una línea completa para `nombreArchivo`. |
| [10](Tarea1.py#L10) | Ejecuta `mostrarArchivo(nombreArchivo)` con los valores disponibles en este punto. |
| [11](Tarea1.py#L11) | Termina aquí la función y devuelve `0`. |

<a id="tarea1-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](Tarea1.py#L13) | Define `mostrarArchivo` con los parámetros `nombreArchivo`. El cuerpo se ejecuta al invocarla. |
| [15](Tarea1.py#L15) | Guarda `abrir_r(nombreArchivo)` en `archivo`. |
| [17](Tarea1.py#L17) | Toma esta rama si `archivo is None` se cumple. |
| [18](Tarea1.py#L18) | Imprime `"No se pudo abrir el archivo."`. |
| [19](Tarea1.py#L19) | Termina aquí la función. |
| [20](Tarea1.py#L20) | Guarda `""` en `linea`. |
| [21](Tarea1.py#L21) | Guarda `1` en `numeroLinea`. |
| [22](Tarea1.py#L22) | Guarda `0` en `lineasPantalla`. |
| [24](Tarea1.py#L24) | Repite el bloque mientras `True` se cumple. |
| [25](Tarea1.py#L25) | Lee una línea completa para `lineaLeida1`. |
| [26](Tarea1.py#L26) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [27](Tarea1.py#L27) | Guarda `lineaLeida1` en `linea`. |
| [28](Tarea1.py#L28) | Toma esta rama si `lineaLeida1 is None` se cumple. |
| [29](Tarea1.py#L29) | Sale del ciclo o de la alternativa actual. |
| [31](Tarea1.py#L31) | Toma esta rama si `lineasPantalla == 24` se cumple. |
| [32](Tarea1.py#L32) | Muestra sin cambiar de línea `"\nPresione Enter para continuar..."`. |
| [33](Tarea1.py#L33) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [34](Tarea1.py#L34) | Guarda `0` en `lineasPantalla`. |
| [36](Tarea1.py#L36) | Imprime `f"{numeroLinea}: {linea}"`. |
| [38](Tarea1.py#L38) | Añade al valor anterior de `numeroLinea` la expresión `1`. |
| [39](Tarea1.py#L39) | Añade al valor anterior de `lineasPantalla` la expresión `1`. |
| [41](Tarea1.py#L41) | Toma esta rama si `archivo is not None` se cumple. |
| [42](Tarea1.py#L42) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [45](Tarea1.py#L45) | Guarda `""` en `pendiente`. |

Líneas [47–54](Tarea1.py#L47): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [55–61](Tarea1.py#L55): `def leer_linea_consola():`. Las instrucciones se repiten en [ej0.py, desde la línea 236](../ExamenFinal/ej0.py#L236); [leer la explicación línea por línea](../ExamenFinal/EXPLICACIONES.md#ej0-l236).

<a id="tarea1-l62"></a>

| Línea | Qué hace |
|---:|---|
| [62](Tarea1.py#L62) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [63](Tarea1.py#L63) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [64](Tarea1.py#L64) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

<a id="tarea1-l66"></a>

| Línea | Qué hace |
|---:|---|
| [66](Tarea1.py#L66) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [67](Tarea1.py#L67) | Intenta la operación que puede fallar. |
| [68](Tarea1.py#L68) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [69](Tarea1.py#L69) | Define qué ocurre en la ruta `except OSError`. |
| [70](Tarea1.py#L70) | Termina aquí la función y devuelve `None`. |

<a id="tarea1-l72"></a>

| Línea | Qué hace |
|---:|---|
| [72](Tarea1.py#L72) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [73](Tarea1.py#L73) | Ejecuta el programa principal y entrega su código de salida al sistema. |
