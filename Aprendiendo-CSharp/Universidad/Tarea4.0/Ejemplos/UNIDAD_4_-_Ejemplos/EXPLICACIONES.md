# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [u4ej01.cs](u4ej01.cs)

Sigue los datos desde el mensaje «Sumatoria» hasta «Promedio».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej01.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u4ej01-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej01.cs#L2) | Habilita los tipos de `System`. |
| [4](u4ej01.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u4ej01-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u4ej01.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u4ej01.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u4ej01.cs#L9) | Guarda `5` en `SIZE`. |
| [10](u4ej01.cs#L10) | Guarda `{ 34, 23, 33, 66, 45 }` en `numeros`. |
| [11](u4ej01.cs#L11) | Guarda `0` en `sumaAcumulada`. |
| [12](u4ej01.cs#L12) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < SIZE; i++`. |
| [14](u4ej01.cs#L14) | Añade al valor anterior de `sumaAcumulada` la expresión `numeros[i]`. |
| [16](u4ej01.cs#L16) | Imprime `$"Sumatoria = {sumaAcumulada,6}"`. |
| [17](u4ej01.cs#L17) | Imprime `$"Promedio  = {(double)(sumaAcumulada) / SIZE,-6:F2}"`. |
| [18](u4ej01.cs#L18) | Termina aquí la función y devuelve `0`. |

## [u4ej02.cs](u4ej02.cs)

Sigue mayor en el programa y observa la salida «El mayor es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej02.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u4ej02-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej02.cs#L2) | Habilita los tipos de `System`. |
| [4](u4ej02.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u4ej02-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u4ej02.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u4ej02.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u4ej02.cs#L9) | Guarda `5` en `SIZE`. |
| [10](u4ej02.cs#L10) | Guarda `{ 34, 23, 33, 66, 45 }` en `numeros`. |
| [11](u4ej02.cs#L11) | Imprime `$"El mayor es {mayor(numeros, SIZE)}"`. |
| [12](u4ej02.cs#L12) | Termina aquí la función y devuelve `0`. |

<a id="u4ej02-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](u4ej02.cs#L15) | Define `mayor` con los parámetros `int[] x, int s`. El cuerpo se ejecuta al invocarla. |
| [17](u4ej02.cs#L17) | Guarda `x[0]` en `m`. |
| [18](u4ej02.cs#L18) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < s; i++`. |
| [20](u4ej02.cs#L20) | Toma esta rama si `x[i] > m` se cumple. |
| [22](u4ej02.cs#L22) | Guarda `x[i]` en `m`. |
| [25](u4ej02.cs#L25) | Termina aquí la función y devuelve `m`. |

## [u4ej03.cs](u4ej03.cs)

Práctica u4ej03: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej03.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u4ej03-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej03.cs#L2) | Habilita los tipos de `System`. |
| [4](u4ej03.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u4ej03-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u4ej03.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u4ej03.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u4ej03.cs#L9) | Guarda `"Guineito con Spaguetti"` en `comida`. |
| [10](u4ej03.cs#L10) | Guarda `0` en `vIte`. |
| [11](u4ej03.cs#L11) | Repite el bloque mientras `vIte != comida.Length` se cumple. |
| [13](u4ej03.cs#L13) | Imprime `$"{comida[vIte]}"`. |
| [14](u4ej03.cs#L14) | Incrementa `vIte` en una unidad. |
| [16](u4ej03.cs#L16) | Termina aquí la función y devuelve `0`. |

## [u4ej04.cs](u4ej04.cs)

Sigue print en el programa.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej04.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u4ej04-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej04.cs#L2) | Habilita los tipos de `System`. |
| [3](u4ej04.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](u4ej04.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u4ej04-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u4ej04.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](u4ej04.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](u4ej04.cs#L10) | Guarda `new()` en `comidas`. |
| [11](u4ej04.cs#L11) | Guarda `0` en `v`. |
| [12](u4ej04.cs#L12) | Ejecuta `comidas.Add("Pincho de Camarones")` con los valores disponibles en este punto. |
| [13](u4ej04.cs#L13) | Ejecuta `comidas.Add("Chuleta Fresca a la Parrilla")` con los valores disponibles en este punto. |
| [14](u4ej04.cs#L14) | Ejecuta `comidas.Add("Fabada")` con los valores disponibles en este punto. |
| [15](u4ej04.cs#L15) | Ejecuta `comidas.Add("Paella Marinera")` con los valores disponibles en este punto. |
| [16](u4ej04.cs#L16) | Ejecuta `comidas.Add("Vino Pinot Noir")` con los valores disponibles en este punto. |
| [17](u4ej04.cs#L17) | Ejecuta `comidas.Add("Vino Late Harvest")` con los valores disponibles en este punto. |
| [18](u4ej04.cs#L18) | Guarda `0` en `v`. |
| [19](u4ej04.cs#L19) | Repite el bloque mientras `v != comidas.Count` se cumple. |
| [21](u4ej04.cs#L21) | Imprime `$"{comidas[v]}"`. |
| [22](u4ej04.cs#L22) | Incrementa `v` en una unidad. |
| [24](u4ej04.cs#L24) | Guarda `0` en `v`. |
| [26](u4ej04.cs#L26) | Ejecuta `comidas.RemoveAt(v + 2)` con los valores disponibles en este punto. |
| [27](u4ej04.cs#L27) | Ejecuta `mostrar(comidas)` con los valores disponibles en este punto. |
| [28](u4ej04.cs#L28) | Imprime `$"\n\n{comidas.Count}"`. |
| [29](u4ej04.cs#L29) | Ejecuta `comidas.Clear()` con los valores disponibles en este punto. |
| [30](u4ej04.cs#L30) | Imprime `$"\n\n{comidas.Count}"`. |
| [31](u4ej04.cs#L31) | Termina aquí la función y devuelve `0`. |

<a id="u4ej04-l34"></a>

| Línea | Qué hace |
|---:|---|
| [34](u4ej04.cs#L34) | Define `mostrar` con los parámetros `List<string> arr`. El cuerpo se ejecuta al invocarla. |
| [36](u4ej04.cs#L36) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < arr.Count; i++`. |
| [38](u4ej04.cs#L38) | Imprime `$"{arr[i]}"`. |

## [u4ej05.cs](u4ej05.cs)

Sigue los datos desde el mensaje «Entre edad».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej05.cpp).

**Prueba:** comparación con C++. Entrada: `18 22 0 -1`.

<a id="u4ej05-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej05.cs#L2) | Habilita los tipos de `System`. |
| [3](u4ej05.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](u4ej05.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u4ej05-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u4ej05.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](u4ej05.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](u4ej05.cs#L10) | Guarda `new()` en `edades`. |
| [13](u4ej05.cs#L13) | Guarda `0` en `edad`. |
| [14](u4ej05.cs#L14) | Guarda `1` en `cont`. |
| [15](u4ej05.cs#L15) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [17](u4ej05.cs#L17) | Muestra sin cambiar de línea `$"Entre edad {cont}: "`. |
| [18](u4ej05.cs#L18) | Incrementa `cont` en una unidad. |
| [19](u4ej05.cs#L19) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [20](u4ej05.cs#L20) | Toma esta rama si `edad == 0` se cumple. |
| [22](u4ej05.cs#L22) | Sale del ciclo o de la alternativa actual. |
| [24](u4ej05.cs#L24) | Ejecuta `edades.Add(edad)` con los valores disponibles en este punto. |
| [26](u4ej05.cs#L26) | Repite el bloque mientras `true` se cumple. |
| [27](u4ej05.cs#L27) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < edades.Count; i++`. |
| [29](u4ej05.cs#L29) | Imprime `$"{edades[i]}"`. |
| [31](u4ej05.cs#L31) | Termina aquí la función y devuelve `0`. |

Líneas [34–44](u4ej05.cs#L34): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u4ej06.cs](u4ej06.cs)

Sigue print en el programa y observa la salida «comidas.size()».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej06.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u4ej06-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej06.cs#L2) | Habilita los tipos de `System`. |
| [3](u4ej06.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](u4ej06.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u4ej06-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u4ej06.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](u4ej06.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](u4ej06.cs#L10) | Guarda `new()` en `comidas`. |
| [11](u4ej06.cs#L11) | Guarda `new()` en `bebidas`. |
| [12](u4ej06.cs#L12) | Guarda `0` en `ite`. |
| [13](u4ej06.cs#L13) | Ejecuta `bebidas.Add("Pina Colada")` con los valores disponibles en este punto. |
| [14](u4ej06.cs#L14) | Ejecuta `bebidas.Add("Vino Carbernet Sauvignon")` con los valores disponibles en este punto. |
| [15](u4ej06.cs#L15) | Ejecuta `bebidas.Add("Vino Pinot Noir")` con los valores disponibles en este punto. |
| [16](u4ej06.cs#L16) | Ejecuta `bebidas.Add("Vino Tempranillo")` con los valores disponibles en este punto. |
| [17](u4ej06.cs#L17) | Ejecuta `bebidas.Add("Vino Merlot")` con los valores disponibles en este punto. |
| [18](u4ej06.cs#L18) | Ejecuta `bebidas.Add("Cerveza Beck's")` con los valores disponibles en este punto. |
| [19](u4ej06.cs#L19) | Ejecuta `comidas.Add("Ravioli relleno de espinacas")` con los valores disponibles en este punto. |
| [20](u4ej06.cs#L20) | Ejecuta `comidas.Add("Canelones rellenos de carne")` con los valores disponibles en este punto. |
| [21](u4ej06.cs#L21) | Ejecuta `comidas.Add("Lasagna de pollo")` con los valores disponibles en este punto. |
| [22](u4ej06.cs#L22) | Ejecuta `comidas.Add("Crema de auyama")` con los valores disponibles en este punto. |
| [23](u4ej06.cs#L23) | Ejecuta `comidas.Add("Ravioli relleno de hongos")` con los valores disponibles en este punto. |
| [24](u4ej06.cs#L24) | Ejecuta `comidas.Add("Alitas en salsa BBQ")` con los valores disponibles en este punto. |
| [25](u4ej06.cs#L25) | Ejecuta `comidas.Add("Costillas Babyback")` con los valores disponibles en este punto. |
| [26](u4ej06.cs#L26) | Ejecuta `comidas.Add("Ribeye 16oz")` con los valores disponibles en este punto. |
| [27](u4ej06.cs#L27) | Ejecuta `comidas.Add("Chivo guisado picante")` con los valores disponibles en este punto. |
| [28](u4ej06.cs#L28) | Imprime `$"comidas.size()  : {comidas.Count}"`. |
| [29](u4ej06.cs#L29) | Imprime `$"comidas.empty() : {((((comidas.Count == 0) ? "Vacio" : "Tiene elementos")))}"`. |
| [30](u4ej06.cs#L30) | Imprime `$"comidas.at(5)   : {comidas[5]}"`. |
| [31](u4ej06.cs#L31) | Guarda `comidas.IndexOf("Ribeye 16oz")` en `ite`. |
| [32](u4ej06.cs#L32) | Imprime `$"comidas.find(\"Ribeye 16oz\"): {comidas[ite]}"`. |
| [34](u4ej06.cs#L34) | Ejecuta `mostrar(comidas)` con los valores disponibles en este punto. |
| [35](u4ej06.cs#L35) | Imprime `"comidas.erase(ite)"`. |
| [36](u4ej06.cs#L36) | Ejecuta `comidas.RemoveAt(ite)` con los valores disponibles en este punto. |
| [37](u4ej06.cs#L37) | Ejecuta `mostrar(comidas)` con los valores disponibles en este punto. |
| [38](u4ej06.cs#L38) | Imprime `"comidas.insert(ite - 4, \"Spaguetti a la bolognesa\")"`. |
| [39](u4ej06.cs#L39) | Ejecuta `comidas.Insert(ite - 4, "Spaguetti a la bolognesa")` con los valores disponibles en este punto. |
| [40](u4ej06.cs#L40) | Ejecuta `mostrar(comidas)` con los valores disponibles en este punto. |
| [41](u4ej06.cs#L41) | Imprime `"comidas.pop_back()"`. |
| [42](u4ej06.cs#L42) | Ejecuta `comidas.RemoveAt(comidas.Count - 1)` con los valores disponibles en este punto. |
| [43](u4ej06.cs#L43) | Ejecuta `mostrar(comidas)` con los valores disponibles en este punto. |
| [44](u4ej06.cs#L44) | Imprime `"comidas.swap(bebidas)"`. |
| [45](u4ej06.cs#L45) | Guarda `(bebidas, comidas)` en `bebidas)`. |
| [46](u4ej06.cs#L46) | Ejecuta `mostrar(comidas)` con los valores disponibles en este punto. |
| [47](u4ej06.cs#L47) | Termina aquí la función y devuelve `0`. |

<a id="u4ej06-l50"></a>

| Línea | Qué hace |
|---:|---|
| [50](u4ej06.cs#L50) | Define `mostrar` con los parámetros `List<string> x`. El cuerpo se ejecuta al invocarla. |
| [52](u4ej06.cs#L52) | Termina la línea de salida. |
| [53](u4ej06.cs#L53) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < x.Count; i++`. |
| [55](u4ej06.cs#L55) | Imprime `$"{x[i]}"`. |
| [57](u4ej06.cs#L57) | Imprime `"\n"`. |

## [u4ej07.cs](u4ej07.cs)

Sigue print en el programa y observa la salida «comidas.size()».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej07.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u4ej07-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej07.cs#L2) | Habilita los tipos de `System`. |
| [3](u4ej07.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](u4ej07.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

Líneas [7–49](u4ej07.cs#L7): `static int Main()`. Las instrucciones se repiten en [u4ej06.cs, desde la línea 7](u4ej06.cs#L7); [leer la explicación línea por línea](EXPLICACIONES.md#u4ej06-l7).

<a id="u4ej07-l50"></a>

| Línea | Qué hace |
|---:|---|
| [50](u4ej07.cs#L50) | Define `mostrar` con los parámetros `List<string> x`. El cuerpo se ejecuta al invocarla. |
| [52](u4ej07.cs#L52) | Termina la línea de salida. |
| [53](u4ej07.cs#L53) | Guarda `0` en `ite`. |
| [54](u4ej07.cs#L54) | Repite el bloque mientras `ite != x.Count` se cumple. |
| [56](u4ej07.cs#L56) | Imprime `$"{x[ite]}"`. |
| [57](u4ej07.cs#L57) | Incrementa `ite` en una unidad. |
| [59](u4ej07.cs#L59) | Imprime `"\n"`. |

## [u4ej08.cs](u4ej08.cs)

Sigue print en el programa y observa la salida «Introduzca los siguientes datos (0 para finalizar)».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej08.cpp).

**Prueba:** comparación con C++. Entrada: `3 ↵ Ana ↵ correo@ejemplo.invalid ↵ 20 60 ↵ 0`.

<a id="u4ej08-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej08.cs#L2) | Habilita los tipos de `System`. |
| [3](u4ej08.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](u4ej08.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u4ej08.cs#L7) | Define `class Contacto`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](u4ej08.cs#L9) | Guarda `0` en `codigo`. |
| [10](u4ej08.cs#L10) | Guarda `""` en `nombre`. |
| [11](u4ej08.cs#L11) | Guarda `""` en `email`. |
| [12](u4ej08.cs#L12) | Guarda `0` en `edad`. |
| [13](u4ej08.cs#L13) | Guarda `0` en `sueldoDeseado`. |
| [14](u4ej08.cs#L14) | Al llamar a `Copiar`, evalúa `(Contacto)MemberwiseClone()`. |

<a id="u4ej08-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](u4ej08.cs#L17) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [19](u4ej08.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [20](u4ej08.cs#L20) | Guarda `new()` en `c`. |
| [21](u4ej08.cs#L21) | Guarda `new()` en `contactos`. |
| [22](u4ej08.cs#L22) | Muestra sin cambiar de línea `"Introduzca los siguientes datos (0 para finalizar)"`. |
| [23](u4ej08.cs#L23) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [25](u4ej08.cs#L25) | Muestra sin cambiar de línea `"\n\nCodigo        : "`. |
| [26](u4ej08.cs#L26) | Lee el siguiente dato y lo convierte a número para `c.codigo`. |
| [27](u4ej08.cs#L27) | Toma esta rama si `c.codigo == 0` se cumple. |
| [29](u4ej08.cs#L29) | Sale del ciclo o de la alternativa actual. |
| [31](u4ej08.cs#L31) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [32](u4ej08.cs#L32) | Muestra sin cambiar de línea `"Nombre        : "`. |
| [33](u4ej08.cs#L33) | Lee una línea completa para `c.nombre`. |
| [34](u4ej08.cs#L34) | Muestra sin cambiar de línea `"Email         : "`. |
| [35](u4ej08.cs#L35) | Lee una línea completa para `c.email`. |
| [36](u4ej08.cs#L36) | Muestra sin cambiar de línea `"Edad          : "`. |
| [37](u4ej08.cs#L37) | Lee el siguiente dato y lo convierte a número para `c.edad`. |
| [38](u4ej08.cs#L38) | Muestra sin cambiar de línea `"Sueldo deseado: "`. |
| [39](u4ej08.cs#L39) | Lee el siguiente dato y lo convierte a número para `c.sueldoDeseado`. |
| [40](u4ej08.cs#L40) | Ejecuta `contactos.Add(c.Copiar())` con los valores disponibles en este punto. |
| [42](u4ej08.cs#L42) | Repite el bloque mientras `true` se cumple. |
| [43](u4ej08.cs#L43) | Ejecuta `mostrar(contactos)` con los valores disponibles en este punto. |
| [44](u4ej08.cs#L44) | Termina aquí la función y devuelve `0`. |

<a id="u4ej08-l47"></a>

| Línea | Qué hace |
|---:|---|
| [47](u4ej08.cs#L47) | Define `mostrar` con los parámetros `List<Contacto> x`. El cuerpo se ejecuta al invocarla. |
| [49](u4ej08.cs#L49) | Termina la línea de salida. |
| [50](u4ej08.cs#L50) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < x.Count; i++`. |
| [52](u4ej08.cs#L52) | Muestra sin cambiar de línea `$"{x[i].codigo,-5}"`. |
| [53](u4ej08.cs#L53) | Muestra sin cambiar de línea `$"{x[i].nombre,-20}"`. |
| [54](u4ej08.cs#L54) | Muestra sin cambiar de línea `$"{x[i].email,-35}"`. |
| [55](u4ej08.cs#L55) | Muestra sin cambiar de línea `$"{x[i].edad,5}"`. |
| [56](u4ej08.cs#L56) | Muestra sin cambiar de línea `$"{x[i].sueldoDeseado,10:F2}"`. |
| [57](u4ej08.cs#L57) | Termina la línea de salida. |
| [59](u4ej08.cs#L59) | Imprime `"\n"`. |

Líneas [62–72](u4ej08.cs#L62): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u4ej09.cs](u4ej09.cs)

Práctica u4ej09: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej09.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u4ej09-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej09.cs#L2) | Habilita los tipos de `System`. |
| [3](u4ej09.cs#L3) | Habilita los tipos de `System.Linq`. |
| [5](u4ej09.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u4ej09-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u4ej09.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](u4ej09.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](u4ej09.cs#L10) | Guarda `3` en `CANT_VENDEDORES`. |
| [11](u4ej09.cs#L11) | Guarda `4` en `CANT_TRIMESTRES`. |
| [12](u4ej09.cs#L12) | Guarda `0` en `row`. |
| [13](u4ej09.cs#L13) | Guarda `0` en `col`. |
| [14](u4ej09.cs#L14) | Guarda `0` en `total_general`. |
| [15](u4ej09.cs#L15) | Guarda `Enumerable.Range(0, CANT_VENDEDORES).Select(_ => new double[CANT_TRIMESTRES]).ToArray()` en `ventas`. |
| [16](u4ej09.cs#L16) | Guarda `new double[CANT_VENDEDORES]` en `ventas_por_vendedor`. |
| [17](u4ej09.cs#L17) | Guarda `new double[CANT_TRIMESTRES]` en `ventas_por_trimestre`. |
| [18](u4ej09.cs#L18) | Guarda `{ "Ene-Mar", "Abr-Jun", "Jul-Sep", "Oct-Dic" }` en `trimestres`. |
| [19](u4ej09.cs#L19) | Guarda `{ "Silvia", "Yeimy", "Maria" }` en `vendedores`. |
| [20](u4ej09.cs#L20) | Guarda `0` en `ventas_por_vendedor[0]`. |
| [21](u4ej09.cs#L21) | Guarda `0` en `ventas_por_vendedor[1]`. |
| [22](u4ej09.cs#L22) | Guarda `0` en `ventas_por_vendedor[2]`. |
| [23](u4ej09.cs#L23) | Guarda `0` en `ventas_por_trimestre[0]`. |
| [24](u4ej09.cs#L24) | Guarda `0` en `ventas_por_trimestre[1]`. |
| [25](u4ej09.cs#L25) | Guarda `0` en `ventas_por_trimestre[2]`. |
| [26](u4ej09.cs#L26) | Guarda `0` en `ventas_por_trimestre[3]`. |
| [28](u4ej09.cs#L28) | Guarda `50500` en `ventas[row][col]`. |
| [29](u4ej09.cs#L29) | Incrementa `col` en una unidad. |
| [30](u4ej09.cs#L30) | Guarda `48023` en `ventas[row][col]`. |
| [31](u4ej09.cs#L31) | Incrementa `col` en una unidad. |
| [32](u4ej09.cs#L32) | Guarda `35490` en `ventas[row][col]`. |
| [33](u4ej09.cs#L33) | Incrementa `col` en una unidad. |
| [34](u4ej09.cs#L34) | Guarda `49099` en `ventas[row][col]`. |
| [35](u4ej09.cs#L35) | Incrementa `col` en una unidad. |
| [36](u4ej09.cs#L36) | Guarda `0` en `col`. |
| [37](u4ej09.cs#L37) | Incrementa `row` en una unidad. |
| [38](u4ej09.cs#L38) | Guarda `56900` en `ventas[row][col]`. |
| [39](u4ej09.cs#L39) | Incrementa `col` en una unidad. |
| [40](u4ej09.cs#L40) | Guarda `34564` en `ventas[row][col]`. |
| [41](u4ej09.cs#L41) | Incrementa `col` en una unidad. |
| [42](u4ej09.cs#L42) | Guarda `68098` en `ventas[row][col]`. |
| [43](u4ej09.cs#L43) | Incrementa `col` en una unidad. |
| [44](u4ej09.cs#L44) | Guarda `55980` en `ventas[row][col]`. |
| [45](u4ej09.cs#L45) | Incrementa `col` en una unidad. |
| [46](u4ej09.cs#L46) | Guarda `0` en `col`. |
| [47](u4ej09.cs#L47) | Incrementa `row` en una unidad. |
| [48](u4ej09.cs#L48) | Guarda `89002` en `ventas[row][col]`. |
| [49](u4ej09.cs#L49) | Incrementa `col` en una unidad. |
| [50](u4ej09.cs#L50) | Guarda `54090` en `ventas[row][col]`. |
| [51](u4ej09.cs#L51) | Incrementa `col` en una unidad. |
| [52](u4ej09.cs#L52) | Guarda `43090` en `ventas[row][col]`. |
| [53](u4ej09.cs#L53) | Incrementa `col` en una unidad. |
| [54](u4ej09.cs#L54) | Guarda `34234` en `ventas[row][col]`. |
| [55](u4ej09.cs#L55) | Incrementa `col` en una unidad. |
| [57](u4ej09.cs#L57) | Guarda `0` en `row`. |
| [58](u4ej09.cs#L58) | Repite el bloque mientras `row < CANT_VENDEDORES` se cumple. |
| [60](u4ej09.cs#L60) | Guarda `0` en `col`. |
| [61](u4ej09.cs#L61) | Repite el bloque mientras `col < CANT_TRIMESTRES` se cumple. |
| [63](u4ej09.cs#L63) | Añade al valor anterior de `ventas_por_vendedor[row]` la expresión `ventas[row][col]`. |
| [64](u4ej09.cs#L64) | Añade al valor anterior de `ventas_por_trimestre[col]` la expresión `ventas[row][col]`. |
| [65](u4ej09.cs#L65) | Añade al valor anterior de `total_general` la expresión `ventas[row][col]`. |
| [66](u4ej09.cs#L66) | Incrementa `col` en una unidad. |
| [68](u4ej09.cs#L68) | Incrementa `row` en una unidad. |
| [70](u4ej09.cs#L70) | Muestra sin cambiar de línea `$"{"Vendedor",-10}"`. |
| [71](u4ej09.cs#L71) | Guarda `0` en `col`. |
| [72](u4ej09.cs#L72) | Repite el bloque mientras `col < CANT_TRIMESTRES` se cumple. |
| [74](u4ej09.cs#L74) | Muestra sin cambiar de línea `$"{trimestres[col],12}"`. |
| [75](u4ej09.cs#L75) | Incrementa `col` en una unidad. |
| [77](u4ej09.cs#L77) | Imprime `$"{"Total",12}"`. |
| [78](u4ej09.cs#L78) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < (5 * 12 + 10); i++`. |
| [80](u4ej09.cs#L80) | Muestra sin cambiar de línea `"-"`. |
| [82](u4ej09.cs#L82) | Termina la línea de salida. |
| [83](u4ej09.cs#L83) | Guarda `0` en `row`. |
| [84](u4ej09.cs#L84) | Repite el bloque mientras `row < CANT_VENDEDORES` se cumple. |
| [86](u4ej09.cs#L86) | Muestra sin cambiar de línea `$"{vendedores[row],-10}"`. |
| [87](u4ej09.cs#L87) | Guarda `0` en `col`. |
| [88](u4ej09.cs#L88) | Repite el bloque mientras `col < CANT_TRIMESTRES` se cumple. |
| [90](u4ej09.cs#L90) | Muestra sin cambiar de línea `$"{ventas[row][col],12:F2}"`. |
| [91](u4ej09.cs#L91) | Incrementa `col` en una unidad. |
| [93](u4ej09.cs#L93) | Muestra sin cambiar de línea `$"{ventas_por_vendedor[row],12:F2}"`. |
| [94](u4ej09.cs#L94) | Termina la línea de salida. |
| [95](u4ej09.cs#L95) | Incrementa `row` en una unidad. |
| [97](u4ej09.cs#L97) | Termina la línea de salida. |
| [98](u4ej09.cs#L98) | Muestra sin cambiar de línea `$"{"Total",-10}"`. |
| [99](u4ej09.cs#L99) | Guarda `0` en `col`. |
| [100](u4ej09.cs#L100) | Repite el bloque mientras `col < CANT_TRIMESTRES` se cumple. |
| [102](u4ej09.cs#L102) | Muestra sin cambiar de línea `$"{ventas_por_trimestre[col],12:F2}"`. |
| [103](u4ej09.cs#L103) | Incrementa `col` en una unidad. |
| [105](u4ej09.cs#L105) | Imprime `$"{total_general,12:F2}\n"`. |
| [106](u4ej09.cs#L106) | Termina aquí la función y devuelve `0`. |

## [u4ej10.cs](u4ej10.cs)

Sigue los datos desde el mensaje «Elemento» hasta «Edad Promedio es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej10.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u4ej10-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej10.cs#L2) | Habilita los tipos de `System`. |
| [4](u4ej10.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u4ej10-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u4ej10.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u4ej10.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u4ej10.cs#L9) | Guarda `5` en `SIZE`. |
| [11](u4ej10.cs#L11) | Guarda `{ 23, 34, 55, 25, 58 }` en `edades`. |
| [12](u4ej10.cs#L12) | Guarda `0` en `sumatoria`. |
| [13](u4ej10.cs#L13) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < SIZE; i++`. |
| [15](u4ej10.cs#L15) | Imprime `$"Elemento {i}: {edades[i]}"`. |
| [16](u4ej10.cs#L16) | Añade al valor anterior de `sumatoria` la expresión `edades[i]`. |
| [18](u4ej10.cs#L18) | Imprime `$"Edad Promedio es {sumatoria / SIZE:g6}"`. |
| [19](u4ej10.cs#L19) | Termina aquí la función y devuelve `0`. |

## [u4ej11.cs](u4ej11.cs)

Sigue los datos desde el mensaje «Entre un numero» hasta «El vector tiene».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/UNIDAD_4_-_Ejemplos/u4ej11.cpp).

**Prueba:** comparación con C++. Entrada: `3`.

<a id="u4ej11-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u4ej11.cs#L2) | Habilita los tipos de `System`. |
| [3](u4ej11.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](u4ej11.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u4ej11-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u4ej11.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](u4ej11.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](u4ej11.cs#L10) | Guarda `new()` en `numeros`. |
| [11](u4ej11.cs#L11) | Guarda `0` en `num`. |
| [12](u4ej11.cs#L12) | Muestra sin cambiar de línea `"Entre un numero: "`. |
| [13](u4ej11.cs#L13) | Lee el siguiente dato y lo convierte a número para `num`. |
| [14](u4ej11.cs#L14) | Ejecuta `numeros.Add(num)` con los valores disponibles en este punto. |
| [15](u4ej11.cs#L15) | Imprime `$"El vector tiene {numeros.Count} elementos."`. |
| [16](u4ej11.cs#L16) | Termina aquí la función y devuelve `0`. |

Líneas [19–29](u4ej11.cs#L19): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).
