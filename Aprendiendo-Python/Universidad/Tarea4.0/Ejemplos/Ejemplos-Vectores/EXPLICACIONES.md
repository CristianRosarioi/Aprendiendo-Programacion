# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [array0.py](array0.py)

Sigue los datos desde el mensaje «> Entre numeros reales, CTRL+Z termina» hasta «La suma de los reales suplidos es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/array0.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="array0-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](array0.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="array0-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](array0.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](array0.py#L5) | Guarda `[0.0] * 10000` en `a`. |
| [7](array0.py#L7) | Guarda `0` en `indice`. |
| [8](array0.py#L8) | Imprime `"\n\n => Entre numeros reales, CTRL+Z termina\n"`. |
| [9](array0.py#L9) | Repite el bloque mientras `True` se cumple. |
| [10](array0.py#L10) | Guarda `True` en `datoValido1`. |
| [11](array0.py#L11) | Intenta la operación que puede fallar. |
| [12](array0.py#L12) | Lee el siguiente dato y lo convierte a número para `a[indice]`. |
| [13](array0.py#L13) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [14](array0.py#L14) | Guarda `False` en `datoValido1`. |
| [15](array0.py#L15) | Toma esta rama si `not datoValido1` se cumple. |
| [16](array0.py#L16) | Sale del ciclo o de la alternativa actual. |
| [17](array0.py#L17) | Añade al valor anterior de `indice` la expresión `1`. |
| [18](array0.py#L18) | Guarda `0` en `suma`. |
| [19](array0.py#L19) | Recorre `i in range(0, indice)`; el límite final de `range` queda fuera del recorrido. |
| [20](array0.py#L20) | Guarda `suma + a[i]` en `suma`. |
| [22](array0.py#L22) | Imprime `f"La suma de los reales suplidos es: {suma:.6g}"`. |
| [23](array0.py#L23) | Termina aquí la función y devuelve `0`. |

<a id="array0-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](array0.py#L25) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [26](array0.py#L26) | Termina aquí la función y devuelve `next(palabras)`. |
| [28](array0.py#L28) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="array0-l30"></a>

| Línea | Qué hace |
|---:|---|
| [30](array0.py#L30) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [31](array0.py#L31) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [cstr0.py](cstr0.py)

Práctica cstr0: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/cstr0.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="cstr0-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](cstr0.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](cstr0.py#L3) | Guarda `"Esto es una cadena al estilo C"` en `cad1`. |
| [4](cstr0.py#L4) | Guarda `""` en `cad2`. |
| [5](cstr0.py#L5) | Guarda `""` en `cad3`. |
| [7](cstr0.py#L7) | Guarda `cad1` en `cad2`. |
| [8](cstr0.py#L8) | Guarda `"Copiando a cad3"` en `cad3`. |
| [9](cstr0.py#L9) | Imprime `f"\n{cad1}\n\n{cad2}\n\n{cad3}"`. |
| [10](cstr0.py#L10) | Termina aquí la función y devuelve `0`. |

<a id="cstr0-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](cstr0.py#L12) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [13](cstr0.py#L13) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [vect0.py](vect0.py)

Práctica vect0: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect0.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect0-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect0.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [4](vect0.py#L4) | Guarda `[]` en `v1`. |
| [6](vect0.py#L6) | Guarda `[0.0] * 10` en `v2`. |
| [8](vect0.py#L8) | Guarda `[3.33] * 5` en `v3`. |
| [10](vect0.py#L10) | Guarda `[]` en `v4`. |
| [13](vect0.py#L13) | Ejecuta `v1.append(1.23)` con los valores disponibles en este punto. |
| [14](vect0.py#L14) | Ejecuta `v2.append(2.34)` con los valores disponibles en este punto. |
| [15](vect0.py#L15) | Ejecuta `v3.append(103.44)` con los valores disponibles en este punto. |
| [16](vect0.py#L16) | Ejecuta `v4.append("Ferreiras")` con los valores disponibles en este punto. |
| [20](vect0.py#L20) | Imprime `f"{v1[0]:.6g}"`. |
| [21](vect0.py#L21) | Imprime `f"{v2[1]:.6g}"`. |
| [22](vect0.py#L22) | Imprime `f"{v3[len(v3) - 1]:.6g}"`. |
| [23](vect0.py#L23) | Imprime `f"{v4[0]}"`. |
| [24](vect0.py#L24) | Imprime `f"{v2[10]:.6g}"`. |
| [25](vect0.py#L25) | Termina aquí la función y devuelve `0`. |

<a id="vect0-l27"></a>

| Línea | Qué hace |
|---:|---|
| [27](vect0.py#L27) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [28](vect0.py#L28) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [vect1.py](vect1.py)

Sigue los datos desde el mensaje «La cantidad maxima de elementos que este vector puede almacenar es» hasta «EL VECTOR ESTA VACIO !!».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect1.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect1.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="vect1-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](vect1.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](vect1.py#L6) | Muestra sin cambiar de línea `"\u001b[2J\u001b[1;1H"`. |
| [7](vect1.py#L7) | Imprime `"\n"`. |
| [8](vect1.py#L8) | Guarda `[]` en `v1`. |
| [9](vect1.py#L9) | Guarda `0.0` en `real`. |
| [11](vect1.py#L11) | Imprime `f"La cantidad maxima de elementos que este vector puede almacenar es:\n {"depende de la memoria disponibl…`. |
| [12](vect1.py#L12) | Repite el bloque mientras `True` se cumple. |
| [13](vect1.py#L13) | Guarda `True` en `datoValido1`. |
| [14](vect1.py#L14) | Intenta la operación que puede fallar. |
| [15](vect1.py#L15) | Lee el siguiente dato y lo convierte a número para `real`. |
| [16](vect1.py#L16) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [17](vect1.py#L17) | Guarda `False` en `datoValido1`. |
| [18](vect1.py#L18) | Toma esta rama si `not datoValido1` se cumple. |
| [19](vect1.py#L19) | Sale del ciclo o de la alternativa actual. |
| [20](vect1.py#L20) | Ejecuta `v1.append(real)` con los valores disponibles en este punto. |
| [22](vect1.py#L22) | Imprime `f"\nLa cantidad actual de elementos en el vector es: {len(v1)}\nLos cuales son: \n"`. |
| [25](vect1.py#L25) | Guarda `0` en `j`. |
| [26](vect1.py#L26) | Repite el bloque mientras `j < len(v1)` se cumple. |
| [27](vect1.py#L27) | Muestra sin cambiar de línea `f"{v1[j]:.6g},  "`. |
| [28](vect1.py#L28) | Añade al valor anterior de `j` la expresión `1`. |
| [30](vect1.py#L30) | Toma esta rama si `not (len(v1) == 0)` se cumple. |
| [31](vect1.py#L31) | Imprime `f"\n\nEl elemento (i= 0, n = 1) es at(0) = {v1[0]:.6g}\n\nEl primer elemento en el vector es: {v1[0]:.6g}…`. |
| [32](vect1.py#L32) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [33](vect1.py#L33) | Imprime `"\n\nEL VECTOR ESTA VACIO !!"`. |
| [34](vect1.py#L34) | Termina aquí la función y devuelve `0`. |

<a id="vect1-l36"></a>

| Línea | Qué hace |
|---:|---|
| [36](vect1.py#L36) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [37](vect1.py#L37) | Termina aquí la función y devuelve `next(palabras)`. |
| [39](vect1.py#L39) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="vect1-l41"></a>

| Línea | Qué hace |
|---:|---|
| [41](vect1.py#L41) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [42](vect1.py#L42) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [vect10.py](vect10.py)

Sigue los datos desde el mensaje «ANTES DE LA ASIGNACION» hasta «DESPUES DE LA ASIGNACION».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect10.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect10-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect10.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](vect10.py#L3) | Guarda `["Fresdebindo Perez"] * 7` en `vect1`. |
| [4](vect10.py#L4) | Guarda `["Gran Dominicano"] * 15` en `vect2`. |
| [5](vect10.py#L5) | Imprime `f"\n\nANTES DE LA ASIGNACION: \nsize de vect1 es: {len(vect1)}\nsize de vect2 es: {len(vect2)}\nprimer el…`. |
| [6](vect10.py#L6) | Guarda `vect1.copy()` en `vect2`. |
| [7](vect10.py#L7) | Imprime `f"\n\nDESPUES DE LA ASIGNACION: \nsize de vect1 es: {len(vect1)}\nsize de vect2 es: {len(vect2)}\n\nprime…`. |
| [8](vect10.py#L8) | Termina aquí la función y devuelve `0`. |

<a id="vect10-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](vect10.py#L10) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [11](vect10.py#L11) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [vect11.py](vect11.py)

Sigue los datos desde el mensaje «DEL VECTOR vect1» hasta «DEL VECTOR vect2».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect11.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect11-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect11.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](vect11.py#L3) | Guarda `["Fresdebindo Perez"] * 33` en `vect1`. |
| [4](vect11.py#L4) | Guarda `["Guebon idiota"] * 67` en `vect2`. |
| [5](vect11.py#L5) | Imprime `f"\n\nDEL VECTOR vect1:\ncapacity() es: {"no expuesta por list"}\n    size() es: {len(vect1)}\nmax_size()…`. |
| [6](vect11.py#L6) | Imprime `f"\n\nDEL VECTOR vect2:\ncapacity() es: {"no expuesta por list"}\n    size() es: {len(vect2)}\nmax_size()…`. |
| [7](vect11.py#L7) | Termina aquí la función y devuelve `0`. |

<a id="vect11-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](vect11.py#L9) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [10](vect11.py#L10) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [vect12.py](vect12.py)

Sigue los datos desde el mensaje «Entre numeros, <CTRL>+Z dos veces termina» hasta «DESPUES DE pop_back».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect12.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect12-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect12.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="vect12-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](vect12.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](vect12.py#L5) | Guarda `[]` en `vect1`. |
| [6](vect12.py#L6) | Guarda `0.0` en `num`. |
| [7](vect12.py#L7) | Imprime `"\n\nEntre numeros, <CTRL>+Z dos veces termina\n"`. |
| [8](vect12.py#L8) | Repite el bloque mientras `True` se cumple. |
| [9](vect12.py#L9) | Guarda `True` en `datoValido1`. |
| [10](vect12.py#L10) | Intenta la operación que puede fallar. |
| [11](vect12.py#L11) | Lee el siguiente dato y lo convierte a número para `num`. |
| [12](vect12.py#L12) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [13](vect12.py#L13) | Guarda `False` en `datoValido1`. |
| [14](vect12.py#L14) | Toma esta rama si `not datoValido1` se cumple. |
| [15](vect12.py#L15) | Sale del ciclo o de la alternativa actual. |
| [16](vect12.py#L16) | Ejecuta `vect1.append(num)` con los valores disponibles en este punto. |
| [17](vect12.py#L17) | Imprime `f"\n\nDEL VECTOR vect1:\n\ncapacity() es: {"no expuesta por list"}\n    size() es: {len(vect1)}\nmax_size…`. |
| [18](vect12.py#L18) | Ejecuta `vect1.pop()` con los valores disponibles en este punto. |
| [19](vect12.py#L19) | Imprime `f"\n\nDESPUES DE pop_back:\n\ncapacity() es: {"no expuesta por list"}\n    size() es: {len(vect1)}\nmax_s…`. |
| [20](vect12.py#L20) | Termina aquí la función y devuelve `0`. |

<a id="vect12-l22"></a>

| Línea | Qué hace |
|---:|---|
| [22](vect12.py#L22) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [23](vect12.py#L23) | Termina aquí la función y devuelve `next(palabras)`. |
| [25](vect12.py#L25) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="vect12-l27"></a>

| Línea | Qué hace |
|---:|---|
| [27](vect12.py#L27) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [28](vect12.py#L28) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [vect2.py](vect2.py)

Práctica vect2: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect2.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect2.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="vect2-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](vect2.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](vect2.py#L5) | Guarda `[]` en `v1`. |
| [6](vect2.py#L6) | Guarda `0` en `iter1`. |
| [7](vect2.py#L7) | Guarda `0` en `iter2`. |
| [9](vect2.py#L9) | Guarda `0.0` en `real`. |
| [12](vect2.py#L12) | Muestra sin cambiar de línea `"\u001b[2J\u001b[1;1H"`. |
| [13](vect2.py#L13) | Imprime `"\nENTRE VALORES REALES. PARA TERMINAR, CTRL+Z DOS VECES (o CTRL+D en Linux/Mac):\n"`. |
| [14](vect2.py#L14) | Repite el bloque mientras `True` se cumple. |
| [15](vect2.py#L15) | Guarda `True` en `datoValido1`. |
| [16](vect2.py#L16) | Intenta la operación que puede fallar. |
| [17](vect2.py#L17) | Lee el siguiente dato y lo convierte a número para `real`. |
| [18](vect2.py#L18) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [19](vect2.py#L19) | Guarda `False` en `datoValido1`. |
| [20](vect2.py#L20) | Toma esta rama si `not datoValido1` se cumple. |
| [21](vect2.py#L21) | Sale del ciclo o de la alternativa actual. |
| [22](vect2.py#L22) | Ejecuta `v1.append(real)` con los valores disponibles en este punto. |
| [24](vect2.py#L24) | Guarda `0` en `iter1`. |
| [25](vect2.py#L25) | Guarda `len(v1)` en `iter2`. |
| [26](vect2.py#L26) | Guarda `iter2 - iter1` en `desplazamiento`. |
| [27](vect2.py#L27) | Muestra sin cambiar de línea `f"\n\ndesplazamiento = iter2 - iter1: {desplazamiento}"`. |
| [28](vect2.py#L28) | Imprime `"\nEl contenido actual del vector es: \n"`. |
| [29](vect2.py#L29) | Guarda `0` en `iter1`. |
| [31](vect2.py#L31) | Repite el bloque mientras `iter1 != len(v1)` se cumple. |
| [33](vect2.py#L33) | Muestra sin cambiar de línea `f"{v1[iter1]:.6g}  "`. |
| [35](vect2.py#L35) | Añade al valor anterior de `iter1` la expresión `1`. |
| [37](vect2.py#L37) | Termina la línea de salida. |
| [39](vect2.py#L39) | Termina aquí la función y devuelve `0`. |

<a id="vect2-l41"></a>

| Línea | Qué hace |
|---:|---|
| [41](vect2.py#L41) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [42](vect2.py#L42) | Termina aquí la función y devuelve `next(palabras)`. |
| [44](vect2.py#L44) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="vect2-l46"></a>

| Línea | Qué hace |
|---:|---|
| [46](vect2.py#L46) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [47](vect2.py#L47) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [vect2D1b.py](vect2D1b.py)

Sigue los datos desde el mensaje «Entre los elementos de las filas» hasta «Cantidad de columnas en la fila».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect2D1b.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 s 4 2 6 n`.

<a id="vect2d1b-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect2D1b.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [4](vect2D1b.py#L4) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [5](vect2D1b.py#L5) | Guarda `[]` en `matriz`. |
| [6](vect2D1b.py#L6) | Repite el bloque mientras `True` se cumple. |
| [7](vect2D1b.py#L7) | Imprime `"\nEntre los elementos de las filas"`. |
| [8](vect2D1b.py#L8) | Guarda `[]` en `fila`. |
| [9](vect2D1b.py#L9) | Toma un elemento por vuelta según `for palabra in palabras`. |
| [10](vect2D1b.py#L10) | Intenta la operación que puede fallar. |
| [11](vect2D1b.py#L11) | Ejecuta `fila.append(int(palabra))` con los valores disponibles en este punto. |
| [12](vect2D1b.py#L12) | Define qué ocurre en la ruta `except ValueError`. |
| [14](vect2D1b.py#L14) | Guarda `palabra` en `respuesta`. |
| [15](vect2D1b.py#L15) | Sale del ciclo o de la alternativa actual. |
| [16](vect2D1b.py#L16) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [17](vect2D1b.py#L17) | Guarda `"n"` en `respuesta`. |
| [18](vect2D1b.py#L18) | Ejecuta `matriz.append(fila)` con los valores disponibles en este punto. |
| [19](vect2D1b.py#L19) | Muestra sin cambiar de línea `"\nOTRA FILA ? s/n: "`. |
| [20](vect2D1b.py#L20) | Toma esta rama si `respuesta.lower() != "s"` se cumple. |
| [21](vect2D1b.py#L21) | Sale del ciclo o de la alternativa actual. |
| [22](vect2D1b.py#L22) | Imprime `f"\n\nCantidad de filas = {len(matriz)}"`. |
| [23](vect2D1b.py#L23) | Toma un elemento por vuelta según `for f, fila in enumerate(matriz)`. |
| [24](vect2D1b.py#L24) | Imprime `f"\nCantidad de columnas en la fila {f} es {len(fila)}\nEstos elementos son: "`. |
| [25](vect2D1b.py#L25) | Toma un elemento por vuelta según `for numero in fila`. |
| [26](vect2D1b.py#L26) | Muestra sin cambiar de línea `numero, end=" "`. |
| [27](vect2D1b.py#L27) | Termina la línea de salida. |

## [vect3.py](vect3.py)

Práctica vect3: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect3.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect3.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="vect3-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](vect3.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](vect3.py#L6) | Muestra sin cambiar de línea `"\u001b[2J\u001b[1;1H"`. |
| [7](vect3.py#L7) | Guarda `[]` en `v1`. |
| [8](vect3.py#L8) | Guarda `0` en `iter1`. |
| [9](vect3.py#L9) | Guarda `0` en `iter2`. |
| [10](vect3.py#L10) | Guarda `0.0` en `real`. |
| [11](vect3.py#L11) | Imprime `"\nENTRE VALORES REALES. PARA TERMINAR (Presione Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter):\n"`. |
| [12](vect3.py#L12) | Repite el bloque mientras `True` se cumple. |
| [13](vect3.py#L13) | Guarda `True` en `datoValido1`. |
| [14](vect3.py#L14) | Intenta la operación que puede fallar. |
| [15](vect3.py#L15) | Lee el siguiente dato y lo convierte a número para `real`. |
| [16](vect3.py#L16) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [17](vect3.py#L17) | Guarda `False` en `datoValido1`. |
| [18](vect3.py#L18) | Toma esta rama si `not datoValido1` se cumple. |
| [19](vect3.py#L19) | Sale del ciclo o de la alternativa actual. |
| [20](vect3.py#L20) | Ejecuta `v1.append(real)` con los valores disponibles en este punto. |
| [22](vect3.py#L22) | Muestra sin cambiar de línea `"\n\nEl contenido actual del vector es: "`. |
| [23](vect3.py#L23) | Guarda `0` en `iter1`. |
| [24](vect3.py#L24) | Repite el bloque mientras `iter1 != len(v1)` se cumple. |
| [25](vect3.py#L25) | Muestra sin cambiar de línea `f"{v1[iter1]:.6g}  "`. |
| [26](vect3.py#L26) | Añade al valor anterior de `iter1` la expresión `1`. |
| [28](vect3.py#L28) | Guarda `0` en `iter2`. |
| [29](vect3.py#L29) | Toma esta rama si `len(v1) >= 2` se cumple. |
| [30](vect3.py#L30) | Guarda `iter2 + 2` en `iter2`. |
| [32](vect3.py#L32) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [33](vect3.py#L33) | Guarda `len(v1)` en `iter2`. |
| [36](vect3.py#L36) | Ejecuta `v1.insert(iter2, 123.456)` con los valores disponibles en este punto. |
| [37](vect3.py#L37) | Guarda `iter2` en `iter2`. |
| [39](vect3.py#L39) | Muestra sin cambiar de línea `"\n\nEl contenido actual del vector es (despues de insertar 123.456): "`. |
| [40](vect3.py#L40) | Guarda `0` en `iter1`. |
| [42](vect3.py#L42) | Repite el bloque mientras `iter1 != len(v1)` se cumple. |
| [43](vect3.py#L43) | Muestra sin cambiar de línea `f"{v1[iter1]:.6g}  "`. |
| [44](vect3.py#L44) | Añade al valor anterior de `iter1` la expresión `1`. |
| [45](vect3.py#L45) | Termina la línea de salida. |
| [46](vect3.py#L46) | Termina aquí la función y devuelve `0`. |

<a id="vect3-l48"></a>

| Línea | Qué hace |
|---:|---|
| [48](vect3.py#L48) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [49](vect3.py#L49) | Termina aquí la función y devuelve `next(palabras)`. |
| [51](vect3.py#L51) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="vect3-l53"></a>

| Línea | Qué hace |
|---:|---|
| [53](vect3.py#L53) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [54](vect3.py#L54) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [vect4.py](vect4.py)

Sigue los datos desde el mensaje «ENTRE VALORES REALES. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter)» hasta «Presione ENTER para terminar».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect4.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect4-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect4.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="vect4-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](vect4.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](vect4.py#L6) | Muestra sin cambiar de línea `"\u001b[2J\u001b[1;1H"`. |
| [7](vect4.py#L7) | Imprime `"\n"`. |
| [8](vect4.py#L8) | Guarda `[]` en `v1`. |
| [10](vect4.py#L10) | Guarda `0` en `iter1`. |
| [11](vect4.py#L11) | Guarda `0` en `iter2`. |
| [13](vect4.py#L13) | Guarda `0.0` en `real`. |
| [14](vect4.py#L14) | Imprime `"ENTRE VALORES REALES. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter):\n"`. |
| [15](vect4.py#L15) | Repite el bloque mientras `True` se cumple. |
| [16](vect4.py#L16) | Guarda `True` en `datoValido1`. |
| [17](vect4.py#L17) | Intenta la operación que puede fallar. |
| [18](vect4.py#L18) | Lee el siguiente dato y lo convierte a número para `real`. |
| [19](vect4.py#L19) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [20](vect4.py#L20) | Guarda `False` en `datoValido1`. |
| [21](vect4.py#L21) | Toma esta rama si `not datoValido1` se cumple. |
| [22](vect4.py#L22) | Sale del ciclo o de la alternativa actual. |
| [23](vect4.py#L23) | Ejecuta `v1.append(real)` con los valores disponibles en este punto. |
| [25](vect4.py#L25) | Imprime `"\n\nEl contenido actual del vector es: "`. |
| [26](vect4.py#L26) | Guarda `0` en `iter1`. |
| [28](vect4.py#L28) | Repite el bloque mientras `iter1 != len(v1)` se cumple. |
| [30](vect4.py#L30) | Muestra sin cambiar de línea `f"{v1[iter1]:.6g}  "`. |
| [32](vect4.py#L32) | Añade al valor anterior de `iter1` la expresión `1`. |
| [35](vect4.py#L35) | Guarda `0` en `iter2`. |
| [36](vect4.py#L36) | Toma esta rama si `len(v1) >= 2` se cumple. |
| [37](vect4.py#L37) | Guarda `iter2 + 2` en `iter2`. |
| [39](vect4.py#L39) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [40](vect4.py#L40) | Guarda `len(v1)` en `iter2`. |
| [43](vect4.py#L43) | Guarda `[123.456] * 5` en `v1[iter2:iter2]`. |
| [45](vect4.py#L45) | Imprime `"\n\nEl contenido actual del vector es (luego de insertar 5 copias de 123.456): "`. |
| [46](vect4.py#L46) | Guarda `0` en `iter1`. |
| [48](vect4.py#L48) | Repite el bloque mientras `iter1 != len(v1)` se cumple. |
| [49](vect4.py#L49) | Muestra sin cambiar de línea `f"{v1[iter1]:.6g}  "`. |
| [50](vect4.py#L50) | Añade al valor anterior de `iter1` la expresión `1`. |
| [51](vect4.py#L51) | Imprime `"\n"`. |
| [53](vect4.py#L53) | Muestra sin cambiar de línea `"Presione ENTER para terminar . . ."`. |
| [55](vect4.py#L55) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [57](vect4.py#L57) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [59](vect4.py#L59) | Termina aquí la función y devuelve `0`. |
| [62](vect4.py#L62) | Guarda `""` en `pendiente`. |

Líneas [64–70](vect4.py#L64): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [71–78](vect4.py#L71): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [79–88](vect4.py#L79): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

<a id="vect4-l89"></a>

| Línea | Qué hace |
|---:|---|
| [89](vect4.py#L89) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [90](vect4.py#L90) | Guarda `leer_caracter()` en `inicial`. |
| [91](vect4.py#L91) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [92](vect4.py#L92) | Termina aquí la función y devuelve `""`. |
| [93](vect4.py#L93) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="vect4-l95"></a>

| Línea | Qué hace |
|---:|---|
| [95](vect4.py#L95) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [96](vect4.py#L96) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="vect4-l98"></a>

| Línea | Qué hace |
|---:|---|
| [98](vect4.py#L98) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [99](vect4.py#L99) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [vect6.py](vect6.py)

Sigue los datos desde el mensaje «ENTRE VALORES REALES. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter)».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect6.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect6-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect6.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="vect6-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](vect6.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](vect6.py#L6) | Muestra sin cambiar de línea `"\u001b[2J\u001b[1;1H"`. |
| [7](vect6.py#L7) | Imprime `"\n"`. |
| [8](vect6.py#L8) | Guarda `[]` en `v1`. |
| [10](vect6.py#L10) | Guarda `0` en `iter1`. |
| [11](vect6.py#L11) | Guarda `0` en `iter2`. |
| [13](vect6.py#L13) | Guarda `0.0` en `real`. |
| [14](vect6.py#L14) | Imprime `"ENTRE VALORES REALES. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter):\n"`. |
| [15](vect6.py#L15) | Repite el bloque mientras `True` se cumple. |
| [16](vect6.py#L16) | Guarda `True` en `datoValido1`. |
| [17](vect6.py#L17) | Intenta la operación que puede fallar. |
| [18](vect6.py#L18) | Lee el siguiente dato y lo convierte a número para `real`. |
| [19](vect6.py#L19) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [20](vect6.py#L20) | Guarda `False` en `datoValido1`. |
| [21](vect6.py#L21) | Toma esta rama si `not datoValido1` se cumple. |
| [22](vect6.py#L22) | Sale del ciclo o de la alternativa actual. |
| [23](vect6.py#L23) | Ejecuta `v1.append(real)` con los valores disponibles en este punto. |
| [25](vect6.py#L25) | Imprime `"\n\nEl contenido actual del vector es: "`. |
| [26](vect6.py#L26) | Guarda `0` en `iter1`. |
| [27](vect6.py#L27) | Repite el bloque mientras `iter1 != len(v1)` se cumple. |
| [28](vect6.py#L28) | Muestra sin cambiar de línea `f"{v1[iter1]:.6g}  "`. |
| [29](vect6.py#L29) | Añade al valor anterior de `iter1` la expresión `1`. |
| [32](vect6.py#L32) | Toma esta rama si `len(v1) >= 3` se cumple. |
| [33](vect6.py#L33) | Guarda `0 + 2` en `iter2`. |
| [36](vect6.py#L36) | Guarda `0` en `iter_limite`. |
| [37](vect6.py#L37) | Toma esta rama si `len(v1) >= 5` se cumple. |
| [38](vect6.py#L38) | Guarda `iter2 + 3` en `iter_limite`. |
| [40](vect6.py#L40) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [41](vect6.py#L41) | Guarda `len(v1)` en `iter_limite`. |
| [44](vect6.py#L44) | Retira `v1[iter2:iter_limite]` de la colección. |
| [45](vect6.py#L45) | Muestra sin cambiar de línea `"\n\n--- Elementos borrados con exito ---"`. |
| [46](vect6.py#L46) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [47](vect6.py#L47) | Muestra sin cambiar de línea `"\n\n[Aviso]: El vector es demasiado corto (menos de 3 elementos). No se realizo el borrado."`. |
| [49](vect6.py#L49) | Imprime `"\n\nEl contenido actual del vector es: "`. |
| [50](vect6.py#L50) | Guarda `0` en `iter1`. |
| [52](vect6.py#L52) | Repite el bloque mientras `iter1 != len(v1)` se cumple. |
| [53](vect6.py#L53) | Muestra sin cambiar de línea `f"{v1[iter1]:.6g}  "`. |
| [54](vect6.py#L54) | Añade al valor anterior de `iter1` la expresión `1`. |
| [55](vect6.py#L55) | Termina la línea de salida. |
| [56](vect6.py#L56) | Termina aquí la función y devuelve `0`. |

<a id="vect6-l58"></a>

| Línea | Qué hace |
|---:|---|
| [58](vect6.py#L58) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [59](vect6.py#L59) | Termina aquí la función y devuelve `next(palabras)`. |
| [61](vect6.py#L61) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="vect6-l63"></a>

| Línea | Qué hace |
|---:|---|
| [63](vect6.py#L63) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [64](vect6.py#L64) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [vect7.py](vect7.py)

Necesario para limpiar cin con seguridad
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect7.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect7-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect7.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="vect7-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](vect7.py#L4) | Define `limpiarEntrada` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](vect7.py#L5) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |

<a id="vect7-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](vect7.py#L7) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](vect7.py#L9) | Muestra sin cambiar de línea `"\u001b[2J\u001b[1;1H"`. |
| [10](vect7.py#L10) | Guarda `[]` en `v1`. |
| [11](vect7.py#L11) | Guarda `[]` en `v2`. |
| [12](vect7.py#L12) | Guarda `0` en `iter1`. |
| [13](vect7.py#L13) | Guarda `0` en `iter2`. |
| [14](vect7.py#L14) | Guarda `0` en `iter3`. |
| [15](vect7.py#L15) | Guarda `0.0` en `real`. |
| [17](vect7.py#L17) | Imprime `"ENTRE VALORES REALES PARA V1. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux + Enter):\n"`. |
| [18](vect7.py#L18) | Repite el bloque mientras `True` se cumple. |
| [19](vect7.py#L19) | Guarda `True` en `datoValido1`. |
| [20](vect7.py#L20) | Intenta la operación que puede fallar. |
| [21](vect7.py#L21) | Lee el siguiente dato y lo convierte a número para `real`. |
| [22](vect7.py#L22) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [23](vect7.py#L23) | Guarda `False` en `datoValido1`. |
| [24](vect7.py#L24) | Toma esta rama si `not datoValido1` se cumple. |
| [25](vect7.py#L25) | Sale del ciclo o de la alternativa actual. |
| [26](vect7.py#L26) | Ejecuta `v1.append(real)` con los valores disponibles en este punto. |
| [27](vect7.py#L27) | Imprime `"\nData en el vector v1 es: "`. |
| [28](vect7.py#L28) | Guarda `0` en `iter1`. |
| [29](vect7.py#L29) | Repite el bloque mientras `iter1 != len(v1)` se cumple. |
| [30](vect7.py#L30) | Muestra sin cambiar de línea `f"{v1[iter1]:.6g}  "`. |
| [31](vect7.py#L31) | Añade al valor anterior de `iter1` la expresión `1`. |
| [32](vect7.py#L32) | Termina la línea de salida. |
| [34](vect7.py#L34) | Ejecuta `limpiarEntrada()` con los valores disponibles en este punto. |
| [36](vect7.py#L36) | Imprime `"\nENTRE VALORES REALES PARA V2. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter):\n"`. |
| [37](vect7.py#L37) | Repite el bloque mientras `True` se cumple. |
| [38](vect7.py#L38) | Guarda `True` en `datoValido2`. |
| [39](vect7.py#L39) | Intenta la operación que puede fallar. |
| [40](vect7.py#L40) | Lee el siguiente dato y lo convierte a número para `real`. |
| [41](vect7.py#L41) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [42](vect7.py#L42) | Guarda `False` en `datoValido2`. |
| [43](vect7.py#L43) | Toma esta rama si `not datoValido2` se cumple. |
| [44](vect7.py#L44) | Sale del ciclo o de la alternativa actual. |
| [45](vect7.py#L45) | Ejecuta `v2.append(real)` con los valores disponibles en este punto. |
| [46](vect7.py#L46) | Imprime `"\nData en el vector v2 es: "`. |
| [47](vect7.py#L47) | Guarda `0` en `iter1`. |
| [48](vect7.py#L48) | Repite el bloque mientras `iter1 != len(v2)` se cumple. |
| [49](vect7.py#L49) | Muestra sin cambiar de línea `f"{v2[iter1]:.6g}  "`. |
| [50](vect7.py#L50) | Añade al valor anterior de `iter1` la expresión `1`. |
| [51](vect7.py#L51) | Termina la línea de salida. |
| [54](vect7.py#L54) | Imprime `"\n--- Aplicando v1.assign() ---"`. |
| [55](vect7.py#L55) | Toma esta rama si `len(v1) >= 4` se cumple. |
| [57](vect7.py#L57) | Guarda `v1[0 + 1:0 + 4]` en `v1`. |
| [58](vect7.py#L58) | Imprime `"Data en el vector v1 (sub-rango copiado): "`. |
| [59](vect7.py#L59) | Guarda `0` en `iter2`. |
| [60](vect7.py#L60) | Repite el bloque mientras `iter2 != len(v1)` se cumple. |
| [61](vect7.py#L61) | Muestra sin cambiar de línea `f"{v1[iter2]:.6g} "`. |
| [62](vect7.py#L62) | Añade al valor anterior de `iter2` la expresión `1`. |
| [63](vect7.py#L63) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [64](vect7.py#L64) | Imprime `"[Aviso]: v1 tiene menos de 4 elementos. No se pudo extraer el rango de forma segura."`. |
| [65](vect7.py#L65) | Muestra sin cambiar de línea `"\n\n"`. |
| [67](vect7.py#L67) | Guarda `[7] * 5` en `v2`. |
| [68](vect7.py#L68) | Imprime `"Data en el vector v2 (asignacion explicita de 5 sietes): "`. |
| [69](vect7.py#L69) | Guarda `0` en `iter3`. |
| [70](vect7.py#L70) | Repite el bloque mientras `iter3 != len(v2)` se cumple. |
| [71](vect7.py#L71) | Muestra sin cambiar de línea `f"{v2[iter3]:.6g} "`. |
| [72](vect7.py#L72) | Añade al valor anterior de `iter3` la expresión `1`. |
| [73](vect7.py#L73) | Termina la línea de salida. |
| [74](vect7.py#L74) | Termina aquí la función y devuelve `0`. |
| [77](vect7.py#L77) | Guarda `""` en `pendiente`. |

Líneas [79–85](vect7.py#L79): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [86–93](vect7.py#L86): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [94–103](vect7.py#L94): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

<a id="vect7-l104"></a>

| Línea | Qué hace |
|---:|---|
| [104](vect7.py#L104) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [105](vect7.py#L105) | Guarda `leer_caracter()` en `inicial`. |
| [106](vect7.py#L106) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [107](vect7.py#L107) | Termina aquí la función y devuelve `""`. |
| [108](vect7.py#L108) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="vect7-l110"></a>

| Línea | Qué hace |
|---:|---|
| [110](vect7.py#L110) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [111](vect7.py#L111) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="vect7-l113"></a>

| Línea | Qué hace |
|---:|---|
| [113](vect7.py#L113) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [114](vect7.py#L114) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [vect8.py](vect8.py)

Necesario para limpiar cin con seguridad
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect8.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect8-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect8.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="vect8-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](vect8.py#L4) | Define `limpiarEntrada` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](vect8.py#L5) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |

<a id="vect8-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](vect8.py#L7) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](vect8.py#L9) | Muestra sin cambiar de línea `"\u001b[2J\u001b[1;1H"`. |
| [10](vect8.py#L10) | Guarda `[]` en `v1`. |
| [11](vect8.py#L11) | Guarda `[]` en `v2`. |
| [12](vect8.py#L12) | Guarda `[]` en `v3`. |
| [13](vect8.py#L13) | Guarda `0` en `iter1`. |
| [14](vect8.py#L14) | Guarda `0` en `iter2`. |
| [15](vect8.py#L15) | Guarda `0` en `iter3`. |
| [16](vect8.py#L16) | Guarda `0.0` en `real`. |
| [18](vect8.py#L18) | Imprime `"ENTRE VALORES REALES PARA V1. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux + Enter):\n"`. |
| [19](vect8.py#L19) | Repite el bloque mientras `True` se cumple. |
| [20](vect8.py#L20) | Guarda `True` en `datoValido1`. |
| [21](vect8.py#L21) | Intenta la operación que puede fallar. |
| [22](vect8.py#L22) | Lee el siguiente dato y lo convierte a número para `real`. |
| [23](vect8.py#L23) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [24](vect8.py#L24) | Guarda `False` en `datoValido1`. |
| [25](vect8.py#L25) | Toma esta rama si `not datoValido1` se cumple. |
| [26](vect8.py#L26) | Sale del ciclo o de la alternativa actual. |
| [27](vect8.py#L27) | Ejecuta `v1.append(real)` con los valores disponibles en este punto. |
| [28](vect8.py#L28) | Ejecuta `limpiarEntrada()` con los valores disponibles en este punto. |
| [29](vect8.py#L29) | Imprime `"\nData en el vector v1 es: "`. |
| [30](vect8.py#L30) | Guarda `0` en `iter1`. |
| [31](vect8.py#L31) | Repite el bloque mientras `iter1 != len(v1)` se cumple. |
| [32](vect8.py#L32) | Muestra sin cambiar de línea `f"{v1[iter1]:.6g}  "`. |
| [33](vect8.py#L33) | Añade al valor anterior de `iter1` la expresión `1`. |
| [34](vect8.py#L34) | Termina la línea de salida. |
| [36](vect8.py#L36) | Imprime `"\nENTRE VALORES REALES PARA VEC2. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter):\n"`. |
| [37](vect8.py#L37) | Repite el bloque mientras `True` se cumple. |
| [38](vect8.py#L38) | Guarda `True` en `datoValido2`. |
| [39](vect8.py#L39) | Intenta la operación que puede fallar. |
| [40](vect8.py#L40) | Lee el siguiente dato y lo convierte a número para `real`. |
| [41](vect8.py#L41) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [42](vect8.py#L42) | Guarda `False` en `datoValido2`. |
| [43](vect8.py#L43) | Toma esta rama si `not datoValido2` se cumple. |
| [44](vect8.py#L44) | Sale del ciclo o de la alternativa actual. |
| [45](vect8.py#L45) | Ejecuta `v2.append(real)` con los valores disponibles en este punto. |
| [46](vect8.py#L46) | Ejecuta `limpiarEntrada()` con los valores disponibles en este punto. |
| [47](vect8.py#L47) | Imprime `"\nData en el vector v2 es: "`. |
| [48](vect8.py#L48) | Guarda `0` en `iter1`. |
| [49](vect8.py#L49) | Repite el bloque mientras `iter1 != len(v2)` se cumple. |
| [50](vect8.py#L50) | Muestra sin cambiar de línea `f"{v2[iter1]:.6g}  "`. |
| [51](vect8.py#L51) | Añade al valor anterior de `iter1` la expresión `1`. |
| [52](vect8.py#L52) | Termina la línea de salida. |
| [54](vect8.py#L54) | Imprime `f"\nLa capacity del vector v1 es: {"no expuesta por list"}"`. |
| [55](vect8.py#L55) | Imprime `f"    El size del vector v1 es: {len(v1)}"`. |
| [56](vect8.py#L56) | Ejecuta `v1.clear()` con los valores disponibles en este punto. |
| [58](vect8.py#L58) | Imprime `"\n--- vector v1 despues de clear() ---"`. |
| [59](vect8.py#L59) | Imprime `f"La capacity del vector v1 es: {"no expuesta por list"}"`. |
| [60](vect8.py#L60) | Imprime `f"    El size del vector v1 es: {len(v1)}"`. |
| [61](vect8.py#L61) | Toma esta rama si `len(v1) == 0` se cumple. |
| [63](vect8.py#L63) | Imprime `"Es que esta vacio de verdad, zoqueta !!"`. |
| [65](vect8.py#L65) | Imprime `"\n--- Manipulando el final de v2 ---"`. |
| [66](vect8.py#L66) | Toma esta rama si `not (len(v2) == 0)` se cumple. |
| [67](vect8.py#L67) | Imprime `f"El ultimo elemento en v2 es : {v2[-1]:.6g}"`. |
| [68](vect8.py#L68) | Ejecuta `v2.pop()` con los valores disponibles en este punto. |
| [70](vect8.py#L70) | Toma esta rama si `not (len(v2) == 0)` se cumple. |
| [71](vect8.py#L71) | Imprime `f"Despues de pop_back(), El nuevo ultimo elemento en v2 es : {v2[-1]:.6g}"`. |
| [72](vect8.py#L72) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [73](vect8.py#L73) | Imprime `"Despues de pop_back(), el vector v2 ha quedado completamente vacio."`. |
| [74](vect8.py#L74) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [75](vect8.py#L75) | Imprime `"[Aviso]: v2 esta vacio. No se puede usar back() ni pop_back()."`. |
| [77](vect8.py#L77) | Imprime `"\nENTRE VALORES REALES PARA V3. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter): \n"`. |
| [78](vect8.py#L78) | Repite el bloque mientras `True` se cumple. |
| [79](vect8.py#L79) | Guarda `True` en `datoValido3`. |
| [80](vect8.py#L80) | Intenta la operación que puede fallar. |
| [81](vect8.py#L81) | Lee el siguiente dato y lo convierte a número para `real`. |
| [82](vect8.py#L82) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [83](vect8.py#L83) | Guarda `False` en `datoValido3`. |
| [84](vect8.py#L84) | Toma esta rama si `not datoValido3` se cumple. |
| [85](vect8.py#L85) | Sale del ciclo o de la alternativa actual. |
| [86](vect8.py#L86) | Ejecuta `v3.append(real)` con los valores disponibles en este punto. |
| [87](vect8.py#L87) | Ejecuta `limpiarEntrada()` con los valores disponibles en este punto. |
| [88](vect8.py#L88) | Imprime `"\nData en el vector v3: "`. |
| [89](vect8.py#L89) | Guarda `0` en `iter2`. |
| [90](vect8.py#L90) | Repite el bloque mientras `iter2 != len(v3)` se cumple. |
| [91](vect8.py#L91) | Muestra sin cambiar de línea `f"{v3[iter2]:.6g} "`. |
| [92](vect8.py#L92) | Añade al valor anterior de `iter2` la expresión `1`. |
| [93](vect8.py#L93) | Muestra sin cambiar de línea `"\n\n"`. |
| [95](vect8.py#L95) | Guarda `v3, v2` en `v3`. |
| [97](vect8.py#L97) | Muestra sin cambiar de línea `"DATOS EN LOS VECTORES DESPUES DEL swap:\n"`. |
| [98](vect8.py#L98) | Imprime `"Data en el vector v2: "`. |
| [99](vect8.py#L99) | Guarda `0` en `iter3`. |
| [100](vect8.py#L100) | Repite el bloque mientras `iter3 != len(v2)` se cumple. |
| [101](vect8.py#L101) | Muestra sin cambiar de línea `f"{v2[iter3]:.6g} "`. |
| [102](vect8.py#L102) | Añade al valor anterior de `iter3` la expresión `1`. |
| [103](vect8.py#L103) | Imprime `"\nData en el vector v3: "`. |
| [104](vect8.py#L104) | Guarda `0` en `iter2`. |
| [105](vect8.py#L105) | Repite el bloque mientras `iter2 != len(v3)` se cumple. |
| [106](vect8.py#L106) | Muestra sin cambiar de línea `f"{v3[iter2]:.6g} "`. |
| [107](vect8.py#L107) | Añade al valor anterior de `iter2` la expresión `1`. |
| [108](vect8.py#L108) | Muestra sin cambiar de línea `"\n\n"`. |
| [109](vect8.py#L109) | Termina aquí la función y devuelve `0`. |
| [112](vect8.py#L112) | Guarda `""` en `pendiente`. |

Líneas [114–120](vect8.py#L114): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [121–128](vect8.py#L121): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [129–138](vect8.py#L129): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

<a id="vect8-l139"></a>

| Línea | Qué hace |
|---:|---|
| [139](vect8.py#L139) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [140](vect8.py#L140) | Guarda `leer_caracter()` en `inicial`. |
| [141](vect8.py#L141) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [142](vect8.py#L142) | Termina aquí la función y devuelve `""`. |
| [143](vect8.py#L143) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="vect8-l145"></a>

| Línea | Qué hace |
|---:|---|
| [145](vect8.py#L145) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [146](vect8.py#L146) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="vect8-l148"></a>

| Línea | Qué hace |
|---:|---|
| [148](vect8.py#L148) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [149](vect8.py#L149) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [vect9.py](vect9.py)

Necesario para limpiar cin de forma robusta
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect9.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect9-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect9.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="vect9-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](vect9.py#L4) | Define `limpiarEntrada` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](vect9.py#L6) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |

<a id="vect9-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](vect9.py#L9) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [11](vect9.py#L11) | Muestra sin cambiar de línea `"\u001b[2J\u001b[1;1H"`. |
| [12](vect9.py#L12) | Guarda `[]` en `vec1`. |
| [13](vect9.py#L13) | Guarda `[]` en `vec2`. |
| [14](vect9.py#L14) | Guarda `[]` en `vec3`. |
| [15](vect9.py#L15) | Guarda `0` en `iter1`. |
| [16](vect9.py#L16) | Guarda `0` en `iter2`. |
| [17](vect9.py#L17) | Guarda `0.0` en `real`. |
| [19](vect9.py#L19) | Imprime `"ENTRE VALORES REALES PARA VEC1. PARA TERMINAR (Ctrl+Z en Win o Ctrl+D en Linux + Enter):\n"`. |
| [20](vect9.py#L20) | Repite el bloque mientras `True` se cumple. |
| [21](vect9.py#L21) | Guarda `True` en `datoValido1`. |
| [22](vect9.py#L22) | Intenta la operación que puede fallar. |
| [23](vect9.py#L23) | Lee el siguiente dato y lo convierte a número para `real`. |
| [24](vect9.py#L24) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [25](vect9.py#L25) | Guarda `False` en `datoValido1`. |
| [26](vect9.py#L26) | Toma esta rama si `not datoValido1` se cumple. |
| [27](vect9.py#L27) | Sale del ciclo o de la alternativa actual. |
| [28](vect9.py#L28) | Ejecuta `vec1.append(real)` con los valores disponibles en este punto. |
| [29](vect9.py#L29) | Ejecuta `limpiarEntrada()` con los valores disponibles en este punto. |
| [32](vect9.py#L32) | Imprime `"\nENTRE VALORES REALES PARA VEC2. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter):\n"`. |
| [33](vect9.py#L33) | Repite el bloque mientras `True` se cumple. |
| [34](vect9.py#L34) | Guarda `True` en `datoValido2`. |
| [35](vect9.py#L35) | Intenta la operación que puede fallar. |
| [36](vect9.py#L36) | Lee el siguiente dato y lo convierte a número para `real`. |
| [37](vect9.py#L37) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [38](vect9.py#L38) | Guarda `False` en `datoValido2`. |
| [39](vect9.py#L39) | Toma esta rama si `not datoValido2` se cumple. |
| [40](vect9.py#L40) | Sale del ciclo o de la alternativa actual. |
| [41](vect9.py#L41) | Ejecuta `vec2.append(real)` con los valores disponibles en este punto. |
| [42](vect9.py#L42) | Ejecuta `limpiarEntrada()` con los valores disponibles en este punto. |
| [44](vect9.py#L44) | Imprime `"\nENTRE VALORES REALES PARA VEC3. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter):\n"`. |
| [45](vect9.py#L45) | Repite el bloque mientras `True` se cumple. |
| [46](vect9.py#L46) | Guarda `True` en `datoValido3`. |
| [47](vect9.py#L47) | Intenta la operación que puede fallar. |
| [48](vect9.py#L48) | Lee el siguiente dato y lo convierte a número para `real`. |
| [49](vect9.py#L49) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [50](vect9.py#L50) | Guarda `False` en `datoValido3`. |
| [51](vect9.py#L51) | Toma esta rama si `not datoValido3` se cumple. |
| [52](vect9.py#L52) | Sale del ciclo o de la alternativa actual. |
| [53](vect9.py#L53) | Ejecuta `vec3.append(real)` con los valores disponibles en este punto. |
| [55](vect9.py#L55) | Muestra sin cambiar de línea `"\u001b[2J\u001b[1;1H"`. |
| [57](vect9.py#L57) | Imprime `"Data en el vector vec1 es: "`. |
| [58](vect9.py#L58) | Guarda `0` en `iter1`. |
| [59](vect9.py#L59) | Repite el bloque mientras `iter1 != len(vec1)` se cumple. |
| [60](vect9.py#L60) | Muestra sin cambiar de línea `f"{vec1[iter1]:.6g}  "`. |
| [61](vect9.py#L61) | Añade al valor anterior de `iter1` la expresión `1`. |
| [63](vect9.py#L63) | Imprime `"\n\nData en el vector vec2 es: "`. |
| [64](vect9.py#L64) | Guarda `0` en `iter1`. |
| [65](vect9.py#L65) | Repite el bloque mientras `iter1 != len(vec2)` se cumple. |
| [66](vect9.py#L66) | Muestra sin cambiar de línea `f"{vec2[iter1]:.6g}  "`. |
| [67](vect9.py#L67) | Añade al valor anterior de `iter1` la expresión `1`. |
| [69](vect9.py#L69) | Imprime `"\n\nData en el vector vec3: "`. |
| [70](vect9.py#L70) | Guarda `0` en `iter2`. |
| [71](vect9.py#L71) | Repite el bloque mientras `iter2 != len(vec3)` se cumple. |
| [72](vect9.py#L72) | Muestra sin cambiar de línea `f"{vec3[iter2]:.6g} "`. |
| [73](vect9.py#L73) | Añade al valor anterior de `iter2` la expresión `1`. |
| [74](vect9.py#L74) | Muestra sin cambiar de línea `"\n\n"`. |
| [76](vect9.py#L76) | Imprime `"OPERACIONES DE COMPARACION ENTRE VECTORES\n"`. |
| [77](vect9.py#L77) | Toma esta rama si `vec1 != vec2` se cumple. |
| [78](vect9.py#L78) | Imprime `"vec1 no es igual a vec2 "`. |
| [79](vect9.py#L79) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [80](vect9.py#L80) | Imprime `"vec1 es igual a vec2 "`. |
| [81](vect9.py#L81) | Toma esta rama si `vec1 == vec3` se cumple. |
| [82](vect9.py#L82) | Imprime `"vec1 es igual a vec3"`. |
| [83](vect9.py#L83) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [84](vect9.py#L84) | Imprime `"vec1 no es igual a vec3 "`. |
| [85](vect9.py#L85) | Toma esta rama si `vec1 < vec2` se cumple. |
| [86](vect9.py#L86) | Imprime `"vec1 es menor que vec2 "`. |
| [87](vect9.py#L87) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [88](vect9.py#L88) | Imprime `"vec1 no es menor que vec2"`. |
| [89](vect9.py#L89) | Toma esta rama si `vec2 > vec1` se cumple. |
| [90](vect9.py#L90) | Imprime `"vec2 es mayor que vec1"`. |
| [91](vect9.py#L91) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [92](vect9.py#L92) | Imprime `"vec2 no es mayor que vec1 "`. |
| [93](vect9.py#L93) | Toma esta rama si `vec2 >= vec1` se cumple. |
| [94](vect9.py#L94) | Imprime `"vec2 es mayor o igual que vec1"`. |
| [95](vect9.py#L95) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [96](vect9.py#L96) | Imprime `"vec2 no es mayor o igual que vec1 "`. |
| [97](vect9.py#L97) | Toma esta rama si `vec1 <= vec2` se cumple. |
| [98](vect9.py#L98) | Imprime `"vec1 es menor o igual que vec2 "`. |
| [99](vect9.py#L99) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [100](vect9.py#L100) | Imprime `"vec1 no es menor o igual que vec2"`. |
| [101](vect9.py#L101) | Toma esta rama si `vec1 > vec2` se cumple. |
| [102](vect9.py#L102) | Imprime `"vec1 es mayor que vec2 "`. |
| [103](vect9.py#L103) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [104](vect9.py#L104) | Imprime `"vec1 es menor o igual que vec2"`. |
| [105](vect9.py#L105) | Termina aquí la función y devuelve `0`. |
| [108](vect9.py#L108) | Guarda `""` en `pendiente`. |

Líneas [110–116](vect9.py#L110): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [117–124](vect9.py#L117): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [125–134](vect9.py#L125): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

<a id="vect9-l135"></a>

| Línea | Qué hace |
|---:|---|
| [135](vect9.py#L135) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [136](vect9.py#L136) | Guarda `leer_caracter()` en `inicial`. |
| [137](vect9.py#L137) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [138](vect9.py#L138) | Termina aquí la función y devuelve `""`. |
| [139](vect9.py#L139) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="vect9-l141"></a>

| Línea | Qué hace |
|---:|---|
| [141](vect9.py#L141) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [142](vect9.py#L142) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="vect9-l144"></a>

| Línea | Qué hace |
|---:|---|
| [144](vect9.py#L144) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [145](vect9.py#L145) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [vectclear0a.py](vectclear0a.py)

Sigue los datos desde el mensaje «> La capacidad del <vector> actual es» hasta «> Me han empujado elementos y ahora tengo».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vectclear0a.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vectclear0a-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](vectclear0a.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](vectclear0a.py#L3) | Guarda `[]` en `v`. |
| [4](vectclear0a.py#L4) | Imprime `f"\n=> La capacidad del <vector> actual es: {"no expuesta por list"}"`. |
| [5](vectclear0a.py#L5) | Ejecuta `v.append("Estamos en <vector>, ! que bien !")` con los valores disponibles en este punto. |
| [6](vectclear0a.py#L6) | Ejecuta `v.append("Y tenemos 6 puntos")` con los valores disponibles en este punto. |
| [7](vectclear0a.py#L7) | Ejecuta `v.append("Para el next lab")` con los valores disponibles en este punto. |
| [8](vectclear0a.py#L8) | Imprime `f"\n=> La capacidad del <vector> actual es: {"no expuesta por list"}"`. |
| [9](vectclear0a.py#L9) | Muestra sin cambiar de línea `"\n=> El contenido actual en el <vector> es:\n\n"`. |
| [10](vectclear0a.py#L10) | Recorre `i in range(0, len(v))`; el límite final de `range` queda fuera del recorrido. |
| [11](vectclear0a.py#L11) | Imprime `f"  {v[i]}"`. |
| [12](vectclear0a.py#L12) | Ejecuta `v.clear()` con los valores disponibles en este punto. |
| [13](vectclear0a.py#L13) | Toma esta rama si `len(v) == 0` se cumple. |
| [14](vectclear0a.py#L14) | Imprime `f"\n=> Estoy vacio, mi size es: {len(v)}  elementos"`. |
| [15](vectclear0a.py#L15) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [16](vectclear0a.py#L16) | Imprime `f"\n=> Estoy lleno con {len(v)} elementos\n\n Los cuales son: "`. |
| [17](vectclear0a.py#L17) | Recorre `k in range(0, len(v))`; el límite final de `range` queda fuera del recorrido. |
| [18](vectclear0a.py#L18) | Imprime `f"   {v[k]}"`. |
| [19](vectclear0a.py#L19) | Imprime `f"\n=> La capacidad del <vector> actual es: {"no expuesta por list"}"`. |
| [20](vectclear0a.py#L20) | Ejecuta `v.append("Ahora le cargo un elemento")` con los valores disponibles en este punto. |
| [21](vectclear0a.py#L21) | Ejecuta `v.append("Otro elemento")` con los valores disponibles en este punto. |
| [22](vectclear0a.py#L22) | Imprime `f"\n=> La capacidad del <vector> actual es: {"no expuesta por list"}"`. |
| [23](vectclear0a.py#L23) | Toma esta rama si `len(v) == 0` se cumple. |
| [24](vectclear0a.py#L24) | Imprime `f"\n=> Estoy vacio, mi size es: {len(v)}  elementos"`. |
| [25](vectclear0a.py#L25) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [26](vectclear0a.py#L26) | Imprime `f"\n=> Me han empujado elementos y ahora tengo {len(v)}, los cuales son: \n"`. |
| [27](vectclear0a.py#L27) | Recorre `k in range(0, len(v))`; el límite final de `range` queda fuera del recorrido. |
| [28](vectclear0a.py#L28) | Imprime `f"   {v[k]}"`. |
| [29](vectclear0a.py#L29) | Termina aquí la función y devuelve `0`. |

<a id="vectclear0a-l31"></a>

| Línea | Qué hace |
|---:|---|
| [31](vectclear0a.py#L31) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [32](vectclear0a.py#L32) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [vecterase0.py](vecterase0.py)

Práctica vecterase0: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vecterase0.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vecterase0-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](vecterase0.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](vecterase0.py#L3) | Guarda `[]` en `v`. |
| [5](vecterase0.py#L5) | Ejecuta `v.append(1.23)` con los valores disponibles en este punto. |
| [6](vecterase0.py#L6) | Ejecuta `v.append(12.33)` con los valores disponibles en este punto. |
| [7](vecterase0.py#L7) | Ejecuta `v.append(13.44)` con los valores disponibles en este punto. |
| [8](vecterase0.py#L8) | Ejecuta `v.append(14.55)` con los valores disponibles en este punto. |
| [9](vecterase0.py#L9) | Ejecuta `v.append(15.66)` con los valores disponibles en este punto. |
| [10](vecterase0.py#L10) | Ejecuta `v.append(16.77)` con los valores disponibles en este punto. |
| [11](vecterase0.py#L11) | Ejecuta `v.append(17.88)` con los valores disponibles en este punto. |
| [13](vecterase0.py#L13) | Muestra sin cambiar de línea `"\n=> El contenido del <vector> es:\n\n"`. |
| [14](vecterase0.py#L14) | Recorre `k in range(0, len(v))`; el límite final de `range` queda fuera del recorrido. |
| [15](vecterase0.py#L15) | Muestra sin cambiar de línea `f"  {v[k]:.6g}"`. |
| [17](vecterase0.py#L17) | Retira `v[0 + 5]` de la colección. |
| [20](vecterase0.py#L20) | Imprime `"\n\n=> El contenido ahora es: \n"`. |
| [21](vecterase0.py#L21) | Recorre `k in range(0, len(v))`; el límite final de `range` queda fuera del recorrido. |
| [22](vecterase0.py#L22) | Muestra sin cambiar de línea `f"  {v[k]:.6g}"`. |
| [24](vecterase0.py#L24) | Retira `v[0 + 2:0 + 4]` de la colección. |
| [26](vecterase0.py#L26) | Imprime `"\n\n=> El contenido ahora es: \n"`. |
| [27](vecterase0.py#L27) | Recorre `k in range(0, len(v))`; el límite final de `range` queda fuera del recorrido. |
| [28](vecterase0.py#L28) | Muestra sin cambiar de línea `f"  {v[k]:.6g}"`. |
| [29](vecterase0.py#L29) | Termina la línea de salida. |
| [30](vecterase0.py#L30) | Termina aquí la función y devuelve `0`. |

<a id="vecterase0-l32"></a>

| Línea | Qué hace |
|---:|---|
| [32](vecterase0.py#L32) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [33](vecterase0.py#L33) | Ejecuta el programa principal y entrega su código de salida al sistema. |
