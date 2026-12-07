# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [u1ej01.py](u1ej01.py)

Sigue los datos desde el mensaje «INTRODUZCA LOS SIGUIENTES DATOS» hasta «Su nombre completo es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej01.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz`.

<a id="u1ej01-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej01.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u1ej01-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u1ej01.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u1ej01.py#L5) | Guarda `""` en `nombre`. |
| [6](u1ej01.py#L6) | Guarda `""` en `apellido`. |
| [7](u1ej01.py#L7) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS\n"`. |
| [8](u1ej01.py#L8) | Muestra sin cambiar de línea `"Nombre  : "`. |
| [9](u1ej01.py#L9) | Lee el siguiente dato para `nombre`. |
| [10](u1ej01.py#L10) | Muestra sin cambiar de línea `"Apellido: "`. |
| [11](u1ej01.py#L11) | Lee el siguiente dato para `apellido`. |
| [12](u1ej01.py#L12) | Imprime `f"\n\nSu nombre completo es: {nombre} {apellido}"`. |
| [13](u1ej01.py#L13) | Termina aquí la función y devuelve `0`. |

<a id="u1ej01-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](u1ej01.py#L15) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](u1ej01.py#L16) | Termina aquí la función y devuelve `next(palabras)`. |
| [18](u1ej01.py#L18) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u1ej01-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](u1ej01.py#L20) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [21](u1ej01.py#L21) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u1ej02.py](u1ej02.py)

Sigue los datos desde el mensaje «INTRODUZCA LOS SIGUIENTES DATOS» hasta «El area del triangulo es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej02.cpp).

**Prueba:** comparación con C++. Entrada: `4.5 6`.

<a id="u1ej02-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej02.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u1ej02-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u1ej02.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u1ej02.py#L5) | Guarda `0.0` en `baseNumero`. |
| [6](u1ej02.py#L6) | Guarda `0.0` en `altura`. |
| [7](u1ej02.py#L7) | Guarda `0.0` en `areaTriangulo`. |
| [8](u1ej02.py#L8) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS\n"`. |
| [9](u1ej02.py#L9) | Muestra sin cambiar de línea `"Base  : "`. |
| [10](u1ej02.py#L10) | Lee el siguiente dato y lo convierte a número para `baseNumero`. |
| [11](u1ej02.py#L11) | Muestra sin cambiar de línea `"Altura: "`. |
| [12](u1ej02.py#L12) | Lee el siguiente dato y lo convierte a número para `altura`. |
| [13](u1ej02.py#L13) | Guarda `(baseNumero * altura) / 2` en `areaTriangulo`. |
| [14](u1ej02.py#L14) | Imprime `f"\n\nEl area del triangulo es: {areaTriangulo:.6g}"`. |
| [15](u1ej02.py#L15) | Termina aquí la función y devuelve `0`. |

<a id="u1ej02-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](u1ej02.py#L17) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [18](u1ej02.py#L18) | Termina aquí la función y devuelve `next(palabras)`. |
| [20](u1ej02.py#L20) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u1ej02-l22"></a>

| Línea | Qué hace |
|---:|---|
| [22](u1ej02.py#L22) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [23](u1ej02.py#L23) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u1ej03.py](u1ej03.py)

Sigue los datos desde el mensaje «INTRODUZCA LOS SIGUIENTES DATOS (base, altura)» hasta «El area del triangulo es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej03.cpp).

**Prueba:** comparación con C++. Entrada: `4.5 6`.

<a id="u1ej03-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej03.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u1ej03-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u1ej03.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u1ej03.py#L5) | Guarda `0.0` en `baseNumero`. |
| [6](u1ej03.py#L6) | Guarda `0.0` en `altura`. |
| [7](u1ej03.py#L7) | Guarda `0.0` en `areaTriangulo`. |
| [8](u1ej03.py#L8) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS (base, altura)\n"`. |
| [9](u1ej03.py#L9) | Lee el siguiente dato y lo convierte a número para `baseNumero`. |
| [10](u1ej03.py#L10) | Lee el siguiente dato y lo convierte a número para `altura`. |
| [11](u1ej03.py#L11) | Guarda `(baseNumero * altura) / 2` en `areaTriangulo`. |
| [12](u1ej03.py#L12) | Imprime `f"\n\nEl area del triangulo es: {areaTriangulo:.6g}"`. |
| [13](u1ej03.py#L13) | Termina aquí la función y devuelve `0`. |

<a id="u1ej03-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](u1ej03.py#L15) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](u1ej03.py#L16) | Termina aquí la función y devuelve `next(palabras)`. |
| [18](u1ej03.py#L18) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u1ej03-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](u1ej03.py#L20) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [21](u1ej03.py#L21) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u1ej04.py](u1ej04.py)

Sigue los datos desde el mensaje «Introduzca su nombre completo» hasta «Su nombre completo es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej04.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz`.

<a id="u1ej04-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej04.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u1ej04.py#L3) | Guarda `""` en `nombre`. |
| [4](u1ej04.py#L4) | Muestra sin cambiar de línea `"Introduzca su nombre completo: "`. |
| [5](u1ej04.py#L5) | Lee una línea completa para `nombre`. |
| [6](u1ej04.py#L6) | Imprime `f"\n\nSu nombre completo es: {nombre}"`. |
| [7](u1ej04.py#L7) | Termina aquí la función y devuelve `0`. |

<a id="u1ej04-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](u1ej04.py#L9) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [10](u1ej04.py#L10) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u1ej05.py](u1ej05.py)

Sigue los datos desde el mensaje «letra1».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej05.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u1ej05-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej05.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u1ej05.py#L3) | Guarda `chr(72)` en `letra1`. |
| [4](u1ej05.py#L4) | Guarda `'B'` en `letra2`. |
| [5](u1ej05.py#L5) | Imprime `f"letra1 = {letra1}\nletra2 = {letra2}"`. |
| [6](u1ej05.py#L6) | Termina aquí la función y devuelve `0`. |

<a id="u1ej05-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](u1ej05.py#L8) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [9](u1ej05.py#L9) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u1ej06.py](u1ej06.py)

Sigue los datos desde el mensaje «INTRODUZCA LOS SIGUIENTES DATOS» hasta «Su nombre completo es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej06.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz`.

<a id="u1ej06-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej06.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

Líneas [4–14](u1ej06.py#L4): `def main():`. Las instrucciones se repiten en [u1ej01.py, desde la línea 4](u1ej01.py#L4); [leer la explicación línea por línea](EXPLICACIONES.md#u1ej01-l4).

<a id="u1ej06-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](u1ej06.py#L15) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](u1ej06.py#L16) | Termina aquí la función y devuelve `next(palabras)`. |
| [18](u1ej06.py#L18) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u1ej06-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](u1ej06.py#L20) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [21](u1ej06.py#L21) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u1ej07.py](u1ej07.py)

Sigue los datos desde el mensaje «INTRODUZCA LOS SIGUIENTES DATOS» hasta «Su nombre».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej07.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz`.

<a id="u1ej07-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej07.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u1ej07-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u1ej07.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u1ej07.py#L5) | Guarda `""` en `nombre`. |
| [6](u1ej07.py#L6) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS\n"`. |
| [7](u1ej07.py#L7) | Muestra sin cambiar de línea `"Nombre  : "`. |
| [8](u1ej07.py#L8) | Lee el siguiente dato para `nombre`. |
| [9](u1ej07.py#L9) | Imprime `f"\n\nSu nombre: {nombre}"`. |
| [10](u1ej07.py#L10) | Termina aquí la función y devuelve `0`. |

<a id="u1ej07-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](u1ej07.py#L12) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [13](u1ej07.py#L13) | Termina aquí la función y devuelve `next(palabras)`. |
| [15](u1ej07.py#L15) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u1ej07-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](u1ej07.py#L17) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [18](u1ej07.py#L18) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u1ej08.py](u1ej08.py)

Sigue los datos desde el mensaje «INTRODUZCA LOS SIGUIENTES DATOS» hasta «Su nombre».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej08.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz`.

<a id="u1ej08-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej08.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u1ej08.py#L3) | Guarda `20` en `TAMANO`. |
| [4](u1ej08.py#L4) | Guarda `""` en `nombre`. |
| [5](u1ej08.py#L5) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS\n"`. |
| [6](u1ej08.py#L6) | Muestra sin cambiar de línea `"Nombre  : "`. |
| [7](u1ej08.py#L7) | Lee una línea completa para `nombre`. |
| [8](u1ej08.py#L8) | Imprime `f"\n\nSu nombre: {nombre}"`. |
| [9](u1ej08.py#L9) | Termina aquí la función y devuelve `0`. |

<a id="u1ej08-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u1ej08.py#L11) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [12](u1ej08.py#L12) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u1ej09.py](u1ej09.py)

Sigue los datos desde el mensaje «INICIO DE CAPTURA DE DATOS» hasta «Su nombre».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej09.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz`.

<a id="u1ej09-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej09.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u1ej09-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u1ej09.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u1ej09.py#L5) | Guarda `20` en `TAMANO`. |
| [6](u1ej09.py#L6) | Guarda `""` en `nombre`. |
| [7](u1ej09.py#L7) | Guarda `""` en `pausa`. |
| [8](u1ej09.py#L8) | Muestra sin cambiar de línea `"INICIO DE CAPTURA DE DATOS\n\nPulse enter para comenzar"`. |
| [9](u1ej09.py#L9) | Guarda `leer_caracter()` en `pausa`. |
| [10](u1ej09.py#L10) | Muestra sin cambiar de línea `"\n\nNombre  : "`. |
| [11](u1ej09.py#L11) | Lee una línea completa para `nombre`. |
| [12](u1ej09.py#L12) | Imprime `f"\n\nSu nombre: {nombre}"`. |
| [13](u1ej09.py#L13) | Termina aquí la función y devuelve `0`. |
| [16](u1ej09.py#L16) | Guarda `""` en `pendiente`. |

Líneas [18–25](u1ej09.py#L18): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [26–32](u1ej09.py#L26): `def leer_linea_consola():`. Las instrucciones se repiten en [AccMashEtapa6_EditarPedido.py, desde la línea 490](../../../ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/AccMashEtapa6_EditarPedido.py#L490); [leer la explicación línea por línea](../../../ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/EXPLICACIONES.md#accmashetapa6-editarpedido-l490).

<a id="u1ej09-l33"></a>

| Línea | Qué hace |
|---:|---|
| [33](u1ej09.py#L33) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [34](u1ej09.py#L34) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u1ej10.py](u1ej10.py)

Sigue los datos desde el mensaje «INICIO DE CAPTURA DE DATOS» hasta «Su nombre».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej10.cpp).

**Prueba:** comparación con C++. Entrada: `20 ↵ Ana Ruiz`.

<a id="u1ej10-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej10.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u1ej10-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u1ej10.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u1ej10.py#L5) | Guarda `20` en `TAMANO`. |
| [6](u1ej10.py#L6) | Guarda `""` en `nombre`. |
| [7](u1ej10.py#L7) | Guarda `0` en `edad`. |
| [8](u1ej10.py#L8) | Imprime `"INICIO DE CAPTURA DE DATOS\n"`. |
| [9](u1ej10.py#L9) | Muestra sin cambiar de línea `"Edad  : "`. |
| [10](u1ej10.py#L10) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [11](u1ej10.py#L11) | Muestra sin cambiar de línea `"Nombre: "`. |
| [12](u1ej10.py#L12) | Lee una línea completa para `nombre`. |
| [13](u1ej10.py#L13) | Imprime `f"\n\nSu nombre : {nombre}\n\nSu edad es: {edad}"`. |
| [14](u1ej10.py#L14) | Termina aquí la función y devuelve `0`. |
| [17](u1ej10.py#L17) | Guarda `""` en `pendiente`. |

Líneas [19–25](u1ej10.py#L19): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [26–33](u1ej10.py#L26): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [34–43](u1ej10.py#L34): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [44–50](u1ej10.py#L44): `def leer_linea_consola():`. Las instrucciones se repiten en [AccMashEtapa6_EditarPedido.py, desde la línea 490](../../../ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/AccMashEtapa6_EditarPedido.py#L490); [leer la explicación línea por línea](../../../ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/EXPLICACIONES.md#accmashetapa6-editarpedido-l490).

<a id="u1ej10-l51"></a>

| Línea | Qué hace |
|---:|---|
| [51](u1ej10.py#L51) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [52](u1ej10.py#L52) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u1ej11.py](u1ej11.py)

Sigue los datos desde el mensaje «INICIO DE CAPTURA DE DATOS» hasta «Su nombre».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej11.cpp).

**Prueba:** comparación con C++. Entrada: `20 ↵ Ana Ruiz`.

<a id="u1ej11-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej11.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u1ej11-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u1ej11.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u1ej11.py#L5) | Guarda `20` en `TAMANO`. |
| [6](u1ej11.py#L6) | Guarda `""` en `nombre`. |
| [7](u1ej11.py#L7) | Guarda `0` en `edad`. |
| [8](u1ej11.py#L8) | Imprime `"INICIO DE CAPTURA DE DATOS\n"`. |
| [9](u1ej11.py#L9) | Muestra sin cambiar de línea `"Edad  : "`. |
| [10](u1ej11.py#L10) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [11](u1ej11.py#L11) | Ejecuta `leer_caracter()` con los valores disponibles en este punto. |
| [13](u1ej11.py#L13) | Muestra sin cambiar de línea `"Nombre: "`. |
| [14](u1ej11.py#L14) | Lee una línea completa para `nombre`. |
| [15](u1ej11.py#L15) | Imprime `f"\n\nSu nombre : {nombre}\n\nSu edad es: {edad}"`. |
| [16](u1ej11.py#L16) | Termina aquí la función y devuelve `0`. |
| [19](u1ej11.py#L19) | Guarda `""` en `pendiente`. |

Líneas [21–27](u1ej11.py#L21): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [28–35](u1ej11.py#L28): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

Líneas [36–45](u1ej11.py#L36): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../ExamenFinal/AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l414).

Líneas [46–52](u1ej11.py#L46): `def leer_linea_consola():`. Las instrucciones se repiten en [AccMashEtapa6_EditarPedido.py, desde la línea 490](../../../ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/AccMashEtapa6_EditarPedido.py#L490); [leer la explicación línea por línea](../../../ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/EXPLICACIONES.md#accmashetapa6-editarpedido-l490).

<a id="u1ej11-l53"></a>

| Línea | Qué hace |
|---:|---|
| [53](u1ej11.py#L53) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [54](u1ej11.py#L54) | Ejecuta el programa principal y entrega su código de salida al sistema. |
