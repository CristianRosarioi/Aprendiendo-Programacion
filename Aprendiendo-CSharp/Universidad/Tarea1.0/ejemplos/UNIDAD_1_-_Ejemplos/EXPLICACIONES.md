# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [u1ej01.cs](u1ej01.cs)

Sigue los datos desde el mensaje «INTRODUZCA LOS SIGUIENTES DATOS» hasta «Su nombre completo es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej01.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz`.

<a id="u1ej01-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej01.cs#L2) | Habilita los tipos de `System`. |
| [4](u1ej01.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u1ej01-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u1ej01.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u1ej01.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u1ej01.cs#L9) | Guarda `""` en `nombre`. |
| [10](u1ej01.cs#L10) | Guarda `""` en `apellido`. |
| [11](u1ej01.cs#L11) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS\n"`. |
| [12](u1ej01.cs#L12) | Muestra sin cambiar de línea `"Nombre  : "`. |
| [13](u1ej01.cs#L13) | Lee el siguiente dato para `nombre`. |
| [14](u1ej01.cs#L14) | Muestra sin cambiar de línea `"Apellido: "`. |
| [15](u1ej01.cs#L15) | Lee el siguiente dato para `apellido`. |
| [16](u1ej01.cs#L16) | Imprime `$"\n\nSu nombre completo es: {nombre} {apellido}"`. |
| [17](u1ej01.cs#L17) | Termina aquí la función y devuelve `0`. |

Líneas [20–30](u1ej01.cs#L20): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u1ej02.cs](u1ej02.cs)

Sigue los datos desde el mensaje «INTRODUZCA LOS SIGUIENTES DATOS» hasta «El area del triangulo es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej02.cpp).

**Prueba:** comparación con C++. Entrada: `4.5 6`.

<a id="u1ej02-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej02.cs#L2) | Habilita los tipos de `System`. |
| [4](u1ej02.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u1ej02-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u1ej02.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u1ej02.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u1ej02.cs#L9) | Guarda `0` en `baseNumero`. |
| [10](u1ej02.cs#L10) | Guarda `0` en `altura`. |
| [11](u1ej02.cs#L11) | Guarda `0` en `areaTriangulo`. |
| [12](u1ej02.cs#L12) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS\n"`. |
| [13](u1ej02.cs#L13) | Muestra sin cambiar de línea `"Base  : "`. |
| [14](u1ej02.cs#L14) | Lee el siguiente dato y lo convierte a número para `baseNumero`. |
| [15](u1ej02.cs#L15) | Muestra sin cambiar de línea `"Altura: "`. |
| [16](u1ej02.cs#L16) | Lee el siguiente dato y lo convierte a número para `altura`. |
| [17](u1ej02.cs#L17) | Guarda `(baseNumero * altura) / 2` en `areaTriangulo`. |
| [18](u1ej02.cs#L18) | Imprime `$"\n\nEl area del triangulo es: {areaTriangulo:g6}"`. |
| [19](u1ej02.cs#L19) | Termina aquí la función y devuelve `0`. |

Líneas [22–32](u1ej02.cs#L22): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u1ej03.cs](u1ej03.cs)

Sigue los datos desde el mensaje «INTRODUZCA LOS SIGUIENTES DATOS (base, altura)» hasta «El area del triangulo es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej03.cpp).

**Prueba:** comparación con C++. Entrada: `4.5 6`.

<a id="u1ej03-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej03.cs#L2) | Habilita los tipos de `System`. |
| [4](u1ej03.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u1ej03-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u1ej03.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u1ej03.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u1ej03.cs#L9) | Guarda `0` en `baseNumero`. |
| [10](u1ej03.cs#L10) | Guarda `0` en `altura`. |
| [11](u1ej03.cs#L11) | Guarda `0` en `areaTriangulo`. |
| [12](u1ej03.cs#L12) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS (base, altura)\n"`. |
| [13](u1ej03.cs#L13) | Lee el siguiente dato y lo convierte a número para `baseNumero`. |
| [14](u1ej03.cs#L14) | Lee el siguiente dato y lo convierte a número para `altura`. |
| [15](u1ej03.cs#L15) | Guarda `(baseNumero * altura) / 2` en `areaTriangulo`. |
| [16](u1ej03.cs#L16) | Imprime `$"\n\nEl area del triangulo es: {areaTriangulo:g6}"`. |
| [17](u1ej03.cs#L17) | Termina aquí la función y devuelve `0`. |

Líneas [20–30](u1ej03.cs#L20): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u1ej04.cs](u1ej04.cs)

Sigue los datos desde el mensaje «Introduzca su nombre completo» hasta «Su nombre completo es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej04.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz`.

<a id="u1ej04-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej04.cs#L2) | Habilita los tipos de `System`. |
| [4](u1ej04.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u1ej04-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u1ej04.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u1ej04.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u1ej04.cs#L9) | Guarda `""` en `nombre`. |
| [10](u1ej04.cs#L10) | Muestra sin cambiar de línea `"Introduzca su nombre completo: "`. |
| [11](u1ej04.cs#L11) | Lee una línea completa para `nombre`. |
| [12](u1ej04.cs#L12) | Imprime `$"\n\nSu nombre completo es: {nombre}"`. |
| [13](u1ej04.cs#L13) | Termina aquí la función y devuelve `0`. |

## [u1ej05.cs](u1ej05.cs)

Sigue los datos desde el mensaje «letra1».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej05.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u1ej05-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej05.cs#L2) | Habilita los tipos de `System`. |
| [4](u1ej05.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u1ej05-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u1ej05.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u1ej05.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u1ej05.cs#L9) | Guarda `(char)(72)` en `letra1`. |
| [10](u1ej05.cs#L10) | Guarda `'B'` en `letra2`. |
| [11](u1ej05.cs#L11) | Imprime `$"letra1 = {letra1}\nletra2 = {letra2}"`. |
| [12](u1ej05.cs#L12) | Termina aquí la función y devuelve `0`. |

## [u1ej06.cs](u1ej06.cs)

Sigue los datos desde el mensaje «INTRODUZCA LOS SIGUIENTES DATOS» hasta «Su nombre completo es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej06.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz`.

<a id="u1ej06-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej06.cs#L2) | Habilita los tipos de `System`. |
| [4](u1ej06.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

Líneas [6–19](u1ej06.cs#L6): `static int Main()`. Las instrucciones se repiten en [u1ej01.cs, desde la línea 6](u1ej01.cs#L6); [leer la explicación línea por línea](EXPLICACIONES.md#u1ej01-l6).

Líneas [20–30](u1ej06.cs#L20): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u1ej07.cs](u1ej07.cs)

Sigue los datos desde el mensaje «INTRODUZCA LOS SIGUIENTES DATOS» hasta «Su nombre».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej07.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz`.

<a id="u1ej07-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej07.cs#L2) | Habilita los tipos de `System`. |
| [4](u1ej07.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u1ej07-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u1ej07.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u1ej07.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u1ej07.cs#L9) | Guarda `""` en `nombre`. |
| [10](u1ej07.cs#L10) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS\n"`. |
| [11](u1ej07.cs#L11) | Muestra sin cambiar de línea `"Nombre  : "`. |
| [12](u1ej07.cs#L12) | Lee el siguiente dato para `nombre`. |
| [13](u1ej07.cs#L13) | Imprime `$"\n\nSu nombre: {nombre}"`. |
| [14](u1ej07.cs#L14) | Termina aquí la función y devuelve `0`. |

Líneas [17–27](u1ej07.cs#L17): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u1ej08.cs](u1ej08.cs)

Sigue los datos desde el mensaje «INTRODUZCA LOS SIGUIENTES DATOS» hasta «Su nombre».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej08.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz`.

<a id="u1ej08-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej08.cs#L2) | Habilita los tipos de `System`. |
| [4](u1ej08.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u1ej08-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u1ej08.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u1ej08.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u1ej08.cs#L9) | Guarda `20` en `TAMANO`. |
| [10](u1ej08.cs#L10) | Guarda `""` en `nombre`. |
| [11](u1ej08.cs#L11) | Imprime `"INTRODUZCA LOS SIGUIENTES DATOS\n"`. |
| [12](u1ej08.cs#L12) | Muestra sin cambiar de línea `"Nombre  : "`. |
| [13](u1ej08.cs#L13) | Lee una línea completa para `nombre`. |
| [14](u1ej08.cs#L14) | Toma esta rama si `(nombre.Length >= TAMANO) nombre = nombre[..(TAMANO - 1)]` se cumple. |
| [15](u1ej08.cs#L15) | Imprime `$"\n\nSu nombre: {nombre}"`. |
| [16](u1ej08.cs#L16) | Termina aquí la función y devuelve `0`. |

## [u1ej09.cs](u1ej09.cs)

Sigue los datos desde el mensaje «INICIO DE CAPTURA DE DATOS» hasta «Su nombre».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej09.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz`.

<a id="u1ej09-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej09.cs#L2) | Habilita los tipos de `System`. |
| [4](u1ej09.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u1ej09-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u1ej09.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u1ej09.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u1ej09.cs#L9) | Guarda `20` en `TAMANO`. |
| [10](u1ej09.cs#L10) | Guarda `""` en `nombre`. |
| [11](u1ej09.cs#L11) | Guarda `'\0'` en `pausa`. |
| [12](u1ej09.cs#L12) | Muestra sin cambiar de línea `"INICIO DE CAPTURA DE DATOS\n\nPulse enter para comenzar"`. |
| [13](u1ej09.cs#L13) | Guarda `(char)Console.Read()` en `pausa`. |
| [14](u1ej09.cs#L14) | Muestra sin cambiar de línea `"\n\nNombre  : "`. |
| [15](u1ej09.cs#L15) | Lee una línea completa para `nombre`. |
| [16](u1ej09.cs#L16) | Toma esta rama si `(nombre.Length >= TAMANO) nombre = nombre[..(TAMANO - 1)]` se cumple. |
| [17](u1ej09.cs#L17) | Imprime `$"\n\nSu nombre: {nombre}"`. |
| [18](u1ej09.cs#L18) | Termina aquí la función y devuelve `0`. |

## [u1ej10.cs](u1ej10.cs)

Sigue los datos desde el mensaje «INICIO DE CAPTURA DE DATOS» hasta «Su nombre».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej10.cpp).

**Prueba:** comparación con C++. Entrada: `20 ↵ Ana Ruiz`.

<a id="u1ej10-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej10.cs#L2) | Habilita los tipos de `System`. |
| [4](u1ej10.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u1ej10-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u1ej10.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u1ej10.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u1ej10.cs#L9) | Guarda `20` en `TAMANO`. |
| [10](u1ej10.cs#L10) | Guarda `""` en `nombre`. |
| [11](u1ej10.cs#L11) | Guarda `0` en `edad`. |
| [12](u1ej10.cs#L12) | Imprime `"INICIO DE CAPTURA DE DATOS\n"`. |
| [13](u1ej10.cs#L13) | Muestra sin cambiar de línea `"Edad  : "`. |
| [14](u1ej10.cs#L14) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [15](u1ej10.cs#L15) | Muestra sin cambiar de línea `"Nombre: "`. |
| [16](u1ej10.cs#L16) | Lee una línea completa para `nombre`. |
| [17](u1ej10.cs#L17) | Toma esta rama si `(nombre.Length >= TAMANO) nombre = nombre[..(TAMANO - 1)]` se cumple. |
| [18](u1ej10.cs#L18) | Imprime `$"\n\nSu nombre : {nombre}\n\nSu edad es: {edad}"`. |
| [19](u1ej10.cs#L19) | Termina aquí la función y devuelve `0`. |

Líneas [22–32](u1ej10.cs#L22): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u1ej11.cs](u1ej11.cs)

Sigue los datos desde el mensaje «INICIO DE CAPTURA DE DATOS» hasta «Su nombre».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/ejemplos/UNIDAD_1_-_Ejemplos/u1ej11.cpp).

**Prueba:** comparación con C++. Entrada: `20 ↵ Ana Ruiz`.

<a id="u1ej11-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u1ej11.cs#L2) | Habilita los tipos de `System`. |
| [4](u1ej11.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u1ej11-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u1ej11.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u1ej11.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u1ej11.cs#L9) | Guarda `20` en `TAMANO`. |
| [10](u1ej11.cs#L10) | Guarda `""` en `nombre`. |
| [11](u1ej11.cs#L11) | Guarda `0` en `edad`. |
| [12](u1ej11.cs#L12) | Imprime `"INICIO DE CAPTURA DE DATOS\n"`. |
| [13](u1ej11.cs#L13) | Muestra sin cambiar de línea `"Edad  : "`. |
| [14](u1ej11.cs#L14) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [15](u1ej11.cs#L15) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [17](u1ej11.cs#L17) | Muestra sin cambiar de línea `"Nombre: "`. |
| [18](u1ej11.cs#L18) | Lee una línea completa para `nombre`. |
| [19](u1ej11.cs#L19) | Toma esta rama si `(nombre.Length >= TAMANO) nombre = nombre[..(TAMANO - 1)]` se cumple. |
| [20](u1ej11.cs#L20) | Imprime `$"\n\nSu nombre : {nombre}\n\nSu edad es: {edad}"`. |
| [21](u1ej11.cs#L21) | Termina aquí la función y devuelve `0`. |

Líneas [24–34](u1ej11.cs#L24): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).
