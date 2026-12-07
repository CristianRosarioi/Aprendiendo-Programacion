# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [abescrdir1.py](abescrdir1.py)

Sigue los datos desde el mensaje «> Escritura directa sobre registros en el archivo ced.bi» hasta «> OTRO REGISTRO A ESCRIBIR ?, S/N».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cpp).

**Prueba:** comparación con C++. Entrada: `1 11 ↵ Sol ↵ Paz ↵ F N`.

<a id="abescrdir1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](abescrdir1.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](abescrdir1.py#L3) | Carga `import struct` para usar sus funciones o tipos en este archivo. |
| [4](abescrdir1.py#L4) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [6](abescrdir1.py#L6) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="abescrdir1-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](abescrdir1.py#L7) | Define `class Cedulado`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](abescrdir1.py#L8) | Guarda `0` en `int`. |
| [9](abescrdir1.py#L9) | Guarda `""` en `str`. |
| [10](abescrdir1.py#L10) | Guarda `""` en `str`. |
| [11](abescrdir1.py#L11) | Guarda `""` en `str`. |

<a id="abescrdir1-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](abescrdir1.py#L13) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](abescrdir1.py#L14) | Guarda `True` en `lecturaCorrecta`. |
| [15](abescrdir1.py#L15) | Muestra sin cambiar de línea `f"\n\n=> Escritura directa sobre registros en el archivo ced.bin \n\n\n=> El Tamano del registro es {72} …`. |
| [16](abescrdir1.py#L16) | Guarda `None` en `flujo`. |
| [17](abescrdir1.py#L17) | Guarda `abrir_binario("ced.bin", "r+")` en `flujo`. |
| [18](abescrdir1.py#L18) | Toma esta rama si `flujo is None` se cumple. |
| [19](abescrdir1.py#L19) | Muestra sin cambiar de línea `"\n=> El archivo no se pudo abrir, termina ejecucion\n\n "`. |
| [20](abescrdir1.py#L20) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |
| [21](abescrdir1.py#L21) | Guarda `0` en `longarchivo`. |
| [23](abescrdir1.py#L23) | Ejecuta `flujo.seek(0, 2)` con los valores disponibles en este punto. |
| [27](abescrdir1.py#L27) | Guarda `flujo.tell()` en `longarchivo`. |
| [28](abescrdir1.py#L28) | Imprime `f"\n\n=> El  tamano ACTUAL del archivo ES DE : {longarchivo} bytes"`. |
| [29](abescrdir1.py#L29) | Guarda `Cedulado()` en `c`. |
| [30](abescrdir1.py#L30) | Guarda `""` en `respuesta`. |
| [31](abescrdir1.py#L31) | Guarda `0` en `numreg`. |
| [32](abescrdir1.py#L32) | Repite el bloque mientras `True` se cumple. |
| [34](abescrdir1.py#L34) | Muestra sin cambiar de línea `f"\n\n=> El total actual de registros es de: {int(longarchivo / 72)}\n\n=> Entre el numero del registro a…`. |
| [35](abescrdir1.py#L35) | Guarda `True` en `lecturaCorrecta`. |
| [36](abescrdir1.py#L36) | Intenta la operación que puede fallar. |
| [37](abescrdir1.py#L37) | Lee el siguiente dato y lo convierte a número para `numreg`. |
| [38](abescrdir1.py#L38) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [39](abescrdir1.py#L39) | Guarda `False` en `lecturaCorrecta`. |
| [41](abescrdir1.py#L41) | Toma esta rama si `numreg <= 0) or (not lecturaCorrecta` se cumple. |
| [42](abescrdir1.py#L42) | Muestra sin cambiar de línea `"\n\n=> Error en el dato, Termina ejecucion!!\n\n\n=> Pulse una tecla... "`. |
| [43](abescrdir1.py#L43) | Termina la línea de salida. |
| [44](abescrdir1.py#L44) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |
| [45](abescrdir1.py#L45) | Toma esta rama si `numreg > int(longarchivo / 72)` se cumple. |
| [46](abescrdir1.py#L46) | Muestra sin cambiar de línea `"\n\n=> Error en el dato, Termina ejecucion!!\n\n\n=> Pulse una tecla... "`. |
| [47](abescrdir1.py#L47) | Termina la línea de salida. |
| [48](abescrdir1.py#L48) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |
| [49](abescrdir1.py#L49) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [50](abescrdir1.py#L50) | Muestra sin cambiar de línea `"\n\n=> El registro existe y se procede a capturar\n   los datos para su reescritura o modificacion =>\n\n"`. |
| [52](abescrdir1.py#L52) | Muestra sin cambiar de línea `" \n=> Entre la cedula del registro a escribir: "`. |
| [53](abescrdir1.py#L53) | Guarda `True` en `lecturaCorrecta`. |
| [54](abescrdir1.py#L54) | Intenta la operación que puede fallar. |
| [55](abescrdir1.py#L55) | Lee el siguiente dato y lo convierte a número para `c.cedula`. |
| [56](abescrdir1.py#L56) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [57](abescrdir1.py#L57) | Guarda `False` en `lecturaCorrecta`. |
| [58](abescrdir1.py#L58) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [59](abescrdir1.py#L59) | Muestra sin cambiar de línea `"    Nombre : "`. |
| [60](abescrdir1.py#L60) | Lee una línea completa para `c.nombre`. |
| [61](abescrdir1.py#L61) | Muestra sin cambiar de línea `"  Apellido : "`. |
| [62](abescrdir1.py#L62) | Lee una línea completa para `c.apellido`. |
| [63](abescrdir1.py#L63) | Muestra sin cambiar de línea `"    Sexo, M/F:  "`. |
| [64](abescrdir1.py#L64) | Guarda `True` en `lecturaCorrecta`. |
| [65](abescrdir1.py#L65) | Intenta la operación que puede fallar. |
| [66](abescrdir1.py#L66) | Lee el siguiente dato para `c.sexo`. |
| [67](abescrdir1.py#L67) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [68](abescrdir1.py#L68) | Guarda `False` en `lecturaCorrecta`. |
| [69](abescrdir1.py#L69) | Toma esta rama si `not lecturaCorrecta` se cumple. |
| [70](abescrdir1.py#L70) | Muestra sin cambiar de línea `"ERROR!!, pulse ENTER: "`. |
| [71](abescrdir1.py#L71) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |
| [73](abescrdir1.py#L73) | Ejecuta `flujo.seek(((numreg - 1) * 72), 0)` con los valores disponibles en este punto. |
| [75](abescrdir1.py#L75) | Ejecuta `escribirCedulado(flujo, c)` con los valores disponibles en este punto. |
| [76](abescrdir1.py#L76) | Muestra sin cambiar de línea `"\n\n=> OTRO REGISTRO A ESCRIBIR ?, S/N:  "`. |
| [77](abescrdir1.py#L77) | Guarda `True` en `lecturaCorrecta`. |
| [78](abescrdir1.py#L78) | Intenta la operación que puede fallar. |
| [79](abescrdir1.py#L79) | Lee el siguiente dato para `respuesta`. |
| [80](abescrdir1.py#L80) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [81](abescrdir1.py#L81) | Guarda `False` en `lecturaCorrecta`. |
| [82](abescrdir1.py#L82) | Toma esta rama si `not ((respuesta == 'S') or (respuesta == 's'))` se cumple. |
| [83](abescrdir1.py#L83) | Sale del ciclo o de la alternativa actual. |
| [84](abescrdir1.py#L84) | Toma esta rama si `flujo is not None` se cumple. |
| [85](abescrdir1.py#L85) | Ejecuta `flujo.close()` con los valores disponibles en este punto. |
| [86](abescrdir1.py#L86) | Muestra sin cambiar de línea `"\n\n"`. |
| [87](abescrdir1.py#L87) | Termina aquí la función y devuelve `0`. |
| [90](abescrdir1.py#L90) | Guarda `""` en `pendiente`. |

Líneas [92–98](abescrdir1.py#L92): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [99–106](abescrdir1.py#L99): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [107–116](abescrdir1.py#L107): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [117–123](abescrdir1.py#L117): `def leer_linea_consola():`. Las instrucciones se repiten en [vect9.py, desde la línea 135](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/vect9.py#L135); [leer la explicación línea por línea](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/EXPLICACIONES.md#vect9-l135).

<a id="abescrdir1-l124"></a>

| Línea | Qué hace |
|---:|---|
| [124](abescrdir1.py#L124) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [125](abescrdir1.py#L125) | Intenta la operación que puede fallar. |
| [126](abescrdir1.py#L126) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [127](abescrdir1.py#L127) | Define qué ocurre en la ruta `except OSError`. |
| [128](abescrdir1.py#L128) | Termina aquí la función y devuelve `None`. |

<a id="abescrdir1-l130"></a>

| Línea | Qué hace |
|---:|---|
| [130](abescrdir1.py#L130) | Define `escribirCedulado` con los parámetros `archivo, dato`. El cuerpo se ejecuta al invocarla. |
| [131](abescrdir1.py#L131) | Ejecuta `archivo.write(struct.pack("<Q30s30sc3x", dato.cedula, dato.nombre.encode("utf-8"), dato.apellido.encode("utf-8"), dato.sexo.encode("utf-8")))` con los valores disponibles en este punto. |

<a id="abescrdir1-l133"></a>

| Línea | Qué hace |
|---:|---|
| [133](abescrdir1.py#L133) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [134](abescrdir1.py#L134) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [abescrlect0.py](abescrlect0.py)

Sigue los datos desde el mensaje «ERROR ABRIENDO EL ARCHIVO DE TEXTO».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/abescrlect0.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="abescrlect0-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](abescrlect0.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](abescrlect0.py#L3) | Guarda `'F'` en `car`. |
| [4](abescrlect0.py#L4) | Guarda `None` en `escr_leer`. |
| [5](abescrlect0.py#L5) | Guarda `abrir_binario("arch3.dat", "r+")` en `escr_leer`. |
| [6](abescrlect0.py#L6) | Toma esta rama si `escr_leer is not None` se cumple. |
| [7](abescrlect0.py#L7) | Ejecuta `escr_leer.write(car.encode("latin-1"))` con los valores disponibles en este punto. |
| [9](abescrlect0.py#L9) | Ejecuta `escr_leer.seek(0, 0)` con los valores disponibles en este punto. |
| [11](abescrlect0.py#L11) | Guarda `escr_leer.read(1)` en `byteLeido1`. |
| [12](abescrlect0.py#L12) | Toma esta rama si `byteLeido1` se cumple. |
| [13](abescrlect0.py#L13) | Guarda `byteLeido1.decode("latin-1")` en `car`. |
| [15](abescrlect0.py#L15) | Imprime `f"\n{car}"`. |
| [17](abescrlect0.py#L17) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [18](abescrlect0.py#L18) | Muestra sin cambiar de línea `"\nERROR ABRIENDO EL ARCHIVO DE TEXTO\n"`. |
| [19](abescrlect0.py#L19) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |
| [20](abescrlect0.py#L20) | Toma esta rama si `escr_leer is not None` se cumple. |
| [21](abescrlect0.py#L21) | Ejecuta `escr_leer.close()` con los valores disponibles en este punto. |
| [22](abescrlect0.py#L22) | Termina aquí la función y devuelve `0`. |

<a id="abescrlect0-l24"></a>

| Línea | Qué hace |
|---:|---|
| [24](abescrlect0.py#L24) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [25](abescrlect0.py#L25) | Intenta la operación que puede fallar. |
| [26](abescrlect0.py#L26) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [27](abescrlect0.py#L27) | Define qué ocurre en la ruta `except OSError`. |
| [28](abescrlect0.py#L28) | Termina aquí la función y devuelve `None`. |

<a id="abescrlect0-l30"></a>

| Línea | Qué hace |
|---:|---|
| [30](abescrlect0.py#L30) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [31](abescrlect0.py#L31) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [abescrlect0a.py](abescrlect0a.py)

Sigue los datos desde el mensaje «ERROR ABRIENDO EL ARCHIVO DE TEXTO».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/abescrlect0a.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="abescrlect0a-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](abescrlect0a.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](abescrlect0a.py#L3) | Guarda `"Archivos binarios solo como texto."` en `texto`. |
| [4](abescrlect0a.py#L4) | Guarda `""` en `cad`. |
| [5](abescrlect0a.py#L5) | Guarda `None` en `escr_leer`. |
| [6](abescrlect0a.py#L6) | Guarda `abrir_binario("arch4.bin", "r+")` en `escr_leer`. |
| [7](abescrlect0a.py#L7) | Toma esta rama si `escr_leer is not None` se cumple. |
| [8](abescrlect0a.py#L8) | Ejecuta `escr_leer.write(texto.encode("utf-8")[:35].ljust(35, b"\0"))` con los valores disponibles en este punto. |
| [9](abescrlect0a.py#L9) | Ejecuta `escr_leer.seek(0, 0)` con los valores disponibles en este punto. |
| [10](abescrlect0a.py#L10) | Guarda `escr_leer.read(35)` en `bloque1`. |
| [11](abescrlect0a.py#L11) | Toma esta rama si `len(bloque1) == 35` se cumple. |
| [12](abescrlect0a.py#L12) | Guarda `bloque1.split(b"\0", 1)[0].decode("utf-8")` en `cad`. |
| [13](abescrlect0a.py#L13) | Imprime `f"{cad}"`. |
| [14](abescrlect0a.py#L14) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [15](abescrlect0a.py#L15) | Muestra sin cambiar de línea `"\nERROR ABRIENDO EL ARCHIVO DE TEXTO\n"`. |
| [16](abescrlect0a.py#L16) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |
| [17](abescrlect0a.py#L17) | Toma esta rama si `escr_leer is not None` se cumple. |
| [18](abescrlect0a.py#L18) | Ejecuta `escr_leer.close()` con los valores disponibles en este punto. |
| [19](abescrlect0a.py#L19) | Termina aquí la función y devuelve `0`. |

<a id="abescrlect0a-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](abescrlect0a.py#L21) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [22](abescrlect0a.py#L22) | Intenta la operación que puede fallar. |
| [23](abescrlect0a.py#L23) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [24](abescrlect0a.py#L24) | Define qué ocurre en la ruta `except OSError`. |
| [25](abescrlect0a.py#L25) | Termina aquí la función y devuelve `None`. |

<a id="abescrlect0a-l27"></a>

| Línea | Qué hace |
|---:|---|
| [27](abescrlect0a.py#L27) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [28](abescrlect0a.py#L28) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [abescrlect0b.py](abescrlect0b.py)

Sigue los datos desde el mensaje «ERROR ABRIENDO EL ARCHIVO DE TEXTO».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/abescrlect0b.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="abescrlect0b-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](abescrlect0b.py#L2) | Carga `import struct` para usar sus funciones o tipos en este archivo. |

<a id="abescrlect0b-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](abescrlect0b.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](abescrlect0b.py#L5) | Guarda `123.456` en `num`. |
| [6](abescrlect0b.py#L6) | Guarda `0.0` en `x`. |
| [7](abescrlect0b.py#L7) | Guarda `None` en `escr_leer`. |
| [8](abescrlect0b.py#L8) | Guarda `abrir_binario("arch4.bin", "r+")` en `escr_leer`. |
| [9](abescrlect0b.py#L9) | Toma esta rama si `escr_leer is not None` se cumple. |
| [10](abescrlect0b.py#L10) | Ejecuta `escr_leer.write(struct.pack("<d", num))` con los valores disponibles en este punto. |
| [11](abescrlect0b.py#L11) | Ejecuta `escr_leer.seek(0, 0)` con los valores disponibles en este punto. |
| [12](abescrlect0b.py#L12) | Guarda `escr_leer.read(8)` en `bloque1`. |
| [13](abescrlect0b.py#L13) | Toma esta rama si `len(bloque1) == 8` se cumple. |
| [14](abescrlect0b.py#L14) | Guarda `struct.unpack("<d", bloque1)[0]` en `x`. |
| [15](abescrlect0b.py#L15) | Imprime `f"{x:.6g}"`. |
| [16](abescrlect0b.py#L16) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [17](abescrlect0b.py#L17) | Muestra sin cambiar de línea `"\nERROR ABRIENDO EL ARCHIVO DE TEXTO\n"`. |
| [18](abescrlect0b.py#L18) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |
| [19](abescrlect0b.py#L19) | Toma esta rama si `escr_leer is not None` se cumple. |
| [20](abescrlect0b.py#L20) | Ejecuta `escr_leer.close()` con los valores disponibles en este punto. |
| [21](abescrlect0b.py#L21) | Termina aquí la función y devuelve `0`. |

<a id="abescrlect0b-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](abescrlect0b.py#L23) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [24](abescrlect0b.py#L24) | Intenta la operación que puede fallar. |
| [25](abescrlect0b.py#L25) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [26](abescrlect0b.py#L26) | Define qué ocurre en la ruta `except OSError`. |
| [27](abescrlect0b.py#L27) | Termina aquí la función y devuelve `None`. |

<a id="abescrlect0b-l29"></a>

| Línea | Qué hace |
|---:|---|
| [29](abescrlect0b.py#L29) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [30](abescrlect0b.py#L30) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [abescrsec1.py](abescrsec1.py)

Sigue los datos desde el mensaje «> ESCRITURA DE REGISTROS EN EL ARCHIVO BINARIO ced.bi» hasta «¿ OTRO REGISTRO A PROCESAR ? S/N».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/abescrsec1.cpp).

**Prueba:** comparación con C++. Entrada: `11 ↵ Sol ↵ Paz ↵ F N`.

<a id="abescrsec1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](abescrsec1.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](abescrsec1.py#L3) | Carga `import struct` para usar sus funciones o tipos en este archivo. |
| [4](abescrsec1.py#L4) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [6](abescrsec1.py#L6) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="abescrsec1-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](abescrsec1.py#L7) | Define `class Cedulado`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](abescrsec1.py#L8) | Guarda `0` en `int`. |
| [9](abescrsec1.py#L9) | Guarda `""` en `str`. |
| [10](abescrsec1.py#L10) | Guarda `""` en `str`. |
| [11](abescrsec1.py#L11) | Guarda `""` en `str`. |

<a id="abescrsec1-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](abescrsec1.py#L13) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](abescrsec1.py#L14) | Guarda `""` en `respuesta`. |
| [15](abescrsec1.py#L15) | Imprime `f"\n\n=> ESCRITURA DE REGISTROS EN EL ARCHIVO BINARIO ced.bin \n\n=> El Tamano del registro es {72} bytes "`. |
| [16](abescrsec1.py#L16) | Guarda `None` en `Escritura`. |
| [17](abescrsec1.py#L17) | Guarda `abrir_binario("ced.bin", "w")` en `Escritura`. |
| [19](abescrsec1.py#L19) | Toma esta rama si `Escritura is None` se cumple. |
| [20](abescrsec1.py#L20) | Muestra sin cambiar de línea `"\n=> ERROR !, Archivo no exite, termina el proceso\n\n=> Pulse una tecla para continuar... "`. |
| [21](abescrsec1.py#L21) | Muestra sin cambiar de línea `"\n\n"`. |
| [22](abescrsec1.py#L22) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |
| [23](abescrsec1.py#L23) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [25](abescrsec1.py#L25) | Guarda `Cedulado()` en `c1`. |
| [26](abescrsec1.py#L26) | Repite el bloque mientras `True` se cumple. |
| [28](abescrsec1.py#L28) | Muestra sin cambiar de línea `"\nCEDULA: "`. |
| [29](abescrsec1.py#L29) | Lee el siguiente dato y lo convierte a número para `c1.cedula`. |
| [30](abescrsec1.py#L30) | Muestra sin cambiar de línea `"\nNOMBRE: "`. |
| [31](abescrsec1.py#L31) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [32](abescrsec1.py#L32) | Lee una línea completa para `c1.nombre`. |
| [33](abescrsec1.py#L33) | Muestra sin cambiar de línea `"\nAPELLIDO: "`. |
| [34](abescrsec1.py#L34) | Lee una línea completa para `c1.apellido`. |
| [35](abescrsec1.py#L35) | Muestra sin cambiar de línea `"\nSEXO [M/F]:  "`. |
| [36](abescrsec1.py#L36) | Lee el siguiente dato para `c1.sexo`. |
| [38](abescrsec1.py#L38) | Ejecuta `escribirCedulado(Escritura, c1)` con los valores disponibles en este punto. |
| [39](abescrsec1.py#L39) | Muestra sin cambiar de línea `"\n\n ¿ OTRO REGISTRO A PROCESAR ? S/N:  "`. |
| [40](abescrsec1.py#L40) | Lee el siguiente dato para `respuesta`. |
| [41](abescrsec1.py#L41) | Toma esta rama si `not ((respuesta == 'S') or (respuesta == 's'))` se cumple. |
| [42](abescrsec1.py#L42) | Sale del ciclo o de la alternativa actual. |
| [44](abescrsec1.py#L44) | Toma esta rama si `Escritura is not None` se cumple. |
| [45](abescrsec1.py#L45) | Ejecuta `Escritura.close()` con los valores disponibles en este punto. |
| [47](abescrsec1.py#L47) | Termina aquí la función y devuelve `0`. |
| [50](abescrsec1.py#L50) | Guarda `""` en `pendiente`. |

Líneas [52–58](abescrsec1.py#L52): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [59–66](abescrsec1.py#L59): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [67–76](abescrsec1.py#L67): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [77–83](abescrsec1.py#L77): `def leer_linea_consola():`. Las instrucciones se repiten en [vect9.py, desde la línea 135](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/vect9.py#L135); [leer la explicación línea por línea](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/EXPLICACIONES.md#vect9-l135).

<a id="abescrsec1-l84"></a>

| Línea | Qué hace |
|---:|---|
| [84](abescrsec1.py#L84) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [85](abescrsec1.py#L85) | Intenta la operación que puede fallar. |
| [86](abescrsec1.py#L86) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [87](abescrsec1.py#L87) | Define qué ocurre en la ruta `except OSError`. |
| [88](abescrsec1.py#L88) | Termina aquí la función y devuelve `None`. |

<a id="abescrsec1-l90"></a>

| Línea | Qué hace |
|---:|---|
| [90](abescrsec1.py#L90) | Define `escribirCedulado` con los parámetros `archivo, dato`. El cuerpo se ejecuta al invocarla. |
| [91](abescrsec1.py#L91) | Ejecuta `archivo.write(struct.pack("<Q30s30sc3x", dato.cedula, dato.nombre.encode("utf-8"), dato.apellido.encode("utf-8"), dato.sexo.encode("utf-8")))` con los valores disponibles en este punto. |

<a id="abescrsec1-l93"></a>

| Línea | Qué hace |
|---:|---|
| [93](abescrsec1.py#L93) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [94](abescrsec1.py#L94) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [ablectdir1.py](ablectdir1.py)

Sigue los datos desde el mensaje «LECTURA DIRECTA DE ced.da» hasta «> OTRO REGISTRO A PROCESAR ?, S/N».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/ablectdir1.cpp).

**Prueba:** comparación con C++. Entrada: `1 N`.

<a id="ablectdir1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ablectdir1.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](ablectdir1.py#L3) | Carga `import struct` para usar sus funciones o tipos en este archivo. |
| [4](ablectdir1.py#L4) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [6](ablectdir1.py#L6) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="ablectdir1-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](ablectdir1.py#L7) | Define `class Cedulado`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](ablectdir1.py#L8) | Guarda `0` en `int`. |
| [9](ablectdir1.py#L9) | Guarda `""` en `str`. |
| [10](ablectdir1.py#L10) | Guarda `""` en `str`. |
| [11](ablectdir1.py#L11) | Guarda `""` en `str`. |
| [13](ablectdir1.py#L13) | Guarda `0` en `posicion`. |

<a id="ablectdir1-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](ablectdir1.py#L15) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](ablectdir1.py#L16) | Guarda `True` en `lecturaCorrecta`. |
| [17](ablectdir1.py#L17) | Imprime `"\n LECTURA DIRECTA DE ced.dat"`. |
| [19](ablectdir1.py#L19) | Guarda `None` en `Lectura`. |
| [20](ablectdir1.py#L20) | Guarda `abrir_binario("ced.bin", "r")` en `Lectura`. |
| [21](ablectdir1.py#L21) | Guarda `False` en `finLectura`. |
| [22](ablectdir1.py#L22) | Toma esta rama si `Lectura is None` se cumple. |
| [23](ablectdir1.py#L23) | Imprime `"ERROR!, Archivo no existe, termina proceso, Pulse ENTER"`. |
| [24](ablectdir1.py#L24) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |
| [25](ablectdir1.py#L25) | Guarda `0` en `longarchivo`. |
| [26](ablectdir1.py#L26) | Ejecuta `Lectura.seek(0, 2)` con los valores disponibles en este punto. |
| [28](ablectdir1.py#L28) | Guarda `Lectura.tell()` en `longarchivo`. |
| [29](ablectdir1.py#L29) | Ejecuta `Lectura.seek(0, 0)` con los valores disponibles en este punto. |
| [31](ablectdir1.py#L31) | Imprime `f"\n\n=> El Tamano del archivo a leer es de: {longarchivo} bytes\n\n\n=> El total actual de registros es …`. |
| [33](ablectdir1.py#L33) | Guarda `""` en `respuesta`. |
| [34](ablectdir1.py#L34) | Guarda `0` en `numreg`. |
| [35](ablectdir1.py#L35) | Repite el bloque mientras `True` se cumple. |
| [37](ablectdir1.py#L37) | Muestra sin cambiar de línea `" \n\n=> Entre el numero del registro a leer: "`. |
| [38](ablectdir1.py#L38) | Guarda `True` en `lecturaCorrecta`. |
| [39](ablectdir1.py#L39) | Intenta la operación que puede fallar. |
| [40](ablectdir1.py#L40) | Lee el siguiente dato y lo convierte a número para `numreg`. |
| [41](ablectdir1.py#L41) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [42](ablectdir1.py#L42) | Guarda `False` en `lecturaCorrecta`. |
| [44](ablectdir1.py#L44) | Toma esta rama si `numreg <= 0) or (not lecturaCorrecta` se cumple. |
| [45](ablectdir1.py#L45) | Muestra sin cambiar de línea `"\n\n=> Error en el dato, Termina ejecucion!!\n\n\n=> Pulse una tecla... "`. |
| [46](ablectdir1.py#L46) | Termina la línea de salida. |
| [47](ablectdir1.py#L47) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |
| [48](ablectdir1.py#L48) | Toma esta rama si `numreg > int(longarchivo / 72)` se cumple. |
| [49](ablectdir1.py#L49) | Muestra sin cambiar de línea `"\n\n=> Error en el dato, Termina ejecucion!!\n\n\n=> Pulse una tecla... "`. |
| [50](ablectdir1.py#L50) | Termina la línea de salida. |
| [51](ablectdir1.py#L51) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |
| [52](ablectdir1.py#L52) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [53](ablectdir1.py#L53) | El bloque no necesita otra operación. |
| [56](ablectdir1.py#L56) | Ejecuta `Lectura.seek((numreg - 1) * 72, 0)` con los valores disponibles en este punto. |
| [58](ablectdir1.py#L58) | Guarda `Cedulado()` en `c`. |
| [59](ablectdir1.py#L59) | Toma esta rama si `int(Lectura.tell()) < longarchivo` se cumple. |
| [61](ablectdir1.py#L61) | Guarda `leerCedulado(Lectura)` en `registroLeido0`. |
| [62](ablectdir1.py#L62) | Guarda `registroLeido0 is None` en `finLectura`. |
| [63](ablectdir1.py#L63) | Toma esta rama si `registroLeido0 is not None` se cumple. |
| [64](ablectdir1.py#L64) | Guarda `registroLeido0` en `c`. |
| [66](ablectdir1.py#L66) | Imprime `f"\n  Cedula: {c.cedula}\n  Nombre: {c.nombre}\nApellido: {c.apellido}\n    Sexo: {c.sexo}"`. |
| [67](ablectdir1.py#L67) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [68](ablectdir1.py#L68) | Muestra sin cambiar de línea `"\nNo mas registro, voy a terminar"`. |
| [69](ablectdir1.py#L69) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |
| [70](ablectdir1.py#L70) | Muestra sin cambiar de línea `"\n\n=> OTRO REGISTRO A PROCESAR ?, S/N:  "`. |
| [71](ablectdir1.py#L71) | Guarda `True` en `lecturaCorrecta`. |
| [72](ablectdir1.py#L72) | Intenta la operación que puede fallar. |
| [73](ablectdir1.py#L73) | Lee el siguiente dato para `respuesta`. |
| [74](ablectdir1.py#L74) | Define qué ocurre en la ruta `except (EOFError, StopIteration, ValueError)`. |
| [75](ablectdir1.py#L75) | Guarda `False` en `lecturaCorrecta`. |
| [76](ablectdir1.py#L76) | Toma esta rama si `not (((not (finLectura)) and (respuesta == 'S')) or (respuesta == 's'))` se cumple. |
| [77](ablectdir1.py#L77) | Sale del ciclo o de la alternativa actual. |
| [78](ablectdir1.py#L78) | Toma esta rama si `Lectura is not None` se cumple. |
| [79](ablectdir1.py#L79) | Ejecuta `Lectura.close()` con los valores disponibles en este punto. |
| [80](ablectdir1.py#L80) | Termina aquí la función y devuelve `0`. |
| [83](ablectdir1.py#L83) | Guarda `""` en `pendiente`. |

Líneas [85–91](ablectdir1.py#L85): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [92–99](ablectdir1.py#L92): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [100–110](ablectdir1.py#L100): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

<a id="ablectdir1-l111"></a>

| Línea | Qué hace |
|---:|---|
| [111](ablectdir1.py#L111) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [112](ablectdir1.py#L112) | Intenta la operación que puede fallar. |
| [113](ablectdir1.py#L113) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [114](ablectdir1.py#L114) | Define qué ocurre en la ruta `except OSError`. |
| [115](ablectdir1.py#L115) | Termina aquí la función y devuelve `None`. |

<a id="ablectdir1-l117"></a>

| Línea | Qué hace |
|---:|---|
| [117](ablectdir1.py#L117) | Define `leerCedulado` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [118](ablectdir1.py#L118) | Guarda `archivo.read(72) if archivo is not None else b""` en `bloque`. |
| [119](ablectdir1.py#L119) | Toma esta rama si `len(bloque) != 72` se cumple. |
| [120](ablectdir1.py#L120) | Termina aquí la función y devuelve `None`. |
| [121](ablectdir1.py#L121) | Guarda `Cedulado()` en `dato`. |
| [122](ablectdir1.py#L122) | Guarda `struct.unpack("<Q30s30sc3x", bloque)` en `campos`. |
| [123](ablectdir1.py#L123) | Guarda `campos[0]` en `dato.cedula`. |
| [124](ablectdir1.py#L124) | Guarda `campos[1].split(b"\0", 1)[0].decode("utf-8", errors="replace")` en `dato.nombre`. |
| [125](ablectdir1.py#L125) | Guarda `campos[2].split(b"\0", 1)[0].decode("utf-8", errors="replace")` en `dato.apellido`. |
| [126](ablectdir1.py#L126) | Guarda `campos[3].split(b"\0", 1)[0].decode("utf-8", errors="replace")` en `dato.sexo`. |
| [127](ablectdir1.py#L127) | Termina aquí la función y devuelve `dato`. |

<a id="ablectdir1-l129"></a>

| Línea | Qué hace |
|---:|---|
| [129](ablectdir1.py#L129) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [130](ablectdir1.py#L130) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [ablectsec1.py](ablectsec1.py)

Sigue los datos desde el mensaje «LECTURA SECUENCIAL DE ARCHIVO BINARIO» hasta «Apellido».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/ablectsec1.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ablectsec1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ablectsec1.py#L2) | Carga `import struct` para usar sus funciones o tipos en este archivo. |
| [3](ablectsec1.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](ablectsec1.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="ablectsec1-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](ablectsec1.py#L6) | Define `class Cedulado`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](ablectsec1.py#L7) | Guarda `0` en `int`. |
| [8](ablectsec1.py#L8) | Guarda `""` en `str`. |
| [9](ablectsec1.py#L9) | Guarda `""` en `str`. |
| [10](ablectsec1.py#L10) | Guarda `""` en `str`. |

<a id="ablectsec1-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](ablectsec1.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](ablectsec1.py#L13) | Muestra sin cambiar de línea `"\n LECTURA SECUENCIAL DE ARCHIVO BINARIO\n\n"`. |
| [14](ablectsec1.py#L14) | Guarda `None` en `Lectura`. |
| [15](ablectsec1.py#L15) | Guarda `abrir_binario("ced.bin", "r")` en `Lectura`. |
| [16](ablectsec1.py#L16) | Guarda `False` en `finLectura`. |
| [17](ablectsec1.py#L17) | Toma esta rama si `Lectura is None` se cumple. |
| [18](ablectsec1.py#L18) | Muestra sin cambiar de línea `"\n=> ERROR !, Archivo no exite, termina el proceso\n\n=> Pulse una tecla para continuar... "`. |
| [19](ablectsec1.py#L19) | Muestra sin cambiar de línea `"\n\n"`. |
| [20](ablectsec1.py#L20) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |
| [21](ablectsec1.py#L21) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [23](ablectsec1.py#L23) | Guarda `Cedulado()` en `c1`. |
| [24](ablectsec1.py#L24) | Guarda `leerCedulado(Lectura)` en `registroLeido0`. |
| [25](ablectsec1.py#L25) | Guarda `registroLeido0 is None` en `finLectura`. |
| [26](ablectsec1.py#L26) | Toma esta rama si `registroLeido0 is not None` se cumple. |
| [27](ablectsec1.py#L27) | Guarda `registroLeido0` en `c1`. |
| [29](ablectsec1.py#L29) | Repite el bloque mientras `not finLectura` se cumple. |
| [31](ablectsec1.py#L31) | Imprime `f" Cedula No.: {c1.cedula}"`. |
| [32](ablectsec1.py#L32) | Imprime `f"     Nombre: {c1.nombre}"`. |
| [33](ablectsec1.py#L33) | Imprime `f"   Apellido: {c1.apellido}"`. |
| [34](ablectsec1.py#L34) | Imprime `f"       Sexo: {c1.sexo}"`. |
| [35](ablectsec1.py#L35) | Imprime `"-------------------------------------"`. |
| [37](ablectsec1.py#L37) | Guarda `leerCedulado(Lectura)` en `registroLeido1`. |
| [38](ablectsec1.py#L38) | Guarda `registroLeido1 is None` en `finLectura`. |
| [39](ablectsec1.py#L39) | Toma esta rama si `registroLeido1 is not None` se cumple. |
| [40](ablectsec1.py#L40) | Guarda `registroLeido1` en `c1`. |
| [43](ablectsec1.py#L43) | Toma esta rama si `Lectura is not None` se cumple. |
| [44](ablectsec1.py#L44) | Ejecuta `Lectura.close()` con los valores disponibles en este punto. |
| [45](ablectsec1.py#L45) | Termina aquí la función y devuelve `0`. |

<a id="ablectsec1-l47"></a>

| Línea | Qué hace |
|---:|---|
| [47](ablectsec1.py#L47) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [48](ablectsec1.py#L48) | Intenta la operación que puede fallar. |
| [49](ablectsec1.py#L49) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [50](ablectsec1.py#L50) | Define qué ocurre en la ruta `except OSError`. |
| [51](ablectsec1.py#L51) | Termina aquí la función y devuelve `None`. |

Líneas [53–64](ablectsec1.py#L53): `def leerCedulado(archivo):`. Las instrucciones se repiten en [ablectdir1.py, desde la línea 117](ablectdir1.py#L117); [leer la explicación línea por línea](EXPLICACIONES.md#ablectdir1-l117).

<a id="ablectsec1-l65"></a>

| Línea | Qué hace |
|---:|---|
| [65](ablectsec1.py#L65) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [66](ablectsec1.py#L66) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [asescr0.py](asescr0.py)

Práctica asescr0: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asescr0.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="asescr0-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](asescr0.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](asescr0.py#L3) | Guarda `abrir_w("fff.dat")` en `escribir`. |
| [4](asescr0.py#L4) | Ejecuta `escribir.write("\nEscritura de archivo de texto\n")` con los valores disponibles en este punto. |
| [5](asescr0.py#L5) | Ejecuta `escribir.write("\nUsando los recursos de fstream\n")` con los valores disponibles en este punto. |
| [6](asescr0.py#L6) | Toma esta rama si `escribir is not None` se cumple. |
| [7](asescr0.py#L7) | Ejecuta `escribir.close()` con los valores disponibles en este punto. |
| [8](asescr0.py#L8) | Termina aquí la función y devuelve `0`. |

<a id="asescr0-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](asescr0.py#L10) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [11](asescr0.py#L11) | Intenta la operación que puede fallar. |
| [12](asescr0.py#L12) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [13](asescr0.py#L13) | Define qué ocurre en la ruta `except OSError`. |
| [14](asescr0.py#L14) | Termina aquí la función y devuelve `None`. |

<a id="asescr0-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](asescr0.py#L16) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [17](asescr0.py#L17) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [asescr0a.py](asescr0a.py)

Demuestra la creación exclusiva de un archivo: si ya existe, no se reemplaza.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asescr0a.cpp).

**Prueba:** comprobación de la adaptación; sin datos por teclado.

<a id="asescr0a-l1"></a>

| Línea | Qué hace |
|---:|---|
| [3](asescr0a.py#L3) | Intenta la operación que puede fallar. |
| [4](asescr0a.py#L4) | Abre el recurso con `with open("arch1.dat", "x", encoding="utf-8") as archivo` y asegura su cierre al salir del bloque. |
| [5](asescr0a.py#L5) | Ejecuta `archivo.write("\nEscritura de archivo de texto\n")` con los valores disponibles en este punto. |
| [6](asescr0a.py#L6) | Define qué ocurre en la ruta `except FileExistsError`. |
| [7](asescr0a.py#L7) | El bloque no necesita otra operación. |

## [asescr0b.py](asescr0b.py)

Escribe diez valores de ancho cinco al inicio de un archivo existente sin borrar los bytes siguientes.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asescr0b.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="asescr0b-l1"></a>

| Línea | Qué hace |
|---:|---|
| [3](asescr0b.py#L3) | Carga `from pathlib import Path` para usar sus funciones o tipos en este archivo. |
| [5](asescr0b.py#L5) | Guarda `Path("salida.dat")` en `ruta`. |
| [6](asescr0b.py#L6) | Toma esta rama si `ruta.exists()` se cumple. |
| [7](asescr0b.py#L7) | Abre el recurso con `with ruta.open("r+b") as archivo` y asegura su cierre al salir del bloque. |
| [8](asescr0b.py#L8) | Guarda `[5.5] * 10` en `numeros`. |
| [9](asescr0b.py#L9) | Toma un elemento por vuelta según `for k, numero in enumerate(numeros)`. |
| [10](asescr0b.py#L10) | Ejecuta `archivo.write(f"{numero + 1.5 * k:5.2g}".encode("ascii"))` con los valores disponibles en este punto. |
| [11](asescr0b.py#L11) | Imprime `"\nEL ARCHIVO salida.dat YA ESTA CREADO...\n\nPUEDES VER SU CONTENIDO CON type salida.dat\n"`. |

## [asescr1.py](asescr1.py)

Crea un archivo de registros si el nombre está disponible; un archivo anterior se conserva.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asescr1.cpp).

**Prueba:** comprobación de la adaptación. Entrada: `grupo.txt ↵ 1 ↵ Ana ↵ Ruiz ↵ 9 ↵ N`.

<a id="asescr1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asescr1.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [4](asescr1.py#L4) | Guarda `""` en `matricula`. |
| [5](asescr1.py#L5) | Guarda `""` en `nombre`. |
| [6](asescr1.py#L6) | Guarda `""` en `apellido`. |
| [7](asescr1.py#L7) | Guarda `""` en `indice`. |

<a id="asescr1-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](asescr1.py#L9) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](asescr1.py#L10) | Guarda `""` en `NombreDeArchivo`. |
| [12](asescr1.py#L12) | Imprime `"\n CREACION DE ARCHIVO DE TEXTO"`. |
| [13](asescr1.py#L13) | Muestra sin cambiar de línea `"\n  Entre el nombre del archivo:  "`. |
| [14](asescr1.py#L14) | Lee el siguiente dato para `NombreDeArchivo`. |
| [15](asescr1.py#L15) | Guarda `crear_archivo(NombreDeArchivo)` en `Escritura`. |
| [16](asescr1.py#L16) | Toma esta rama si `Escritura is None` se cumple. |
| [17](asescr1.py#L17) | Muestra sin cambiar de línea `"\n ERROR! NO SE PUDO ABRIR EL ARCHIVO, SE ABORTA EL PROCESO\n\nPulse ENTER para continuar "`. |
| [18](asescr1.py#L18) | Interrumpe esta ruta de ejecución con `SystemExit(0)`. |
| [19](asescr1.py#L19) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [20](asescr1.py#L20) | Imprime `"\nEL ARCHIVO SE ABRIO EXITOSAMENTE\nSE PROCEDE A CAPTURAR LA INFORMACION PARA SU ESCRITURA"`. |
| [21](asescr1.py#L21) | Guarda `""` en `resp`. |
| [22](asescr1.py#L22) | Repite el bloque mientras `True` se cumple. |
| [23](asescr1.py#L23) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [24](asescr1.py#L24) | Muestra sin cambiar de línea `"\nMATRICULA: "`. |
| [25](asescr1.py#L25) | Lee una línea completa para `matricula`. |
| [26](asescr1.py#L26) | Muestra sin cambiar de línea `"\nNOMBRE: "`. |
| [27](asescr1.py#L27) | Lee una línea completa para `nombre`. |
| [28](asescr1.py#L28) | Muestra sin cambiar de línea `"\nAPELLIDO: "`. |
| [29](asescr1.py#L29) | Lee una línea completa para `apellido`. |
| [30](asescr1.py#L30) | Muestra sin cambiar de línea `"\nINDICE [1.0-10.0]):  "`. |
| [31](asescr1.py#L31) | Lee una línea completa para `indice`. |
| [35](asescr1.py#L35) | Ejecuta `Escritura.write(f"{matricula} {nombre} {apellido} {indice}\n")` con los valores disponibles en este punto. |
| [36](asescr1.py#L36) | Muestra sin cambiar de línea `"\n\n ¿ OTRO REGISTRO A PROCESAR ? S/N:  "`. |
| [37](asescr1.py#L37) | Lee el siguiente dato para `resp`. |
| [38](asescr1.py#L38) | Toma esta rama si `not ((resp == 'S') or (resp == 's'))` se cumple. |
| [39](asescr1.py#L39) | Sale del ciclo o de la alternativa actual. |
| [41](asescr1.py#L41) | Toma esta rama si `Escritura is not None` se cumple. |
| [42](asescr1.py#L42) | Ejecuta `Escritura.close()` con los valores disponibles en este punto. |
| [43](asescr1.py#L43) | Imprime `f"\n\nREGISTROS ESCRITOS EXITOSAMENTE, VERIFIQUE CON\ntype {NombreDeArchivo}\n"`. |
| [44](asescr1.py#L44) | Termina aquí la función y devuelve `0`. |
| [47](asescr1.py#L47) | Guarda `""` en `pendiente`. |

Líneas [49–55](asescr1.py#L49): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [56–63](asescr1.py#L56): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [64–73](asescr1.py#L64): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [74–80](asescr1.py#L74): `def leer_linea_consola():`. Las instrucciones se repiten en [vect9.py, desde la línea 135](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/vect9.py#L135); [leer la explicación línea por línea](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/EXPLICACIONES.md#vect9-l135).

<a id="asescr1-l81"></a>

| Línea | Qué hace |
|---:|---|
| [81](asescr1.py#L81) | Define `crear_archivo` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [82](asescr1.py#L82) | Intenta la operación que puede fallar. |
| [83](asescr1.py#L83) | Termina aquí la función y devuelve `open(nombre, "x", encoding="utf-8")`. |
| [84](asescr1.py#L84) | Define qué ocurre en la ruta `except OSError`. |
| [85](asescr1.py#L85) | Termina aquí la función y devuelve `None`. |

<a id="asescr1-l87"></a>

| Línea | Qué hace |
|---:|---|
| [87](asescr1.py#L87) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [88](asescr1.py#L88) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [asescrlect0.py](asescrlect0.py)

Práctica asescrlect0: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asescrlect0.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="asescrlect0-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asescrlect0.py#L2) | Carga `import os` para usar sus funciones o tipos en este archivo. |
| [4](asescrlect0.py#L4) | Guarda `""` en `linea`. |

<a id="asescrlect0-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](asescrlect0.py#L6) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](asescrlect0.py#L8) | Guarda `"Hotel Estudiantes"` en `nombre`. |
| [9](asescrlect0.py#L9) | Guarda `103` en `hab`. |
| [10](asescrlect0.py#L10) | Guarda `265.09` en `precio`. |
| [12](asescrlect0.py#L12) | Guarda `abrir_a("Hoteles.txt")` en `escritor`. |
| [13](asescrlect0.py#L13) | Toma esta rama si `escritor is None` se cumple. |
| [14](asescrlect0.py#L14) | Imprime `"\nError !! "`. |
| [15](asescrlect0.py#L15) | Interrumpe esta ruta de ejecución con `SystemExit(0)`. |
| [16](asescrlect0.py#L16) | Ejecuta `escritor.write(f"{nombre} {hab} {precio:.6g}\n")` con los valores disponibles en este punto. |
| [17](asescrlect0.py#L17) | Toma esta rama si `escritor is not None` se cumple. |
| [18](asescrlect0.py#L18) | Ejecuta `escritor.close()` con los valores disponibles en este punto. |
| [20](asescrlect0.py#L20) | Guarda `abrir_r("Hoteles.txt")` en `lector`. |
| [21](asescrlect0.py#L21) | Toma esta rama si `lector is None` se cumple. |
| [22](asescrlect0.py#L22) | Imprime `"\nError !! "`. |
| [23](asescrlect0.py#L23) | Interrumpe esta ruta de ejecución con `SystemExit(0)`. |
| [25](asescrlect0.py#L25) | Repite el bloque mientras `not (lector is None or lector.tell() == os.fstat(lector.fileno()).st_size)` se cumple. |
| [26](asescrlect0.py#L26) | Lee una línea completa para `linea`. |
| [27](asescrlect0.py#L27) | Muestra sin cambiar de línea `f"\n{linea}"`. |
| [28](asescrlect0.py#L28) | Toma esta rama si `lector is not None` se cumple. |
| [29](asescrlect0.py#L29) | Ejecuta `lector.close()` con los valores disponibles en este punto. |
| [30](asescrlect0.py#L30) | Imprime `"\n"`. |
| [31](asescrlect0.py#L31) | Termina aquí la función y devuelve `0`. |

<a id="asescrlect0-l33"></a>

| Línea | Qué hace |
|---:|---|
| [33](asescrlect0.py#L33) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [34](asescrlect0.py#L34) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [35](asescrlect0.py#L35) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

<a id="asescrlect0-l37"></a>

| Línea | Qué hace |
|---:|---|
| [37](asescrlect0.py#L37) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [38](asescrlect0.py#L38) | Intenta la operación que puede fallar. |
| [39](asescrlect0.py#L39) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [40](asescrlect0.py#L40) | Define qué ocurre en la ruta `except OSError`. |
| [41](asescrlect0.py#L41) | Termina aquí la función y devuelve `None`. |

<a id="asescrlect0-l43"></a>

| Línea | Qué hace |
|---:|---|
| [43](asescrlect0.py#L43) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [44](asescrlect0.py#L44) | Intenta la operación que puede fallar. |
| [45](asescrlect0.py#L45) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [46](asescrlect0.py#L46) | Define qué ocurre en la ruta `except OSError`. |
| [47](asescrlect0.py#L47) | Termina aquí la función y devuelve `None`. |

<a id="asescrlect0-l49"></a>

| Línea | Qué hace |
|---:|---|
| [49](asescrlect0.py#L49) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [50](asescrlect0.py#L50) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [asleer0a.py](asleer0a.py)

Práctica asleer0a: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asleer0a.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="asleer0a-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asleer0a.py#L2) | Carga `import os` para usar sus funciones o tipos en este archivo. |

<a id="asleer0a-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](asleer0a.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](asleer0a.py#L5) | Guarda `""` en `palabra`. |
| [6](asleer0a.py#L6) | Guarda `abrir_r("fff.dat")` en `leer`. |
| [7](asleer0a.py#L7) | Repite el bloque mientras `not (leer is None or leer.tell() == os.fstat(leer.fileno()).st_size)` se cumple. |
| [8](asleer0a.py#L8) | Guarda `palabra_archivo(leer)` en `palabra`. |
| [10](asleer0a.py#L10) | Imprime `f"{palabra}"`. |
| [12](asleer0a.py#L12) | Toma esta rama si `leer is not None` se cumple. |
| [13](asleer0a.py#L13) | Ejecuta `leer.close()` con los valores disponibles en este punto. |
| [14](asleer0a.py#L14) | Termina aquí la función y devuelve `0`. |

Líneas [16–30](asleer0a.py#L16): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../ExamenFinal/AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l437).

<a id="asleer0a-l31"></a>

| Línea | Qué hace |
|---:|---|
| [31](asleer0a.py#L31) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [32](asleer0a.py#L32) | Intenta la operación que puede fallar. |
| [33](asleer0a.py#L33) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [34](asleer0a.py#L34) | Define qué ocurre en la ruta `except OSError`. |
| [35](asleer0a.py#L35) | Termina aquí la función y devuelve `None`. |

<a id="asleer0a-l37"></a>

| Línea | Qué hace |
|---:|---|
| [37](asleer0a.py#L37) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [38](asleer0a.py#L38) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [asleer0b.py](asleer0b.py)

Lee cada carácter una vez. En el original se consulta eof antes de leer y se imprime por segunda vez el último carácter.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asleer0b.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="asleer0b-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](asleer0b.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](asleer0b.py#L3) | Guarda `None` en `leer`. |
| [4](asleer0b.py#L4) | Guarda `abrir_binario("arch1.dat", "r")` en `leer`. |
| [5](asleer0b.py#L5) | Guarda `False` en `finleer`. |
| [6](asleer0b.py#L6) | Guarda `""` en `car`. |
| [7](asleer0b.py#L7) | Repite el bloque mientras `True` se cumple. |
| [8](asleer0b.py#L8) | Guarda `leer.read(1)` en `byteLeido1`. |
| [9](asleer0b.py#L9) | Guarda `not byteLeido1` en `finleer`. |
| [10](asleer0b.py#L10) | Toma esta rama si `byteLeido1` se cumple. |
| [11](asleer0b.py#L11) | Guarda `byteLeido1.decode("latin-1")` en `car`. |
| [12](asleer0b.py#L12) | Toma esta rama si `finleer` se cumple. |
| [13](asleer0b.py#L13) | Sale del ciclo o de la alternativa actual. |
| [14](asleer0b.py#L14) | Muestra sin cambiar de línea `f"{car}"`. |
| [15](asleer0b.py#L15) | Toma esta rama si `leer is not None` se cumple. |
| [16](asleer0b.py#L16) | Ejecuta `leer.close()` con los valores disponibles en este punto. |
| [17](asleer0b.py#L17) | Termina aquí la función y devuelve `0`. |

<a id="asleer0b-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](asleer0b.py#L19) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [20](asleer0b.py#L20) | Intenta la operación que puede fallar. |
| [21](asleer0b.py#L21) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [22](asleer0b.py#L22) | Define qué ocurre en la ruta `except OSError`. |
| [23](asleer0b.py#L23) | Termina aquí la función y devuelve `None`. |

<a id="asleer0b-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](asleer0b.py#L25) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [26](asleer0b.py#L26) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [asleer0c.py](asleer0c.py)

Práctica asleer0c: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asleer0c.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="asleer0c-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asleer0c.py#L2) | Carga `import os` para usar sus funciones o tipos en este archivo. |

<a id="asleer0c-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](asleer0c.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](asleer0c.py#L5) | Guarda `""` en `linea`. |
| [6](asleer0c.py#L6) | Guarda `abrir_r("fff.dat")` en `leer`. |
| [7](asleer0c.py#L7) | Repite el bloque mientras `not (leer is None or leer.tell() == os.fstat(leer.fileno()).st_size)` se cumple. |
| [8](asleer0c.py#L8) | Lee una línea completa para `linea`. |
| [9](asleer0c.py#L9) | Imprime `f"{linea}"`. |
| [11](asleer0c.py#L11) | Toma esta rama si `leer is not None` se cumple. |
| [12](asleer0c.py#L12) | Ejecuta `leer.close()` con los valores disponibles en este punto. |
| [13](asleer0c.py#L13) | Termina aquí la función y devuelve `0`. |

<a id="asleer0c-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](asleer0c.py#L15) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [16](asleer0c.py#L16) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [17](asleer0c.py#L17) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

<a id="asleer0c-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](asleer0c.py#L19) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [20](asleer0c.py#L20) | Intenta la operación que puede fallar. |
| [21](asleer0c.py#L21) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [22](asleer0c.py#L22) | Define qué ocurre en la ruta `except OSError`. |
| [23](asleer0c.py#L23) | Termina aquí la función y devuelve `None`. |

<a id="asleer0c-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](asleer0c.py#L25) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [26](asleer0c.py#L26) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [asleer0d.py](asleer0d.py)

Sigue los datos desde el mensaje «ERROR ABRIENDO EL ARCHIVO DE TEXTO».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asleer0d.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="asleer0d-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asleer0d.py#L2) | Carga `import os` para usar sus funciones o tipos en este archivo. |

<a id="asleer0d-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](asleer0d.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](asleer0d.py#L5) | Guarda `""` en `line`. |
| [6](asleer0d.py#L6) | Guarda `abrir_r("fff.dat")` en `leer`. |
| [7](asleer0d.py#L7) | Toma esta rama si `leer is not None` se cumple. |
| [8](asleer0d.py#L8) | Repite el bloque mientras `not (leer is None or leer.tell() == os.fstat(leer.fileno()).st_size)` se cumple. |
| [10](asleer0d.py#L10) | Lee una línea completa para `line`. |
| [11](asleer0d.py#L11) | Imprime `f"{line}"`. |
| [12](asleer0d.py#L12) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [13](asleer0d.py#L13) | Muestra sin cambiar de línea `"\nERROR ABRIENDO EL ARCHIVO DE TEXTO\n"`. |
| [14](asleer0d.py#L14) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |
| [15](asleer0d.py#L15) | Toma esta rama si `leer is not None` se cumple. |
| [16](asleer0d.py#L16) | Ejecuta `leer.close()` con los valores disponibles en este punto. |
| [17](asleer0d.py#L17) | Termina aquí la función y devuelve `0`. |

<a id="asleer0d-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](asleer0d.py#L19) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [20](asleer0d.py#L20) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [21](asleer0d.py#L21) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

<a id="asleer0d-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](asleer0d.py#L23) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [24](asleer0d.py#L24) | Intenta la operación que puede fallar. |
| [25](asleer0d.py#L25) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [26](asleer0d.py#L26) | Define qué ocurre en la ruta `except OSError`. |
| [27](asleer0d.py#L27) | Termina aquí la función y devuelve `None`. |

<a id="asleer0d-l29"></a>

| Línea | Qué hace |
|---:|---|
| [29](asleer0d.py#L29) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [30](asleer0d.py#L30) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [asleer1.py](asleer1.py)

Práctica asleer1: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asleer1.cpp).

**Prueba:** comparación con C++. Entrada: `fff.dat`.

<a id="asleer1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asleer1.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](asleer1.py#L3) | Carga `import os` para usar sus funciones o tipos en este archivo. |

<a id="asleer1-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](asleer1.py#L5) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](asleer1.py#L6) | Guarda `""` en `linea`. |
| [7](asleer1.py#L7) | Guarda `""` en `NombreArchivo`. |
| [8](asleer1.py#L8) | Muestra sin cambiar de línea `"\n\nEntre el nombre del archivo de texto a leer: "`. |
| [9](asleer1.py#L9) | Lee el siguiente dato para `NombreArchivo`. |
| [10](asleer1.py#L10) | Guarda `None` en `lee`. |
| [11](asleer1.py#L11) | Guarda `abrir_r(NombreArchivo)` en `lee`. |
| [13](asleer1.py#L13) | Toma esta rama si `lee is None` se cumple. |
| [14](asleer1.py#L14) | Imprime `"\nError !! "`. |
| [15](asleer1.py#L15) | Interrumpe esta ruta de ejecución con `SystemExit(0)`. |
| [16](asleer1.py#L16) | Repite el bloque mientras `not (lee is None or lee.tell() == os.fstat(lee.fileno()).st_size)` se cumple. |
| [17](asleer1.py#L17) | Toma esta rama si `lee is None) or (lee is None` se cumple. |
| [18](asleer1.py#L18) | Muestra sin cambiar de línea `"\nError durante lectura de archivo"`. |
| [19](asleer1.py#L19) | Sale del ciclo o de la alternativa actual. |
| [20](asleer1.py#L20) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [22](asleer1.py#L22) | Lee una línea completa para `linea`. |
| [24](asleer1.py#L24) | Muestra sin cambiar de línea `f"\n{linea}"`. |
| [25](asleer1.py#L25) | Toma esta rama si `lee is not None` se cumple. |
| [26](asleer1.py#L26) | Ejecuta `lee.close()` con los valores disponibles en este punto. |
| [27](asleer1.py#L27) | Termina aquí la función y devuelve `0`. |

<a id="asleer1-l29"></a>

| Línea | Qué hace |
|---:|---|
| [29](asleer1.py#L29) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [30](asleer1.py#L30) | Termina aquí la función y devuelve `next(palabras)`. |
| [32](asleer1.py#L32) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="asleer1-l34"></a>

| Línea | Qué hace |
|---:|---|
| [34](asleer1.py#L34) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [35](asleer1.py#L35) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [36](asleer1.py#L36) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

<a id="asleer1-l38"></a>

| Línea | Qué hace |
|---:|---|
| [38](asleer1.py#L38) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [39](asleer1.py#L39) | Intenta la operación que puede fallar. |
| [40](asleer1.py#L40) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [41](asleer1.py#L41) | Define qué ocurre en la ruta `except OSError`. |
| [42](asleer1.py#L42) | Termina aquí la función y devuelve `None`. |

<a id="asleer1-l44"></a>

| Línea | Qué hace |
|---:|---|
| [44](asleer1.py#L44) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [45](asleer1.py#L45) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [asput0.py](asput0.py)

Sigue los datos desde el mensaje «> Entre un caracter, para terminar CTRL+Z».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asput0.cpp).

**Prueba:** comparación con C++. Entrada: `ABC 7`.

<a id="asput0-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asput0.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [4](asput0.py#L4) | Imprime `"\n=> Entre un caracter, para terminar CTRL+Z:\n"`. |
| [5](asput0.py#L5) | Abre el recurso con `with open("ggg.dat", "w", encoding="utf-8") as archivo` y asegura su cierre al salir del bloque. |
| [6](asput0.py#L6) | Toma un elemento por vuelta según `for linea in sys.stdin`. |
| [7](asput0.py#L7) | Toma un elemento por vuelta según `for caracter in linea`. |
| [8](asput0.py#L8) | Toma esta rama si `not caracter.isspace()` se cumple. |
| [9](asput0.py#L9) | Ejecuta `archivo.write(caracter)` con los valores disponibles en este punto. |
