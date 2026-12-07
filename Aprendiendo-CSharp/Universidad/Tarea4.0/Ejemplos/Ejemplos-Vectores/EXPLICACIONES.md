# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [array0.cs](array0.cs)

Sigue los datos desde el mensaje «> Entre numeros reales, CTRL+Z termina» hasta «La suma de los reales suplidos es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/array0.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="array0-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](array0.cs#L2) | Habilita los tipos de `System`. |
| [4](array0.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="array0-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](array0.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](array0.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](array0.cs#L9) | Guarda `new double[10000]` en `a`. |
| [11](array0.cs#L11) | Guarda `0` en `indice`. |
| [12](array0.cs#L12) | Imprime `"\n\n => Entre numeros reales, CTRL+Z termina\n"`. |
| [13](array0.cs#L13) | Repite el bloque mientras `true` se cumple. |
| [15](array0.cs#L15) | Guarda `true` en `datoValido1`. |
| [16](array0.cs#L16) | Intenta la operación que puede fallar. |
| [18](array0.cs#L18) | Lee el siguiente dato y lo convierte a número para `a[indice]`. |
| [20](array0.cs#L20) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [22](array0.cs#L22) | Guarda `false` en `datoValido1`. |
| [24](array0.cs#L24) | Toma esta rama si `!(datoValido1)` se cumple. |
| [26](array0.cs#L26) | Sale del ciclo o de la alternativa actual. |
| [28](array0.cs#L28) | Incrementa `indice` en una unidad. |
| [30](array0.cs#L30) | Guarda `0` en `suma`. |
| [31](array0.cs#L31) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < indice; i++`. |
| [33](array0.cs#L33) | Guarda `suma + a[i]` en `suma`. |
| [36](array0.cs#L36) | Imprime `$"La suma de los reales suplidos es: {suma:g6}"`. |
| [37](array0.cs#L37) | Termina aquí la función y devuelve `0`. |

Líneas [40–50](array0.cs#L40): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [cstr0.cs](cstr0.cs)

Práctica cstr0: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/cstr0.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="cstr0-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](cstr0.cs#L2) | Habilita los tipos de `System`. |
| [4](cstr0.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="cstr0-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](cstr0.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](cstr0.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](cstr0.cs#L9) | Guarda `"Esto es una cadena al estilo C"` en `cad1`. |
| [10](cstr0.cs#L10) | Guarda `""` en `cad2`. |
| [11](cstr0.cs#L11) | Guarda `""` en `cad3`. |
| [13](cstr0.cs#L13) | Guarda `cad1` en `cad2`. |
| [14](cstr0.cs#L14) | Guarda `"Copiando a cad3"` en `cad3`. |
| [15](cstr0.cs#L15) | Imprime `$"\n{cad1}\n\n{cad2}\n\n{cad3}"`. |
| [16](cstr0.cs#L16) | Termina aquí la función y devuelve `0`. |

## [vect0.cs](vect0.cs)

Práctica vect0: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect0.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

Líneas [1–7](vect0.cs#L1): `// Práctica vect0: sigue los argumentos, los valores iniciales y el resultado del código.`. Las instrucciones se repiten en [Tarea2.cs, desde la línea 1](../../Tarea2.cs#L1); [leer la explicación línea por línea](../../EXPLICACIONES.md#tarea2-l1).

<a id="vect0-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](vect0.cs#L8) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](vect0.cs#L10) | Fija el punto como separador decimal en la lectura y la impresión. |
| [12](vect0.cs#L12) | Guarda `new()` en `v1`. |
| [14](vect0.cs#L14) | Guarda `Enumerable.Repeat((float)(0), 10).ToList()` en `v2`. |
| [16](vect0.cs#L16) | Guarda `Enumerable.Repeat((float)(3.33), 5).ToList()` en `v3`. |
| [18](vect0.cs#L18) | Guarda `new()` en `v4`. |
| [21](vect0.cs#L21) | Ejecuta `v1.Add((float)(1.23))` con los valores disponibles en este punto. |
| [22](vect0.cs#L22) | Ejecuta `v2.Add((float)(2.34))` con los valores disponibles en este punto. |
| [23](vect0.cs#L23) | Ejecuta `v3.Add((float)(103.44))` con los valores disponibles en este punto. |
| [24](vect0.cs#L24) | Ejecuta `v4.Add("Ferreiras")` con los valores disponibles en este punto. |
| [28](vect0.cs#L28) | Imprime `$"{v1[0]:g6}"`. |
| [29](vect0.cs#L29) | Imprime `$"{v2[1]:g6}"`. |
| [30](vect0.cs#L30) | Imprime `$"{v3[v3.Count - 1]:g6}"`. |
| [31](vect0.cs#L31) | Imprime `$"{v4[0]}"`. |
| [32](vect0.cs#L32) | Imprime `$"{v2[10]:g6}"`. |
| [33](vect0.cs#L33) | Termina aquí la función y devuelve `0`. |

## [vect1.cs](vect1.cs)

Sigue los datos desde el mensaje «La cantidad maxima de elementos que este vector puede almacenar es» hasta «EL VECTOR ESTA VACIO !!».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect1.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect1.cs#L2) | Habilita los tipos de `System`. |
| [3](vect1.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](vect1.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="vect1-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](vect1.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](vect1.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [11](vect1.cs#L11) | Muestra sin cambiar de línea `"\u001b[2J\u001b[1;1H"`. |
| [12](vect1.cs#L12) | Imprime `"\n"`. |
| [13](vect1.cs#L13) | Guarda `new()` en `v1`. |
| [14](vect1.cs#L14) | Guarda `0` en `real`. |
| [16](vect1.cs#L16) | Imprime `$"La cantidad maxima de elementos que este vector puede almacenar es:\n {Array.MaxLength.ToString()} Elem…`. |
| [17](vect1.cs#L17) | Repite el bloque mientras `true` se cumple. |
| [19](vect1.cs#L19) | Guarda `true` en `datoValido1`. |
| [20](vect1.cs#L20) | Intenta la operación que puede fallar. |
| [22](vect1.cs#L22) | Lee el siguiente dato y lo convierte a número para `real`. |
| [24](vect1.cs#L24) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [26](vect1.cs#L26) | Guarda `false` en `datoValido1`. |
| [28](vect1.cs#L28) | Toma esta rama si `!(datoValido1)` se cumple. |
| [30](vect1.cs#L30) | Sale del ciclo o de la alternativa actual. |
| [32](vect1.cs#L32) | Ejecuta `v1.Add(real)` con los valores disponibles en este punto. |
| [35](vect1.cs#L35) | Imprime `$"\nLa cantidad actual de elementos en el vector es: {v1.Count}\nLos cuales son: \n"`. |
| [38](vect1.cs#L38) | Guarda `0` en `j`. |
| [39](vect1.cs#L39) | Repite el bloque mientras `j < v1.Count` se cumple. |
| [41](vect1.cs#L41) | Muestra sin cambiar de línea `$"{v1[j]:g6},  "`. |
| [42](vect1.cs#L42) | Incrementa `j` en una unidad. |
| [45](vect1.cs#L45) | Toma esta rama si `!(v1.Count == 0)` se cumple. |
| [47](vect1.cs#L47) | Imprime `$"\n\nEl elemento (i= 0, n = 1) es at(0) = {v1[0]:g6}\n\nEl primer elemento en el vector es: {v1[0]:g6}\n…`. |
| [49](vect1.cs#L49) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [51](vect1.cs#L51) | Imprime `"\n\nEL VECTOR ESTA VACIO !!"`. |
| [53](vect1.cs#L53) | Termina aquí la función y devuelve `0`. |

Líneas [56–66](vect1.cs#L56): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [vect10.cs](vect10.cs)

Sigue los datos desde el mensaje «ANTES DE LA ASIGNACION» hasta «DESPUES DE LA ASIGNACION».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect10.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

Líneas [1–7](vect10.cs#L1): `// Sigue los datos desde el mensaje «ANTES DE LA ASIGNACION» hasta «DESPUES DE LA ASIGNACION».`. Las instrucciones se repiten en [Tarea2.cs, desde la línea 1](../../Tarea2.cs#L1); [leer la explicación línea por línea](../../EXPLICACIONES.md#tarea2-l1).

<a id="vect10-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](vect10.cs#L8) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](vect10.cs#L10) | Fija el punto como separador decimal en la lectura y la impresión. |
| [11](vect10.cs#L11) | Guarda `Enumerable.Repeat((string)("Fresdebindo Perez"), 7).ToList()` en `vect1`. |
| [12](vect10.cs#L12) | Guarda `Enumerable.Repeat((string)("Gran Dominicano"), 15).ToList()` en `vect2`. |
| [13](vect10.cs#L13) | Imprime `$"\n\nANTES DE LA ASIGNACION: \nsize de vect1 es: {vect1.Count}\nsize de vect2 es: {vect2.Count}\nprimer …`. |
| [14](vect10.cs#L14) | Guarda `new List<string>(vect1)` en `vect2`. |
| [15](vect10.cs#L15) | Imprime `$"\n\nDESPUES DE LA ASIGNACION: \nsize de vect1 es: {vect1.Count}\nsize de vect2 es: {vect2.Count}\n\npri…`. |
| [16](vect10.cs#L16) | Termina aquí la función y devuelve `0`. |

## [vect11.cs](vect11.cs)

Sigue los datos desde el mensaje «DEL VECTOR vect1» hasta «DEL VECTOR vect2».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect11.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

Líneas [1–7](vect11.cs#L1): `// Sigue los datos desde el mensaje «DEL VECTOR vect1» hasta «DEL VECTOR vect2».`. Las instrucciones se repiten en [Tarea2.cs, desde la línea 1](../../Tarea2.cs#L1); [leer la explicación línea por línea](../../EXPLICACIONES.md#tarea2-l1).

<a id="vect11-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](vect11.cs#L8) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](vect11.cs#L10) | Fija el punto como separador decimal en la lectura y la impresión. |
| [11](vect11.cs#L11) | Guarda `Enumerable.Repeat((string)("Fresdebindo Perez"), 33).ToList()` en `vect1`. |
| [12](vect11.cs#L12) | Guarda `Enumerable.Repeat((string)("Guebon idiota"), 67).ToList()` en `vect2`. |
| [13](vect11.cs#L13) | Imprime `$"\n\nDEL VECTOR vect1:\ncapacity() es: {vect1.Capacity}\n    size() es: {vect1.Count}\nmax_size() es: {A…`. |
| [14](vect11.cs#L14) | Imprime `$"\n\nDEL VECTOR vect2:\ncapacity() es: {vect2.Capacity}\n    size() es: {vect2.Count}\nmax_size() es: {A…`. |
| [15](vect11.cs#L15) | Termina aquí la función y devuelve `0`. |

## [vect12.cs](vect12.cs)

Sigue los datos desde el mensaje «Entre numeros, <CTRL>+Z dos veces termina» hasta «DESPUES DE pop_back».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect12.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect12-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect12.cs#L2) | Habilita los tipos de `System`. |
| [3](vect12.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](vect12.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="vect12-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](vect12.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](vect12.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](vect12.cs#L10) | Guarda `new()` en `vect1`. |
| [11](vect12.cs#L11) | Guarda `(float)(0.0)` en `num`. |
| [12](vect12.cs#L12) | Imprime `"\n\nEntre numeros, <CTRL>+Z dos veces termina\n"`. |
| [13](vect12.cs#L13) | Repite el bloque mientras `true` se cumple. |
| [15](vect12.cs#L15) | Guarda `true` en `datoValido1`. |
| [16](vect12.cs#L16) | Intenta la operación que puede fallar. |
| [18](vect12.cs#L18) | Lee el siguiente dato y lo convierte a número para `num`. |
| [20](vect12.cs#L20) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [22](vect12.cs#L22) | Guarda `false` en `datoValido1`. |
| [24](vect12.cs#L24) | Toma esta rama si `!(datoValido1)` se cumple. |
| [26](vect12.cs#L26) | Sale del ciclo o de la alternativa actual. |
| [28](vect12.cs#L28) | Ejecuta `vect1.Add(num)` con los valores disponibles en este punto. |
| [30](vect12.cs#L30) | Imprime `$"\n\nDEL VECTOR vect1:\n\ncapacity() es: {vect1.Capacity}\n    size() es: {vect1.Count}\nmax_size() es: …`. |
| [31](vect12.cs#L31) | Ejecuta `vect1.RemoveAt(vect1.Count - 1)` con los valores disponibles en este punto. |
| [32](vect12.cs#L32) | Imprime `$"\n\nDESPUES DE pop_back:\n\ncapacity() es: {vect1.Capacity}\n    size() es: {vect1.Count}\nmax_size() e…`. |
| [33](vect12.cs#L33) | Termina aquí la función y devuelve `0`. |

Líneas [36–46](vect12.cs#L36): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [vect2.cs](vect2.cs)

Práctica vect2: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect2.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect2.cs#L2) | Habilita los tipos de `System`. |
| [3](vect2.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](vect2.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="vect2-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](vect2.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](vect2.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](vect2.cs#L10) | Guarda `new()` en `v1`. |
| [11](vect2.cs#L11) | Guarda `0` en `iter1`. |
| [12](vect2.cs#L12) | Guarda `0` en `iter2`. |
| [14](vect2.cs#L14) | Guarda `0` en `real`. |
| [17](vect2.cs#L17) | Muestra sin cambiar de línea `"\u001b[2J\u001b[1;1H"`. |
| [18](vect2.cs#L18) | Imprime `"\nENTRE VALORES REALES. PARA TERMINAR, CTRL+Z DOS VECES (o CTRL+D en Linux/Mac):\n"`. |
| [19](vect2.cs#L19) | Repite el bloque mientras `true` se cumple. |
| [21](vect2.cs#L21) | Guarda `true` en `datoValido1`. |
| [22](vect2.cs#L22) | Intenta la operación que puede fallar. |
| [24](vect2.cs#L24) | Lee el siguiente dato y lo convierte a número para `real`. |
| [26](vect2.cs#L26) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [28](vect2.cs#L28) | Guarda `false` en `datoValido1`. |
| [30](vect2.cs#L30) | Toma esta rama si `!(datoValido1)` se cumple. |
| [32](vect2.cs#L32) | Sale del ciclo o de la alternativa actual. |
| [34](vect2.cs#L34) | Ejecuta `v1.Add(real)` con los valores disponibles en este punto. |
| [37](vect2.cs#L37) | Guarda `0` en `iter1`. |
| [38](vect2.cs#L38) | Guarda `v1.Count` en `iter2`. |
| [39](vect2.cs#L39) | Guarda `iter2 - iter1` en `desplazamiento`. |
| [40](vect2.cs#L40) | Muestra sin cambiar de línea `$"\n\ndesplazamiento = iter2 - iter1: {desplazamiento}"`. |
| [41](vect2.cs#L41) | Imprime `"\nEl contenido actual del vector es: \n"`. |
| [42](vect2.cs#L42) | Guarda `0` en `iter1`. |
| [44](vect2.cs#L44) | Repite el bloque mientras `iter1 != v1.Count` se cumple. |
| [47](vect2.cs#L47) | Muestra sin cambiar de línea `$"{v1[iter1]:g6}  "`. |
| [49](vect2.cs#L49) | Incrementa `iter1` en una unidad. |
| [52](vect2.cs#L52) | Termina la línea de salida. |
| [54](vect2.cs#L54) | Termina aquí la función y devuelve `0`. |

Líneas [57–67](vect2.cs#L57): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [vect2D1b.cs](vect2D1b.cs)

Sigue los datos desde el mensaje «Entre los elementos de las filas» hasta «Cantidad de columnas en la fila».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect2D1b.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 s 4 2 6 n`.

<a id="vect2d1b-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect2D1b.cs#L2) | Habilita los tipos de `System`. |
| [3](vect2D1b.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](vect2D1b.cs#L5) | Ejecuta `IEnumerable<string> Palabras()` con los valores disponibles en este punto. |
| [7](vect2D1b.cs#L7) | Declara `string? linea` para usar ese dato con el tipo indicado. |
| [8](vect2D1b.cs#L8) | Repite el bloque mientras `(linea = Console.ReadLine()) != null` se cumple. |
| [9](vect2D1b.cs#L9) | Toma un elemento por vuelta según `foreach (string p in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [10](vect2D1b.cs#L10) | Completa la definición con `yield return p`. |
| [12](vect2D1b.cs#L12) | Abre el recurso con `using var entrada = Palabras().GetEnumerator()` y asegura su cierre al salir del bloque. |
| [13](vect2D1b.cs#L13) | Guarda `new List<List<int>>()` en `matriz`. |
| [14](vect2D1b.cs#L14) | Declara `string respuesta` para usar ese dato con el tipo indicado. |
| [15](vect2D1b.cs#L15) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [17](vect2D1b.cs#L17) | Imprime `"\nEntre los elementos de las filas"`. |
| [18](vect2D1b.cs#L18) | Guarda `new List<int>()` en `fila`. |
| [19](vect2D1b.cs#L19) | Guarda `"n"` en `respuesta`. |
| [20](vect2D1b.cs#L20) | Repite el bloque mientras `entrada.MoveNext()` se cumple. |
| [22](vect2D1b.cs#L22) | Toma esta rama si `!int.TryParse(entrada.Current, out int numero)` se cumple. |
| [24](vect2D1b.cs#L24) | Guarda `entrada.Current` en `respuesta`. |
| [25](vect2D1b.cs#L25) | Sale del ciclo o de la alternativa actual. |
| [27](vect2D1b.cs#L27) | Ejecuta `fila.Add(numero)` con los valores disponibles en este punto. |
| [29](vect2D1b.cs#L29) | Ejecuta `matriz.Add(fila)` con los valores disponibles en este punto. |
| [30](vect2D1b.cs#L30) | Muestra sin cambiar de línea `"\nOTRA FILA ? s/n: "`. |
| [31](vect2D1b.cs#L31) | Ejecuta `} while (respuesta.Equals("s", StringComparison.OrdinalIgnoreCase))` con los valores disponibles en este punto. |
| [33](vect2D1b.cs#L33) | Imprime `$"\n\nCantidad de filas = {matriz.Count}"`. |
| [34](vect2D1b.cs#L34) | Controla el índice con inicialización, condición de continuación y actualización: `int f = 0; f < matriz.Count; f++`. |
| [36](vect2D1b.cs#L36) | Imprime `$"\nCantidad de columnas en la fila {f} es {matriz[f].Count}\nEstos elementos son: "`. |
| [37](vect2D1b.cs#L37) | Toma un elemento por vuelta según `foreach (int numero in matriz[f]) Console.Write($"{numero} ")`. |
| [38](vect2D1b.cs#L38) | Termina la línea de salida. |

## [vect3.cs](vect3.cs)

Práctica vect3: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect3.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect3.cs#L2) | Habilita los tipos de `System`. |
| [3](vect3.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](vect3.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="vect3-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](vect3.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](vect3.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [11](vect3.cs#L11) | Muestra sin cambiar de línea `"\u001b[2J\u001b[1;1H"`. |
| [12](vect3.cs#L12) | Guarda `new()` en `v1`. |
| [13](vect3.cs#L13) | Guarda `0` en `iter1`. |
| [14](vect3.cs#L14) | Guarda `0` en `iter2`. |
| [15](vect3.cs#L15) | Guarda `0` en `real`. |
| [16](vect3.cs#L16) | Imprime `"\nENTRE VALORES REALES. PARA TERMINAR (Presione Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter):\n"`. |
| [17](vect3.cs#L17) | Repite el bloque mientras `true` se cumple. |
| [19](vect3.cs#L19) | Guarda `true` en `datoValido1`. |
| [20](vect3.cs#L20) | Intenta la operación que puede fallar. |
| [22](vect3.cs#L22) | Lee el siguiente dato y lo convierte a número para `real`. |
| [24](vect3.cs#L24) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [26](vect3.cs#L26) | Guarda `false` en `datoValido1`. |
| [28](vect3.cs#L28) | Toma esta rama si `!(datoValido1)` se cumple. |
| [30](vect3.cs#L30) | Sale del ciclo o de la alternativa actual. |
| [32](vect3.cs#L32) | Ejecuta `v1.Add(real)` con los valores disponibles en este punto. |
| [35](vect3.cs#L35) | Muestra sin cambiar de línea `"\n\nEl contenido actual del vector es: "`. |
| [36](vect3.cs#L36) | Guarda `0` en `iter1`. |
| [37](vect3.cs#L37) | Repite el bloque mientras `iter1 != v1.Count` se cumple. |
| [39](vect3.cs#L39) | Muestra sin cambiar de línea `$"{v1[iter1]:g6}  "`. |
| [40](vect3.cs#L40) | Incrementa `iter1` en una unidad. |
| [43](vect3.cs#L43) | Guarda `0` en `iter2`. |
| [44](vect3.cs#L44) | Toma esta rama si `v1.Count >= 2` se cumple. |
| [46](vect3.cs#L46) | Guarda `iter2 + 2` en `iter2`. |
| [49](vect3.cs#L49) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [51](vect3.cs#L51) | Guarda `v1.Count` en `iter2`. |
| [55](vect3.cs#L55) | Ejecuta `v1.Insert(iter2, 123.456f)` con los valores disponibles en este punto. |
| [56](vect3.cs#L56) | Guarda `iter2` en `iter2`. |
| [58](vect3.cs#L58) | Muestra sin cambiar de línea `"\n\nEl contenido actual del vector es (despues de insertar 123.456): "`. |
| [59](vect3.cs#L59) | Guarda `0` en `iter1`. |
| [61](vect3.cs#L61) | Repite el bloque mientras `iter1 != v1.Count` se cumple. |
| [63](vect3.cs#L63) | Muestra sin cambiar de línea `$"{v1[iter1]:g6}  "`. |
| [64](vect3.cs#L64) | Incrementa `iter1` en una unidad. |
| [66](vect3.cs#L66) | Termina la línea de salida. |
| [67](vect3.cs#L67) | Termina aquí la función y devuelve `0`. |

Líneas [70–80](vect3.cs#L70): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [vect4.cs](vect4.cs)

Sigue los datos desde el mensaje «ENTRE VALORES REALES. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter)» hasta «Presione ENTER para terminar».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect4.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

Líneas [1–7](vect4.cs#L1): `// Sigue los datos desde el mensaje «ENTRE VALORES REALES. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter)» hasta «Presione ENTER para terminar».`. Las instrucciones se repiten en [Tarea2.cs, desde la línea 1](../../Tarea2.cs#L1); [leer la explicación línea por línea](../../EXPLICACIONES.md#tarea2-l1).

<a id="vect4-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](vect4.cs#L8) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](vect4.cs#L10) | Fija el punto como separador decimal en la lectura y la impresión. |
| [12](vect4.cs#L12) | Muestra sin cambiar de línea `"\u001b[2J\u001b[1;1H"`. |
| [13](vect4.cs#L13) | Imprime `"\n"`. |
| [14](vect4.cs#L14) | Guarda `new()` en `v1`. |
| [16](vect4.cs#L16) | Guarda `0` en `iter1`. |
| [17](vect4.cs#L17) | Guarda `0` en `iter2`. |
| [19](vect4.cs#L19) | Guarda `0` en `real`. |
| [20](vect4.cs#L20) | Imprime `"ENTRE VALORES REALES. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter):\n"`. |
| [21](vect4.cs#L21) | Repite el bloque mientras `true` se cumple. |
| [23](vect4.cs#L23) | Guarda `true` en `datoValido1`. |
| [24](vect4.cs#L24) | Intenta la operación que puede fallar. |
| [26](vect4.cs#L26) | Lee el siguiente dato y lo convierte a número para `real`. |
| [28](vect4.cs#L28) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [30](vect4.cs#L30) | Guarda `false` en `datoValido1`. |
| [32](vect4.cs#L32) | Toma esta rama si `!(datoValido1)` se cumple. |
| [34](vect4.cs#L34) | Sale del ciclo o de la alternativa actual. |
| [36](vect4.cs#L36) | Ejecuta `v1.Add(real)` con los valores disponibles en este punto. |
| [39](vect4.cs#L39) | Imprime `"\n\nEl contenido actual del vector es: "`. |
| [40](vect4.cs#L40) | Guarda `0` en `iter1`. |
| [42](vect4.cs#L42) | Repite el bloque mientras `iter1 != v1.Count` se cumple. |
| [45](vect4.cs#L45) | Muestra sin cambiar de línea `$"{v1[iter1]:g6}  "`. |
| [47](vect4.cs#L47) | Incrementa `iter1` en una unidad. |
| [51](vect4.cs#L51) | Guarda `0` en `iter2`. |
| [52](vect4.cs#L52) | Toma esta rama si `v1.Count >= 2` se cumple. |
| [54](vect4.cs#L54) | Guarda `iter2 + 2` en `iter2`. |
| [57](vect4.cs#L57) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [59](vect4.cs#L59) | Guarda `v1.Count` en `iter2`. |
| [63](vect4.cs#L63) | Ejecuta `v1.InsertRange(iter2, Enumerable.Repeat(123.456f, 5))` con los valores disponibles en este punto. |
| [65](vect4.cs#L65) | Imprime `"\n\nEl contenido actual del vector es (luego de insertar 5 copias de 123.456): "`. |
| [66](vect4.cs#L66) | Guarda `0` en `iter1`. |
| [68](vect4.cs#L68) | Repite el bloque mientras `iter1 != v1.Count` se cumple. |
| [70](vect4.cs#L70) | Muestra sin cambiar de línea `$"{v1[iter1]:g6}  "`. |
| [71](vect4.cs#L71) | Incrementa `iter1` en una unidad. |
| [73](vect4.cs#L73) | Imprime `"\n"`. |
| [75](vect4.cs#L75) | Muestra sin cambiar de línea `"Presione ENTER para terminar . . ."`. |
| [77](vect4.cs#L77) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [79](vect4.cs#L79) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [81](vect4.cs#L81) | Termina aquí la función y devuelve `0`. |

Líneas [84–93](vect4.cs#L84): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="vect4-l94"></a>

| Línea | Qué hace |
|---:|---|
| [94](vect4.cs#L94) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

## [vect6.cs](vect6.cs)

Sigue los datos desde el mensaje «ENTRE VALORES REALES. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter)».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect6.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect6-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect6.cs#L2) | Habilita los tipos de `System`. |
| [3](vect6.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](vect6.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="vect6-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](vect6.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](vect6.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [11](vect6.cs#L11) | Muestra sin cambiar de línea `"\u001b[2J\u001b[1;1H"`. |
| [12](vect6.cs#L12) | Imprime `"\n"`. |
| [13](vect6.cs#L13) | Guarda `new()` en `v1`. |
| [15](vect6.cs#L15) | Guarda `0` en `iter1`. |
| [16](vect6.cs#L16) | Guarda `0` en `iter2`. |
| [18](vect6.cs#L18) | Guarda `0` en `real`. |
| [19](vect6.cs#L19) | Imprime `"ENTRE VALORES REALES. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter):\n"`. |
| [20](vect6.cs#L20) | Repite el bloque mientras `true` se cumple. |
| [22](vect6.cs#L22) | Guarda `true` en `datoValido1`. |
| [23](vect6.cs#L23) | Intenta la operación que puede fallar. |
| [25](vect6.cs#L25) | Lee el siguiente dato y lo convierte a número para `real`. |
| [27](vect6.cs#L27) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [29](vect6.cs#L29) | Guarda `false` en `datoValido1`. |
| [31](vect6.cs#L31) | Toma esta rama si `!(datoValido1)` se cumple. |
| [33](vect6.cs#L33) | Sale del ciclo o de la alternativa actual. |
| [35](vect6.cs#L35) | Ejecuta `v1.Add(real)` con los valores disponibles en este punto. |
| [38](vect6.cs#L38) | Imprime `"\n\nEl contenido actual del vector es: "`. |
| [39](vect6.cs#L39) | Guarda `0` en `iter1`. |
| [40](vect6.cs#L40) | Repite el bloque mientras `iter1 != v1.Count` se cumple. |
| [42](vect6.cs#L42) | Muestra sin cambiar de línea `$"{v1[iter1]:g6}  "`. |
| [43](vect6.cs#L43) | Incrementa `iter1` en una unidad. |
| [47](vect6.cs#L47) | Toma esta rama si `v1.Count >= 3` se cumple. |
| [49](vect6.cs#L49) | Guarda `0 + 2` en `iter2`. |
| [52](vect6.cs#L52) | Guarda `0` en `iter_limite`. |
| [53](vect6.cs#L53) | Toma esta rama si `v1.Count >= 5` se cumple. |
| [55](vect6.cs#L55) | Guarda `iter2 + 3` en `iter_limite`. |
| [58](vect6.cs#L58) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [60](vect6.cs#L60) | Guarda `v1.Count` en `iter_limite`. |
| [64](vect6.cs#L64) | Ejecuta `v1.RemoveRange(iter2, (iter_limite) - (iter2))` con los valores disponibles en este punto. |
| [65](vect6.cs#L65) | Muestra sin cambiar de línea `"\n\n--- Elementos borrados con exito ---"`. |
| [67](vect6.cs#L67) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [69](vect6.cs#L69) | Muestra sin cambiar de línea `"\n\n[Aviso]: El vector es demasiado corto (menos de 3 elementos). No se realizo el borrado."`. |
| [72](vect6.cs#L72) | Imprime `"\n\nEl contenido actual del vector es: "`. |
| [73](vect6.cs#L73) | Guarda `0` en `iter1`. |
| [75](vect6.cs#L75) | Repite el bloque mientras `iter1 != v1.Count` se cumple. |
| [77](vect6.cs#L77) | Muestra sin cambiar de línea `$"{v1[iter1]:g6}  "`. |
| [78](vect6.cs#L78) | Incrementa `iter1` en una unidad. |
| [80](vect6.cs#L80) | Termina la línea de salida. |
| [81](vect6.cs#L81) | Termina aquí la función y devuelve `0`. |

Líneas [84–94](vect6.cs#L84): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [vect7.cs](vect7.cs)

Necesario para limpiar cin con seguridad
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect7.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

Líneas [1–7](vect7.cs#L1): `// Necesario para limpiar cin con seguridad`. Las instrucciones se repiten en [Tarea2.cs, desde la línea 1](../../Tarea2.cs#L1); [leer la explicación línea por línea](../../EXPLICACIONES.md#tarea2-l1).

<a id="vect7-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](vect7.cs#L8) | Define `limpiarEntrada` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](vect7.cs#L10) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |

<a id="vect7-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](vect7.cs#L13) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](vect7.cs#L15) | Fija el punto como separador decimal en la lectura y la impresión. |
| [17](vect7.cs#L17) | Muestra sin cambiar de línea `"\u001b[2J\u001b[1;1H"`. |
| [18](vect7.cs#L18) | Guarda `new()` en `v1`. |
| [19](vect7.cs#L19) | Guarda `new()` en `v2`. |
| [20](vect7.cs#L20) | Guarda `0` en `iter1`. |
| [21](vect7.cs#L21) | Guarda `0` en `iter2`. |
| [22](vect7.cs#L22) | Guarda `0` en `iter3`. |
| [23](vect7.cs#L23) | Guarda `0` en `real`. |
| [25](vect7.cs#L25) | Imprime `"ENTRE VALORES REALES PARA V1. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux + Enter):\n"`. |
| [26](vect7.cs#L26) | Repite el bloque mientras `true` se cumple. |
| [28](vect7.cs#L28) | Guarda `true` en `datoValido1`. |
| [29](vect7.cs#L29) | Intenta la operación que puede fallar. |
| [31](vect7.cs#L31) | Lee el siguiente dato y lo convierte a número para `real`. |
| [33](vect7.cs#L33) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [35](vect7.cs#L35) | Guarda `false` en `datoValido1`. |
| [37](vect7.cs#L37) | Toma esta rama si `!(datoValido1)` se cumple. |
| [39](vect7.cs#L39) | Sale del ciclo o de la alternativa actual. |
| [41](vect7.cs#L41) | Ejecuta `v1.Add(real)` con los valores disponibles en este punto. |
| [43](vect7.cs#L43) | Imprime `"\nData en el vector v1 es: "`. |
| [44](vect7.cs#L44) | Guarda `0` en `iter1`. |
| [45](vect7.cs#L45) | Repite el bloque mientras `iter1 != v1.Count` se cumple. |
| [47](vect7.cs#L47) | Muestra sin cambiar de línea `$"{v1[iter1]:g6}  "`. |
| [48](vect7.cs#L48) | Incrementa `iter1` en una unidad. |
| [50](vect7.cs#L50) | Termina la línea de salida. |
| [52](vect7.cs#L52) | Ejecuta `limpiarEntrada()` con los valores disponibles en este punto. |
| [54](vect7.cs#L54) | Imprime `"\nENTRE VALORES REALES PARA V2. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter):\n"`. |
| [55](vect7.cs#L55) | Repite el bloque mientras `true` se cumple. |
| [57](vect7.cs#L57) | Guarda `true` en `datoValido2`. |
| [58](vect7.cs#L58) | Intenta la operación que puede fallar. |
| [60](vect7.cs#L60) | Lee el siguiente dato y lo convierte a número para `real`. |
| [62](vect7.cs#L62) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [64](vect7.cs#L64) | Guarda `false` en `datoValido2`. |
| [66](vect7.cs#L66) | Toma esta rama si `!(datoValido2)` se cumple. |
| [68](vect7.cs#L68) | Sale del ciclo o de la alternativa actual. |
| [70](vect7.cs#L70) | Ejecuta `v2.Add(real)` con los valores disponibles en este punto. |
| [72](vect7.cs#L72) | Imprime `"\nData en el vector v2 es: "`. |
| [73](vect7.cs#L73) | Guarda `0` en `iter1`. |
| [74](vect7.cs#L74) | Repite el bloque mientras `iter1 != v2.Count` se cumple. |
| [76](vect7.cs#L76) | Muestra sin cambiar de línea `$"{v2[iter1]:g6}  "`. |
| [77](vect7.cs#L77) | Incrementa `iter1` en una unidad. |
| [79](vect7.cs#L79) | Termina la línea de salida. |
| [82](vect7.cs#L82) | Imprime `"\n--- Aplicando v1.assign() ---"`. |
| [83](vect7.cs#L83) | Toma esta rama si `v1.Count >= 4` se cumple. |
| [86](vect7.cs#L86) | Guarda `v1.GetRange(0 + 1, (0 + 4) - (0 + 1))` en `v1`. |
| [87](vect7.cs#L87) | Imprime `"Data en el vector v1 (sub-rango copiado): "`. |
| [88](vect7.cs#L88) | Guarda `0` en `iter2`. |
| [89](vect7.cs#L89) | Repite el bloque mientras `iter2 != v1.Count` se cumple. |
| [91](vect7.cs#L91) | Muestra sin cambiar de línea `$"{v1[iter2]:g6} "`. |
| [92](vect7.cs#L92) | Incrementa `iter2` en una unidad. |
| [95](vect7.cs#L95) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [97](vect7.cs#L97) | Imprime `"[Aviso]: v1 tiene menos de 4 elementos. No se pudo extraer el rango de forma segura."`. |
| [99](vect7.cs#L99) | Muestra sin cambiar de línea `"\n\n"`. |
| [101](vect7.cs#L101) | Guarda `Enumerable.Repeat((float)(7), 5).ToList()` en `v2`. |
| [102](vect7.cs#L102) | Imprime `"Data en el vector v2 (asignacion explicita de 5 sietes): "`. |
| [103](vect7.cs#L103) | Guarda `0` en `iter3`. |
| [104](vect7.cs#L104) | Repite el bloque mientras `iter3 != v2.Count` se cumple. |
| [106](vect7.cs#L106) | Muestra sin cambiar de línea `$"{v2[iter3]:g6} "`. |
| [107](vect7.cs#L107) | Incrementa `iter3` en una unidad. |
| [109](vect7.cs#L109) | Termina la línea de salida. |
| [110](vect7.cs#L110) | Termina aquí la función y devuelve `0`. |

Líneas [113–122](vect7.cs#L113): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="vect7-l123"></a>

| Línea | Qué hace |
|---:|---|
| [123](vect7.cs#L123) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

## [vect8.cs](vect8.cs)

Necesario para limpiar cin con seguridad
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect8.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect8-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect8.cs#L2) | Habilita los tipos de `System`. |
| [3](vect8.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](vect8.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="vect8-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](vect8.cs#L7) | Define `limpiarEntrada` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](vect8.cs#L9) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |

<a id="vect8-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](vect8.cs#L12) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](vect8.cs#L14) | Fija el punto como separador decimal en la lectura y la impresión. |
| [16](vect8.cs#L16) | Muestra sin cambiar de línea `"\u001b[2J\u001b[1;1H"`. |
| [17](vect8.cs#L17) | Guarda `new()` en `v1`. |
| [18](vect8.cs#L18) | Guarda `new()` en `v2`. |
| [19](vect8.cs#L19) | Guarda `new()` en `v3`. |
| [20](vect8.cs#L20) | Guarda `0` en `iter1`. |
| [21](vect8.cs#L21) | Guarda `0` en `iter2`. |
| [22](vect8.cs#L22) | Guarda `0` en `iter3`. |
| [23](vect8.cs#L23) | Guarda `0` en `real`. |
| [25](vect8.cs#L25) | Imprime `"ENTRE VALORES REALES PARA V1. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux + Enter):\n"`. |
| [26](vect8.cs#L26) | Repite el bloque mientras `true` se cumple. |
| [28](vect8.cs#L28) | Guarda `true` en `datoValido1`. |
| [29](vect8.cs#L29) | Intenta la operación que puede fallar. |
| [31](vect8.cs#L31) | Lee el siguiente dato y lo convierte a número para `real`. |
| [33](vect8.cs#L33) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [35](vect8.cs#L35) | Guarda `false` en `datoValido1`. |
| [37](vect8.cs#L37) | Toma esta rama si `!(datoValido1)` se cumple. |
| [39](vect8.cs#L39) | Sale del ciclo o de la alternativa actual. |
| [41](vect8.cs#L41) | Ejecuta `v1.Add(real)` con los valores disponibles en este punto. |
| [43](vect8.cs#L43) | Ejecuta `limpiarEntrada()` con los valores disponibles en este punto. |
| [44](vect8.cs#L44) | Imprime `"\nData en el vector v1 es: "`. |
| [45](vect8.cs#L45) | Guarda `0` en `iter1`. |
| [46](vect8.cs#L46) | Repite el bloque mientras `iter1 != v1.Count` se cumple. |
| [48](vect8.cs#L48) | Muestra sin cambiar de línea `$"{v1[iter1]:g6}  "`. |
| [49](vect8.cs#L49) | Incrementa `iter1` en una unidad. |
| [51](vect8.cs#L51) | Termina la línea de salida. |
| [53](vect8.cs#L53) | Imprime `"\nENTRE VALORES REALES PARA VEC2. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter):\n"`. |
| [54](vect8.cs#L54) | Repite el bloque mientras `true` se cumple. |
| [56](vect8.cs#L56) | Guarda `true` en `datoValido2`. |
| [57](vect8.cs#L57) | Intenta la operación que puede fallar. |
| [59](vect8.cs#L59) | Lee el siguiente dato y lo convierte a número para `real`. |
| [61](vect8.cs#L61) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [63](vect8.cs#L63) | Guarda `false` en `datoValido2`. |
| [65](vect8.cs#L65) | Toma esta rama si `!(datoValido2)` se cumple. |
| [67](vect8.cs#L67) | Sale del ciclo o de la alternativa actual. |
| [69](vect8.cs#L69) | Ejecuta `v2.Add(real)` con los valores disponibles en este punto. |
| [71](vect8.cs#L71) | Ejecuta `limpiarEntrada()` con los valores disponibles en este punto. |
| [72](vect8.cs#L72) | Imprime `"\nData en el vector v2 es: "`. |
| [73](vect8.cs#L73) | Guarda `0` en `iter1`. |
| [74](vect8.cs#L74) | Repite el bloque mientras `iter1 != v2.Count` se cumple. |
| [76](vect8.cs#L76) | Muestra sin cambiar de línea `$"{v2[iter1]:g6}  "`. |
| [77](vect8.cs#L77) | Incrementa `iter1` en una unidad. |
| [79](vect8.cs#L79) | Termina la línea de salida. |
| [81](vect8.cs#L81) | Imprime `$"\nLa capacity del vector v1 es: {v1.Capacity}"`. |
| [82](vect8.cs#L82) | Imprime `$"    El size del vector v1 es: {v1.Count}"`. |
| [83](vect8.cs#L83) | Ejecuta `v1.Clear()` con los valores disponibles en este punto. |
| [85](vect8.cs#L85) | Imprime `"\n--- vector v1 despues de clear() ---"`. |
| [86](vect8.cs#L86) | Imprime `$"La capacity del vector v1 es: {v1.Capacity}"`. |
| [87](vect8.cs#L87) | Imprime `$"    El size del vector v1 es: {v1.Count}"`. |
| [88](vect8.cs#L88) | Toma esta rama si `v1.Count == 0` se cumple. |
| [91](vect8.cs#L91) | Imprime `"Es que esta vacio de verdad, zoqueta !!"`. |
| [94](vect8.cs#L94) | Imprime `"\n--- Manipulando el final de v2 ---"`. |
| [95](vect8.cs#L95) | Toma esta rama si `!(v2.Count == 0)` se cumple. |
| [97](vect8.cs#L97) | Imprime `$"El ultimo elemento en v2 es : {v2[^1]:g6}"`. |
| [98](vect8.cs#L98) | Ejecuta `v2.RemoveAt(v2.Count - 1)` con los valores disponibles en este punto. |
| [100](vect8.cs#L100) | Toma esta rama si `!(v2.Count == 0)` se cumple. |
| [102](vect8.cs#L102) | Imprime `$"Despues de pop_back(), El nuevo ultimo elemento en v2 es : {v2[^1]:g6}"`. |
| [104](vect8.cs#L104) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [106](vect8.cs#L106) | Imprime `"Despues de pop_back(), el vector v2 ha quedado completamente vacio."`. |
| [109](vect8.cs#L109) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [111](vect8.cs#L111) | Imprime `"[Aviso]: v2 esta vacio. No se puede usar back() ni pop_back()."`. |
| [114](vect8.cs#L114) | Imprime `"\nENTRE VALORES REALES PARA V3. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter): \n"`. |
| [115](vect8.cs#L115) | Repite el bloque mientras `true` se cumple. |
| [117](vect8.cs#L117) | Guarda `true` en `datoValido3`. |
| [118](vect8.cs#L118) | Intenta la operación que puede fallar. |
| [120](vect8.cs#L120) | Lee el siguiente dato y lo convierte a número para `real`. |
| [122](vect8.cs#L122) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [124](vect8.cs#L124) | Guarda `false` en `datoValido3`. |
| [126](vect8.cs#L126) | Toma esta rama si `!(datoValido3)` se cumple. |
| [128](vect8.cs#L128) | Sale del ciclo o de la alternativa actual. |
| [130](vect8.cs#L130) | Ejecuta `v3.Add(real)` con los valores disponibles en este punto. |
| [132](vect8.cs#L132) | Ejecuta `limpiarEntrada()` con los valores disponibles en este punto. |
| [133](vect8.cs#L133) | Imprime `"\nData en el vector v3: "`. |
| [134](vect8.cs#L134) | Guarda `0` en `iter2`. |
| [135](vect8.cs#L135) | Repite el bloque mientras `iter2 != v3.Count` se cumple. |
| [137](vect8.cs#L137) | Muestra sin cambiar de línea `$"{v3[iter2]:g6} "`. |
| [138](vect8.cs#L138) | Incrementa `iter2` en una unidad. |
| [140](vect8.cs#L140) | Muestra sin cambiar de línea `"\n\n"`. |
| [142](vect8.cs#L142) | Guarda `(v3, v2)` en `v3)`. |
| [144](vect8.cs#L144) | Muestra sin cambiar de línea `"DATOS EN LOS VECTORES DESPUES DEL swap:\n"`. |
| [145](vect8.cs#L145) | Imprime `"Data en el vector v2: "`. |
| [146](vect8.cs#L146) | Guarda `0` en `iter3`. |
| [147](vect8.cs#L147) | Repite el bloque mientras `iter3 != v2.Count` se cumple. |
| [149](vect8.cs#L149) | Muestra sin cambiar de línea `$"{v2[iter3]:g6} "`. |
| [150](vect8.cs#L150) | Incrementa `iter3` en una unidad. |
| [152](vect8.cs#L152) | Imprime `"\nData en el vector v3: "`. |
| [153](vect8.cs#L153) | Guarda `0` en `iter2`. |
| [154](vect8.cs#L154) | Repite el bloque mientras `iter2 != v3.Count` se cumple. |
| [156](vect8.cs#L156) | Muestra sin cambiar de línea `$"{v3[iter2]:g6} "`. |
| [157](vect8.cs#L157) | Incrementa `iter2` en una unidad. |
| [159](vect8.cs#L159) | Muestra sin cambiar de línea `"\n\n"`. |
| [160](vect8.cs#L160) | Termina aquí la función y devuelve `0`. |

Líneas [163–172](vect8.cs#L163): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="vect8-l173"></a>

| Línea | Qué hace |
|---:|---|
| [173](vect8.cs#L173) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

## [vect9.cs](vect9.cs)

Necesario para limpiar cin de forma robusta
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vect9.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vect9-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vect9.cs#L2) | Habilita los tipos de `System`. |
| [3](vect9.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](vect9.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

Líneas [7–13](vect9.cs#L7): `static void limpiarEntrada()`. Las instrucciones se repiten en [vect8.cs, desde la línea 7](vect8.cs#L7); [leer la explicación línea por línea](EXPLICACIONES.md#vect8-l7).

<a id="vect9-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](vect9.cs#L14) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](vect9.cs#L16) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](vect9.cs#L18) | Muestra sin cambiar de línea `"\u001b[2J\u001b[1;1H"`. |
| [19](vect9.cs#L19) | Guarda `new()` en `vec1`. |
| [20](vect9.cs#L20) | Guarda `new()` en `vec2`. |
| [21](vect9.cs#L21) | Guarda `new()` en `vec3`. |
| [22](vect9.cs#L22) | Guarda `0` en `iter1`. |
| [23](vect9.cs#L23) | Guarda `0` en `iter2`. |
| [24](vect9.cs#L24) | Guarda `0` en `real`. |
| [26](vect9.cs#L26) | Imprime `"ENTRE VALORES REALES PARA VEC1. PARA TERMINAR (Ctrl+Z en Win o Ctrl+D en Linux + Enter):\n"`. |
| [27](vect9.cs#L27) | Repite el bloque mientras `true` se cumple. |
| [29](vect9.cs#L29) | Guarda `true` en `datoValido1`. |
| [30](vect9.cs#L30) | Intenta la operación que puede fallar. |
| [32](vect9.cs#L32) | Lee el siguiente dato y lo convierte a número para `real`. |
| [34](vect9.cs#L34) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [36](vect9.cs#L36) | Guarda `false` en `datoValido1`. |
| [38](vect9.cs#L38) | Toma esta rama si `!(datoValido1)` se cumple. |
| [40](vect9.cs#L40) | Sale del ciclo o de la alternativa actual. |
| [42](vect9.cs#L42) | Ejecuta `vec1.Add(real)` con los valores disponibles en este punto. |
| [44](vect9.cs#L44) | Ejecuta `limpiarEntrada()` con los valores disponibles en este punto. |
| [47](vect9.cs#L47) | Imprime `"\nENTRE VALORES REALES PARA VEC2. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter):\n"`. |
| [48](vect9.cs#L48) | Repite el bloque mientras `true` se cumple. |
| [50](vect9.cs#L50) | Guarda `true` en `datoValido2`. |
| [51](vect9.cs#L51) | Intenta la operación que puede fallar. |
| [53](vect9.cs#L53) | Lee el siguiente dato y lo convierte a número para `real`. |
| [55](vect9.cs#L55) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [57](vect9.cs#L57) | Guarda `false` en `datoValido2`. |
| [59](vect9.cs#L59) | Toma esta rama si `!(datoValido2)` se cumple. |
| [61](vect9.cs#L61) | Sale del ciclo o de la alternativa actual. |
| [63](vect9.cs#L63) | Ejecuta `vec2.Add(real)` con los valores disponibles en este punto. |
| [65](vect9.cs#L65) | Ejecuta `limpiarEntrada()` con los valores disponibles en este punto. |
| [67](vect9.cs#L67) | Imprime `"\nENTRE VALORES REALES PARA VEC3. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter):\n"`. |
| [68](vect9.cs#L68) | Repite el bloque mientras `true` se cumple. |
| [70](vect9.cs#L70) | Guarda `true` en `datoValido3`. |
| [71](vect9.cs#L71) | Intenta la operación que puede fallar. |
| [73](vect9.cs#L73) | Lee el siguiente dato y lo convierte a número para `real`. |
| [75](vect9.cs#L75) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [77](vect9.cs#L77) | Guarda `false` en `datoValido3`. |
| [79](vect9.cs#L79) | Toma esta rama si `!(datoValido3)` se cumple. |
| [81](vect9.cs#L81) | Sale del ciclo o de la alternativa actual. |
| [83](vect9.cs#L83) | Ejecuta `vec3.Add(real)` con los valores disponibles en este punto. |
| [86](vect9.cs#L86) | Muestra sin cambiar de línea `"\u001b[2J\u001b[1;1H"`. |
| [88](vect9.cs#L88) | Imprime `"Data en el vector vec1 es: "`. |
| [89](vect9.cs#L89) | Guarda `0` en `iter1`. |
| [90](vect9.cs#L90) | Repite el bloque mientras `iter1 != vec1.Count` se cumple. |
| [92](vect9.cs#L92) | Muestra sin cambiar de línea `$"{vec1[iter1]:g6}  "`. |
| [93](vect9.cs#L93) | Incrementa `iter1` en una unidad. |
| [96](vect9.cs#L96) | Imprime `"\n\nData en el vector vec2 es: "`. |
| [97](vect9.cs#L97) | Guarda `0` en `iter1`. |
| [98](vect9.cs#L98) | Repite el bloque mientras `iter1 != vec2.Count` se cumple. |
| [100](vect9.cs#L100) | Muestra sin cambiar de línea `$"{vec2[iter1]:g6}  "`. |
| [101](vect9.cs#L101) | Incrementa `iter1` en una unidad. |
| [104](vect9.cs#L104) | Imprime `"\n\nData en el vector vec3: "`. |
| [105](vect9.cs#L105) | Guarda `0` en `iter2`. |
| [106](vect9.cs#L106) | Repite el bloque mientras `iter2 != vec3.Count` se cumple. |
| [108](vect9.cs#L108) | Muestra sin cambiar de línea `$"{vec3[iter2]:g6} "`. |
| [109](vect9.cs#L109) | Incrementa `iter2` en una unidad. |
| [111](vect9.cs#L111) | Muestra sin cambiar de línea `"\n\n"`. |
| [113](vect9.cs#L113) | Imprime `"OPERACIONES DE COMPARACION ENTRE VECTORES\n"`. |
| [114](vect9.cs#L114) | Toma esta rama si `Comparar(vec1, vec2) != 0` se cumple. |
| [116](vect9.cs#L116) | Imprime `"vec1 no es igual a vec2 "`. |
| [118](vect9.cs#L118) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [120](vect9.cs#L120) | Imprime `"vec1 es igual a vec2 "`. |
| [122](vect9.cs#L122) | Toma esta rama si `Comparar(vec1, vec3) == 0` se cumple. |
| [124](vect9.cs#L124) | Imprime `"vec1 es igual a vec3"`. |
| [126](vect9.cs#L126) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [128](vect9.cs#L128) | Imprime `"vec1 no es igual a vec3 "`. |
| [130](vect9.cs#L130) | Toma esta rama si `Comparar(vec1, vec2) < 0` se cumple. |
| [132](vect9.cs#L132) | Imprime `"vec1 es menor que vec2 "`. |
| [134](vect9.cs#L134) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [136](vect9.cs#L136) | Imprime `"vec1 no es menor que vec2"`. |
| [138](vect9.cs#L138) | Toma esta rama si `Comparar(vec2, vec1) > 0` se cumple. |
| [140](vect9.cs#L140) | Imprime `"vec2 es mayor que vec1"`. |
| [142](vect9.cs#L142) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [144](vect9.cs#L144) | Imprime `"vec2 no es mayor que vec1 "`. |
| [146](vect9.cs#L146) | Toma esta rama si `Comparar(vec2, vec1) >= 0` se cumple. |
| [148](vect9.cs#L148) | Imprime `"vec2 es mayor o igual que vec1"`. |
| [150](vect9.cs#L150) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [152](vect9.cs#L152) | Imprime `"vec2 no es mayor o igual que vec1 "`. |
| [154](vect9.cs#L154) | Toma esta rama si `Comparar(vec1, vec2) <= 0` se cumple. |
| [156](vect9.cs#L156) | Imprime `"vec1 es menor o igual que vec2 "`. |
| [158](vect9.cs#L158) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [160](vect9.cs#L160) | Imprime `"vec1 no es menor o igual que vec2"`. |
| [162](vect9.cs#L162) | Toma esta rama si `Comparar(vec1, vec2) > 0` se cumple. |
| [164](vect9.cs#L164) | Imprime `"vec1 es mayor que vec2 "`. |
| [166](vect9.cs#L166) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [168](vect9.cs#L168) | Imprime `"vec1 es menor o igual que vec2"`. |
| [170](vect9.cs#L170) | Termina aquí la función y devuelve `0`. |

Líneas [173–182](vect9.cs#L173): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="vect9-l183"></a>

| Línea | Qué hace |
|---:|---|
| [183](vect9.cs#L183) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

<a id="vect9-l184"></a>

| Línea | Qué hace |
|---:|---|
| [184](vect9.cs#L184) | Define `Comparar` con los parámetros `List<float> a, List<float> b`. El cuerpo se ejecuta al invocarla. |
| [186](vect9.cs#L186) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < Math.Min(a.Count, b.Count); i++`. |
| [188](vect9.cs#L188) | Guarda `a[i].CompareTo(b[i])` en `orden`. |
| [189](vect9.cs#L189) | Toma esta rama si `(orden != 0) return orden` se cumple. |
| [191](vect9.cs#L191) | Termina aquí la función y devuelve `a.Count.CompareTo(b.Count)`. |

## [vectclear0a.cs](vectclear0a.cs)

Sigue los datos desde el mensaje «> La capacidad del <vector> actual es» hasta «> Me han empujado elementos y ahora tengo».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vectclear0a.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vectclear0a-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vectclear0a.cs#L2) | Habilita los tipos de `System`. |
| [3](vectclear0a.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](vectclear0a.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="vectclear0a-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](vectclear0a.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](vectclear0a.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](vectclear0a.cs#L10) | Guarda `new()` en `v`. |
| [11](vectclear0a.cs#L11) | Imprime `$"\n=> La capacidad del <vector> actual es: {v.Capacity}"`. |
| [12](vectclear0a.cs#L12) | Ejecuta `v.Add("Estamos en <vector>, ! que bien !")` con los valores disponibles en este punto. |
| [13](vectclear0a.cs#L13) | Ejecuta `v.Add("Y tenemos 6 puntos")` con los valores disponibles en este punto. |
| [14](vectclear0a.cs#L14) | Ejecuta `v.Add("Para el next lab")` con los valores disponibles en este punto. |
| [15](vectclear0a.cs#L15) | Imprime `$"\n=> La capacidad del <vector> actual es: {v.Capacity}"`. |
| [16](vectclear0a.cs#L16) | Muestra sin cambiar de línea `"\n=> El contenido actual en el <vector> es:\n\n"`. |
| [17](vectclear0a.cs#L17) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < v.Count; i++`. |
| [19](vectclear0a.cs#L19) | Imprime `$"  {v[i]}"`. |
| [21](vectclear0a.cs#L21) | Ejecuta `v.Clear()` con los valores disponibles en este punto. |
| [22](vectclear0a.cs#L22) | Toma esta rama si `v.Count == 0` se cumple. |
| [24](vectclear0a.cs#L24) | Imprime `$"\n=> Estoy vacio, mi size es: {v.Count}  elementos"`. |
| [26](vectclear0a.cs#L26) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [28](vectclear0a.cs#L28) | Imprime `$"\n=> Estoy lleno con {v.Count} elementos\n\n Los cuales son: "`. |
| [29](vectclear0a.cs#L29) | Controla el índice con inicialización, condición de continuación y actualización: `int k = 0; k < v.Count; k++`. |
| [31](vectclear0a.cs#L31) | Imprime `$"   {v[k]}"`. |
| [34](vectclear0a.cs#L34) | Imprime `$"\n=> La capacidad del <vector> actual es: {v.Capacity}"`. |
| [35](vectclear0a.cs#L35) | Ejecuta `v.Add("Ahora le cargo un elemento")` con los valores disponibles en este punto. |
| [36](vectclear0a.cs#L36) | Ejecuta `v.Add("Otro elemento")` con los valores disponibles en este punto. |
| [37](vectclear0a.cs#L37) | Imprime `$"\n=> La capacidad del <vector> actual es: {v.Capacity}"`. |
| [38](vectclear0a.cs#L38) | Toma esta rama si `v.Count == 0` se cumple. |
| [40](vectclear0a.cs#L40) | Imprime `$"\n=> Estoy vacio, mi size es: {v.Count}  elementos"`. |
| [42](vectclear0a.cs#L42) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [44](vectclear0a.cs#L44) | Imprime `$"\n=> Me han empujado elementos y ahora tengo {v.Count}, los cuales son: \n"`. |
| [45](vectclear0a.cs#L45) | Controla el índice con inicialización, condición de continuación y actualización: `int k = 0; k < v.Count; k++`. |
| [47](vectclear0a.cs#L47) | Imprime `$"   {v[k]}"`. |
| [50](vectclear0a.cs#L50) | Termina aquí la función y devuelve `0`. |

## [vecterase0.cs](vecterase0.cs)

Práctica vecterase0: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/Ejemplos-Vectores/vecterase0.cpp).

**Prueba:** comparación con C++. Entrada: `3 1 4 2 6`.

<a id="vecterase0-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](vecterase0.cs#L2) | Habilita los tipos de `System`. |
| [3](vecterase0.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](vecterase0.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="vecterase0-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](vecterase0.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](vecterase0.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](vecterase0.cs#L10) | Guarda `new()` en `v`. |
| [12](vecterase0.cs#L12) | Ejecuta `v.Add(1.23)` con los valores disponibles en este punto. |
| [13](vecterase0.cs#L13) | Ejecuta `v.Add(12.33)` con los valores disponibles en este punto. |
| [14](vecterase0.cs#L14) | Ejecuta `v.Add(13.44)` con los valores disponibles en este punto. |
| [15](vecterase0.cs#L15) | Ejecuta `v.Add(14.55)` con los valores disponibles en este punto. |
| [16](vecterase0.cs#L16) | Ejecuta `v.Add(15.66)` con los valores disponibles en este punto. |
| [17](vecterase0.cs#L17) | Ejecuta `v.Add(16.77)` con los valores disponibles en este punto. |
| [18](vecterase0.cs#L18) | Ejecuta `v.Add(17.88)` con los valores disponibles en este punto. |
| [20](vecterase0.cs#L20) | Muestra sin cambiar de línea `"\n=> El contenido del <vector> es:\n\n"`. |
| [21](vecterase0.cs#L21) | Controla el índice con inicialización, condición de continuación y actualización: `int k = 0; k < v.Count; k++`. |
| [23](vecterase0.cs#L23) | Muestra sin cambiar de línea `$"  {v[k]:g6}"`. |
| [26](vecterase0.cs#L26) | Ejecuta `v.RemoveAt(0 + 5)` con los valores disponibles en este punto. |
| [29](vecterase0.cs#L29) | Imprime `"\n\n=> El contenido ahora es: \n"`. |
| [30](vecterase0.cs#L30) | Controla el índice con inicialización, condición de continuación y actualización: `int k = 0; k < v.Count; k++`. |
| [32](vecterase0.cs#L32) | Muestra sin cambiar de línea `$"  {v[k]:g6}"`. |
| [35](vecterase0.cs#L35) | Ejecuta `v.RemoveRange(0 + 2, (0 + 4) - (0 + 2))` con los valores disponibles en este punto. |
| [37](vecterase0.cs#L37) | Imprime `"\n\n=> El contenido ahora es: \n"`. |
| [38](vecterase0.cs#L38) | Controla el índice con inicialización, condición de continuación y actualización: `int k = 0; k < v.Count; k++`. |
| [40](vecterase0.cs#L40) | Muestra sin cambiar de línea `$"  {v[k]:g6}"`. |
| [42](vecterase0.cs#L42) | Termina la línea de salida. |
| [43](vecterase0.cs#L43) | Termina aquí la función y devuelve `0`. |
