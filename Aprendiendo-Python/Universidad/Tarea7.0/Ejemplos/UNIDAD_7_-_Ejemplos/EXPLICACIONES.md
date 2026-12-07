# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [copiar.py](copiar.py)

Copia un archivo byte por byte de contenido, incluidos los bytes nulos. No escribe la marca de fin de archivo.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/copiar.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="copiar-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](copiar.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](copiar.py#L3) | Carga `from shutil import copyfile` para usar sus funciones o tipos en este archivo. |
| [5](copiar.py#L5) | Toma esta rama si `len(sys.argv) != 3` se cumple. |
| [6](copiar.py#L6) | Interrumpe esta ruta de ejecución con `SystemExit("Uso: python3 copiar.py origen destino")`. |
| [7](copiar.py#L7) | Intenta la operación que puede fallar. |
| [8](copiar.py#L8) | Ejecuta `copyfile(sys.argv[1], sys.argv[2])` con los valores disponibles en este punto. |
| [9](copiar.py#L9) | Define qué ocurre en la ruta `except OSError as error`. |
| [10](copiar.py#L10) | Interrumpe esta ruta de ejecución con `SystemExit(str(error))`. |

## [u7ej01.py](u7ej01.py)

Este programa usa el objeto fstream para escribir data en un archivo.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej01.cpp).

**Prueba:** comparación con C++. Entrada: `clase.txt`.

<a id="u7ej01-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej01.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u7ej01.py#L3) | Guarda `None` en `dataFile`. |
| [4](u7ej01.py#L4) | Guarda `""` en `archivoTXT`. |
| [5](u7ej01.py#L5) | Muestra sin cambiar de línea `"Nombre del archivo: "`. |
| [6](u7ej01.py#L6) | Lee una línea completa para `archivoTXT`. |
| [7](u7ej01.py#L7) | Muestra sin cambiar de línea `"Abriendo archivo...\n"`. |
| [8](u7ej01.py#L8) | Guarda `abrir_w(archivoTXT)` en `dataFile`. |
| [11](u7ej01.py#L11) | Muestra sin cambiar de línea `"Ahora escribiremos data en el archivo.\n"`. |
| [12](u7ej01.py#L12) | Ejecuta `dataFile.write("Diany Martinez\n")` con los valores disponibles en este punto. |
| [13](u7ej01.py#L13) | Ejecuta `dataFile.write("Jeyson Ortega\n")` con los valores disponibles en este punto. |
| [14](u7ej01.py#L14) | Ejecuta `dataFile.write("Yeimy Jimenez\n")` con los valores disponibles en este punto. |
| [15](u7ej01.py#L15) | Ejecuta `dataFile.write("Maria Duran\n")` con los valores disponibles en este punto. |
| [16](u7ej01.py#L16) | Ejecuta `dataFile.write("Angel Grullon\n")` con los valores disponibles en este punto. |
| [17](u7ej01.py#L17) | Toma esta rama si `dataFile is not None` se cumple. |
| [18](u7ej01.py#L18) | Ejecuta `dataFile.close()` con los valores disponibles en este punto. |
| [20](u7ej01.py#L20) | Muestra sin cambiar de línea `"Fin.\n"`. |
| [21](u7ej01.py#L21) | Termina aquí la función y devuelve `0`. |

<a id="u7ej01-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](u7ej01.py#L23) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [24](u7ej01.py#L24) | Intenta la operación que puede fallar. |
| [25](u7ej01.py#L25) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [26](u7ej01.py#L26) | Define qué ocurre en la ruta `except OSError`. |
| [27](u7ej01.py#L27) | Termina aquí la función y devuelve `None`. |

<a id="u7ej01-l29"></a>

| Línea | Qué hace |
|---:|---|
| [29](u7ej01.py#L29) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [30](u7ej01.py#L30) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej02.py](u7ej02.py)

********************************************************************************
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej02.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej02-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej02.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u7ej02.py#L3) | Guarda `None` en `dataFile`. |
| [4](u7ej02.py#L4) | Muestra sin cambiar de línea `"Abriendo archivo...\n"`. |
| [6](u7ej02.py#L6) | Guarda `abrir_a("texto.txt")` en `dataFile`. |
| [7](u7ej02.py#L7) | Muestra sin cambiar de línea `"Escribiendo mas data en el archivo.\n"`. |
| [8](u7ej02.py#L8) | Ejecuta `dataFile.write("Canario\n")` con los valores disponibles en este punto. |
| [9](u7ej02.py#L9) | Ejecuta `dataFile.write("Pico Cruzado\n")` con los valores disponibles en este punto. |
| [10](u7ej02.py#L10) | Ejecuta `dataFile.write("Lechuza Cara Ceniza\n")` con los valores disponibles en este punto. |
| [11](u7ej02.py#L11) | Ejecuta `dataFile.write("Cigua Palmera\n")` con los valores disponibles en este punto. |
| [12](u7ej02.py#L12) | Muestra sin cambiar de línea `"Cerrando el archivo.\n"`. |
| [14](u7ej02.py#L14) | Toma esta rama si `dataFile is not None` se cumple. |
| [15](u7ej02.py#L15) | Ejecuta `dataFile.close()` con los valores disponibles en este punto. |
| [16](u7ej02.py#L16) | Muestra sin cambiar de línea `"Fin.\n"`. |
| [17](u7ej02.py#L17) | Termina aquí la función y devuelve `0`. |

<a id="u7ej02-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](u7ej02.py#L19) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [20](u7ej02.py#L20) | Intenta la operación que puede fallar. |
| [21](u7ej02.py#L21) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [22](u7ej02.py#L22) | Define qué ocurre en la ruta `except OSError`. |
| [23](u7ej02.py#L23) | Termina aquí la función y devuelve `None`. |

<a id="u7ej02-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](u7ej02.py#L25) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [26](u7ej02.py#L26) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej03.py](u7ej03.py)

Sigue los datos desde el mensaje «Crea archivo ya que no existe» hasta «Archivo ya existe :)».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej03.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej03-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej03.py#L2) | Carga `from pathlib import Path` para usar sus funciones o tipos en este archivo. |
| [4](u7ej03.py#L4) | Guarda `Path("existe.txt")` en `ruta`. |
| [5](u7ej03.py#L5) | Intenta la operación que puede fallar. |
| [6](u7ej03.py#L6) | Abre el recurso con `with ruta.open("x", encoding="utf-8") as archivo` y asegura su cierre al salir del bloque. |
| [7](u7ej03.py#L7) | Imprime `"Crea archivo ya que no existe."`. |
| [8](u7ej03.py#L8) | Ejecuta `archivo.write("Esta es una nueva linea.\n")` con los valores disponibles en este punto. |
| [9](u7ej03.py#L9) | Define qué ocurre en la ruta `except FileExistsError`. |
| [10](u7ej03.py#L10) | Imprime `"Archivo ya existe :)"`. |

## [u7ej04.py](u7ej04.py)

Sigue los datos desde el mensaje «Matricula» hasta «Desea continuar (S/N)?».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej04.cpp).

**Prueba:** comparación con C++. Entrada: `1 ↵ Ana Ruiz ↵ 3 N`.

<a id="u7ej04-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej04.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](u7ej04.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](u7ej04.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u7ej04-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u7ej04.py#L6) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u7ej04.py#L7) | Guarda `""` en `str`. |
| [8](u7ej04.py#L8) | Guarda `""` en `str`. |
| [9](u7ej04.py#L9) | Guarda `0` en `int`. |

<a id="u7ej04-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u7ej04.py#L11) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [12](u7ej04.py#L12) | Guarda `""` en `continuar`. |
| [13](u7ej04.py#L13) | Guarda `Estudiante()` en `e`. |
| [14](u7ej04.py#L14) | Guarda `None` en `dataFile`. |
| [15](u7ej04.py#L15) | Guarda `abrir_a("estud1.txt")` en `dataFile`. |
| [16](u7ej04.py#L16) | Repite el bloque mientras `True` se cumple. |
| [17](u7ej04.py#L17) | Muestra sin cambiar de línea `"Matricula: "`. |
| [18](u7ej04.py#L18) | Lee una línea completa para `e.matricula`. |
| [19](u7ej04.py#L19) | Muestra sin cambiar de línea `"Nombre   : "`. |
| [20](u7ej04.py#L20) | Lee una línea completa para `e.nombre`. |
| [21](u7ej04.py#L21) | Muestra sin cambiar de línea `"Carrera  : "`. |
| [22](u7ej04.py#L22) | Lee el siguiente dato y lo convierte a número para `e.carrera`. |
| [23](u7ej04.py#L23) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [24](u7ej04.py#L24) | Ejecuta `dataFile.write(f"{e.matricula:<15}{e.nombre:<35}{e.carrera:<10}\n")` con los valores disponibles en este punto. |
| [25](u7ej04.py#L25) | Muestra sin cambiar de línea `"Desea continuar (S/N)? "`. |
| [26](u7ej04.py#L26) | Lee el siguiente dato para `continuar`. |
| [27](u7ej04.py#L27) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [28](u7ej04.py#L28) | Toma esta rama si `not ((continuar == 'S') or (continuar == 's'))` se cumple. |
| [29](u7ej04.py#L29) | Sale del ciclo o de la alternativa actual. |
| [30](u7ej04.py#L30) | Toma esta rama si `dataFile is not None` se cumple. |
| [31](u7ej04.py#L31) | Ejecuta `dataFile.close()` con los valores disponibles en este punto. |
| [32](u7ej04.py#L32) | Termina aquí la función y devuelve `0`. |
| [35](u7ej04.py#L35) | Guarda `""` en `pendiente`. |

Líneas [37–43](u7ej04.py#L37): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [44–51](u7ej04.py#L44): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [52–61](u7ej04.py#L52): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [62–68](u7ej04.py#L62): `def leer_linea_consola():`. Las instrucciones se repiten en [vect9.py, desde la línea 135](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/vect9.py#L135); [leer la explicación línea por línea](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/EXPLICACIONES.md#vect9-l135).

<a id="u7ej04-l69"></a>

| Línea | Qué hace |
|---:|---|
| [69](u7ej04.py#L69) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [70](u7ej04.py#L70) | Intenta la operación que puede fallar. |
| [71](u7ej04.py#L71) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [72](u7ej04.py#L72) | Define qué ocurre en la ruta `except OSError`. |
| [73](u7ej04.py#L73) | Termina aquí la función y devuelve `None`. |

<a id="u7ej04-l75"></a>

| Línea | Qué hace |
|---:|---|
| [75](u7ej04.py#L75) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [76](u7ej04.py#L76) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej05.py](u7ej05.py)

Práctica u7ej05: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej05.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej05-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej05.py#L2) | Carga `import os` para usar sus funciones o tipos en este archivo. |
| [3](u7ej05.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](u7ej05.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u7ej05-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u7ej05.py#L6) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u7ej05.py#L7) | Guarda `""` en `str`. |
| [8](u7ej05.py#L8) | Guarda `""` en `str`. |
| [9](u7ej05.py#L9) | Guarda `0` en `int`. |

<a id="u7ej05-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u7ej05.py#L11) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [12](u7ej05.py#L12) | Guarda `""` en `linea`. |
| [13](u7ej05.py#L13) | Guarda `Estudiante()` en `e`. |
| [14](u7ej05.py#L14) | Guarda `None` en `dataFile`. |
| [15](u7ej05.py#L15) | Guarda `abrir_r("estud1.txt")` en `dataFile`. |
| [16](u7ej05.py#L16) | Repite el bloque mientras `not (dataFile is None or dataFile.tell() == os.fstat(dataFile.fileno()).st_size)` se cumple. |
| [17](u7ej05.py#L17) | Lee una línea completa para `linea`. |
| [18](u7ej05.py#L18) | Imprime `f"{linea}"`. |
| [19](u7ej05.py#L19) | Toma esta rama si `dataFile is not None` se cumple. |
| [20](u7ej05.py#L20) | Ejecuta `dataFile.close()` con los valores disponibles en este punto. |
| [21](u7ej05.py#L21) | Termina aquí la función y devuelve `0`. |

<a id="u7ej05-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](u7ej05.py#L23) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [24](u7ej05.py#L24) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [25](u7ej05.py#L25) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

<a id="u7ej05-l27"></a>

| Línea | Qué hace |
|---:|---|
| [27](u7ej05.py#L27) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [28](u7ej05.py#L28) | Intenta la operación que puede fallar. |
| [29](u7ej05.py#L29) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [30](u7ej05.py#L30) | Define qué ocurre en la ruta `except OSError`. |
| [31](u7ej05.py#L31) | Termina aquí la función y devuelve `None`. |

<a id="u7ej05-l33"></a>

| Línea | Qué hace |
|---:|---|
| [33](u7ej05.py#L33) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [34](u7ej05.py#L34) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej06.py](u7ej06.py)

Este programa usa una estructura para almacenar un registro en un archivo
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej06.cpp).

**Prueba:** comparación con C++. Entrada: `Ana ↵ 20 ↵ Calle ↵ Centro ↵ 000 ↵ N`.

<a id="u7ej06-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej06.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](u7ej06.py#L3) | Carga `import struct` para usar sus funciones o tipos en este archivo. |
| [4](u7ej06.py#L4) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [6](u7ej06.py#L6) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u7ej06-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u7ej06.py#L7) | Define `class Info`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](u7ej06.py#L8) | Guarda `""` en `str`. |
| [9](u7ej06.py#L9) | Guarda `0` en `int`. |
| [10](u7ej06.py#L10) | Guarda `""` en `str`. |
| [11](u7ej06.py#L11) | Guarda `""` en `str`. |
| [12](u7ej06.py#L12) | Guarda `""` en `str`. |
| [14](u7ej06.py#L14) | Guarda `51` en `NOMBRE_SIZE`. |
| [15](u7ej06.py#L15) | Guarda `51` en `DIRECCION_SIZE`. |
| [16](u7ej06.py#L16) | Guarda `14` en `TELEFONO_SIZE`. |

<a id="u7ej06-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](u7ej06.py#L18) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [19](u7ej06.py#L19) | Guarda `Info()` en `personas`. |
| [21](u7ej06.py#L21) | Guarda `""` en `continuar`. |
| [23](u7ej06.py#L23) | Guarda `None` en `archivoPersonas`. |
| [24](u7ej06.py#L24) | Guarda `abrir_binario("curso.dat", "a")` en `archivoPersonas`. |
| [25](u7ej06.py#L25) | Repite el bloque mientras `True` se cumple. |
| [27](u7ej06.py#L27) | Muestra sin cambiar de línea `"Entre la siguiente informacion sobre una persona:\n"`. |
| [28](u7ej06.py#L28) | Muestra sin cambiar de línea `"Nombre             : "`. |
| [29](u7ej06.py#L29) | Lee una línea completa para `personas.nombre`. |
| [30](u7ej06.py#L30) | Muestra sin cambiar de línea `"Edad               : "`. |
| [31](u7ej06.py#L31) | Lee el siguiente dato y lo convierte a número para `personas.edad`. |
| [32](u7ej06.py#L32) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [33](u7ej06.py#L33) | Muestra sin cambiar de línea `"Direccion (linea 1): "`. |
| [34](u7ej06.py#L34) | Lee una línea completa para `personas.direccion1`. |
| [35](u7ej06.py#L35) | Muestra sin cambiar de línea `"Direccion (linea 2): "`. |
| [36](u7ej06.py#L36) | Lee una línea completa para `personas.direccion2`. |
| [37](u7ej06.py#L37) | Muestra sin cambiar de línea `"Telefono           : "`. |
| [38](u7ej06.py#L38) | Lee una línea completa para `personas.telefono`. |
| [42](u7ej06.py#L42) | Ejecuta `escribirInfo(archivoPersonas, personas)` con los valores disponibles en este punto. |
| [43](u7ej06.py#L43) | Muestra sin cambiar de línea `"Desea continuar? "`. |
| [44](u7ej06.py#L44) | Lee el siguiente dato para `continuar`. |
| [45](u7ej06.py#L45) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [46](u7ej06.py#L46) | Toma esta rama si `not ((continuar == 'S') or (continuar == 's'))` se cumple. |
| [47](u7ej06.py#L47) | Sale del ciclo o de la alternativa actual. |
| [49](u7ej06.py#L49) | Toma esta rama si `archivoPersonas is not None` se cumple. |
| [50](u7ej06.py#L50) | Ejecuta `archivoPersonas.close()` con los valores disponibles en este punto. |
| [51](u7ej06.py#L51) | Termina aquí la función y devuelve `0`. |
| [54](u7ej06.py#L54) | Guarda `""` en `pendiente`. |

Líneas [56–62](u7ej06.py#L56): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [63–70](u7ej06.py#L63): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [71–80](u7ej06.py#L71): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [81–87](u7ej06.py#L81): `def leer_linea_consola():`. Las instrucciones se repiten en [vect9.py, desde la línea 135](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/vect9.py#L135); [leer la explicación línea por línea](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/EXPLICACIONES.md#vect9-l135).

<a id="u7ej06-l88"></a>

| Línea | Qué hace |
|---:|---|
| [88](u7ej06.py#L88) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [89](u7ej06.py#L89) | Intenta la operación que puede fallar. |
| [90](u7ej06.py#L90) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [91](u7ej06.py#L91) | Define qué ocurre en la ruta `except OSError`. |
| [92](u7ej06.py#L92) | Termina aquí la función y devuelve `None`. |

<a id="u7ej06-l94"></a>

| Línea | Qué hace |
|---:|---|
| [94](u7ej06.py#L94) | Define `escribirInfo` con los parámetros `archivo, dato`. El cuerpo se ejecuta al invocarla. |
| [95](u7ej06.py#L95) | Ejecuta `archivo.write(struct.pack("<51sxi51s51s14s", dato.nombre.encode("utf-8"), dato.edad, dato.direccion1.encode("utf-8"), dato.direccion2.encode("utf-8"), dato.telefono.encode("utf-8")))` con los valores disponibles en este punto. |

<a id="u7ej06-l97"></a>

| Línea | Qué hace |
|---:|---|
| [97](u7ej06.py#L97) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [98](u7ej06.py#L98) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej07.py](u7ej07.py)

Este programa utiliza una estructura para leer un archivo binario
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej07.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej07-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej07.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](u7ej07.py#L3) | Carga `import struct` para usar sus funciones o tipos en este archivo. |
| [4](u7ej07.py#L4) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [6](u7ej07.py#L6) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

Líneas [7–17](u7ej07.py#L7): `class Info:`. Las instrucciones se repiten en [u7ej06.py, desde la línea 7](u7ej06.py#L7); [leer la explicación línea por línea](EXPLICACIONES.md#u7ej06-l7).

<a id="u7ej07-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](u7ej07.py#L18) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [19](u7ej07.py#L19) | Guarda `Info()` en `personas`. |
| [20](u7ej07.py#L20) | Guarda `""` en `continuar`. |
| [21](u7ej07.py#L21) | Guarda `None` en `archivoPersonas`. |
| [22](u7ej07.py#L22) | Guarda `False` en `finarchivoPersonas`. |
| [23](u7ej07.py#L23) | Guarda `abrir_binario("curso.dat", "r")` en `archivoPersonas`. |
| [25](u7ej07.py#L25) | Toma esta rama si `archivoPersonas is None` se cumple. |
| [26](u7ej07.py#L26) | Muestra sin cambiar de línea `"Error abriendo el archivo.\n"`. |
| [27](u7ej07.py#L27) | Termina aquí la función y devuelve `0`. |
| [28](u7ej07.py#L28) | Muestra sin cambiar de línea `"Aqui estan los registros en el archivo:\n\n"`. |
| [30](u7ej07.py#L30) | Guarda `leerInfo(archivoPersonas)` en `registroLeido0`. |
| [31](u7ej07.py#L31) | Guarda `registroLeido0 is None` en `finarchivoPersonas`. |
| [32](u7ej07.py#L32) | Toma esta rama si `registroLeido0 is not None` se cumple. |
| [33](u7ej07.py#L33) | Guarda `registroLeido0` en `personas`. |
| [35](u7ej07.py#L35) | Repite el bloque mientras `not finarchivoPersonas` se cumple. |
| [37](u7ej07.py#L37) | Muestra sin cambiar de línea `"Nombre             : "`. |
| [38](u7ej07.py#L38) | Imprime `f"{personas.nombre}"`. |
| [39](u7ej07.py#L39) | Muestra sin cambiar de línea `"Edad               : "`. |
| [40](u7ej07.py#L40) | Imprime `f"{personas.edad}"`. |
| [41](u7ej07.py#L41) | Muestra sin cambiar de línea `"Direccion (linea 1): "`. |
| [42](u7ej07.py#L42) | Imprime `f"{personas.direccion1}"`. |
| [43](u7ej07.py#L43) | Muestra sin cambiar de línea `"Direccion (linea 2): "`. |
| [44](u7ej07.py#L44) | Imprime `f"{personas.direccion2}"`. |
| [45](u7ej07.py#L45) | Muestra sin cambiar de línea `"Telefono           : "`. |
| [46](u7ej07.py#L46) | Imprime `f"{personas.telefono}"`. |
| [48](u7ej07.py#L48) | Muestra sin cambiar de línea `"\nPresione Enter para ver el proximo record.\n"`. |
| [49](u7ej07.py#L49) | Guarda `leer_caracter()` en `continuar`. |
| [51](u7ej07.py#L51) | Guarda `leerInfo(archivoPersonas)` en `registroLeido1`. |
| [52](u7ej07.py#L52) | Guarda `registroLeido1 is None` en `finarchivoPersonas`. |
| [53](u7ej07.py#L53) | Toma esta rama si `registroLeido1 is not None` se cumple. |
| [54](u7ej07.py#L54) | Guarda `registroLeido1` en `personas`. |
| [55](u7ej07.py#L55) | Muestra sin cambiar de línea `"Esa es toda la data en el archivo!\n"`. |
| [56](u7ej07.py#L56) | Toma esta rama si `archivoPersonas is not None` se cumple. |
| [57](u7ej07.py#L57) | Ejecuta `archivoPersonas.close()` con los valores disponibles en este punto. |
| [58](u7ej07.py#L58) | Termina aquí la función y devuelve `0`. |
| [61](u7ej07.py#L61) | Guarda `""` en `pendiente`. |

Líneas [63–70](u7ej07.py#L63): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

<a id="u7ej07-l71"></a>

| Línea | Qué hace |
|---:|---|
| [71](u7ej07.py#L71) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [72](u7ej07.py#L72) | Intenta la operación que puede fallar. |
| [73](u7ej07.py#L73) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [74](u7ej07.py#L74) | Define qué ocurre en la ruta `except OSError`. |
| [75](u7ej07.py#L75) | Termina aquí la función y devuelve `None`. |

<a id="u7ej07-l77"></a>

| Línea | Qué hace |
|---:|---|
| [77](u7ej07.py#L77) | Define `leerInfo` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [78](u7ej07.py#L78) | Guarda `archivo.read(172) if archivo is not None else b""` en `bloque`. |
| [79](u7ej07.py#L79) | Toma esta rama si `len(bloque) != 172` se cumple. |
| [80](u7ej07.py#L80) | Termina aquí la función y devuelve `None`. |
| [81](u7ej07.py#L81) | Guarda `Info()` en `dato`. |
| [82](u7ej07.py#L82) | Guarda `struct.unpack("<51sxi51s51s14s", bloque)` en `campos`. |
| [83](u7ej07.py#L83) | Guarda `campos[0].split(b"\0", 1)[0].decode("utf-8", errors="replace")` en `dato.nombre`. |
| [84](u7ej07.py#L84) | Guarda `campos[1]` en `dato.edad`. |
| [85](u7ej07.py#L85) | Guarda `campos[2].split(b"\0", 1)[0].decode("utf-8", errors="replace")` en `dato.direccion1`. |
| [86](u7ej07.py#L86) | Guarda `campos[3].split(b"\0", 1)[0].decode("utf-8", errors="replace")` en `dato.direccion2`. |
| [87](u7ej07.py#L87) | Guarda `campos[4].split(b"\0", 1)[0].decode("utf-8", errors="replace")` en `dato.telefono`. |
| [88](u7ej07.py#L88) | Termina aquí la función y devuelve `dato`. |

<a id="u7ej07-l90"></a>

| Línea | Qué hace |
|---:|---|
| [90](u7ej07.py#L90) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [91](u7ej07.py#L91) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej08.py](u7ej08.py)

archivo en formato HTML
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej08.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej08-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej08.py#L2) | Carga `import struct` para usar sus funciones o tipos en este archivo. |
| [3](u7ej08.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](u7ej08.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

Líneas [6–16](u7ej08.py#L6): `class Info:`. Las instrucciones se repiten en [u7ej06.py, desde la línea 7](u7ej06.py#L7); [leer la explicación línea por línea](EXPLICACIONES.md#u7ej06-l7).

<a id="u7ej08-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](u7ej08.py#L17) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [18](u7ej08.py#L18) | Guarda `Info()` en `personas`. |
| [19](u7ej08.py#L19) | Guarda `""` en `continuar`. |
| [20](u7ej08.py#L20) | Guarda `None` en `archivoPersonas`. |
| [21](u7ej08.py#L21) | Guarda `False` en `finarchivoPersonas`. |
| [22](u7ej08.py#L22) | Guarda `None` en `htmlFile`. |
| [24](u7ej08.py#L24) | Guarda `abrir_binario("curso.dat", "r")` en `archivoPersonas`. |
| [25](u7ej08.py#L25) | Guarda `abrir_w("curso.html")` en `htmlFile`. |
| [26](u7ej08.py#L26) | Toma esta rama si `archivoPersonas is None` se cumple. |
| [27](u7ej08.py#L27) | Muestra sin cambiar de línea `"Error opening file. Program aborting.\n"`. |
| [28](u7ej08.py#L28) | Termina aquí la función y devuelve `0`. |
| [29](u7ej08.py#L29) | Muestra sin cambiar de línea `"Aqui estan los registros en el archivo:\n\n"`. |
| [30](u7ej08.py#L30) | Guarda `leerInfo(archivoPersonas)` en `registroLeido0`. |
| [31](u7ej08.py#L31) | Guarda `registroLeido0 is None` en `finarchivoPersonas`. |
| [32](u7ej08.py#L32) | Toma esta rama si `registroLeido0 is not None` se cumple. |
| [33](u7ej08.py#L33) | Guarda `registroLeido0` en `personas`. |
| [34](u7ej08.py#L34) | Guarda `\"1\" cellpadding=\"1\">\n")` en `border`. |
| [35](u7ej08.py#L35) | Ejecuta `htmlFile.write("<tr>\n")` con los valores disponibles en este punto. |
| [36](u7ej08.py#L36) | Ejecuta `htmlFile.write("<th>Nombre</th><th>Edad</th><th>Direccion</th><th>Sector</th><th>Telefono</th>\n")` con los valores disponibles en este punto. |
| [37](u7ej08.py#L37) | Ejecuta `htmlFile.write("</tr>\n")` con los valores disponibles en este punto. |
| [38](u7ej08.py#L38) | Repite el bloque mientras `not finarchivoPersonas` se cumple. |
| [39](u7ej08.py#L39) | Ejecuta `htmlFile.write("<tr>\n")` con los valores disponibles en este punto. |
| [40](u7ej08.py#L40) | Ejecuta `htmlFile.write(f"<td>{personas.nombre}</td><td>{personas.edad}</td><td>{personas.direccion1}</td><td>{personas.direccion2}</td><td>{personas.telefono}</td>\n")` con los valores disponibles en este punto. |
| [41](u7ej08.py#L41) | Ejecuta `htmlFile.write("</tr>\n")` con los valores disponibles en este punto. |
| [42](u7ej08.py#L42) | Guarda `leerInfo(archivoPersonas)` en `registroLeido1`. |
| [43](u7ej08.py#L43) | Guarda `registroLeido1 is None` en `finarchivoPersonas`. |
| [44](u7ej08.py#L44) | Toma esta rama si `registroLeido1 is not None` se cumple. |
| [45](u7ej08.py#L45) | Guarda `registroLeido1` en `personas`. |
| [46](u7ej08.py#L46) | Ejecuta `htmlFile.write("</table>")` con los valores disponibles en este punto. |
| [47](u7ej08.py#L47) | Toma esta rama si `htmlFile is not None` se cumple. |
| [48](u7ej08.py#L48) | Ejecuta `htmlFile.close()` con los valores disponibles en este punto. |
| [49](u7ej08.py#L49) | Toma esta rama si `archivoPersonas is not None` se cumple. |
| [50](u7ej08.py#L50) | Ejecuta `archivoPersonas.close()` con los valores disponibles en este punto. |
| [51](u7ej08.py#L51) | Termina aquí la función y devuelve `0`. |

<a id="u7ej08-l53"></a>

| Línea | Qué hace |
|---:|---|
| [53](u7ej08.py#L53) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [54](u7ej08.py#L54) | Intenta la operación que puede fallar. |
| [55](u7ej08.py#L55) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [56](u7ej08.py#L56) | Define qué ocurre en la ruta `except OSError`. |
| [57](u7ej08.py#L57) | Termina aquí la función y devuelve `None`. |

<a id="u7ej08-l59"></a>

| Línea | Qué hace |
|---:|---|
| [59](u7ej08.py#L59) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [60](u7ej08.py#L60) | Intenta la operación que puede fallar. |
| [61](u7ej08.py#L61) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [62](u7ej08.py#L62) | Define qué ocurre en la ruta `except OSError`. |
| [63](u7ej08.py#L63) | Termina aquí la función y devuelve `None`. |

Líneas [65–77](u7ej08.py#L65): `def leerInfo(archivo):`. Las instrucciones se repiten en [u7ej07.py, desde la línea 77](u7ej07.py#L77); [leer la explicación línea por línea](EXPLICACIONES.md#u7ej07-l77).

<a id="u7ej08-l78"></a>

| Línea | Qué hace |
|---:|---|
| [78](u7ej08.py#L78) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [79](u7ej08.py#L79) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej09.py](u7ej09.py)

Este programa demuestra el uso de la funcion seekg().
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej09.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej09-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej09.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u7ej09.py#L3) | Guarda `""` en `ch`. |
| [5](u7ej09.py#L5) | Guarda `None` en `file`. |
| [6](u7ej09.py#L6) | Guarda `abrir_binario("letters.txt", "r")` en `file`. |
| [9](u7ej09.py#L9) | Ejecuta `file.seek(5, 0)` con los valores disponibles en este punto. |
| [10](u7ej09.py#L10) | Guarda `file.read(1)` en `byteLeido1`. |
| [11](u7ej09.py#L11) | Toma esta rama si `byteLeido1` se cumple. |
| [12](u7ej09.py#L12) | Guarda `byteLeido1.decode("latin-1")` en `ch`. |
| [13](u7ej09.py#L13) | Imprime `f"5 bytes desde el inicio: {ch}"`. |
| [16](u7ej09.py#L16) | Ejecuta `file.seek(-10, 2)` con los valores disponibles en este punto. |
| [17](u7ej09.py#L17) | Guarda `file.read(1)` en `byteLeido2`. |
| [18](u7ej09.py#L18) | Toma esta rama si `byteLeido2` se cumple. |
| [19](u7ej09.py#L19) | Guarda `byteLeido2.decode("latin-1")` en `ch`. |
| [20](u7ej09.py#L20) | Imprime `f"10mo byte desde el fin: {ch}"`. |
| [23](u7ej09.py#L23) | Ejecuta `file.seek(3, 1)` con los valores disponibles en este punto. |
| [24](u7ej09.py#L24) | Guarda `file.read(1)` en `byteLeido3`. |
| [25](u7ej09.py#L25) | Toma esta rama si `byteLeido3` se cumple. |
| [26](u7ej09.py#L26) | Guarda `byteLeido3.decode("latin-1")` en `ch`. |
| [27](u7ej09.py#L27) | Imprime `f"3 bytes desde la poscion actual: {ch}"`. |
| [28](u7ej09.py#L28) | Toma esta rama si `file is not None` se cumple. |
| [29](u7ej09.py#L29) | Ejecuta `file.close()` con los valores disponibles en este punto. |
| [30](u7ej09.py#L30) | Termina aquí la función y devuelve `0`. |

<a id="u7ej09-l32"></a>

| Línea | Qué hace |
|---:|---|
| [32](u7ej09.py#L32) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [33](u7ej09.py#L33) | Intenta la operación que puede fallar. |
| [34](u7ej09.py#L34) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [35](u7ej09.py#L35) | Define qué ocurre en la ruta `except OSError`. |
| [36](u7ej09.py#L36) | Termina aquí la función y devuelve `None`. |

<a id="u7ej09-l38"></a>

| Línea | Qué hace |
|---:|---|
| [38](u7ej09.py#L38) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [39](u7ej09.py#L39) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej10.py](u7ej10.py)

Este programa lee de forma aleatoria un registro en un archivo
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej10.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej10-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej10.py#L2) | Carga `import struct` para usar sus funciones o tipos en este archivo. |
| [3](u7ej10.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](u7ej10.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u7ej10-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u7ej10.py#L6) | Define `class Info`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u7ej10.py#L7) | Guarda `""` en `str`. |
| [8](u7ej10.py#L8) | Guarda `0` en `int`. |
| [9](u7ej10.py#L9) | Guarda `""` en `str`. |
| [10](u7ej10.py#L10) | Guarda `""` en `str`. |
| [11](u7ej10.py#L11) | Guarda `""` en `str`. |
| [13](u7ej10.py#L13) | Guarda `51` en `NAME_SIZE`. |
| [14](u7ej10.py#L14) | Guarda `51` en `ADDR_SIZE`. |
| [15](u7ej10.py#L15) | Guarda `14` en `PHONE_SIZE`. |

<a id="u7ej10-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](u7ej10.py#L17) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [18](u7ej10.py#L18) | Guarda `Info()` en `person`. |
| [19](u7ej10.py#L19) | Guarda `None` en `people`. |
| [21](u7ej10.py#L21) | Guarda `abrir_binario("curso.dat", "r")` en `people`. |
| [23](u7ej10.py#L23) | Toma esta rama si `people is None` se cumple. |
| [24](u7ej10.py#L24) | Muestra sin cambiar de línea `"Error abriendo el archivo.  Fin del programa.\n"`. |
| [25](u7ej10.py#L25) | Termina aquí la función y devuelve `0`. |
| [27](u7ej10.py#L27) | Muestra sin cambiar de línea `"Record 1:\n"`. |
| [28](u7ej10.py#L28) | Ejecuta `people.seek(byteNum(1), 0)` con los valores disponibles en este punto. |
| [29](u7ej10.py#L29) | Guarda `leerInfo(people)` en `registroLeido0`. |
| [30](u7ej10.py#L30) | Toma esta rama si `registroLeido0 is not None` se cumple. |
| [31](u7ej10.py#L31) | Guarda `registroLeido0` en `person`. |
| [32](u7ej10.py#L32) | Ejecuta `showRec(person)` con los valores disponibles en este punto. |
| [34](u7ej10.py#L34) | Muestra sin cambiar de línea `"\nRecord 0:\n"`. |
| [35](u7ej10.py#L35) | Ejecuta `people.seek(byteNum(0), 0)` con los valores disponibles en este punto. |
| [36](u7ej10.py#L36) | Guarda `leerInfo(people)` en `registroLeido1`. |
| [37](u7ej10.py#L37) | Toma esta rama si `registroLeido1 is not None` se cumple. |
| [38](u7ej10.py#L38) | Guarda `registroLeido1` en `person`. |
| [39](u7ej10.py#L39) | Ejecuta `showRec(person)` con los valores disponibles en este punto. |
| [41](u7ej10.py#L41) | Toma esta rama si `people is not None` se cumple. |
| [42](u7ej10.py#L42) | Ejecuta `people.close()` con los valores disponibles en este punto. |
| [43](u7ej10.py#L43) | Termina aquí la función y devuelve `0`. |

<a id="u7ej10-l45"></a>

| Línea | Qué hace |
|---:|---|
| [45](u7ej10.py#L45) | Define `byteNum` con los parámetros `recNum`. El cuerpo se ejecuta al invocarla. |
| [46](u7ej10.py#L46) | Termina aquí la función y devuelve `172 * recNum`. |

<a id="u7ej10-l48"></a>

| Línea | Qué hace |
|---:|---|
| [48](u7ej10.py#L48) | Define `showRec` con los parámetros `record`. El cuerpo se ejecuta al invocarla. |
| [49](u7ej10.py#L49) | Muestra sin cambiar de línea `"Nombre             : "`. |
| [50](u7ej10.py#L50) | Imprime `f"{record.name}"`. |
| [51](u7ej10.py#L51) | Muestra sin cambiar de línea `"Edad               : "`. |
| [52](u7ej10.py#L52) | Imprime `f"{record.age}"`. |
| [53](u7ej10.py#L53) | Muestra sin cambiar de línea `"Direccion (linea 1): "`. |
| [54](u7ej10.py#L54) | Imprime `f"{record.address1}"`. |
| [55](u7ej10.py#L55) | Muestra sin cambiar de línea `"Direccion (linea 2): "`. |
| [56](u7ej10.py#L56) | Imprime `f"{record.address2}"`. |
| [57](u7ej10.py#L57) | Muestra sin cambiar de línea `"Telefono           : "`. |
| [58](u7ej10.py#L58) | Imprime `f"{record.phone}"`. |

<a id="u7ej10-l60"></a>

| Línea | Qué hace |
|---:|---|
| [60](u7ej10.py#L60) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [61](u7ej10.py#L61) | Intenta la operación que puede fallar. |
| [62](u7ej10.py#L62) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [63](u7ej10.py#L63) | Define qué ocurre en la ruta `except OSError`. |
| [64](u7ej10.py#L64) | Termina aquí la función y devuelve `None`. |

<a id="u7ej10-l66"></a>

| Línea | Qué hace |
|---:|---|
| [66](u7ej10.py#L66) | Define `leerInfo` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [67](u7ej10.py#L67) | Guarda `archivo.read(172) if archivo is not None else b""` en `bloque`. |
| [68](u7ej10.py#L68) | Toma esta rama si `len(bloque) != 172` se cumple. |
| [69](u7ej10.py#L69) | Termina aquí la función y devuelve `None`. |
| [70](u7ej10.py#L70) | Guarda `Info()` en `dato`. |
| [71](u7ej10.py#L71) | Guarda `struct.unpack("<51sxi51s51s14s", bloque)` en `campos`. |
| [72](u7ej10.py#L72) | Guarda `campos[0].split(b"\0", 1)[0].decode("utf-8", errors="replace")` en `dato.name`. |
| [73](u7ej10.py#L73) | Guarda `campos[1]` en `dato.age`. |
| [74](u7ej10.py#L74) | Guarda `campos[2].split(b"\0", 1)[0].decode("utf-8", errors="replace")` en `dato.address1`. |
| [75](u7ej10.py#L75) | Guarda `campos[3].split(b"\0", 1)[0].decode("utf-8", errors="replace")` en `dato.address2`. |
| [76](u7ej10.py#L76) | Guarda `campos[4].split(b"\0", 1)[0].decode("utf-8", errors="replace")` en `dato.phone`. |
| [77](u7ej10.py#L77) | Termina aquí la función y devuelve `dato`. |

<a id="u7ej10-l79"></a>

| Línea | Qué hace |
|---:|---|
| [79](u7ej10.py#L79) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [80](u7ej10.py#L80) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej11.py](u7ej11.py)

Este programa demuestra el uso de la funcion tellg
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej11.cpp).

**Prueba:** comparación con C++. Entrada: `2 S 27 N`.

<a id="u7ej11-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej11.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u7ej11-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u7ej11.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u7ej11.py#L5) | Guarda `0` en `offset`. |
| [7](u7ej11.py#L7) | Guarda `0` en `numBytes`. |
| [9](u7ej11.py#L9) | Guarda `""` en `ch`. |
| [11](u7ej11.py#L11) | Guarda `""` en `again`. |
| [14](u7ej11.py#L14) | Guarda `None` en `file`. |
| [15](u7ej11.py#L15) | Guarda `abrir_binario("letters.txt", "r")` en `file`. |
| [17](u7ej11.py#L17) | Ejecuta `file.seek(0, 2)` con los valores disponibles en este punto. |
| [18](u7ej11.py#L18) | Guarda `file.tell()` en `numBytes`. |
| [19](u7ej11.py#L19) | Muestra sin cambiar de línea `f"El archivo tiene {numBytes} bytes.\n"`. |
| [21](u7ej11.py#L21) | Ejecuta `file.seek(0, 0)` con los valores disponibles en este punto. |
| [23](u7ej11.py#L23) | Repite el bloque mientras `True` se cumple. |
| [25](u7ej11.py#L25) | Imprime `f"Posicion actual: {file.tell()}"`. |
| [27](u7ej11.py#L27) | Muestra sin cambiar de línea `"Entre la posicion (offset) a la que quiere moverse desde el inicio: "`. |
| [28](u7ej11.py#L28) | Lee el siguiente dato y lo convierte a número para `offset`. |
| [31](u7ej11.py#L31) | Toma esta rama si `offset >= numBytes` se cumple. |
| [32](u7ej11.py#L32) | Muestra sin cambiar de línea `"No puede leer una posicion luego del fin del archivo.\n"`. |
| [33](u7ej11.py#L33) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [34](u7ej11.py#L34) | Ejecuta `file.seek(offset, 0)` con los valores disponibles en este punto. |
| [35](u7ej11.py#L35) | Guarda `file.read(1)` en `byteLeido1`. |
| [36](u7ej11.py#L36) | Toma esta rama si `byteLeido1` se cumple. |
| [37](u7ej11.py#L37) | Guarda `byteLeido1.decode("latin-1")` en `ch`. |
| [38](u7ej11.py#L38) | Imprime `f"Caracter leido: {ch}"`. |
| [39](u7ej11.py#L39) | Muestra sin cambiar de línea `"Leer otro caracter (S/N)? "`. |
| [40](u7ej11.py#L40) | Lee el siguiente dato para `again`. |
| [41](u7ej11.py#L41) | Toma esta rama si `not ((again == 'S') or (again == 's'))` se cumple. |
| [42](u7ej11.py#L42) | Sale del ciclo o de la alternativa actual. |
| [45](u7ej11.py#L45) | Toma esta rama si `file is not None` se cumple. |
| [46](u7ej11.py#L46) | Ejecuta `file.close()` con los valores disponibles en este punto. |
| [47](u7ej11.py#L47) | Termina aquí la función y devuelve `0`. |
| [50](u7ej11.py#L50) | Guarda `""` en `pendiente`. |

Líneas [52–58](u7ej11.py#L52): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [59–66](u7ej11.py#L59): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [67–77](u7ej11.py#L67): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

<a id="u7ej11-l78"></a>

| Línea | Qué hace |
|---:|---|
| [78](u7ej11.py#L78) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [79](u7ej11.py#L79) | Intenta la operación que puede fallar. |
| [80](u7ej11.py#L80) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [81](u7ej11.py#L81) | Define qué ocurre en la ruta `except OSError`. |
| [82](u7ej11.py#L82) | Termina aquí la función y devuelve `None`. |

<a id="u7ej11-l84"></a>

| Línea | Qué hace |
|---:|---|
| [84](u7ej11.py#L84) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [85](u7ej11.py#L85) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej12.py](u7ej12.py)

Programa que agrega registros a un archivo (los registros no tendran datos)
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej12.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej12-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej12.py#L2) | Carga `import struct` para usar sus funciones o tipos en este archivo. |
| [3](u7ej12.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](u7ej12.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u7ej12-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u7ej12.py#L6) | Define `class InventoryItem`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u7ej12.py#L7) | Guarda `""` en `str`. |
| [8](u7ej12.py#L8) | Guarda `0` en `int`. |
| [9](u7ej12.py#L9) | Guarda `0.0` en `float`. |
| [11](u7ej12.py#L11) | Guarda `31` en `DESC_SIZE`. |
| [12](u7ej12.py#L12) | Guarda `5` en `NUM_RECORDS`. |

<a id="u7ej12-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](u7ej12.py#L14) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](u7ej12.py#L16) | Guarda `InventoryItem("", 0, 0.0)` en `record`. |
| [18](u7ej12.py#L18) | Guarda `None` en `inventory`. |
| [19](u7ej12.py#L19) | Guarda `abrir_binario("invent.dat", "w")` en `inventory`. |
| [21](u7ej12.py#L21) | Recorre `count in range(0, NUM_RECORDS)`; el límite final de `range` queda fuera del recorrido. |
| [22](u7ej12.py#L22) | Imprime `f"Escribiendo el record {count}"`. |
| [23](u7ej12.py#L23) | Ejecuta `escribirInventoryItem(inventory, record)` con los valores disponibles en este punto. |
| [25](u7ej12.py#L25) | Toma esta rama si `inventory is not None` se cumple. |
| [26](u7ej12.py#L26) | Ejecuta `inventory.close()` con los valores disponibles en este punto. |
| [27](u7ej12.py#L27) | Termina aquí la función y devuelve `0`. |

<a id="u7ej12-l29"></a>

| Línea | Qué hace |
|---:|---|
| [29](u7ej12.py#L29) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [30](u7ej12.py#L30) | Intenta la operación que puede fallar. |
| [31](u7ej12.py#L31) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [32](u7ej12.py#L32) | Define qué ocurre en la ruta `except OSError`. |
| [33](u7ej12.py#L33) | Termina aquí la función y devuelve `None`. |

<a id="u7ej12-l35"></a>

| Línea | Qué hace |
|---:|---|
| [35](u7ej12.py#L35) | Define `escribirInventoryItem` con los parámetros `archivo, dato`. El cuerpo se ejecuta al invocarla. |
| [36](u7ej12.py#L36) | Ejecuta `archivo.write(struct.pack("<31sxi4xd", dato.desc.encode("utf-8"), dato.qty, dato.price))` con los valores disponibles en este punto. |

<a id="u7ej12-l38"></a>

| Línea | Qué hace |
|---:|---|
| [38](u7ej12.py#L38) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [39](u7ej12.py#L39) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej13.py](u7ej13.py)

Este programa muestra el contenido del archivo de inventario
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej13.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej13-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej13.py#L2) | Carga `import struct` para usar sus funciones o tipos en este archivo. |
| [3](u7ej13.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](u7ej13.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u7ej13-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u7ej13.py#L6) | Define `class InventoryItem`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u7ej13.py#L7) | Guarda `""` en `str`. |
| [8](u7ej13.py#L8) | Guarda `0` en `int`. |
| [9](u7ej13.py#L9) | Guarda `0.0` en `float`. |
| [11](u7ej13.py#L11) | Guarda `31` en `DESC_SIZE`. |

<a id="u7ej13-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](u7ej13.py#L13) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](u7ej13.py#L14) | Guarda `InventoryItem()` en `record`. |
| [17](u7ej13.py#L17) | Guarda `None` en `inventory`. |
| [18](u7ej13.py#L18) | Guarda `abrir_binario("invent.dat", "r")` en `inventory`. |
| [19](u7ej13.py#L19) | Guarda `False` en `fininventory`. |
| [22](u7ej13.py#L22) | Guarda `leerInventoryItem(inventory)` en `registroLeido0`. |
| [23](u7ej13.py#L23) | Guarda `registroLeido0 is None` en `fininventory`. |
| [24](u7ej13.py#L24) | Toma esta rama si `registroLeido0 is not None` se cumple. |
| [25](u7ej13.py#L25) | Guarda `registroLeido0` en `record`. |
| [29](u7ej13.py#L29) | Repite el bloque mientras `not fininventory` se cumple. |
| [30](u7ej13.py#L30) | Muestra sin cambiar de línea `"Descripcion: "`. |
| [31](u7ej13.py#L31) | Imprime `f"{record.desc}"`. |
| [32](u7ej13.py#L32) | Muestra sin cambiar de línea `"Cantidad   : "`. |
| [33](u7ej13.py#L33) | Imprime `f"{record.qty}"`. |
| [34](u7ej13.py#L34) | Muestra sin cambiar de línea `"Precio     : "`. |
| [35](u7ej13.py#L35) | Imprime `f"{record.price:.6g}\n"`. |
| [36](u7ej13.py#L36) | Guarda `leerInventoryItem(inventory)` en `registroLeido1`. |
| [37](u7ej13.py#L37) | Guarda `registroLeido1 is None` en `fininventory`. |
| [38](u7ej13.py#L38) | Toma esta rama si `registroLeido1 is not None` se cumple. |
| [39](u7ej13.py#L39) | Guarda `registroLeido1` en `record`. |
| [41](u7ej13.py#L41) | Toma esta rama si `inventory is not None` se cumple. |
| [42](u7ej13.py#L42) | Ejecuta `inventory.close()` con los valores disponibles en este punto. |
| [43](u7ej13.py#L43) | Termina aquí la función y devuelve `0`. |

<a id="u7ej13-l45"></a>

| Línea | Qué hace |
|---:|---|
| [45](u7ej13.py#L45) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [46](u7ej13.py#L46) | Intenta la operación que puede fallar. |
| [47](u7ej13.py#L47) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [48](u7ej13.py#L48) | Define qué ocurre en la ruta `except OSError`. |
| [49](u7ej13.py#L49) | Termina aquí la función y devuelve `None`. |

<a id="u7ej13-l51"></a>

| Línea | Qué hace |
|---:|---|
| [51](u7ej13.py#L51) | Define `leerInventoryItem` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [52](u7ej13.py#L52) | Guarda `archivo.read(48) if archivo is not None else b""` en `bloque`. |
| [53](u7ej13.py#L53) | Toma esta rama si `len(bloque) != 48` se cumple. |
| [54](u7ej13.py#L54) | Termina aquí la función y devuelve `None`. |
| [55](u7ej13.py#L55) | Guarda `InventoryItem()` en `dato`. |
| [56](u7ej13.py#L56) | Guarda `struct.unpack("<31sxi4xd", bloque)` en `campos`. |
| [57](u7ej13.py#L57) | Guarda `campos[0].split(b"\0", 1)[0].decode("utf-8", errors="replace")` en `dato.desc`. |
| [58](u7ej13.py#L58) | Guarda `campos[1]` en `dato.qty`. |
| [59](u7ej13.py#L59) | Guarda `campos[2]` en `dato.price`. |
| [60](u7ej13.py#L60) | Termina aquí la función y devuelve `dato`. |

<a id="u7ej13-l62"></a>

| Línea | Qué hace |
|---:|---|
| [62](u7ej13.py#L62) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [63](u7ej13.py#L63) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej14.py](u7ej14.py)

Este programa permite al usuario editar un registro en especifico
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej14.cpp).

**Prueba:** comparación con C++. Entrada: `0 ↵ Goma ↵ 3 17.5`.

<a id="u7ej14-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej14.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](u7ej14.py#L3) | Carga `import struct` para usar sus funciones o tipos en este archivo. |
| [4](u7ej14.py#L4) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [6](u7ej14.py#L6) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

Líneas [7–13](u7ej14.py#L7): `class InventoryItem:`. Las instrucciones se repiten en [u7ej13.py, desde la línea 6](u7ej13.py#L6); [leer la explicación línea por línea](EXPLICACIONES.md#u7ej13-l6).

<a id="u7ej14-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](u7ej14.py#L14) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](u7ej14.py#L15) | Guarda `InventoryItem()` en `record`. |
| [17](u7ej14.py#L17) | Guarda `0` en `recNum`. |
| [20](u7ej14.py#L20) | Guarda `None` en `inventory`. |
| [21](u7ej14.py#L21) | Guarda `abrir_binario("invent.dat", "r+")` en `inventory`. |
| [23](u7ej14.py#L23) | Muestra sin cambiar de línea `"Que record desea editar? "`. |
| [24](u7ej14.py#L24) | Lee el siguiente dato y lo convierte a número para `recNum`. |
| [26](u7ej14.py#L26) | Ejecuta `inventory.seek(recNum * 48, 0)` con los valores disponibles en este punto. |
| [27](u7ej14.py#L27) | Guarda `leerInventoryItem(inventory)` en `registroLeido0`. |
| [28](u7ej14.py#L28) | Toma esta rama si `registroLeido0 is not None` se cumple. |
| [29](u7ej14.py#L29) | Guarda `registroLeido0` en `record`. |
| [31](u7ej14.py#L31) | Muestra sin cambiar de línea `"Descripcion: "`. |
| [32](u7ej14.py#L32) | Imprime `f"{record.desc}"`. |
| [33](u7ej14.py#L33) | Muestra sin cambiar de línea `"Cantidad   : "`. |
| [34](u7ej14.py#L34) | Imprime `f"{record.qty}"`. |
| [35](u7ej14.py#L35) | Muestra sin cambiar de línea `"Precio     : "`. |
| [36](u7ej14.py#L36) | Imprime `f"{record.price:.6g}\n"`. |
| [38](u7ej14.py#L38) | Muestra sin cambiar de línea `"Introduzca los nuevos datos:\n"`. |
| [39](u7ej14.py#L39) | Muestra sin cambiar de línea `"Descripcion: "`. |
| [40](u7ej14.py#L40) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [41](u7ej14.py#L41) | Lee una línea completa para `record.desc`. |
| [42](u7ej14.py#L42) | Muestra sin cambiar de línea `"Cantidad   : "`. |
| [43](u7ej14.py#L43) | Lee el siguiente dato y lo convierte a número para `record.qty`. |
| [44](u7ej14.py#L44) | Muestra sin cambiar de línea `"Precio     : "`. |
| [45](u7ej14.py#L45) | Lee el siguiente dato y lo convierte a número para `record.price`. |
| [47](u7ej14.py#L47) | Ejecuta `inventory.seek(recNum * 48, 0)` con los valores disponibles en este punto. |
| [49](u7ej14.py#L49) | Ejecuta `escribirInventoryItem(inventory, record)` con los valores disponibles en este punto. |
| [51](u7ej14.py#L51) | Toma esta rama si `inventory is not None` se cumple. |
| [52](u7ej14.py#L52) | Ejecuta `inventory.close()` con los valores disponibles en este punto. |
| [53](u7ej14.py#L53) | Termina aquí la función y devuelve `0`. |
| [56](u7ej14.py#L56) | Guarda `""` en `pendiente`. |

Líneas [58–64](u7ej14.py#L58): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [65–72](u7ej14.py#L65): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [73–82](u7ej14.py#L73): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [83–89](u7ej14.py#L83): `def leer_linea_consola():`. Las instrucciones se repiten en [vect9.py, desde la línea 135](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/vect9.py#L135); [leer la explicación línea por línea](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/EXPLICACIONES.md#vect9-l135).

<a id="u7ej14-l90"></a>

| Línea | Qué hace |
|---:|---|
| [90](u7ej14.py#L90) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [91](u7ej14.py#L91) | Intenta la operación que puede fallar. |
| [92](u7ej14.py#L92) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [93](u7ej14.py#L93) | Define qué ocurre en la ruta `except OSError`. |
| [94](u7ej14.py#L94) | Termina aquí la función y devuelve `None`. |

Líneas [96–106](u7ej14.py#L96): `def leerInventoryItem(archivo):`. Las instrucciones se repiten en [u7ej13.py, desde la línea 51](u7ej13.py#L51); [leer la explicación línea por línea](EXPLICACIONES.md#u7ej13-l51).

<a id="u7ej14-l107"></a>

| Línea | Qué hace |
|---:|---|
| [107](u7ej14.py#L107) | Define `escribirInventoryItem` con los parámetros `archivo, dato`. El cuerpo se ejecuta al invocarla. |
| [108](u7ej14.py#L108) | Ejecuta `archivo.write(struct.pack("<31sxi4xd", dato.desc.encode("utf-8"), dato.qty, dato.price))` con los valores disponibles en este punto. |

<a id="u7ej14-l110"></a>

| Línea | Qué hace |
|---:|---|
| [110](u7ej14.py#L110) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [111](u7ej14.py#L111) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej15.py](u7ej15.py)

vacation packages.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej15.cpp).

**Prueba:** comparación con C++. Entrada: `reservas.dat ↵ 1 1 2 1 Y 5 x 6`.

<a id="u7ej15-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej15.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](u7ej15.py#L3) | Carga `import struct` para usar sus funciones o tipos en este archivo. |
| [4](u7ej15.py#L4) | Carga `from dataclasses import dataclass, field` para usar sus funciones o tipos en este archivo. |
| [6](u7ej15.py#L6) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u7ej15-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u7ej15.py#L7) | Define `class Package1`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](u7ej15.py#L8) | Guarda `0` en `int`. |
| [9](u7ej15.py#L9) | Guarda `0` en `int`. |
| [10](u7ej15.py#L10) | Guarda `0` en `int`. |
| [11](u7ej15.py#L11) | Guarda `0` en `int`. |
| [12](u7ej15.py#L12) | Guarda `0.0` en `float`. |
| [13](u7ej15.py#L13) | Guarda `0.0` en `float`. |
| [14](u7ej15.py#L14) | Guarda `0.0` en `float`. |
| [15](u7ej15.py#L15) | Guarda `0.0` en `float`. |
| [16](u7ej15.py#L16) | Guarda `0.0` en `float`. |
| [17](u7ej15.py#L17) | Guarda `0.0` en `float`. |
| [19](u7ej15.py#L19) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u7ej15-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](u7ej15.py#L20) | Define `class Package2`: agrupa los datos o comportamientos que se usarán juntos. |
| [21](u7ej15.py#L21) | Guarda `0` en `int`. |
| [22](u7ej15.py#L22) | Guarda `0` en `int`. |
| [23](u7ej15.py#L23) | Guarda `0` en `int`. |
| [24](u7ej15.py#L24) | Guarda `0.0` en `float`. |
| [25](u7ej15.py#L25) | Guarda `0.0` en `float`. |
| [26](u7ej15.py#L26) | Guarda `0.0` en `float`. |
| [27](u7ej15.py#L27) | Guarda `0.0` en `float`. |
| [28](u7ej15.py#L28) | Guarda `0.0` en `float`. |
| [30](u7ej15.py#L30) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u7ej15-l31"></a>

| Línea | Qué hace |
|---:|---|
| [31](u7ej15.py#L31) | Define `class Package3`: agrupa los datos o comportamientos que se usarán juntos. |
| [32](u7ej15.py#L32) | Guarda `0` en `int`. |
| [33](u7ej15.py#L33) | Guarda `0` en `int`. |
| [34](u7ej15.py#L34) | Guarda `0` en `int`. |
| [35](u7ej15.py#L35) | Guarda `0.0` en `float`. |
| [36](u7ej15.py#L36) | Guarda `0.0` en `float`. |
| [37](u7ej15.py#L37) | Guarda `0.0` en `float`. |
| [38](u7ej15.py#L38) | Guarda `0.0` en `float`. |
| [39](u7ej15.py#L39) | Guarda `0.0` en `float`. |
| [41](u7ej15.py#L41) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u7ej15-l42"></a>

| Línea | Qué hace |
|---:|---|
| [42](u7ej15.py#L42) | Define `class Package4`: agrupa los datos o comportamientos que se usarán juntos. |
| [43](u7ej15.py#L43) | Guarda `0` en `int`. |
| [44](u7ej15.py#L44) | Guarda `0` en `int`. |
| [45](u7ej15.py#L45) | Guarda `0.0` en `float`. |
| [46](u7ej15.py#L46) | Guarda `0.0` en `float`. |
| [47](u7ej15.py#L47) | Guarda `0.0` en `float`. |
| [48](u7ej15.py#L48) | Guarda `0.0` en `float`. |
| [49](u7ej15.py#L49) | Guarda `0.0` en `float`. |
| [51](u7ej15.py#L51) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u7ej15-l52"></a>

| Línea | Qué hace |
|---:|---|
| [52](u7ej15.py#L52) | Define `class Pack`: agrupa los datos o comportamientos que se usarán juntos. |
| [53](u7ej15.py#L53) | Guarda `field(default_factory=Package1)` en `Package1`. |
| [54](u7ej15.py#L54) | Guarda `field(default_factory=Package2)` en `Package2`. |
| [55](u7ej15.py#L55) | Guarda `field(default_factory=Package3)` en `Package3`. |
| [56](u7ej15.py#L56) | Guarda `field(default_factory=Package4)` en `Package4`. |
| [58](u7ej15.py#L58) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u7ej15-l59"></a>

| Línea | Qué hace |
|---:|---|
| [59](u7ej15.py#L59) | Define `class Reservation`: agrupa los datos o comportamientos que se usarán juntos. |
| [60](u7ej15.py#L60) | Guarda `0` en `int`. |
| [61](u7ej15.py#L61) | Guarda `field(default_factory=Pack)` en `Pack`. |
| [63](u7ej15.py#L63) | Guarda `350.0` en `CLIMB_RATE`. |
| [64](u7ej15.py#L64) | Guarda `1000.0` en `SCUBA_RATE`. |
| [65](u7ej15.py#L65) | Guarda `400.0` en `SKY_DIVE_RATE`. |
| [66](u7ej15.py#L66) | Guarda `700.0` en `CAVE_RATE`. |
| [67](u7ej15.py#L67) | Guarda `100.0` en `CLIMB_INSTRUCT`. |
| [68](u7ej15.py#L68) | Guarda `100.0` en `SCUBA_INSTRUCT`. |
| [69](u7ej15.py#L69) | Guarda `40.0` en `DAILY_CAMP_RENTAL`. |
| [70](u7ej15.py#L70) | Guarda `65.0` en `DAY_LODGE_1`. |
| [71](u7ej15.py#L71) | Guarda `120.0` en `DAY_LODGE_2`. |

<a id="u7ej15-l73"></a>

| Línea | Qué hace |
|---:|---|
| [73](u7ej15.py#L73) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [74](u7ej15.py#L74) | Guarda `0` en `selection`. |
| [75](u7ej15.py#L75) | Guarda `Reservation()` en `group`. |
| [76](u7ej15.py#L76) | Guarda `None` en `file`. |
| [77](u7ej15.py#L77) | Guarda `abrirReserva()` en `file`. |
| [78](u7ej15.py#L78) | Repite el bloque mientras `True` se cumple. |
| [79](u7ej15.py#L79) | Guarda `menu()` en `selection`. |
| [80](u7ej15.py#L80) | Toma esta rama si `selection == 1` se cumple. |
| [81](u7ej15.py#L81) | Ejecuta `climbing(group)` con los valores disponibles en este punto. |
| [82](u7ej15.py#L82) | Toma esta rama si `selection == 2` se cumple. |
| [83](u7ej15.py#L83) | Ejecuta `scuba(group)` con los valores disponibles en este punto. |
| [84](u7ej15.py#L84) | Toma esta rama si `selection == 3` se cumple. |
| [85](u7ej15.py#L85) | Ejecuta `skyDive(group)` con los valores disponibles en este punto. |
| [86](u7ej15.py#L86) | Toma esta rama si `selection == 4` se cumple. |
| [87](u7ej15.py#L87) | Ejecuta `spelunk(group)` con los valores disponibles en este punto. |
| [88](u7ej15.py#L88) | Toma esta rama si `selection == 5` se cumple. |
| [89](u7ej15.py#L89) | Ejecuta `showRes(file)` con los valores disponibles en este punto. |
| [90](u7ej15.py#L90) | Toma esta rama si `selection == 6` se cumple. |
| [91](u7ej15.py#L91) | Muestra sin cambiar de línea `"Exiting program.\n\n"`. |
| [92](u7ej15.py#L92) | Toma esta rama si `selection < 5` se cumple. |
| [93](u7ej15.py#L93) | Ejecuta `displayInfo(group)` con los valores disponibles en este punto. |
| [94](u7ej15.py#L94) | Ejecuta `saveInfo(group, file)` con los valores disponibles en este punto. |
| [95](u7ej15.py#L95) | Toma esta rama si `selection == 6` se cumple. |
| [96](u7ej15.py#L96) | Sale del ciclo o de la alternativa actual. |
| [97](u7ej15.py#L97) | Toma esta rama si `file is not None` se cumple. |
| [98](u7ej15.py#L98) | Ejecuta `file.close()` con los valores disponibles en este punto. |
| [99](u7ej15.py#L99) | Termina aquí la función y devuelve `0`. |

<a id="u7ej15-l101"></a>

| Línea | Qué hace |
|---:|---|
| [101](u7ej15.py#L101) | Define `abrirReserva` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [102](u7ej15.py#L102) | Guarda `None` en `file`. |
| [103](u7ej15.py#L103) | Guarda `256` en `SIZE`. |
| [104](u7ej15.py#L104) | Guarda `""` en `fileName`. |
| [105](u7ej15.py#L105) | Muestra sin cambiar de línea `"File name: "`. |
| [106](u7ej15.py#L106) | Lee una línea completa para `fileName`. |
| [107](u7ej15.py#L107) | Guarda `abrir_binario(fileName, "r+")` en `file`. |
| [108](u7ej15.py#L108) | Toma esta rama si `file is None` se cumple. |
| [109](u7ej15.py#L109) | Muestra sin cambiar de línea `f"Creating {fileName}...\n"`. |
| [111](u7ej15.py#L111) | Guarda `abrir_binario(fileName, "w")` en `file`. |
| [113](u7ej15.py#L113) | Toma esta rama si `file is not None` se cumple. |
| [114](u7ej15.py#L114) | Ejecuta `file.close()` con los valores disponibles en este punto. |
| [116](u7ej15.py#L116) | Guarda `abrir_binario(fileName, "r+")` en `file`. |
| [117](u7ej15.py#L117) | Termina aquí la función y devuelve `file`. |

<a id="u7ej15-l119"></a>

| Línea | Qué hace |
|---:|---|
| [119](u7ej15.py#L119) | Define `saveInfo` con los parámetros `group, file`. El cuerpo se ejecuta al invocarla. |
| [120](u7ej15.py#L120) | Guarda `""` en `yorN`. |
| [121](u7ej15.py#L121) | Muestra sin cambiar de línea `"Do you want to save this data? (Y/N) "`. |
| [122](u7ej15.py#L122) | Lee el siguiente dato para `yorN`. |
| [123](u7ej15.py#L123) | Guarda `yorN.upper()` en `yorN`. |
| [125](u7ej15.py#L125) | Repite el bloque mientras `yorN != 'Y') and (yorN != 'N'` se cumple. |
| [126](u7ej15.py#L126) | Muestra sin cambiar de línea `"Please enter Y or N\n"`. |
| [127](u7ej15.py#L127) | Lee el siguiente dato para `yorN`. |
| [128](u7ej15.py#L128) | Guarda `yorN.upper()` en `yorN`. |
| [130](u7ej15.py#L130) | Toma esta rama si `yorN == 'Y'` se cumple. |
| [131](u7ej15.py#L131) | Muestra sin cambiar de línea `"Saving reservation data.\n"`. |
| [132](u7ej15.py#L132) | Ejecuta `escribirReservation(file, group)` con los valores disponibles en este punto. |
| [133](u7ej15.py#L133) | Toma esta rama si `file is None` se cumple. |
| [134](u7ej15.py#L134) | Muestra sin cambiar de línea `"Could not write to file!\n"`. |

<a id="u7ej15-l136"></a>

| Línea | Qué hace |
|---:|---|
| [136](u7ej15.py#L136) | Define `menu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [137](u7ej15.py#L137) | Guarda `0` en `choice`. |
| [138](u7ej15.py#L138) | Muestra sin cambiar de línea `"High Adventure Travel Agency\n"`. |
| [139](u7ej15.py#L139) | Muestra sin cambiar de línea `"----------------------------\n"`. |
| [140](u7ej15.py#L140) | Muestra sin cambiar de línea `"1) Devil's Courthouse Adventure Weekend\n"`. |
| [141](u7ej15.py#L141) | Muestra sin cambiar de línea `"2) Scuba Bahama\n"`. |
| [142](u7ej15.py#L142) | Muestra sin cambiar de línea `"3) Sky Dive Colorado\n"`. |
| [143](u7ej15.py#L143) | Muestra sin cambiar de línea `"4) Barron Cliff Spelunk\n"`. |
| [144](u7ej15.py#L144) | Muestra sin cambiar de línea `"5) Show Booked Reservations\n"`. |
| [145](u7ej15.py#L145) | Muestra sin cambiar de línea `"6) Exit Program\n\n"`. |
| [146](u7ej15.py#L146) | Muestra sin cambiar de línea `"Enter 1, 2, 3, 4, 5, or 6: "`. |
| [147](u7ej15.py#L147) | Lee el siguiente dato y lo convierte a número para `choice`. |
| [148](u7ej15.py#L148) | Repite el bloque mientras `choice < 1) or (choice > 6` se cumple. |
| [149](u7ej15.py#L149) | Muestra sin cambiar de línea `"Invalid Selection\n"`. |
| [150](u7ej15.py#L150) | Lee el siguiente dato y lo convierte a número para `choice`. |
| [151](u7ej15.py#L151) | Termina aquí la función y devuelve `choice`. |

<a id="u7ej15-l153"></a>

| Línea | Qué hace |
|---:|---|
| [153](u7ej15.py#L153) | Define `climbing` con los parámetros `group`. El cuerpo se ejecuta al invocarla. |
| [154](u7ej15.py#L154) | Guarda `1` en `group.packNum`. |
| [155](u7ej15.py#L155) | Muestra sin cambiar de línea `"\nDevil's Courthouse Adventure Weekend\n"`. |
| [156](u7ej15.py#L156) | Muestra sin cambiar de línea `"------------------------------------\n"`. |
| [157](u7ej15.py#L157) | Muestra sin cambiar de línea `"How many will be going who need an instructor? "`. |
| [158](u7ej15.py#L158) | Lee el siguiente dato y lo convierte a número para `group.packs.climb.beginners`. |
| [159](u7ej15.py#L159) | Muestra sin cambiar de línea `"How many advanced climbers will be going? "`. |
| [160](u7ej15.py#L160) | Lee el siguiente dato y lo convierte a número para `group.packs.climb.advanced`. |
| [161](u7ej15.py#L161) | Guarda `group.packs.climb.beginners + group.packs.climb.advanced` en `group.packs.climb.num`. |
| [162](u7ej15.py#L162) | Muestra sin cambiar de línea `"How many will rent camping equipment? "`. |
| [163](u7ej15.py#L163) | Lee el siguiente dato y lo convierte a número para `group.packs.climb.needEquip`. |
| [165](u7ej15.py#L165) | Guarda `group.packs.climb.num * CLIMB_RATE` en `group.packs.climb.baseCharges`. |
| [166](u7ej15.py#L166) | Guarda `group.packs.climb.baseCharges` en `group.packs.climb.charges`. |
| [168](u7ej15.py#L168) | Toma esta rama si `group.packs.climb.num > 4` se cumple. |
| [169](u7ej15.py#L169) | Guarda `group.packs.climb.charges * .1` en `group.packs.climb.discount`. |
| [170](u7ej15.py#L170) | Resta del valor anterior de `group.packs.climb.charges` la expresión `group.packs.climb.discount`. |
| [171](u7ej15.py#L171) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [172](u7ej15.py#L172) | Guarda `0` en `group.packs.climb.discount`. |
| [174](u7ej15.py#L174) | Guarda `group.packs.climb.beginners * CLIMB_INSTRUCT` en `group.packs.climb.instruction`. |
| [175](u7ej15.py#L175) | Añade al valor anterior de `group.packs.climb.charges` la expresión `group.packs.climb.instruction`. |
| [177](u7ej15.py#L177) | Guarda `group.packs.climb.needEquip * DAILY_CAMP_RENTAL * 4` en `group.packs.climb.equipment`. |
| [178](u7ej15.py#L178) | Añade al valor anterior de `group.packs.climb.charges` la expresión `group.packs.climb.equipment`. |
| [180](u7ej15.py#L180) | Guarda `group.packs.climb.charges / 2.0` en `group.packs.climb.deposit`. |

<a id="u7ej15-l182"></a>

| Línea | Qué hace |
|---:|---|
| [182](u7ej15.py#L182) | Define `scuba` con los parámetros `group`. El cuerpo se ejecuta al invocarla. |
| [183](u7ej15.py#L183) | Guarda `2` en `group.packNum`. |
| [184](u7ej15.py#L184) | Muestra sin cambiar de línea `"\nScuba Bahama\n"`. |
| [185](u7ej15.py#L185) | Muestra sin cambiar de línea `"------------------------------------\n"`. |
| [186](u7ej15.py#L186) | Muestra sin cambiar de línea `"How many will be going who need an instructor? "`. |
| [187](u7ej15.py#L187) | Lee el siguiente dato y lo convierte a número para `group.packs.scuba.beginners`. |
| [188](u7ej15.py#L188) | Muestra sin cambiar de línea `"How many advanced scuba divers will be going? "`. |
| [189](u7ej15.py#L189) | Lee el siguiente dato y lo convierte a número para `group.packs.scuba.advanced`. |
| [190](u7ej15.py#L190) | Guarda `group.packs.scuba.beginners + group.packs.scuba.advanced` en `group.packs.scuba.num`. |
| [192](u7ej15.py#L192) | Guarda `group.packs.scuba.num * SCUBA_RATE` en `group.packs.scuba.baseCharges`. |
| [193](u7ej15.py#L193) | Guarda `group.packs.scuba.baseCharges` en `group.packs.scuba.charges`. |
| [195](u7ej15.py#L195) | Toma esta rama si `group.packs.scuba.num > 4` se cumple. |
| [196](u7ej15.py#L196) | Guarda `group.packs.scuba.charges * .1` en `group.packs.scuba.discount`. |
| [197](u7ej15.py#L197) | Resta del valor anterior de `group.packs.scuba.charges` la expresión `group.packs.scuba.discount`. |
| [198](u7ej15.py#L198) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [199](u7ej15.py#L199) | Guarda `0` en `group.packs.scuba.discount`. |
| [201](u7ej15.py#L201) | Guarda `group.packs.scuba.beginners * SCUBA_INSTRUCT` en `group.packs.scuba.instruction`. |
| [202](u7ej15.py#L202) | Añade al valor anterior de `group.packs.scuba.charges` la expresión `group.packs.scuba.instruction`. |
| [204](u7ej15.py#L204) | Guarda `group.packs.scuba.charges / 2.0` en `group.packs.scuba.deposit`. |

<a id="u7ej15-l206"></a>

| Línea | Qué hace |
|---:|---|
| [206](u7ej15.py#L206) | Define `skyDive` con los parámetros `group`. El cuerpo se ejecuta al invocarla. |
| [207](u7ej15.py#L207) | Guarda `3` en `group.packNum`. |
| [208](u7ej15.py#L208) | Muestra sin cambiar de línea `"\nSky Dive Colorado\n"`. |
| [209](u7ej15.py#L209) | Muestra sin cambiar de línea `"------------------------------------\n"`. |
| [210](u7ej15.py#L210) | Muestra sin cambiar de línea `"How many will be going? "`. |
| [211](u7ej15.py#L211) | Lee el siguiente dato y lo convierte a número para `group.packs.sky.num`. |
| [213](u7ej15.py#L213) | Guarda `group.packs.sky.num * SKY_DIVE_RATE` en `group.packs.sky.baseCharges`. |
| [214](u7ej15.py#L214) | Guarda `group.packs.sky.baseCharges` en `group.packs.sky.charges`. |
| [216](u7ej15.py#L216) | Toma esta rama si `group.packs.sky.num > 4` se cumple. |
| [217](u7ej15.py#L217) | Guarda `group.packs.sky.charges * .1` en `group.packs.sky.discount`. |
| [218](u7ej15.py#L218) | Resta del valor anterior de `group.packs.sky.charges` la expresión `group.packs.sky.discount`. |
| [219](u7ej15.py#L219) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [220](u7ej15.py#L220) | Guarda `0` en `group.packs.sky.discount`. |
| [222](u7ej15.py#L222) | Muestra sin cambiar de línea `"How may will stay at Wilderness Lodge? "`. |
| [223](u7ej15.py#L223) | Lee el siguiente dato y lo convierte a número para `group.packs.sky.lodge1`. |
| [224](u7ej15.py#L224) | Muestra sin cambiar de línea `"How many will stay at Luxury Inn? "`. |
| [225](u7ej15.py#L225) | Lee el siguiente dato y lo convierte a número para `group.packs.sky.lodge2`. |
| [226](u7ej15.py#L226) | Guarda `(group.packs.sky.lodge1 * DAY_LODGE_1) + (group.packs.sky.lodge2 * DAY_LODGE_2)` en `group.packs.sky.lodging`. |
| [227](u7ej15.py#L227) | Añade al valor anterior de `group.packs.sky.charges` la expresión `group.packs.sky.lodging`. |
| [229](u7ej15.py#L229) | Guarda `group.packs.sky.charges / 2.0` en `group.packs.sky.deposit`. |

<a id="u7ej15-l231"></a>

| Línea | Qué hace |
|---:|---|
| [231](u7ej15.py#L231) | Define `spelunk` con los parámetros `group`. El cuerpo se ejecuta al invocarla. |
| [232](u7ej15.py#L232) | Guarda `4` en `group.packNum`. |
| [233](u7ej15.py#L233) | Muestra sin cambiar de línea `"\nBarron Cliff spelunk Weekend\n"`. |
| [234](u7ej15.py#L234) | Muestra sin cambiar de línea `"------------------------------------\n"`. |
| [235](u7ej15.py#L235) | Muestra sin cambiar de línea `"How many will be going? "`. |
| [236](u7ej15.py#L236) | Lee el siguiente dato y lo convierte a número para `group.packs.spel.num`. |
| [237](u7ej15.py#L237) | Muestra sin cambiar de línea `"How many will rent camping equipment? "`. |
| [238](u7ej15.py#L238) | Lee el siguiente dato y lo convierte a número para `group.packs.spel.needEquip`. |
| [240](u7ej15.py#L240) | Guarda `group.packs.spel.num * CAVE_RATE` en `group.packs.spel.baseCharges`. |
| [241](u7ej15.py#L241) | Guarda `group.packs.spel.baseCharges` en `group.packs.spel.charges`. |
| [243](u7ej15.py#L243) | Toma esta rama si `group.packs.spel.num > 4` se cumple. |
| [244](u7ej15.py#L244) | Guarda `group.packs.spel.charges * .1` en `group.packs.spel.discount`. |
| [245](u7ej15.py#L245) | Resta del valor anterior de `group.packs.spel.charges` la expresión `group.packs.spel.discount`. |
| [246](u7ej15.py#L246) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [247](u7ej15.py#L247) | Guarda `0` en `group.packs.spel.discount`. |
| [249](u7ej15.py#L249) | Guarda `group.packs.spel.needEquip * DAILY_CAMP_RENTAL * 4` en `group.packs.spel.equipment`. |
| [250](u7ej15.py#L250) | Añade al valor anterior de `group.packs.spel.charges` la expresión `group.packs.spel.equipment`. |
| [252](u7ej15.py#L252) | Guarda `group.packs.spel.charges / 2.0` en `group.packs.spel.deposit`. |

<a id="u7ej15-l254"></a>

| Línea | Qué hace |
|---:|---|
| [254](u7ej15.py#L254) | Define `displayInfo` con los parámetros `group`. El cuerpo se ejecuta al invocarla. |
| [255](u7ej15.py#L255) | Toma esta rama si `group.packNum == 1` se cumple. |
| [256](u7ej15.py#L256) | Ejecuta `displayPack1(group)` con los valores disponibles en este punto. |
| [257](u7ej15.py#L257) | Toma esta rama si `group.packNum == 2` se cumple. |
| [258](u7ej15.py#L258) | Ejecuta `displayPack2(group)` con los valores disponibles en este punto. |
| [259](u7ej15.py#L259) | Toma esta rama si `group.packNum == 3` se cumple. |
| [260](u7ej15.py#L260) | Ejecuta `displayPack3(group)` con los valores disponibles en este punto. |
| [261](u7ej15.py#L261) | Toma esta rama si `group.packNum == 4` se cumple. |
| [262](u7ej15.py#L262) | Ejecuta `displayPack4(group)` con los valores disponibles en este punto. |
| [263](u7ej15.py#L263) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [264](u7ej15.py#L264) | Muestra sin cambiar de línea `"ERROR: Invalid package number.\n"`. |

<a id="u7ej15-l266"></a>

| Línea | Qué hace |
|---:|---|
| [266](u7ej15.py#L266) | Define `displayPack1` con los parámetros `group`. El cuerpo se ejecuta al invocarla. |
| [267](u7ej15.py#L267) | Muestra sin cambiar de línea `"Package: Devil's Courthouse Adventure Weekend\n"`. |
| [268](u7ej15.py#L268) | Imprime `f"Number in party:  {group.packs.climb.num}"`. |
| [269](u7ej15.py#L269) | Imprime `f"Base charges: ${group.packs.climb.baseCharges:.2f}"`. |
| [270](u7ej15.py#L270) | Imprime `f"Instruction cost: ${group.packs.climb.instruction:.2f}"`. |
| [271](u7ej15.py#L271) | Imprime `f"Equipment rental: ${group.packs.climb.equipment:.2f}"`. |
| [272](u7ej15.py#L272) | Imprime `f"Discount: ${group.packs.climb.discount:.2f}"`. |
| [273](u7ej15.py#L273) | Imprime `f"Total charges: ${group.packs.climb.charges:.2f}"`. |
| [274](u7ej15.py#L274) | Imprime `f"Required deposit: ${group.packs.climb.deposit:.2f}\n"`. |

<a id="u7ej15-l276"></a>

| Línea | Qué hace |
|---:|---|
| [276](u7ej15.py#L276) | Define `displayPack2` con los parámetros `group`. El cuerpo se ejecuta al invocarla. |
| [277](u7ej15.py#L277) | Muestra sin cambiar de línea `"Package: Scuba Bahama\n"`. |
| [278](u7ej15.py#L278) | Imprime `f"Number in party:  {group.packs.scuba.num}"`. |
| [279](u7ej15.py#L279) | Imprime `f"Base charges: ${group.packs.scuba.baseCharges:.2f}"`. |
| [280](u7ej15.py#L280) | Imprime `f"Instruction cost: ${group.packs.scuba.instruction:.2f}"`. |
| [281](u7ej15.py#L281) | Imprime `f"Discount: ${group.packs.scuba.discount:.2f}"`. |
| [282](u7ej15.py#L282) | Imprime `f"Total charges: ${group.packs.scuba.charges:.2f}"`. |
| [283](u7ej15.py#L283) | Imprime `f"Required deposit: ${group.packs.scuba.deposit:.2f}\n"`. |

<a id="u7ej15-l285"></a>

| Línea | Qué hace |
|---:|---|
| [285](u7ej15.py#L285) | Define `displayPack3` con los parámetros `group`. El cuerpo se ejecuta al invocarla. |
| [286](u7ej15.py#L286) | Muestra sin cambiar de línea `"Package: Sky Dive Colorado\n"`. |
| [287](u7ej15.py#L287) | Imprime `f"Number in party:  {group.packs.sky.num}"`. |
| [288](u7ej15.py#L288) | Imprime `f"Base charges: ${group.packs.sky.baseCharges:.2f}"`. |
| [289](u7ej15.py#L289) | Imprime `f"Lodging: ${group.packs.sky.lodging:.2f}"`. |
| [290](u7ej15.py#L290) | Imprime `f"Discount: ${group.packs.sky.discount:.2f}"`. |
| [291](u7ej15.py#L291) | Imprime `f"Total charges: ${group.packs.sky.charges:.2f}"`. |
| [292](u7ej15.py#L292) | Imprime `f"Required deposit: ${group.packs.sky.deposit:.2f}\n"`. |

<a id="u7ej15-l294"></a>

| Línea | Qué hace |
|---:|---|
| [294](u7ej15.py#L294) | Define `displayPack4` con los parámetros `group`. El cuerpo se ejecuta al invocarla. |
| [295](u7ej15.py#L295) | Muestra sin cambiar de línea `"Package: Barron Cliff Spelunk\n"`. |
| [296](u7ej15.py#L296) | Imprime `f"Number in party:  {group.packs.spel.num}"`. |
| [297](u7ej15.py#L297) | Imprime `f"Base charges: ${group.packs.spel.baseCharges:.2f}"`. |
| [298](u7ej15.py#L298) | Imprime `f"Equipment rental: ${group.packs.spel.equipment:.2f}"`. |
| [299](u7ej15.py#L299) | Imprime `f"Discount: ${group.packs.spel.discount:.2f}"`. |
| [300](u7ej15.py#L300) | Imprime `f"Total charges: ${group.packs.spel.charges:.2f}"`. |
| [301](u7ej15.py#L301) | Imprime `f"Required deposit: ${group.packs.spel.deposit:.2f}\n"`. |

<a id="u7ej15-l303"></a>

| Línea | Qué hace |
|---:|---|
| [303](u7ej15.py#L303) | Define `showRes` con los parámetros `file`. El cuerpo se ejecuta al invocarla. |
| [304](u7ej15.py#L304) | Guarda `Reservation()` en `temp`. |
| [305](u7ej15.py#L305) | Guarda `""` en `skip`. |
| [306](u7ej15.py#L306) | Ejecuta `file.seek(0, 0)` con los valores disponibles en este punto. |
| [308](u7ej15.py#L308) | Guarda `leerReservation(file)` en `registroLeido0`. |
| [309](u7ej15.py#L309) | Guarda `registroLeido0 is None` en `finfile`. |
| [310](u7ej15.py#L310) | Toma esta rama si `registroLeido0 is not None` se cumple. |
| [311](u7ej15.py#L311) | Guarda `registroLeido0` en `temp`. |
| [312](u7ej15.py#L312) | Repite el bloque mientras `not finfile` se cumple. |
| [313](u7ej15.py#L313) | Ejecuta `displayInfo(temp)` con los valores disponibles en este punto. |
| [314](u7ej15.py#L314) | Muestra sin cambiar de línea `"Type a character and press Enter to continue:"`. |
| [315](u7ej15.py#L315) | Lee el siguiente dato para `skip`. |
| [316](u7ej15.py#L316) | Guarda `leerReservation(file)` en `registroLeido1`. |
| [317](u7ej15.py#L317) | Guarda `registroLeido1 is None` en `finfile`. |
| [318](u7ej15.py#L318) | Toma esta rama si `registroLeido1 is not None` se cumple. |
| [319](u7ej15.py#L319) | Guarda `registroLeido1` en `temp`. |
| [320](u7ej15.py#L320) | Toma esta rama si `file is None` se cumple. |
| [321](u7ej15.py#L321) | El bloque no necesita otra operación. |
| [325](u7ej15.py#L325) | Guarda `""` en `pendiente`. |

Líneas [327–333](u7ej15.py#L327): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [334–341](u7ej15.py#L334): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [342–351](u7ej15.py#L342): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [352–358](u7ej15.py#L352): `def leer_linea_consola():`. Las instrucciones se repiten en [vect9.py, desde la línea 135](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/vect9.py#L135); [leer la explicación línea por línea](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/EXPLICACIONES.md#vect9-l135).

<a id="u7ej15-l359"></a>

| Línea | Qué hace |
|---:|---|
| [359](u7ej15.py#L359) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [360](u7ej15.py#L360) | Intenta la operación que puede fallar. |
| [361](u7ej15.py#L361) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [362](u7ej15.py#L362) | Define qué ocurre en la ruta `except OSError`. |
| [363](u7ej15.py#L363) | Termina aquí la función y devuelve `None`. |

<a id="u7ej15-l365"></a>

| Línea | Qué hace |
|---:|---|
| [365](u7ej15.py#L365) | Define `leerReservation` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [366](u7ej15.py#L366) | Guarda `archivo.read(72) if archivo is not None else b""` en `bloque`. |
| [367](u7ej15.py#L367) | Toma esta rama si `len(bloque) != 72` se cumple. |
| [368](u7ej15.py#L368) | Termina aquí la función y devuelve `None`. |
| [369](u7ej15.py#L369) | Guarda `Reservation()` en `dato`. |
| [370](u7ej15.py#L370) | Guarda `struct.unpack_from("<i", bloque)[0]` en `dato.packNum`. |
| [371](u7ej15.py#L371) | Toma esta rama si `dato.packNum == 1` se cumple. |
| [372](u7ej15.py#L372) | Guarda `struct.unpack("<i4xiiiidddddd", bloque)` en `campos`. |
| [373](u7ej15.py#L373) | Guarda `campos[1]` en `dato.packs.climb.num`. |
| [374](u7ej15.py#L374) | Guarda `campos[2]` en `dato.packs.climb.beginners`. |
| [375](u7ej15.py#L375) | Guarda `campos[3]` en `dato.packs.climb.advanced`. |
| [376](u7ej15.py#L376) | Guarda `campos[4]` en `dato.packs.climb.needEquip`. |
| [377](u7ej15.py#L377) | Guarda `campos[5]` en `dato.packs.climb.baseCharges`. |
| [378](u7ej15.py#L378) | Guarda `campos[6]` en `dato.packs.climb.charges`. |
| [379](u7ej15.py#L379) | Guarda `campos[7]` en `dato.packs.climb.instruction`. |
| [380](u7ej15.py#L380) | Guarda `campos[8]` en `dato.packs.climb.equipment`. |
| [381](u7ej15.py#L381) | Guarda `campos[9]` en `dato.packs.climb.discount`. |
| [382](u7ej15.py#L382) | Guarda `campos[10]` en `dato.packs.climb.deposit`. |
| [383](u7ej15.py#L383) | Toma esta rama si `dato.packNum == 2` se cumple. |
| [384](u7ej15.py#L384) | Guarda `struct.unpack("<i4xiii4xddddd8x", bloque)` en `campos`. |
| [385](u7ej15.py#L385) | Guarda `campos[1]` en `dato.packs.scuba.num`. |
| [386](u7ej15.py#L386) | Guarda `campos[2]` en `dato.packs.scuba.beginners`. |
| [387](u7ej15.py#L387) | Guarda `campos[3]` en `dato.packs.scuba.advanced`. |
| [388](u7ej15.py#L388) | Guarda `campos[4]` en `dato.packs.scuba.baseCharges`. |
| [389](u7ej15.py#L389) | Guarda `campos[5]` en `dato.packs.scuba.charges`. |
| [390](u7ej15.py#L390) | Guarda `campos[6]` en `dato.packs.scuba.instruction`. |
| [391](u7ej15.py#L391) | Guarda `campos[7]` en `dato.packs.scuba.discount`. |
| [392](u7ej15.py#L392) | Guarda `campos[8]` en `dato.packs.scuba.deposit`. |
| [393](u7ej15.py#L393) | Toma esta rama si `dato.packNum == 3` se cumple. |
| [394](u7ej15.py#L394) | Guarda `struct.unpack("<i4xiii4xddddd8x", bloque)` en `campos`. |
| [395](u7ej15.py#L395) | Guarda `campos[1]` en `dato.packs.sky.num`. |
| [396](u7ej15.py#L396) | Guarda `campos[2]` en `dato.packs.sky.lodge1`. |
| [397](u7ej15.py#L397) | Guarda `campos[3]` en `dato.packs.sky.lodge2`. |
| [398](u7ej15.py#L398) | Guarda `campos[4]` en `dato.packs.sky.baseCharges`. |
| [399](u7ej15.py#L399) | Guarda `campos[5]` en `dato.packs.sky.charges`. |
| [400](u7ej15.py#L400) | Guarda `campos[6]` en `dato.packs.sky.discount`. |
| [401](u7ej15.py#L401) | Guarda `campos[7]` en `dato.packs.sky.lodging`. |
| [402](u7ej15.py#L402) | Guarda `campos[8]` en `dato.packs.sky.deposit`. |
| [403](u7ej15.py#L403) | Toma esta rama si `dato.packNum == 4` se cumple. |
| [404](u7ej15.py#L404) | Guarda `struct.unpack("<i4xiiddddd16x", bloque)` en `campos`. |
| [405](u7ej15.py#L405) | Guarda `campos[1]` en `dato.packs.spel.num`. |
| [406](u7ej15.py#L406) | Guarda `campos[2]` en `dato.packs.spel.needEquip`. |
| [407](u7ej15.py#L407) | Guarda `campos[3]` en `dato.packs.spel.baseCharges`. |
| [408](u7ej15.py#L408) | Guarda `campos[4]` en `dato.packs.spel.charges`. |
| [409](u7ej15.py#L409) | Guarda `campos[5]` en `dato.packs.spel.equipment`. |
| [410](u7ej15.py#L410) | Guarda `campos[6]` en `dato.packs.spel.discount`. |
| [411](u7ej15.py#L411) | Guarda `campos[7]` en `dato.packs.spel.deposit`. |
| [412](u7ej15.py#L412) | Termina aquí la función y devuelve `dato`. |

<a id="u7ej15-l414"></a>

| Línea | Qué hace |
|---:|---|
| [414](u7ej15.py#L414) | Define `escribirReservation` con los parámetros `archivo, dato`. El cuerpo se ejecuta al invocarla. |
| [415](u7ej15.py#L415) | Toma esta rama si `dato.packNum == 1` se cumple. |
| [416](u7ej15.py#L416) | Ejecuta `archivo.write(struct.pack("<i4xiiiidddddd", dato.packNum, dato.packs.climb.num, dato.packs.climb.beginners, dato.packs.climb.advanced, dato.packs.climb.needEquip, dato.packs.climb.baseCharges, dato.packs.climb.charges, dato.packs.climb.instruction, dato.packs.climb.equipment, dato.packs.climb.discount, dato.packs.climb.deposit))` con los valores disponibles en este punto. |
| [417](u7ej15.py#L417) | Toma esta rama si `dato.packNum == 2` se cumple. |
| [418](u7ej15.py#L418) | Ejecuta `archivo.write(struct.pack("<i4xiii4xddddd8x", dato.packNum, dato.packs.scuba.num, dato.packs.scuba.beginners, dato.packs.scuba.advanced, dato.packs.scuba.baseCharges, dato.packs.scuba.charges, dato.packs.scuba.instruction, dato.packs.scuba.discount, dato.packs.scuba.deposit))` con los valores disponibles en este punto. |
| [419](u7ej15.py#L419) | Toma esta rama si `dato.packNum == 3` se cumple. |
| [420](u7ej15.py#L420) | Ejecuta `archivo.write(struct.pack("<i4xiii4xddddd8x", dato.packNum, dato.packs.sky.num, dato.packs.sky.lodge1, dato.packs.sky.lodge2, dato.packs.sky.baseCharges, dato.packs.sky.charges, dato.packs.sky.discount, dato.packs.sky.lodging, dato.packs.sky.deposit))` con los valores disponibles en este punto. |
| [421](u7ej15.py#L421) | Toma esta rama si `dato.packNum == 4` se cumple. |
| [422](u7ej15.py#L422) | Ejecuta `archivo.write(struct.pack("<i4xiiddddd16x", dato.packNum, dato.packs.spel.num, dato.packs.spel.needEquip, dato.packs.spel.baseCharges, dato.packs.spel.charges, dato.packs.spel.equipment, dato.packs.spel.discount, dato.packs.spel.deposit))` con los valores disponibles en este punto. |

<a id="u7ej15-l424"></a>

| Línea | Qué hace |
|---:|---|
| [424](u7ej15.py#L424) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [425](u7ej15.py#L425) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej16.py](u7ej16.py)

Sigue los datos desde el mensaje «Abriendo archivo» hasta «Fin del programa».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej16.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej16-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej16.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u7ej16.py#L3) | Guarda `None` en `dataFile`. |
| [4](u7ej16.py#L4) | Muestra sin cambiar de línea `"Abriendo archivo...\n"`. |
| [5](u7ej16.py#L5) | Guarda `abrir_w("libros.txt")` en `dataFile`. |
| [6](u7ej16.py#L6) | Muestra sin cambiar de línea `"Escribiendo en el archivo...\n"`. |
| [7](u7ej16.py#L7) | Ejecuta `dataFile.write("Expert Oracle PL/SQL\n")` con los valores disponibles en este punto. |
| [8](u7ej16.py#L8) | Ejecuta `dataFile.write("Ruby On Rails\n")` con los valores disponibles en este punto. |
| [9](u7ej16.py#L9) | Ejecuta `dataFile.write("Database Design Solutions\n")` con los valores disponibles en este punto. |
| [10](u7ej16.py#L10) | Ejecuta `dataFile.write("Starting Out C++\n")` con los valores disponibles en este punto. |
| [11](u7ej16.py#L11) | Ejecuta `dataFile.write("Oracle PL/SQL Best Practices\n")` con los valores disponibles en este punto. |
| [12](u7ej16.py#L12) | Muestra sin cambiar de línea `"Cerrando archivo...\n"`. |
| [13](u7ej16.py#L13) | Toma esta rama si `dataFile is not None` se cumple. |
| [14](u7ej16.py#L14) | Ejecuta `dataFile.close()` con los valores disponibles en este punto. |
| [15](u7ej16.py#L15) | Muestra sin cambiar de línea `"Fin del programa.\n"`. |
| [16](u7ej16.py#L16) | Termina aquí la función y devuelve `0`. |

<a id="u7ej16-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](u7ej16.py#L18) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [19](u7ej16.py#L19) | Intenta la operación que puede fallar. |
| [20](u7ej16.py#L20) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [21](u7ej16.py#L21) | Define qué ocurre en la ruta `except OSError`. |
| [22](u7ej16.py#L22) | Termina aquí la función y devuelve `None`. |

<a id="u7ej16-l24"></a>

| Línea | Qué hace |
|---:|---|
| [24](u7ej16.py#L24) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [25](u7ej16.py#L25) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej17.py](u7ej17.py)

Sigue los datos desde el mensaje «Abriendo archivo» hasta «Fin del programa».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej17.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej17-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej17.py#L2) | Carga `import os` para usar sus funciones o tipos en este archivo. |

<a id="u7ej17-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u7ej17.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u7ej17.py#L5) | Guarda `None` en `dataFile`. |
| [6](u7ej17.py#L6) | Guarda `""` en `linea`. |
| [7](u7ej17.py#L7) | Muestra sin cambiar de línea `"Abriendo archivo...\n\n"`. |
| [8](u7ej17.py#L8) | Guarda `abrir_r("libros.txt")` en `dataFile`. |
| [9](u7ej17.py#L9) | Toma esta rama si `dataFile is None` se cumple. |
| [10](u7ej17.py#L10) | Muestra sin cambiar de línea `"Error al abrir el archivo.\n"`. |
| [11](u7ej17.py#L11) | Muestra sin cambiar de línea `"Puede que el archivo no exista.\n"`. |
| [12](u7ej17.py#L12) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [13](u7ej17.py#L13) | Muestra sin cambiar de línea `"Leyendo el archivo...\n"`. |
| [14](u7ej17.py#L14) | Repite el bloque mientras `not (dataFile is None or dataFile.tell() == os.fstat(dataFile.fileno()).st_size)` se cumple. |
| [15](u7ej17.py#L15) | Lee una línea completa para `linea`. |
| [16](u7ej17.py#L16) | Imprime `f"{linea}"`. |
| [17](u7ej17.py#L17) | Muestra sin cambiar de línea `"Cerrando archivo...\n"`. |
| [18](u7ej17.py#L18) | Toma esta rama si `dataFile is not None` se cumple. |
| [19](u7ej17.py#L19) | Ejecuta `dataFile.close()` con los valores disponibles en este punto. |
| [20](u7ej17.py#L20) | Muestra sin cambiar de línea `"Fin del programa.\n"`. |
| [21](u7ej17.py#L21) | Termina aquí la función y devuelve `0`. |

<a id="u7ej17-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](u7ej17.py#L23) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [24](u7ej17.py#L24) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [25](u7ej17.py#L25) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

<a id="u7ej17-l27"></a>

| Línea | Qué hace |
|---:|---|
| [27](u7ej17.py#L27) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [28](u7ej17.py#L28) | Intenta la operación que puede fallar. |
| [29](u7ej17.py#L29) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [30](u7ej17.py#L30) | Define qué ocurre en la ruta `except OSError`. |
| [31](u7ej17.py#L31) | Termina aquí la función y devuelve `None`. |

<a id="u7ej17-l33"></a>

| Línea | Qué hace |
|---:|---|
| [33](u7ej17.py#L33) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [34](u7ej17.py#L34) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej18.py](u7ej18.py)

Sigue los datos desde el mensaje «Titulo» hasta «Desea agregar otra cancion (s/n)?».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej18.cpp).

**Prueba:** comparación con C++. Entrada: `Curso ↵ 120 ↵ N`.

<a id="u7ej18-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej18.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](u7ej18.py#L3) | Carga `import struct` para usar sus funciones o tipos en este archivo. |
| [4](u7ej18.py#L4) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [6](u7ej18.py#L6) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u7ej18-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u7ej18.py#L7) | Define `class Track`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](u7ej18.py#L8) | Guarda `0` en `int`. |
| [9](u7ej18.py#L9) | Guarda `""` en `str`. |
| [10](u7ej18.py#L10) | Guarda `0` en `int`. |

<a id="u7ej18-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](u7ej18.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](u7ej18.py#L13) | Guarda `Track()` en `track`. |
| [14](u7ej18.py#L14) | Guarda `""` en `continuar`. |
| [15](u7ej18.py#L15) | Guarda `None` en `musicFile`. |
| [16](u7ej18.py#L16) | Guarda `0` en `contador`. |
| [17](u7ej18.py#L17) | Guarda `abrir_binario("musica.dat", "w")` en `musicFile`. |
| [18](u7ej18.py#L18) | Repite el bloque mientras `True` se cumple. |
| [19](u7ej18.py#L19) | Guarda `contador` en `track.trackId`. |
| [20](u7ej18.py#L20) | Añade al valor anterior de `contador` la expresión `1`. |
| [21](u7ej18.py#L21) | Muestra sin cambiar de línea `"Titulo         : "`. |
| [22](u7ej18.py#L22) | Lee una línea completa para `track.titulo`. |
| [23](u7ej18.py#L23) | Muestra sin cambiar de línea `"Duracion (segs): "`. |
| [24](u7ej18.py#L24) | Lee el siguiente dato y lo convierte a número para `track.duracion`. |
| [25](u7ej18.py#L25) | Ejecuta `escribirTrack(musicFile, track)` con los valores disponibles en este punto. |
| [26](u7ej18.py#L26) | Muestra sin cambiar de línea `"\nDesea agregar otra cancion (s/n)? "`. |
| [27](u7ej18.py#L27) | Guarda `leer_caracter()` en `continuar`. |
| [28](u7ej18.py#L28) | Toma esta rama si `not (continuar.upper() == 'S')` se cumple. |
| [29](u7ej18.py#L29) | Sale del ciclo o de la alternativa actual. |
| [30](u7ej18.py#L30) | Toma esta rama si `musicFile is not None` se cumple. |
| [31](u7ej18.py#L31) | Ejecuta `musicFile.close()` con los valores disponibles en este punto. |
| [32](u7ej18.py#L32) | Termina aquí la función y devuelve `0`. |
| [35](u7ej18.py#L35) | Guarda `""` en `pendiente`. |

Líneas [37–43](u7ej18.py#L37): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [44–51](u7ej18.py#L44): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [52–61](u7ej18.py#L52): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [62–68](u7ej18.py#L62): `def leer_linea_consola():`. Las instrucciones se repiten en [vect9.py, desde la línea 135](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/vect9.py#L135); [leer la explicación línea por línea](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/EXPLICACIONES.md#vect9-l135).

<a id="u7ej18-l69"></a>

| Línea | Qué hace |
|---:|---|
| [69](u7ej18.py#L69) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [70](u7ej18.py#L70) | Intenta la operación que puede fallar. |
| [71](u7ej18.py#L71) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [72](u7ej18.py#L72) | Define qué ocurre en la ruta `except OSError`. |
| [73](u7ej18.py#L73) | Termina aquí la función y devuelve `None`. |

<a id="u7ej18-l75"></a>

| Línea | Qué hace |
|---:|---|
| [75](u7ej18.py#L75) | Define `escribirTrack` con los parámetros `archivo, dato`. El cuerpo se ejecuta al invocarla. |
| [76](u7ej18.py#L76) | Ejecuta `archivo.write(struct.pack("<i40si", dato.trackId, dato.titulo.encode("utf-8"), dato.duracion))` con los valores disponibles en este punto. |

<a id="u7ej18-l78"></a>

| Línea | Qué hace |
|---:|---|
| [78](u7ej18.py#L78) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [79](u7ej18.py#L79) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej19.py](u7ej19.py)

Sigue los datos desde el mensaje «Entre datos de contacto (0 - Salir)» hasta «Nombre».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej19.cpp).

**Prueba:** comparación con C++. Entrada: `Ana ↵ 19 ↵ 0`.

<a id="u7ej19-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej19.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](u7ej19.py#L3) | Carga `import struct` para usar sus funciones o tipos en este archivo. |
| [4](u7ej19.py#L4) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [6](u7ej19.py#L6) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u7ej19-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u7ej19.py#L7) | Define `class Contacto`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](u7ej19.py#L8) | Guarda `""` en `str`. |
| [9](u7ej19.py#L9) | Guarda `0` en `int`. |

<a id="u7ej19-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u7ej19.py#L11) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [12](u7ej19.py#L12) | Guarda `Contacto()` en `contc`. |
| [13](u7ej19.py#L13) | Guarda `None` en `datos`. |
| [14](u7ej19.py#L14) | Guarda `abrir_binario("contacto.dat", "a")` en `datos`. |
| [15](u7ej19.py#L15) | Muestra sin cambiar de línea `"Entre datos de contacto (0 - Salir):\n"`. |
| [16](u7ej19.py#L16) | Repite el bloque mientras `True` se cumple. |
| [17](u7ej19.py#L17) | Muestra sin cambiar de línea `"\nNombre: "`. |
| [18](u7ej19.py#L18) | Lee una línea completa para `contc.nombre`. |
| [19](u7ej19.py#L19) | Toma esta rama si `((contc.nombre > "0") - (contc.nombre < "0")) == 0` se cumple. |
| [20](u7ej19.py#L20) | Sale del ciclo o de la alternativa actual. |
| [21](u7ej19.py#L21) | Muestra sin cambiar de línea `"Edad  : "`. |
| [22](u7ej19.py#L22) | Lee el siguiente dato y lo convierte a número para `contc.edad`. |
| [23](u7ej19.py#L23) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [24](u7ej19.py#L24) | Ejecuta `escribirContacto(datos, contc)` con los valores disponibles en este punto. |
| [25](u7ej19.py#L25) | Toma esta rama si `datos is not None` se cumple. |
| [26](u7ej19.py#L26) | Ejecuta `datos.close()` con los valores disponibles en este punto. |
| [27](u7ej19.py#L27) | Termina aquí la función y devuelve `0`. |
| [30](u7ej19.py#L30) | Guarda `""` en `pendiente`. |

Líneas [32–38](u7ej19.py#L32): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [39–46](u7ej19.py#L39): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [47–56](u7ej19.py#L47): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [57–63](u7ej19.py#L57): `def leer_linea_consola():`. Las instrucciones se repiten en [vect9.py, desde la línea 135](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/vect9.py#L135); [leer la explicación línea por línea](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/EXPLICACIONES.md#vect9-l135).

<a id="u7ej19-l64"></a>

| Línea | Qué hace |
|---:|---|
| [64](u7ej19.py#L64) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [65](u7ej19.py#L65) | Intenta la operación que puede fallar. |
| [66](u7ej19.py#L66) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [67](u7ej19.py#L67) | Define qué ocurre en la ruta `except OSError`. |
| [68](u7ej19.py#L68) | Termina aquí la función y devuelve `None`. |

<a id="u7ej19-l70"></a>

| Línea | Qué hace |
|---:|---|
| [70](u7ej19.py#L70) | Define `escribirContacto` con los parámetros `archivo, dato`. El cuerpo se ejecuta al invocarla. |
| [71](u7ej19.py#L71) | Ejecuta `archivo.write(struct.pack("<30s2xI", dato.nombre.encode("utf-8"), dato.edad))` con los valores disponibles en este punto. |

<a id="u7ej19-l73"></a>

| Línea | Qué hace |
|---:|---|
| [73](u7ej19.py#L73) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [74](u7ej19.py#L74) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej20.py](u7ej20.py)

Sigue los datos desde el mensaje «Presione cualquier tecla para listar los contactos».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej20.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej20-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej20.py#L2) | Carga `import struct` para usar sus funciones o tipos en este archivo. |
| [3](u7ej20.py#L3) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [5](u7ej20.py#L5) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u7ej20-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u7ej20.py#L6) | Define `class Contacto`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u7ej20.py#L7) | Guarda `""` en `str`. |
| [8](u7ej20.py#L8) | Guarda `0` en `int`. |

<a id="u7ej20-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](u7ej20.py#L10) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [11](u7ej20.py#L11) | Guarda `Contacto()` en `contc`. |
| [12](u7ej20.py#L12) | Guarda `None` en `datos`. |
| [13](u7ej20.py#L13) | Guarda `abrir_binario("contacto.dat", "r")` en `datos`. |
| [14](u7ej20.py#L14) | Guarda `False` en `findatos`. |
| [15](u7ej20.py#L15) | Muestra sin cambiar de línea `"Presione cualquier tecla para listar los contactos:"`. |
| [16](u7ej20.py#L16) | Imprime `"\n"`. |
| [17](u7ej20.py#L17) | Guarda `leerContacto(datos)` en `registroLeido0`. |
| [18](u7ej20.py#L18) | Guarda `registroLeido0 is None` en `findatos`. |
| [19](u7ej20.py#L19) | Toma esta rama si `registroLeido0 is not None` se cumple. |
| [20](u7ej20.py#L20) | Guarda `registroLeido0` en `contc`. |
| [21](u7ej20.py#L21) | Repite el bloque mientras `not findatos` se cumple. |
| [22](u7ej20.py#L22) | Imprime `f"{contc.nombre:<30}\t{contc.edad:>5}"`. |
| [23](u7ej20.py#L23) | Guarda `leerContacto(datos)` en `registroLeido1`. |
| [24](u7ej20.py#L24) | Guarda `registroLeido1 is None` en `findatos`. |
| [25](u7ej20.py#L25) | Toma esta rama si `registroLeido1 is not None` se cumple. |
| [26](u7ej20.py#L26) | Guarda `registroLeido1` en `contc`. |
| [27](u7ej20.py#L27) | Toma esta rama si `datos is not None` se cumple. |
| [28](u7ej20.py#L28) | Ejecuta `datos.close()` con los valores disponibles en este punto. |
| [29](u7ej20.py#L29) | Termina aquí la función y devuelve `0`. |

<a id="u7ej20-l31"></a>

| Línea | Qué hace |
|---:|---|
| [31](u7ej20.py#L31) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [32](u7ej20.py#L32) | Intenta la operación que puede fallar. |
| [33](u7ej20.py#L33) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [34](u7ej20.py#L34) | Define qué ocurre en la ruta `except OSError`. |
| [35](u7ej20.py#L35) | Termina aquí la función y devuelve `None`. |

<a id="u7ej20-l37"></a>

| Línea | Qué hace |
|---:|---|
| [37](u7ej20.py#L37) | Define `leerContacto` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [38](u7ej20.py#L38) | Guarda `archivo.read(36) if archivo is not None else b""` en `bloque`. |
| [39](u7ej20.py#L39) | Toma esta rama si `len(bloque) != 36` se cumple. |
| [40](u7ej20.py#L40) | Termina aquí la función y devuelve `None`. |
| [41](u7ej20.py#L41) | Guarda `Contacto()` en `dato`. |
| [42](u7ej20.py#L42) | Guarda `struct.unpack("<30s2xI", bloque)` en `campos`. |
| [43](u7ej20.py#L43) | Guarda `campos[0].split(b"\0", 1)[0].decode("utf-8", errors="replace")` en `dato.nombre`. |
| [44](u7ej20.py#L44) | Guarda `campos[1]` en `dato.edad`. |
| [45](u7ej20.py#L45) | Termina aquí la función y devuelve `dato`. |

<a id="u7ej20-l47"></a>

| Línea | Qué hace |
|---:|---|
| [47](u7ej20.py#L47) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [48](u7ej20.py#L48) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej21.py](u7ej21.py)

Sigue los datos desde el mensaje «La 3ra fecha es» hasta «Fecha».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej21.cpp).

**Prueba:** comparación con C++. Entrada: `20261206`.

<a id="u7ej21-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej21.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u7ej21.py#L3) | Guarda `8` en `BYTES_READ_WRITE`. |
| [4](u7ej21.py#L4) | Guarda `""` en `fecha`. |
| [5](u7ej21.py#L5) | Guarda `0` en `bytes`. |
| [6](u7ej21.py#L6) | Guarda `0` en `skip`. |
| [7](u7ej21.py#L7) | Guarda `None` en `file`. |
| [8](u7ej21.py#L8) | Guarda `abrir_binario("fechas.txt", "r+")` en `file`. |
| [9](u7ej21.py#L9) | Ejecuta `file.seek(16, 0)` con los valores disponibles en este punto. |
| [10](u7ej21.py#L10) | Guarda `file.read(BYTES_READ_WRITE)` en `bloque1`. |
| [11](u7ej21.py#L11) | Toma esta rama si `len(bloque1) == BYTES_READ_WRITE` se cumple. |
| [12](u7ej21.py#L12) | Guarda `bloque1.split(b"\0", 1)[0].decode("utf-8")` en `fecha`. |
| [13](u7ej21.py#L13) | Imprime `f"La 3ra fecha es: {fecha}"`. |
| [14](u7ej21.py#L14) | Ejecuta `file.seek(int((6 * BYTES_READ_WRITE)), 0)` con los valores disponibles en este punto. |
| [15](u7ej21.py#L15) | Guarda `file.read(BYTES_READ_WRITE)` en `bloque2`. |
| [16](u7ej21.py#L16) | Toma esta rama si `len(bloque2) == BYTES_READ_WRITE` se cumple. |
| [17](u7ej21.py#L17) | Guarda `bloque2.split(b"\0", 1)[0].decode("utf-8")` en `fecha`. |
| [18](u7ej21.py#L18) | Imprime `f"La 7ma fecha es: {fecha}"`. |
| [19](u7ej21.py#L19) | Ejecuta `file.seek(0, 2)` con los valores disponibles en este punto. |
| [20](u7ej21.py#L20) | Guarda `file.tell()` en `bytes`. |
| [21](u7ej21.py#L21) | Muestra sin cambiar de línea `f"\nEl archivo tiene {bytes} bytes.\n"`. |
| [22](u7ej21.py#L22) | Muestra sin cambiar de línea `"\nEntre una nueva fecha (YYYYMMDD): "`. |
| [23](u7ej21.py#L23) | Lee una línea completa para `fecha`. |
| [24](u7ej21.py#L24) | Ejecuta `file.write(fecha.encode("utf-8")[:BYTES_READ_WRITE].ljust(BYTES_READ_WRITE, b"\0"))` con los valores disponibles en este punto. |
| [25](u7ej21.py#L25) | Añade al valor anterior de `bytes` la expresión `BYTES_READ_WRITE`. |
| [26](u7ej21.py#L26) | Ejecuta `file.seek(0, 0)` con los valores disponibles en este punto. |
| [27](u7ej21.py#L27) | Guarda `0` en `skip`. |
| [28](u7ej21.py#L28) | Repite el bloque mientras `(skip * BYTES_READ_WRITE) != bytes` se cumple. |
| [29](u7ej21.py#L29) | Ejecuta `file.seek(skip * BYTES_READ_WRITE, 0)` con los valores disponibles en este punto. |
| [30](u7ej21.py#L30) | Guarda `file.read(BYTES_READ_WRITE)` en `bloque3`. |
| [31](u7ej21.py#L31) | Toma esta rama si `len(bloque3) == BYTES_READ_WRITE` se cumple. |
| [32](u7ej21.py#L32) | Guarda `bloque3.split(b"\0", 1)[0].decode("utf-8")` en `fecha`. |
| [33](u7ej21.py#L33) | Añade al valor anterior de `skip` la expresión `1`. |
| [34](u7ej21.py#L34) | Imprime `f"Fecha {skip}: {fecha}"`. |
| [35](u7ej21.py#L35) | Toma esta rama si `file is not None` se cumple. |
| [36](u7ej21.py#L36) | Ejecuta `file.close()` con los valores disponibles en este punto. |
| [37](u7ej21.py#L37) | Termina aquí la función y devuelve `0`. |

<a id="u7ej21-l39"></a>

| Línea | Qué hace |
|---:|---|
| [39](u7ej21.py#L39) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [40](u7ej21.py#L40) | Intenta la operación que puede fallar. |
| [41](u7ej21.py#L41) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [42](u7ej21.py#L42) | Define qué ocurre en la ruta `except OSError`. |
| [43](u7ej21.py#L43) | Termina aquí la función y devuelve `None`. |

<a id="u7ej21-l45"></a>

| Línea | Qué hace |
|---:|---|
| [45](u7ej21.py#L45) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [46](u7ej21.py#L46) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej22.py](u7ej22.py)

Sigue los datos desde el mensaje «Ubicaciones [0 - para salir]» hasta «Longitud».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej22.cpp).

**Prueba:** comparación con C++. Entrada: `Sur ↵ 18.5 -69 ↵ 0`.

<a id="u7ej22-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej22.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](u7ej22.py#L3) | Carga `import struct` para usar sus funciones o tipos en este archivo. |
| [4](u7ej22.py#L4) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [6](u7ej22.py#L6) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u7ej22-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u7ej22.py#L7) | Define `class Ubicacion`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](u7ej22.py#L8) | Guarda `""` en `str`. |
| [9](u7ej22.py#L9) | Guarda `0.0` en `float`. |
| [10](u7ej22.py#L10) | Guarda `0.0` en `float`. |

<a id="u7ej22-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](u7ej22.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](u7ej22.py#L13) | Guarda `Ubicacion()` en `lugar`. |
| [14](u7ej22.py#L14) | Guarda `None` en `ubicaciones`. |
| [15](u7ej22.py#L15) | Guarda `abrir_binario("lugar.dat", "w")` en `ubicaciones`. |
| [16](u7ej22.py#L16) | Muestra sin cambiar de línea `"Ubicaciones [0 - para salir]\n\n"`. |
| [17](u7ej22.py#L17) | Repite el bloque mientras `True` se cumple. |
| [18](u7ej22.py#L18) | Muestra sin cambiar de línea `"Lugar   : "`. |
| [19](u7ej22.py#L19) | Lee una línea completa para `lugar.nombre`. |
| [20](u7ej22.py#L20) | Toma esta rama si `((lugar.nombre > "0") - (lugar.nombre < "0")) == 0` se cumple. |
| [21](u7ej22.py#L21) | Sale del ciclo o de la alternativa actual. |
| [22](u7ej22.py#L22) | Muestra sin cambiar de línea `"Latitud : "`. |
| [23](u7ej22.py#L23) | Lee el siguiente dato y lo convierte a número para `lugar.latitud`. |
| [24](u7ej22.py#L24) | Muestra sin cambiar de línea `"Longitud: "`. |
| [25](u7ej22.py#L25) | Lee el siguiente dato y lo convierte a número para `lugar.longitud`. |
| [26](u7ej22.py#L26) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [27](u7ej22.py#L27) | Ejecuta `escribirUbicacion(ubicaciones, lugar)` con los valores disponibles en este punto. |
| [28](u7ej22.py#L28) | Toma esta rama si `ubicaciones is not None` se cumple. |
| [29](u7ej22.py#L29) | Ejecuta `ubicaciones.close()` con los valores disponibles en este punto. |
| [30](u7ej22.py#L30) | Termina aquí la función y devuelve `0`. |
| [33](u7ej22.py#L33) | Guarda `""` en `pendiente`. |

Líneas [35–41](u7ej22.py#L35): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [42–49](u7ej22.py#L42): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [50–59](u7ej22.py#L50): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [60–66](u7ej22.py#L60): `def leer_linea_consola():`. Las instrucciones se repiten en [vect9.py, desde la línea 135](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/vect9.py#L135); [leer la explicación línea por línea](../../../Tarea4.0/Ejemplos/Ejemplos-Vectores/EXPLICACIONES.md#vect9-l135).

<a id="u7ej22-l67"></a>

| Línea | Qué hace |
|---:|---|
| [67](u7ej22.py#L67) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [68](u7ej22.py#L68) | Intenta la operación que puede fallar. |
| [69](u7ej22.py#L69) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [70](u7ej22.py#L70) | Define qué ocurre en la ruta `except OSError`. |
| [71](u7ej22.py#L71) | Termina aquí la función y devuelve `None`. |

<a id="u7ej22-l73"></a>

| Línea | Qué hace |
|---:|---|
| [73](u7ej22.py#L73) | Define `escribirUbicacion` con los parámetros `archivo, dato`. El cuerpo se ejecuta al invocarla. |
| [74](u7ej22.py#L74) | Ejecuta `archivo.write(struct.pack("<40sdd", dato.nombre.encode("utf-8"), dato.latitud, dato.longitud))` con los valores disponibles en este punto. |

<a id="u7ej22-l76"></a>

| Línea | Qué hace |
|---:|---|
| [76](u7ej22.py#L76) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [77](u7ej22.py#L77) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej23.py](u7ej23.py)

Sigue byteNumero, muestraUbicacion en el programa y observa la salida «Existe».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej23.cpp).

**Prueba:** comparación con C++. Entrada: `2 1 0`.

<a id="u7ej23-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej23.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](u7ej23.py#L3) | Carga `import struct` para usar sus funciones o tipos en este archivo. |
| [4](u7ej23.py#L4) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [6](u7ej23.py#L6) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u7ej23-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u7ej23.py#L7) | Define `class Ubicacion`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](u7ej23.py#L8) | Guarda `""` en `str`. |
| [9](u7ej23.py#L9) | Guarda `0.0` en `float`. |
| [10](u7ej23.py#L10) | Guarda `0.0` en `float`. |

<a id="u7ej23-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](u7ej23.py#L12) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](u7ej23.py#L13) | Guarda `Ubicacion()` en `lugar`. |
| [14](u7ej23.py#L14) | Guarda `None` en `ubicaciones`. |
| [15](u7ej23.py#L15) | Guarda `0` en `bytes`. |
| [16](u7ej23.py#L16) | Guarda `0` en `pos`. |
| [17](u7ej23.py#L17) | Guarda `abrir_binario("lugar.dat", "r")` en `ubicaciones`. |
| [18](u7ej23.py#L18) | Toma esta rama si `ubicaciones is not None` se cumple. |
| [19](u7ej23.py#L19) | Ejecuta `ubicaciones.seek(0, 2)` con los valores disponibles en este punto. |
| [20](u7ej23.py#L20) | Guarda `ubicaciones.tell()` en `bytes`. |
| [21](u7ej23.py#L21) | Muestra sin cambiar de línea `f"Existen {int(bytes / 56)} ubicaciones, cual desea visualizar (1 - {int(bytes / 56)})? [0 - Salir]\n\n"`. |
| [22](u7ej23.py#L22) | Repite el bloque mientras `True` se cumple. |
| [23](u7ej23.py#L23) | Muestra sin cambiar de línea `"Ubicacion No.: "`. |
| [24](u7ej23.py#L24) | Lee el siguiente dato y lo convierte a número para `pos`. |
| [25](u7ej23.py#L25) | Toma esta rama si `pos == 0` se cumple. |
| [26](u7ej23.py#L26) | Sale del ciclo o de la alternativa actual. |
| [27](u7ej23.py#L27) | Toma esta rama si `pos > int(bytes / 56)) or (pos < 0` se cumple. |
| [28](u7ej23.py#L28) | Muestra sin cambiar de línea `"Numero de ubicacion incorrecto.\n\n"`. |
| [29](u7ej23.py#L29) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [30](u7ej23.py#L30) | Ejecuta `ubicaciones.seek(byteNumero(pos), 0)` con los valores disponibles en este punto. |
| [31](u7ej23.py#L31) | Guarda `leerUbicacion(ubicaciones)` en `registroLeido0`. |
| [32](u7ej23.py#L32) | Toma esta rama si `registroLeido0 is not None` se cumple. |
| [33](u7ej23.py#L33) | Guarda `registroLeido0` en `lugar`. |
| [34](u7ej23.py#L34) | Ejecuta `muestraUbicacion(lugar)` con los valores disponibles en este punto. |
| [35](u7ej23.py#L35) | Toma esta rama si `ubicaciones is not None` se cumple. |
| [36](u7ej23.py#L36) | Ejecuta `ubicaciones.close()` con los valores disponibles en este punto. |
| [37](u7ej23.py#L37) | Termina aquí la función y devuelve `0`. |

<a id="u7ej23-l39"></a>

| Línea | Qué hace |
|---:|---|
| [39](u7ej23.py#L39) | Define `byteNumero` con los parámetros `recNumero`. El cuerpo se ejecuta al invocarla. |
| [40](u7ej23.py#L40) | Termina aquí la función y devuelve `56 * (recNumero - 1)`. |

<a id="u7ej23-l42"></a>

| Línea | Qué hace |
|---:|---|
| [42](u7ej23.py#L42) | Define `muestraUbicacion` con los parámetros `record`. El cuerpo se ejecuta al invocarla. |
| [43](u7ej23.py#L43) | Imprime `f"{record.nombre} -> Latitud: {record.latitud:.6g} Longitud: {record.longitud:.6g}\n"`. |

<a id="u7ej23-l45"></a>

| Línea | Qué hace |
|---:|---|
| [45](u7ej23.py#L45) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [46](u7ej23.py#L46) | Termina aquí la función y devuelve `next(palabras)`. |
| [48](u7ej23.py#L48) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u7ej23-l50"></a>

| Línea | Qué hace |
|---:|---|
| [50](u7ej23.py#L50) | Define `abrir_binario` con los parámetros `nombre, modo`. El cuerpo se ejecuta al invocarla. |
| [51](u7ej23.py#L51) | Intenta la operación que puede fallar. |
| [52](u7ej23.py#L52) | Termina aquí la función y devuelve `open(nombre, modo + "b")`. |
| [53](u7ej23.py#L53) | Define qué ocurre en la ruta `except OSError`. |
| [54](u7ej23.py#L54) | Termina aquí la función y devuelve `None`. |

<a id="u7ej23-l56"></a>

| Línea | Qué hace |
|---:|---|
| [56](u7ej23.py#L56) | Define `leerUbicacion` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [57](u7ej23.py#L57) | Guarda `archivo.read(56) if archivo is not None else b""` en `bloque`. |
| [58](u7ej23.py#L58) | Toma esta rama si `len(bloque) != 56` se cumple. |
| [59](u7ej23.py#L59) | Termina aquí la función y devuelve `None`. |
| [60](u7ej23.py#L60) | Guarda `Ubicacion()` en `dato`. |
| [61](u7ej23.py#L61) | Guarda `struct.unpack("<40sdd", bloque)` en `campos`. |
| [62](u7ej23.py#L62) | Guarda `campos[0].split(b"\0", 1)[0].decode("utf-8", errors="replace")` en `dato.nombre`. |
| [63](u7ej23.py#L63) | Guarda `campos[1]` en `dato.latitud`. |
| [64](u7ej23.py#L64) | Guarda `campos[2]` en `dato.longitud`. |
| [65](u7ej23.py#L65) | Termina aquí la función y devuelve `dato`. |

<a id="u7ej23-l67"></a>

| Línea | Qué hace |
|---:|---|
| [67](u7ej23.py#L67) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [68](u7ej23.py#L68) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u7ej24.py](u7ej24.py)

Sigue getRandomNumber, writeNumber, openFile, closeFile en el programa y observa la salida «Escribiendo numeros».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej24.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej24-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej24.py#L2) | Carga `import random` para usar sus funciones o tipos en este archivo. |
| [4](u7ej24.py#L4) | Guarda `10` en `TOTAL_NUMBER`. |
| [5](u7ej24.py#L5) | Guarda `100` en `LIMIT_NUMBER`. |

<a id="u7ej24-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u7ej24.py#L7) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u7ej24.py#L8) | Guarda `None` en `oddFile`. |
| [9](u7ej24.py#L9) | Guarda `None` en `evenFile`. |
| [10](u7ej24.py#L10) | Guarda `abrirNumeros("impares.txt")` en `oddFile`. |
| [11](u7ej24.py#L11) | Guarda `abrirNumeros("pares.txt")` en `evenFile`. |
| [12](u7ej24.py#L12) | Guarda `0` en `number`. |
| [14](u7ej24.py#L14) | Muestra sin cambiar de línea `"Escribiendo numeros:\n\n"`. |
| [15](u7ej24.py#L15) | Recorre `i in range(0, TOTAL_NUMBER)`; el límite final de `range` queda fuera del recorrido. |
| [16](u7ej24.py#L16) | Guarda `getRandomNumber()` en `number`. |
| [17](u7ej24.py#L17) | Muestra sin cambiar de línea `f"{number}  "`. |
| [18](u7ej24.py#L18) | Toma esta rama si `number % 2 == 0` se cumple. |
| [19](u7ej24.py#L19) | Ejecuta `writeNumber(evenFile, number)` con los valores disponibles en este punto. |
| [20](u7ej24.py#L20) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [21](u7ej24.py#L21) | Ejecuta `writeNumber(oddFile, number)` con los valores disponibles en este punto. |
| [22](u7ej24.py#L22) | Ejecuta `closeFile(oddFile)` con los valores disponibles en este punto. |
| [23](u7ej24.py#L23) | Ejecuta `closeFile(evenFile)` con los valores disponibles en este punto. |
| [24](u7ej24.py#L24) | Imprime `"\n\nTerminado!"`. |
| [25](u7ej24.py#L25) | Termina aquí la función y devuelve `0`. |

<a id="u7ej24-l27"></a>

| Línea | Qué hace |
|---:|---|
| [27](u7ej24.py#L27) | Define `getRandomNumber` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [28](u7ej24.py#L28) | Termina aquí la función y devuelve `residuo(random.randrange(2147483648), LIMIT_NUMBER) + 1`. |

<a id="u7ej24-l30"></a>

| Línea | Qué hace |
|---:|---|
| [30](u7ej24.py#L30) | Define `writeNumber` con los parámetros `file, number`. El cuerpo se ejecuta al invocarla. |
| [31](u7ej24.py#L31) | Ejecuta `file.write(f"{number}\n")` con los valores disponibles en este punto. |

<a id="u7ej24-l33"></a>

| Línea | Qué hace |
|---:|---|
| [33](u7ej24.py#L33) | Define `abrirNumeros` con los parámetros `fileName`. El cuerpo se ejecuta al invocarla. |
| [34](u7ej24.py#L34) | Guarda `None` en `file`. |
| [35](u7ej24.py#L35) | Guarda `abrir_w(fileName)` en `file`. |
| [36](u7ej24.py#L36) | Termina aquí la función y devuelve `file`. |

<a id="u7ej24-l38"></a>

| Línea | Qué hace |
|---:|---|
| [38](u7ej24.py#L38) | Define `closeFile` con los parámetros `file`. El cuerpo se ejecuta al invocarla. |
| [39](u7ej24.py#L39) | Toma esta rama si `file is not None` se cumple. |
| [40](u7ej24.py#L40) | Ejecuta `file.close()` con los valores disponibles en este punto. |

<a id="u7ej24-l42"></a>

| Línea | Qué hace |
|---:|---|
| [42](u7ej24.py#L42) | Define `residuo` con los parámetros `a, b`. El cuerpo se ejecuta al invocarla. |
| [44](u7ej24.py#L44) | Guarda `abs(a) % abs(b)` en `resto`. |
| [45](u7ej24.py#L45) | Termina aquí la función y devuelve `-resto if a < 0 else resto`. |

<a id="u7ej24-l47"></a>

| Línea | Qué hace |
|---:|---|
| [47](u7ej24.py#L47) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [48](u7ej24.py#L48) | Intenta la operación que puede fallar. |
| [49](u7ej24.py#L49) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [50](u7ej24.py#L50) | Define qué ocurre en la ruta `except OSError`. |
| [51](u7ej24.py#L51) | Termina aquí la función y devuelve `None`. |

<a id="u7ej24-l53"></a>

| Línea | Qué hace |
|---:|---|
| [53](u7ej24.py#L53) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [54](u7ej24.py#L54) | Ejecuta el programa principal y entrega su código de salida al sistema. |
