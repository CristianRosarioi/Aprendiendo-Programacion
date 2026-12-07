# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [u4ej01.py](u4ej01.py)

Sigue los datos desde el mensaje «Sumatoria» hasta «Promedio».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej01.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u4ej01-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej01.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u4ej01.py#L3) | Guarda `5` en `SIZE`. |
| [4](u4ej01.py#L4) | Guarda `[34, 23, 33, 66, 45]` en `numeros`. |
| [5](u4ej01.py#L5) | Guarda `0` en `sumaAcumulada`. |
| [6](u4ej01.py#L6) | Recorre `i in range(0, SIZE)`; el límite final de `range` queda fuera del recorrido. |
| [7](u4ej01.py#L7) | Añade al valor anterior de `sumaAcumulada` la expresión `numeros[i]`. |
| [8](u4ej01.py#L8) | Imprime `f"Sumatoria = {sumaAcumulada:>6}"`. |
| [9](u4ej01.py#L9) | Imprime `f"Promedio  = {float(sumaAcumulada) / SIZE:<6.2f}"`. |
| [10](u4ej01.py#L10) | Termina aquí la función y devuelve `0`. |

<a id="u4ej01-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](u4ej01.py#L12) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [13](u4ej01.py#L13) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u4ej02.py](u4ej02.py)

Sigue mayor en el programa y observa la salida «El mayor es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej02.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u4ej02-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej02.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u4ej02.py#L3) | Guarda `5` en `SIZE`. |
| [4](u4ej02.py#L4) | Guarda `[34, 23, 33, 66, 45]` en `numeros`. |
| [5](u4ej02.py#L5) | Imprime `f"El mayor es {mayor(numeros, SIZE)}"`. |
| [6](u4ej02.py#L6) | Termina aquí la función y devuelve `0`. |

<a id="u4ej02-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](u4ej02.py#L8) | Define `mayor` con los parámetros `x, s`. El cuerpo se ejecuta al invocarla. |
| [9](u4ej02.py#L9) | Guarda `x[0]` en `m`. |
| [10](u4ej02.py#L10) | Recorre `i in range(0, s)`; el límite final de `range` queda fuera del recorrido. |
| [11](u4ej02.py#L11) | Toma esta rama si `x[i] > m` se cumple. |
| [12](u4ej02.py#L12) | Guarda `x[i]` en `m`. |
| [13](u4ej02.py#L13) | Termina aquí la función y devuelve `m`. |

<a id="u4ej02-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](u4ej02.py#L15) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [16](u4ej02.py#L16) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u4ej03.py](u4ej03.py)

Práctica u4ej03: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej03.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u4ej03-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej03.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u4ej03.py#L3) | Guarda `"Guineito con Spaguetti"` en `comida`. |
| [4](u4ej03.py#L4) | Guarda `0` en `vIte`. |
| [5](u4ej03.py#L5) | Repite el bloque mientras `vIte != len(comida)` se cumple. |
| [6](u4ej03.py#L6) | Imprime `f"{comida[vIte]}"`. |
| [7](u4ej03.py#L7) | Añade al valor anterior de `vIte` la expresión `1`. |
| [8](u4ej03.py#L8) | Termina aquí la función y devuelve `0`. |

<a id="u4ej03-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](u4ej03.py#L10) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [11](u4ej03.py#L11) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u4ej04.py](u4ej04.py)

Sigue print en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej04.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u4ej04-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej04.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u4ej04.py#L3) | Guarda `[]` en `comidas`. |
| [4](u4ej04.py#L4) | Guarda `0` en `v`. |
| [5](u4ej04.py#L5) | Ejecuta `comidas.append("Pincho de Camarones")` con los valores disponibles en este punto. |
| [6](u4ej04.py#L6) | Ejecuta `comidas.append("Chuleta Fresca a la Parrilla")` con los valores disponibles en este punto. |
| [7](u4ej04.py#L7) | Ejecuta `comidas.append("Fabada")` con los valores disponibles en este punto. |
| [8](u4ej04.py#L8) | Ejecuta `comidas.append("Paella Marinera")` con los valores disponibles en este punto. |
| [9](u4ej04.py#L9) | Ejecuta `comidas.append("Vino Pinot Noir")` con los valores disponibles en este punto. |
| [10](u4ej04.py#L10) | Ejecuta `comidas.append("Vino Late Harvest")` con los valores disponibles en este punto. |
| [11](u4ej04.py#L11) | Guarda `0` en `v`. |
| [12](u4ej04.py#L12) | Repite el bloque mientras `v != len(comidas)` se cumple. |
| [13](u4ej04.py#L13) | Imprime `f"{comidas[v]}"`. |
| [14](u4ej04.py#L14) | Añade al valor anterior de `v` la expresión `1`. |
| [15](u4ej04.py#L15) | Guarda `0` en `v`. |
| [17](u4ej04.py#L17) | Retira `comidas[v + 2]` de la colección. |
| [18](u4ej04.py#L18) | Ejecuta `mostrar(comidas)` con los valores disponibles en este punto. |
| [19](u4ej04.py#L19) | Imprime `f"\n\n{len(comidas)}"`. |
| [20](u4ej04.py#L20) | Ejecuta `comidas.clear()` con los valores disponibles en este punto. |
| [21](u4ej04.py#L21) | Imprime `f"\n\n{len(comidas)}"`. |
| [22](u4ej04.py#L22) | Termina aquí la función y devuelve `0`. |

<a id="u4ej04-l24"></a>

| Línea | Qué hace |
|---:|---|
| [24](u4ej04.py#L24) | Define `mostrar` con los parámetros `arr`. El cuerpo se ejecuta al invocarla. |
| [25](u4ej04.py#L25) | Recorre `i in range(0, len(arr))`; el límite final de `range` queda fuera del recorrido. |
| [26](u4ej04.py#L26) | Imprime `f"{arr[i]}"`. |

<a id="u4ej04-l28"></a>

| Línea | Qué hace |
|---:|---|
| [28](u4ej04.py#L28) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [29](u4ej04.py#L29) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u4ej05.py](u4ej05.py)

Sigue los datos desde el mensaje «Entre edad».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej05.cpp).

**Prueba:** comparación con C++. Entrada: `18 22 0 -1`.

<a id="u4ej05-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej05.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u4ej05-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u4ej05.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u4ej05.py#L5) | Guarda `[]` en `edades`. |
| [8](u4ej05.py#L8) | Guarda `0` en `edad`. |
| [9](u4ej05.py#L9) | Guarda `1` en `cont`. |
| [10](u4ej05.py#L10) | Repite el bloque mientras `True` se cumple. |
| [11](u4ej05.py#L11) | Muestra sin cambiar de línea `f"Entre edad {cont}: "`. |
| [12](u4ej05.py#L12) | Añade al valor anterior de `cont` la expresión `1`. |
| [13](u4ej05.py#L13) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [14](u4ej05.py#L14) | Toma esta rama si `edad == 0` se cumple. |
| [15](u4ej05.py#L15) | Sale del ciclo o de la alternativa actual. |
| [16](u4ej05.py#L16) | Ejecuta `edades.append(edad)` con los valores disponibles en este punto. |
| [17](u4ej05.py#L17) | Recorre `i in range(0, len(edades))`; el límite final de `range` queda fuera del recorrido. |
| [18](u4ej05.py#L18) | Imprime `f"{edades[i]}"`. |
| [19](u4ej05.py#L19) | Termina aquí la función y devuelve `0`. |

<a id="u4ej05-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](u4ej05.py#L21) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [22](u4ej05.py#L22) | Termina aquí la función y devuelve `next(palabras)`. |
| [24](u4ej05.py#L24) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u4ej05-l26"></a>

| Línea | Qué hace |
|---:|---|
| [26](u4ej05.py#L26) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [27](u4ej05.py#L27) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u4ej06.py](u4ej06.py)

Sigue print en el programa y observa la salida «comidas.size()».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej06.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u4ej06-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej06.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u4ej06.py#L3) | Guarda `[]` en `comidas`. |
| [4](u4ej06.py#L4) | Guarda `[]` en `bebidas`. |
| [5](u4ej06.py#L5) | Guarda `0` en `ite`. |
| [6](u4ej06.py#L6) | Ejecuta `bebidas.append("Pina Colada")` con los valores disponibles en este punto. |
| [7](u4ej06.py#L7) | Ejecuta `bebidas.append("Vino Carbernet Sauvignon")` con los valores disponibles en este punto. |
| [8](u4ej06.py#L8) | Ejecuta `bebidas.append("Vino Pinot Noir")` con los valores disponibles en este punto. |
| [9](u4ej06.py#L9) | Ejecuta `bebidas.append("Vino Tempranillo")` con los valores disponibles en este punto. |
| [10](u4ej06.py#L10) | Ejecuta `bebidas.append("Vino Merlot")` con los valores disponibles en este punto. |
| [11](u4ej06.py#L11) | Ejecuta `bebidas.append("Cerveza Beck's")` con los valores disponibles en este punto. |
| [12](u4ej06.py#L12) | Ejecuta `comidas.append("Ravioli relleno de espinacas")` con los valores disponibles en este punto. |
| [13](u4ej06.py#L13) | Ejecuta `comidas.append("Canelones rellenos de carne")` con los valores disponibles en este punto. |
| [14](u4ej06.py#L14) | Ejecuta `comidas.append("Lasagna de pollo")` con los valores disponibles en este punto. |
| [15](u4ej06.py#L15) | Ejecuta `comidas.append("Crema de auyama")` con los valores disponibles en este punto. |
| [16](u4ej06.py#L16) | Ejecuta `comidas.append("Ravioli relleno de hongos")` con los valores disponibles en este punto. |
| [17](u4ej06.py#L17) | Ejecuta `comidas.append("Alitas en salsa BBQ")` con los valores disponibles en este punto. |
| [18](u4ej06.py#L18) | Ejecuta `comidas.append("Costillas Babyback")` con los valores disponibles en este punto. |
| [19](u4ej06.py#L19) | Ejecuta `comidas.append("Ribeye 16oz")` con los valores disponibles en este punto. |
| [20](u4ej06.py#L20) | Ejecuta `comidas.append("Chivo guisado picante")` con los valores disponibles en este punto. |
| [21](u4ej06.py#L21) | Imprime `f"comidas.size()  : {len(comidas)}"`. |
| [22](u4ej06.py#L22) | Imprime `f"comidas.empty() : {(("Vacio" if (len(comidas) == 0) else "Tiene elementos"))}"`. |
| [23](u4ej06.py#L23) | Imprime `f"comidas.at(5)   : {comidas[5]}"`. |
| [24](u4ej06.py#L24) | Guarda `comidas.index("Ribeye 16oz") if "Ribeye 16oz" in comidas else len(comidas)` en `ite`. |
| [25](u4ej06.py#L25) | Imprime `f"comidas.find(\"Ribeye 16oz\"): {comidas[ite]}"`. |
| [27](u4ej06.py#L27) | Ejecuta `mostrar(comidas)` con los valores disponibles en este punto. |
| [28](u4ej06.py#L28) | Imprime `"comidas.erase(ite)"`. |
| [29](u4ej06.py#L29) | Retira `comidas[ite]` de la colección. |
| [30](u4ej06.py#L30) | Ejecuta `mostrar(comidas)` con los valores disponibles en este punto. |
| [31](u4ej06.py#L31) | Imprime `"comidas.insert(ite - 4, \"Spaguetti a la bolognesa\")"`. |
| [32](u4ej06.py#L32) | Ejecuta `comidas.insert(ite - 4, "Spaguetti a la bolognesa")` con los valores disponibles en este punto. |
| [33](u4ej06.py#L33) | Ejecuta `mostrar(comidas)` con los valores disponibles en este punto. |
| [34](u4ej06.py#L34) | Imprime `"comidas.pop_back()"`. |
| [35](u4ej06.py#L35) | Ejecuta `comidas.pop()` con los valores disponibles en este punto. |
| [36](u4ej06.py#L36) | Ejecuta `mostrar(comidas)` con los valores disponibles en este punto. |
| [37](u4ej06.py#L37) | Imprime `"comidas.swap(bebidas)"`. |
| [38](u4ej06.py#L38) | Guarda `bebidas, comidas` en `bebidas`. |
| [39](u4ej06.py#L39) | Ejecuta `mostrar(comidas)` con los valores disponibles en este punto. |
| [40](u4ej06.py#L40) | Termina aquí la función y devuelve `0`. |

<a id="u4ej06-l42"></a>

| Línea | Qué hace |
|---:|---|
| [42](u4ej06.py#L42) | Define `mostrar` con los parámetros `x`. El cuerpo se ejecuta al invocarla. |
| [43](u4ej06.py#L43) | Termina la línea de salida. |
| [44](u4ej06.py#L44) | Recorre `i in range(0, len(x))`; el límite final de `range` queda fuera del recorrido. |
| [45](u4ej06.py#L45) | Imprime `f"{x[i]}"`. |
| [46](u4ej06.py#L46) | Imprime `"\n"`. |

<a id="u4ej06-l48"></a>

| Línea | Qué hace |
|---:|---|
| [48](u4ej06.py#L48) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [49](u4ej06.py#L49) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u4ej07.py](u4ej07.py)

Sigue print en el programa y observa la salida «comidas.size()».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej07.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

Líneas [2–41](u4ej07.py#L2): `def main():`. Las instrucciones se repiten en [u4ej06.py, desde la línea 2](u4ej06.py#L2); [leer la explicación línea por línea](EXPLICACIONES.md#u4ej06-l2).

<a id="u4ej07-l42"></a>

| Línea | Qué hace |
|---:|---|
| [42](u4ej07.py#L42) | Define `mostrar` con los parámetros `x`. El cuerpo se ejecuta al invocarla. |
| [43](u4ej07.py#L43) | Termina la línea de salida. |
| [44](u4ej07.py#L44) | Guarda `0` en `ite`. |
| [45](u4ej07.py#L45) | Repite el bloque mientras `ite != len(x)` se cumple. |
| [46](u4ej07.py#L46) | Imprime `f"{x[ite]}"`. |
| [47](u4ej07.py#L47) | Añade al valor anterior de `ite` la expresión `1`. |
| [48](u4ej07.py#L48) | Imprime `"\n"`. |

<a id="u4ej07-l50"></a>

| Línea | Qué hace |
|---:|---|
| [50](u4ej07.py#L50) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [51](u4ej07.py#L51) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u4ej08.py](u4ej08.py)

Sigue print en el programa y observa la salida «Introduzca los siguientes datos (0 para finalizar)».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej08.cpp).

**Prueba:** comparación con C++. Entrada: `3 ↵ Ana ↵ correo@ejemplo.invalid ↵ 20 60 ↵ 0`.

<a id="u4ej08-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej08.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [3](u4ej08.py#L3) | Carga `import copy` para usar sus funciones o tipos en este archivo. |
| [4](u4ej08.py#L4) | Carga `from dataclasses import dataclass` para usar sus funciones o tipos en este archivo. |
| [6](u4ej08.py#L6) | Python crea un constructor a partir de los campos anotados en las líneas siguientes. |

<a id="u4ej08-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u4ej08.py#L7) | Define `class Contacto`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](u4ej08.py#L8) | Guarda `0` en `int`. |
| [9](u4ej08.py#L9) | Guarda `""` en `str`. |
| [10](u4ej08.py#L10) | Guarda `""` en `str`. |
| [11](u4ej08.py#L11) | Guarda `0` en `int`. |
| [12](u4ej08.py#L12) | Guarda `0.0` en `float`. |

<a id="u4ej08-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](u4ej08.py#L14) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](u4ej08.py#L15) | Guarda `Contacto()` en `c`. |
| [16](u4ej08.py#L16) | Guarda `[]` en `contactos`. |
| [17](u4ej08.py#L17) | Muestra sin cambiar de línea `"Introduzca los siguientes datos (0 para finalizar)"`. |
| [18](u4ej08.py#L18) | Repite el bloque mientras `True` se cumple. |
| [19](u4ej08.py#L19) | Muestra sin cambiar de línea `"\n\nCodigo        : "`. |
| [20](u4ej08.py#L20) | Lee el siguiente dato y lo convierte a número para `c.codigo`. |
| [21](u4ej08.py#L21) | Toma esta rama si `c.codigo == 0` se cumple. |
| [22](u4ej08.py#L22) | Sale del ciclo o de la alternativa actual. |
| [23](u4ej08.py#L23) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [24](u4ej08.py#L24) | Muestra sin cambiar de línea `"Nombre        : "`. |
| [25](u4ej08.py#L25) | Lee una línea completa para `c.nombre`. |
| [26](u4ej08.py#L26) | Muestra sin cambiar de línea `"Email         : "`. |
| [27](u4ej08.py#L27) | Lee una línea completa para `c.email`. |
| [28](u4ej08.py#L28) | Muestra sin cambiar de línea `"Edad          : "`. |
| [29](u4ej08.py#L29) | Lee el siguiente dato y lo convierte a número para `c.edad`. |
| [30](u4ej08.py#L30) | Muestra sin cambiar de línea `"Sueldo deseado: "`. |
| [31](u4ej08.py#L31) | Lee el siguiente dato y lo convierte a número para `c.sueldoDeseado`. |
| [32](u4ej08.py#L32) | Ejecuta `contactos.append(copy.deepcopy(c))` con los valores disponibles en este punto. |
| [33](u4ej08.py#L33) | Ejecuta `mostrar(contactos)` con los valores disponibles en este punto. |
| [34](u4ej08.py#L34) | Termina aquí la función y devuelve `0`. |

<a id="u4ej08-l36"></a>

| Línea | Qué hace |
|---:|---|
| [36](u4ej08.py#L36) | Define `mostrar` con los parámetros `x`. El cuerpo se ejecuta al invocarla. |
| [37](u4ej08.py#L37) | Termina la línea de salida. |
| [38](u4ej08.py#L38) | Recorre `i in range(0, len(x))`; el límite final de `range` queda fuera del recorrido. |
| [39](u4ej08.py#L39) | Muestra sin cambiar de línea `f"{x[i].codigo:<5}"`. |
| [40](u4ej08.py#L40) | Muestra sin cambiar de línea `f"{x[i].nombre:<20}"`. |
| [41](u4ej08.py#L41) | Muestra sin cambiar de línea `f"{x[i].email:<35}"`. |
| [42](u4ej08.py#L42) | Muestra sin cambiar de línea `f"{x[i].edad:>5}"`. |
| [43](u4ej08.py#L43) | Muestra sin cambiar de línea `f"{x[i].sueldoDeseado:>10.2f}"`. |
| [44](u4ej08.py#L44) | Termina la línea de salida. |
| [45](u4ej08.py#L45) | Imprime `"\n"`. |
| [48](u4ej08.py#L48) | Guarda `""` en `pendiente`. |

Líneas [50–56](u4ej08.py#L50): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [57–64](u4ej08.py#L57): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [65–74](u4ej08.py#L65): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [75–81](u4ej08.py#L75): `def leer_linea_consola():`. Las instrucciones se repiten en [vect9.py, desde la línea 135](../Ejemplos-Vectores/vect9.py#L135); [leer la explicación línea por línea](../Ejemplos-Vectores/EXPLICACIONES.md#vect9-l135).

<a id="u4ej08-l82"></a>

| Línea | Qué hace |
|---:|---|
| [82](u4ej08.py#L82) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [83](u4ej08.py#L83) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u4ej09.py](u4ej09.py)

Práctica u4ej09: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej09.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u4ej09-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej09.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u4ej09.py#L3) | Guarda `3` en `CANT_VENDEDORES`. |
| [4](u4ej09.py#L4) | Guarda `4` en `CANT_TRIMESTRES`. |
| [5](u4ej09.py#L5) | Guarda `0` en `row`. |
| [6](u4ej09.py#L6) | Guarda `0` en `col`. |
| [7](u4ej09.py#L7) | Guarda `0` en `total_general`. |
| [8](u4ej09.py#L8) | Guarda `[[0.0] * CANT_TRIMESTRES for _ in range(CANT_VENDEDORES)]` en `ventas`. |
| [9](u4ej09.py#L9) | Guarda `[0.0] * CANT_VENDEDORES` en `ventas_por_vendedor`. |
| [10](u4ej09.py#L10) | Guarda `[0.0] * CANT_TRIMESTRES` en `ventas_por_trimestre`. |
| [11](u4ej09.py#L11) | Guarda `["Ene-Mar", "Abr-Jun", "Jul-Sep", "Oct-Dic"]` en `trimestres`. |
| [12](u4ej09.py#L12) | Guarda `["Silvia", "Yeimy", "Maria"]` en `vendedores`. |
| [13](u4ej09.py#L13) | Guarda `0` en `ventas_por_vendedor[0]`. |
| [14](u4ej09.py#L14) | Guarda `0` en `ventas_por_vendedor[1]`. |
| [15](u4ej09.py#L15) | Guarda `0` en `ventas_por_vendedor[2]`. |
| [16](u4ej09.py#L16) | Guarda `0` en `ventas_por_trimestre[0]`. |
| [17](u4ej09.py#L17) | Guarda `0` en `ventas_por_trimestre[1]`. |
| [18](u4ej09.py#L18) | Guarda `0` en `ventas_por_trimestre[2]`. |
| [19](u4ej09.py#L19) | Guarda `0` en `ventas_por_trimestre[3]`. |
| [21](u4ej09.py#L21) | Guarda `50500` en `ventas[row][col]`. |
| [22](u4ej09.py#L22) | Añade al valor anterior de `col` la expresión `1`. |
| [23](u4ej09.py#L23) | Guarda `48023` en `ventas[row][col]`. |
| [24](u4ej09.py#L24) | Añade al valor anterior de `col` la expresión `1`. |
| [25](u4ej09.py#L25) | Guarda `35490` en `ventas[row][col]`. |
| [26](u4ej09.py#L26) | Añade al valor anterior de `col` la expresión `1`. |
| [27](u4ej09.py#L27) | Guarda `49099` en `ventas[row][col]`. |
| [28](u4ej09.py#L28) | Añade al valor anterior de `col` la expresión `1`. |
| [29](u4ej09.py#L29) | Guarda `0` en `col`. |
| [30](u4ej09.py#L30) | Añade al valor anterior de `row` la expresión `1`. |
| [31](u4ej09.py#L31) | Guarda `56900` en `ventas[row][col]`. |
| [32](u4ej09.py#L32) | Añade al valor anterior de `col` la expresión `1`. |
| [33](u4ej09.py#L33) | Guarda `34564` en `ventas[row][col]`. |
| [34](u4ej09.py#L34) | Añade al valor anterior de `col` la expresión `1`. |
| [35](u4ej09.py#L35) | Guarda `68098` en `ventas[row][col]`. |
| [36](u4ej09.py#L36) | Añade al valor anterior de `col` la expresión `1`. |
| [37](u4ej09.py#L37) | Guarda `55980` en `ventas[row][col]`. |
| [38](u4ej09.py#L38) | Añade al valor anterior de `col` la expresión `1`. |
| [39](u4ej09.py#L39) | Guarda `0` en `col`. |
| [40](u4ej09.py#L40) | Añade al valor anterior de `row` la expresión `1`. |
| [41](u4ej09.py#L41) | Guarda `89002` en `ventas[row][col]`. |
| [42](u4ej09.py#L42) | Añade al valor anterior de `col` la expresión `1`. |
| [43](u4ej09.py#L43) | Guarda `54090` en `ventas[row][col]`. |
| [44](u4ej09.py#L44) | Añade al valor anterior de `col` la expresión `1`. |
| [45](u4ej09.py#L45) | Guarda `43090` en `ventas[row][col]`. |
| [46](u4ej09.py#L46) | Añade al valor anterior de `col` la expresión `1`. |
| [47](u4ej09.py#L47) | Guarda `34234` en `ventas[row][col]`. |
| [48](u4ej09.py#L48) | Añade al valor anterior de `col` la expresión `1`. |
| [50](u4ej09.py#L50) | Guarda `0` en `row`. |
| [51](u4ej09.py#L51) | Repite el bloque mientras `row < CANT_VENDEDORES` se cumple. |
| [52](u4ej09.py#L52) | Guarda `0` en `col`. |
| [53](u4ej09.py#L53) | Repite el bloque mientras `col < CANT_TRIMESTRES` se cumple. |
| [54](u4ej09.py#L54) | Añade al valor anterior de `ventas_por_vendedor[row]` la expresión `ventas[row][col]`. |
| [55](u4ej09.py#L55) | Añade al valor anterior de `ventas_por_trimestre[col]` la expresión `ventas[row][col]`. |
| [56](u4ej09.py#L56) | Añade al valor anterior de `total_general` la expresión `ventas[row][col]`. |
| [57](u4ej09.py#L57) | Añade al valor anterior de `col` la expresión `1`. |
| [58](u4ej09.py#L58) | Añade al valor anterior de `row` la expresión `1`. |
| [59](u4ej09.py#L59) | Muestra sin cambiar de línea `f"{"Vendedor":<10}"`. |
| [60](u4ej09.py#L60) | Guarda `0` en `col`. |
| [61](u4ej09.py#L61) | Repite el bloque mientras `col < CANT_TRIMESTRES` se cumple. |
| [62](u4ej09.py#L62) | Muestra sin cambiar de línea `f"{trimestres[col]:>12}"`. |
| [63](u4ej09.py#L63) | Añade al valor anterior de `col` la expresión `1`. |
| [64](u4ej09.py#L64) | Imprime `f"{"Total":>12}"`. |
| [65](u4ej09.py#L65) | Recorre `i in range(0, (5 * 12 + 10))`; el límite final de `range` queda fuera del recorrido. |
| [66](u4ej09.py#L66) | Muestra sin cambiar de línea `"-"`. |
| [67](u4ej09.py#L67) | Termina la línea de salida. |
| [68](u4ej09.py#L68) | Guarda `0` en `row`. |
| [69](u4ej09.py#L69) | Repite el bloque mientras `row < CANT_VENDEDORES` se cumple. |
| [70](u4ej09.py#L70) | Muestra sin cambiar de línea `f"{vendedores[row]:<10}"`. |
| [71](u4ej09.py#L71) | Guarda `0` en `col`. |
| [72](u4ej09.py#L72) | Repite el bloque mientras `col < CANT_TRIMESTRES` se cumple. |
| [73](u4ej09.py#L73) | Muestra sin cambiar de línea `f"{ventas[row][col]:>12.2f}"`. |
| [74](u4ej09.py#L74) | Añade al valor anterior de `col` la expresión `1`. |
| [75](u4ej09.py#L75) | Muestra sin cambiar de línea `f"{ventas_por_vendedor[row]:>12.2f}"`. |
| [76](u4ej09.py#L76) | Termina la línea de salida. |
| [77](u4ej09.py#L77) | Añade al valor anterior de `row` la expresión `1`. |
| [78](u4ej09.py#L78) | Termina la línea de salida. |
| [79](u4ej09.py#L79) | Muestra sin cambiar de línea `f"{"Total":<10}"`. |
| [80](u4ej09.py#L80) | Guarda `0` en `col`. |
| [81](u4ej09.py#L81) | Repite el bloque mientras `col < CANT_TRIMESTRES` se cumple. |
| [82](u4ej09.py#L82) | Muestra sin cambiar de línea `f"{ventas_por_trimestre[col]:>12.2f}"`. |
| [83](u4ej09.py#L83) | Añade al valor anterior de `col` la expresión `1`. |
| [84](u4ej09.py#L84) | Imprime `f"{total_general:>12.2f}\n"`. |
| [85](u4ej09.py#L85) | Termina aquí la función y devuelve `0`. |

<a id="u4ej09-l87"></a>

| Línea | Qué hace |
|---:|---|
| [87](u4ej09.py#L87) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [88](u4ej09.py#L88) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u4ej10.py](u4ej10.py)

Sigue los datos desde el mensaje «Elemento» hasta «Edad Promedio es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej10.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u4ej10-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej10.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u4ej10.py#L3) | Guarda `5` en `SIZE`. |
| [5](u4ej10.py#L5) | Guarda `[23, 34, 55, 25, 58]` en `edades`. |
| [6](u4ej10.py#L6) | Guarda `0` en `sumatoria`. |
| [7](u4ej10.py#L7) | Recorre `i in range(0, SIZE)`; el límite final de `range` queda fuera del recorrido. |
| [8](u4ej10.py#L8) | Imprime `f"Elemento {i}: {edades[i]}"`. |
| [9](u4ej10.py#L9) | Añade al valor anterior de `sumatoria` la expresión `edades[i]`. |
| [10](u4ej10.py#L10) | Imprime `f"Edad Promedio es {sumatoria / SIZE:.6g}"`. |
| [11](u4ej10.py#L11) | Termina aquí la función y devuelve `0`. |

<a id="u4ej10-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](u4ej10.py#L13) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [14](u4ej10.py#L14) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u4ej11.py](u4ej11.py)

Sigue los datos desde el mensaje «Entre un numero» hasta «El vector tiene».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej11.cpp).

**Prueba:** comparación con C++. Entrada: `3`.

<a id="u4ej11-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej11.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u4ej11-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u4ej11.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u4ej11.py#L5) | Guarda `[]` en `numeros`. |
| [6](u4ej11.py#L6) | Guarda `0` en `num`. |
| [7](u4ej11.py#L7) | Muestra sin cambiar de línea `"Entre un numero: "`. |
| [8](u4ej11.py#L8) | Lee el siguiente dato y lo convierte a número para `num`. |
| [9](u4ej11.py#L9) | Ejecuta `numeros.append(num)` con los valores disponibles en este punto. |
| [10](u4ej11.py#L10) | Imprime `f"El vector tiene {len(numeros)} elementos."`. |
| [11](u4ej11.py#L11) | Termina aquí la función y devuelve `0`. |

<a id="u4ej11-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](u4ej11.py#L13) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](u4ej11.py#L14) | Termina aquí la función y devuelve `next(palabras)`. |
| [16](u4ej11.py#L16) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u4ej11-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](u4ej11.py#L18) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [19](u4ej11.py#L19) | Ejecuta el programa principal y entrega su código de salida al sistema. |
