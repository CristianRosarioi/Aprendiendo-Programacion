# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [15_Asistencia_Matriz.py](15_Asistencia_Matriz.py)

SIMULACRO 15 - CONTROL SEMANAL DE ASISTENCIA Cinco alumnos, cinco dias, asistencia en matriz [5][5]. Practica: matrices, for anidados, funciones, switch y archivos.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/15_Asistencia_Matriz/15_Asistencia_Matriz.cpp).

**Prueba:** comparación con C++. Entrada: `1 2 1 0 1 0 1 2 0`.

<a id="15-asistencia-matriz-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](15_Asistencia_Matriz.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [4](15_Asistencia_Matriz.py#L4) | Guarda `5` en `ALUMNOS`. |
| [5](15_Asistencia_Matriz.py#L5) | Guarda `5` en `DIAS`. |
| [6](15_Asistencia_Matriz.py#L6) | Guarda `["Ana", "Luis", "Rosa", "Pedro", "Maria"]` en `alumnos`. |
| [7](15_Asistencia_Matriz.py#L7) | Guarda `[[0] * DIAS for _ in range(ALUMNOS)]` en `asistencia`. |

<a id="15-asistencia-matriz-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](15_Asistencia_Matriz.py#L9) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](15_Asistencia_Matriz.py#L10) | Guarda `abrir_r("asistencia.txt")` en `archivo`. |
| [11](15_Asistencia_Matriz.py#L11) | Toma esta rama si `archivo is None` se cumple. |
| [12](15_Asistencia_Matriz.py#L12) | Termina aquí la función. |
| [13](15_Asistencia_Matriz.py#L13) | Recorre `i in range(0, ALUMNOS)`; el límite final de `range` queda fuera del recorrido. |
| [14](15_Asistencia_Matriz.py#L14) | Recorre `j in range(0, DIAS)`; el límite final de `range` queda fuera del recorrido. |
| [15](15_Asistencia_Matriz.py#L15) | Guarda `True` en `datoValido1`. |
| [16](15_Asistencia_Matriz.py#L16) | Intenta la operación que puede fallar. |
| [17](15_Asistencia_Matriz.py#L17) | Guarda `int(palabra_archivo(archivo))` en `asistencia[i][j]`. |
| [18](15_Asistencia_Matriz.py#L18) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [19](15_Asistencia_Matriz.py#L19) | Guarda `False` en `datoValido1`. |
| [20](15_Asistencia_Matriz.py#L20) | Toma esta rama si `not datoValido1` se cumple. |
| [21](15_Asistencia_Matriz.py#L21) | Guarda `0` en `asistencia[i][j]`. |
| [22](15_Asistencia_Matriz.py#L22) | Toma esta rama si `archivo is not None` se cumple. |
| [23](15_Asistencia_Matriz.py#L23) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="15-asistencia-matriz-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](15_Asistencia_Matriz.py#L25) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [26](15_Asistencia_Matriz.py#L26) | Guarda `abrir_w("asistencia.txt")` en `archivo`. |
| [27](15_Asistencia_Matriz.py#L27) | Toma esta rama si `archivo is None` se cumple. |
| [28](15_Asistencia_Matriz.py#L28) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [29](15_Asistencia_Matriz.py#L29) | Termina aquí la función. |
| [30](15_Asistencia_Matriz.py#L30) | Recorre `i in range(0, ALUMNOS)`; el límite final de `range` queda fuera del recorrido. |
| [31](15_Asistencia_Matriz.py#L31) | Recorre `j in range(0, DIAS)`; el límite final de `range` queda fuera del recorrido. |
| [32](15_Asistencia_Matriz.py#L32) | Ejecuta `archivo.write(f"{asistencia[i][j]} ")` con los valores disponibles en este punto. |
| [33](15_Asistencia_Matriz.py#L33) | Ejecuta `archivo.write("\n")` con los valores disponibles en este punto. |
| [34](15_Asistencia_Matriz.py#L34) | Toma esta rama si `archivo is not None` se cumple. |
| [35](15_Asistencia_Matriz.py#L35) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="15-asistencia-matriz-l37"></a>

| Línea | Qué hace |
|---:|---|
| [37](15_Asistencia_Matriz.py#L37) | Define `mostrar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [38](15_Asistencia_Matriz.py#L38) | Muestra sin cambiar de línea `f"{"Alumno":<13}L M X J V \| Total\n"`. |
| [39](15_Asistencia_Matriz.py#L39) | Recorre `i in range(0, ALUMNOS)`; el límite final de `range` queda fuera del recorrido. |
| [40](15_Asistencia_Matriz.py#L40) | Guarda `0` en `total`. |
| [41](15_Asistencia_Matriz.py#L41) | Muestra sin cambiar de línea `f"{alumnos[i]:<13}"`. |
| [42](15_Asistencia_Matriz.py#L42) | Recorre `j in range(0, DIAS)`; el límite final de `range` queda fuera del recorrido. |
| [43](15_Asistencia_Matriz.py#L43) | Muestra sin cambiar de línea `f"{asistencia[i][j]} "`. |
| [44](15_Asistencia_Matriz.py#L44) | Añade al valor anterior de `total` la expresión `asistencia[i][j]`. |
| [45](15_Asistencia_Matriz.py#L45) | Muestra sin cambiar de línea `f"\| {total}/5\n"`. |

<a id="15-asistencia-matriz-l47"></a>

| Línea | Qué hace |
|---:|---|
| [47](15_Asistencia_Matriz.py#L47) | Define `registrarDia` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [48](15_Asistencia_Matriz.py#L48) | Guarda `0` en `dia`. |
| [49](15_Asistencia_Matriz.py#L49) | Muestra sin cambiar de línea `"Dia (1=Lunes ... 5=Viernes): "`. |
| [50](15_Asistencia_Matriz.py#L50) | Lee el siguiente dato y lo convierte a número para `dia`. |
| [51](15_Asistencia_Matriz.py#L51) | Toma esta rama si `dia < 1) or (dia > DIAS` se cumple. |
| [52](15_Asistencia_Matriz.py#L52) | Muestra sin cambiar de línea `"Dia invalido.\n"`. |
| [53](15_Asistencia_Matriz.py#L53) | Termina aquí la función. |
| [54](15_Asistencia_Matriz.py#L54) | Resta del valor anterior de `dia` la expresión `1`. |
| [55](15_Asistencia_Matriz.py#L55) | Recorre `i in range(0, ALUMNOS)`; el límite final de `range` queda fuera del recorrido. |
| [56](15_Asistencia_Matriz.py#L56) | Guarda `0` en `valor`. |
| [57](15_Asistencia_Matriz.py#L57) | Muestra sin cambiar de línea `f"{alumnos[i]} asistio? (1=Si, 0=No): "`. |
| [58](15_Asistencia_Matriz.py#L58) | Lee el siguiente dato y lo convierte a número para `valor`. |
| [59](15_Asistencia_Matriz.py#L59) | Repite el bloque mientras `valor != 0) and (valor != 1` se cumple. |
| [60](15_Asistencia_Matriz.py#L60) | Muestra sin cambiar de línea `"Introduzca 1 o 0: "`. |
| [61](15_Asistencia_Matriz.py#L61) | Lee el siguiente dato y lo convierte a número para `valor`. |
| [62](15_Asistencia_Matriz.py#L62) | Guarda `valor` en `asistencia[i][dia]`. |
| [63](15_Asistencia_Matriz.py#L63) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [64](15_Asistencia_Matriz.py#L64) | Muestra sin cambiar de línea `"Asistencia del dia guardada.\n"`. |

<a id="15-asistencia-matriz-l66"></a>

| Línea | Qué hace |
|---:|---|
| [66](15_Asistencia_Matriz.py#L66) | Define `reporteDia` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [67](15_Asistencia_Matriz.py#L67) | Guarda `0` en `dia`. |
| [68](15_Asistencia_Matriz.py#L68) | Guarda `0` en `presentes`. |
| [69](15_Asistencia_Matriz.py#L69) | Muestra sin cambiar de línea `"Dia (1-5): "`. |
| [70](15_Asistencia_Matriz.py#L70) | Lee el siguiente dato y lo convierte a número para `dia`. |
| [71](15_Asistencia_Matriz.py#L71) | Toma esta rama si `dia < 1) or (dia > DIAS` se cumple. |
| [72](15_Asistencia_Matriz.py#L72) | Muestra sin cambiar de línea `"Dia invalido.\n"`. |
| [73](15_Asistencia_Matriz.py#L73) | Termina aquí la función. |
| [74](15_Asistencia_Matriz.py#L74) | Recorre `i in range(0, ALUMNOS)`; el límite final de `range` queda fuera del recorrido. |
| [75](15_Asistencia_Matriz.py#L75) | Añade al valor anterior de `presentes` la expresión `asistencia[i][dia - 1]`. |
| [76](15_Asistencia_Matriz.py#L76) | Imprime `f"Presentes: {presentes} \| Ausentes: {ALUMNOS - presentes}"`. |

<a id="15-asistencia-matriz-l78"></a>

| Línea | Qué hace |
|---:|---|
| [78](15_Asistencia_Matriz.py#L78) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [79](15_Asistencia_Matriz.py#L79) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [80](15_Asistencia_Matriz.py#L80) | Guarda `0` en `opcion`. |
| [81](15_Asistencia_Matriz.py#L81) | Repite el bloque mientras `True` se cumple. |
| [82](15_Asistencia_Matriz.py#L82) | Muestra sin cambiar de línea `"\n=== ASISTENCIA ===\n1. Registrar dia\n2. Ver tabla semanal\n3. Resumen de dia\n0. Salir\nOpcion: "`. |
| [83](15_Asistencia_Matriz.py#L83) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [84](15_Asistencia_Matriz.py#L84) | Toma esta rama si `opcion == 1` se cumple. |
| [85](15_Asistencia_Matriz.py#L85) | Ejecuta `registrarDia()` con los valores disponibles en este punto. |
| [86](15_Asistencia_Matriz.py#L86) | Toma esta rama si `opcion == 2` se cumple. |
| [87](15_Asistencia_Matriz.py#L87) | Ejecuta `mostrar()` con los valores disponibles en este punto. |
| [88](15_Asistencia_Matriz.py#L88) | Toma esta rama si `opcion == 3` se cumple. |
| [89](15_Asistencia_Matriz.py#L89) | Ejecuta `reporteDia()` con los valores disponibles en este punto. |
| [90](15_Asistencia_Matriz.py#L90) | Toma esta rama si `opcion == 0` se cumple. |
| [91](15_Asistencia_Matriz.py#L91) | El bloque no necesita otra operación. |
| [92](15_Asistencia_Matriz.py#L92) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [93](15_Asistencia_Matriz.py#L93) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [94](15_Asistencia_Matriz.py#L94) | Toma esta rama si `opcion == 0` se cumple. |
| [95](15_Asistencia_Matriz.py#L95) | Sale del ciclo o de la alternativa actual. |
| [96](15_Asistencia_Matriz.py#L96) | Termina aquí la función y devuelve `0`. |

<a id="15-asistencia-matriz-l98"></a>

| Línea | Qué hace |
|---:|---|
| [98](15_Asistencia_Matriz.py#L98) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [99](15_Asistencia_Matriz.py#L99) | Termina aquí la función y devuelve `next(palabras)`. |
| [101](15_Asistencia_Matriz.py#L101) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

Líneas [103–117](15_Asistencia_Matriz.py#L103): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="15-asistencia-matriz-l118"></a>

| Línea | Qué hace |
|---:|---|
| [118](15_Asistencia_Matriz.py#L118) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [119](15_Asistencia_Matriz.py#L119) | Intenta la operación que puede fallar. |
| [120](15_Asistencia_Matriz.py#L120) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [121](15_Asistencia_Matriz.py#L121) | Define qué ocurre en la ruta `except OSError`. |
| [122](15_Asistencia_Matriz.py#L122) | Termina aquí la función y devuelve `None`. |

<a id="15-asistencia-matriz-l124"></a>

| Línea | Qué hace |
|---:|---|
| [124](15_Asistencia_Matriz.py#L124) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [125](15_Asistencia_Matriz.py#L125) | Intenta la operación que puede fallar. |
| [126](15_Asistencia_Matriz.py#L126) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [127](15_Asistencia_Matriz.py#L127) | Define qué ocurre en la ruta `except OSError`. |
| [128](15_Asistencia_Matriz.py#L128) | Termina aquí la función y devuelve `None`. |

<a id="15-asistencia-matriz-l130"></a>

| Línea | Qué hace |
|---:|---|
| [130](15_Asistencia_Matriz.py#L130) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [131](15_Asistencia_Matriz.py#L131) | Ejecuta el programa principal y entrega su código de salida al sistema. |
