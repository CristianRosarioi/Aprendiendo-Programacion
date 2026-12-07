# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [ej1.cs](ej1.cs)

Sigue los datos desde el mensaje «Ingrese la nota» hasta «Promedio».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/ejemplosAI/ej1.cpp).

**Prueba:** comparación con C++. Entrada: `75 80 90 50`.

<a id="ej1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ej1.cs#L2) | Habilita los tipos de `System`. |
| [4](ej1.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej1-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](ej1.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](ej1.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](ej1.cs#L9) | Guarda `4` en `TAMANO`. |
| [10](ej1.cs#L10) | Guarda `new double[TAMANO]` en `notas`. |
| [11](ej1.cs#L11) | Guarda `0` en `suma`. |
| [12](ej1.cs#L12) | Guarda `0` en `i`. |
| [13](ej1.cs#L13) | Guarda `0` en `i`. |
| [14](ej1.cs#L14) | Repite el bloque mientras `i < TAMANO` se cumple. |
| [16](ej1.cs#L16) | Muestra sin cambiar de línea `$"Ingrese la nota {i + 1}: "`. |
| [17](ej1.cs#L17) | Lee el siguiente dato y lo convierte a número para `notas[i]`. |
| [18](ej1.cs#L18) | Incrementa `i` en una unidad. |
| [20](ej1.cs#L20) | Imprime `"\nNotas ingresadas:"`. |
| [21](ej1.cs#L21) | Guarda `0` en `i`. |
| [22](ej1.cs#L22) | Repite el bloque mientras `i < TAMANO` se cumple. |
| [24](ej1.cs#L24) | Imprime `$"{notas[i]:g6}"`. |
| [25](ej1.cs#L25) | Añade al valor anterior de `suma` la expresión `notas[i]`. |
| [26](ej1.cs#L26) | Incrementa `i` en una unidad. |
| [28](ej1.cs#L28) | Imprime `$"Promedio: {suma / TAMANO:g6}"`. |
| [29](ej1.cs#L29) | Termina aquí la función y devuelve `0`. |

Líneas [32–42](ej1.cs#L32): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [ej2.cs](ej2.cs)

Sigue los datos desde el mensaje «Cantidad de numeros» hasta «El numero mayor es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/ejemplosAI/ej2.cpp).

**Prueba:** comparación con C++. Entrada: `3 4 9 5`.

<a id="ej2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ej2.cs#L2) | Habilita los tipos de `System`. |
| [3](ej2.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](ej2.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej2-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](ej2.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](ej2.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](ej2.cs#L10) | Guarda `new()` en `numeros`. |
| [11](ej2.cs#L11) | Guarda `0` en `cantidad`. |
| [12](ej2.cs#L12) | Guarda `0` en `numero`. |
| [13](ej2.cs#L13) | Guarda `0` en `mayor`. |
| [14](ej2.cs#L14) | Guarda `0` en `contador`. |
| [15](ej2.cs#L15) | Guarda `0` en `i`. |
| [16](ej2.cs#L16) | Muestra sin cambiar de línea `"Cantidad de numeros: "`. |
| [17](ej2.cs#L17) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [18](ej2.cs#L18) | Repite el bloque mientras `cantidad < 0` se cumple. |
| [20](ej2.cs#L20) | Muestra sin cambiar de línea `"La cantidad no puede ser negativa: "`. |
| [21](ej2.cs#L21) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [23](ej2.cs#L23) | Guarda `0` en `contador`. |
| [24](ej2.cs#L24) | Repite el bloque mientras `contador < cantidad` se cumple. |
| [26](ej2.cs#L26) | Muestra sin cambiar de línea `$"Numero {contador + 1}: "`. |
| [27](ej2.cs#L27) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [28](ej2.cs#L28) | Ejecuta `numeros.Add(numero)` con los valores disponibles en este punto. |
| [29](ej2.cs#L29) | Incrementa `contador` en una unidad. |
| [31](ej2.cs#L31) | Toma esta rama si `numeros.Count == 0` se cumple. |
| [33](ej2.cs#L33) | Imprime `"No se ingresaron numeros."`. |
| [35](ej2.cs#L35) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [37](ej2.cs#L37) | Guarda `numeros[0]` en `mayor`. |
| [38](ej2.cs#L38) | Guarda `1` en `i`. |
| [39](ej2.cs#L39) | Repite el bloque mientras `i < numeros.Count` se cumple. |
| [41](ej2.cs#L41) | Toma esta rama si `numeros[i] > mayor` se cumple. |
| [43](ej2.cs#L43) | Guarda `numeros[i]` en `mayor`. |
| [45](ej2.cs#L45) | Incrementa `i` en una unidad. |
| [47](ej2.cs#L47) | Imprime `$"El numero mayor es: {mayor}"`. |
| [49](ej2.cs#L49) | Termina aquí la función y devuelve `0`. |

Líneas [52–62](ej2.cs#L52): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [ej3.cs](ej3.cs)

Sigue los datos desde el mensaje «Contenido final» hasta «Cantidad despues de clear».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/ejemplosAI/ej3.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

Líneas [1–7](ej3.cs#L1): `// Sigue los datos desde el mensaje «Contenido final» hasta «Cantidad despues de clear».`. Las instrucciones se repiten en [Tarea2.cs, desde la línea 1](../../Tarea2.cs#L1); [leer la explicación línea por línea](../../EXPLICACIONES.md#tarea2-l1).

<a id="ej3-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](ej3.cs#L8) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](ej3.cs#L10) | Fija el punto como separador decimal en la lectura y la impresión. |
| [11](ej3.cs#L11) | Guarda `new()` en `numeros`. |
| [12](ej3.cs#L12) | Guarda `0` en `i`. |
| [13](ej3.cs#L13) | Ejecuta `numeros.Add(10)` con los valores disponibles en este punto. |
| [14](ej3.cs#L14) | Ejecuta `numeros.Add(20)` con los valores disponibles en este punto. |
| [15](ej3.cs#L15) | Ejecuta `numeros.Add(30)` con los valores disponibles en este punto. |
| [17](ej3.cs#L17) | Ejecuta `numeros.Insert(0 + 1, 15)` con los valores disponibles en este punto. |
| [20](ej3.cs#L20) | Ejecuta `numeros.RemoveAt(0 + 2)` con los valores disponibles en este punto. |
| [23](ej3.cs#L23) | Ejecuta `numeros.RemoveAt(numeros.Count - 1)` con los valores disponibles en este punto. |
| [26](ej3.cs#L26) | Toma esta rama si `numeros.Count > 4` se cumple. |
| [28](ej3.cs#L28) | Ejecuta `numeros.RemoveRange(4, numeros.Count - 4)` con los valores disponibles en este punto. |
| [30](ej3.cs#L30) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [32](ej3.cs#L32) | Ejecuta `numeros.AddRange(Enumerable.Repeat(99, 4 - numeros.Count))` con los valores disponibles en este punto. |
| [36](ej3.cs#L36) | Imprime `"Contenido final:"`. |
| [37](ej3.cs#L37) | Guarda `0` en `i`. |
| [38](ej3.cs#L38) | Repite el bloque mientras `i < numeros.Count` se cumple. |
| [40](ej3.cs#L40) | Muestra sin cambiar de línea `$"{numeros[i]} "`. |
| [41](ej3.cs#L41) | Incrementa `i` en una unidad. |
| [43](ej3.cs#L43) | Imprime `$"\nPrimero: {numeros[0]}"`. |
| [44](ej3.cs#L44) | Imprime `$"Ultimo: {numeros[^1]}"`. |
| [45](ej3.cs#L45) | Imprime `$"Cantidad: {numeros.Count}"`. |
| [46](ej3.cs#L46) | Ejecuta `numeros.Clear()` con los valores disponibles en este punto. |
| [47](ej3.cs#L47) | Imprime `$"Cantidad despues de clear: {numeros.Count}"`. |
| [48](ej3.cs#L48) | Termina aquí la función y devuelve `0`. |

## [ej4.cs](ej4.cs)

Sigue los datos desde el mensaje «Numeros multiplicados por dos».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/ejemplosAI/ej4.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ej4-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ej4.cs#L2) | Habilita los tipos de `System`. |
| [3](ej4.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](ej4.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej4-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](ej4.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](ej4.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](ej4.cs#L10) | Guarda `new()` en `numeros`. |
| [11](ej4.cs#L11) | Guarda `0` en `iter`. |
| [12](ej4.cs#L12) | Ejecuta `numeros.Add(5)` con los valores disponibles en este punto. |
| [13](ej4.cs#L13) | Ejecuta `numeros.Add(10)` con los valores disponibles en este punto. |
| [14](ej4.cs#L14) | Ejecuta `numeros.Add(15)` con los valores disponibles en este punto. |
| [15](ej4.cs#L15) | Guarda `0` en `iter`. |
| [16](ej4.cs#L16) | Repite el bloque mientras `iter != numeros.Count` se cumple. |
| [18](ej4.cs#L18) | Guarda `numeros[iter] * 2` en `numeros[iter]`. |
| [19](ej4.cs#L19) | Incrementa `iter` en una unidad. |
| [21](ej4.cs#L21) | Imprime `"Numeros multiplicados por dos:"`. |
| [22](ej4.cs#L22) | Guarda `0` en `iter`. |
| [23](ej4.cs#L23) | Repite el bloque mientras `iter != numeros.Count` se cumple. |
| [25](ej4.cs#L25) | Imprime `$"{numeros[iter]}"`. |
| [26](ej4.cs#L26) | Incrementa `iter` en una unidad. |
| [28](ej4.cs#L28) | Termina aquí la función y devuelve `0`. |

## [ej5.cs](ej5.cs)

Sigue los datos desde el mensaje «Estudiante» hasta «Estudiante con la nota mayor».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/ejemplosAI/ej5.cpp).

**Prueba:** comparación con C++. Entrada: `10 ↵ Ana Ruiz ↵ 80 ↵ 20 ↵ Luis Paz ↵ 60 ↵ 30 ↵ Sol Gil ↵ 100`.

<a id="ej5-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ej5.cs#L2) | Habilita los tipos de `System`. |
| [3](ej5.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [5](ej5.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](ej5.cs#L7) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](ej5.cs#L9) | Guarda `""` en `matricula`. |
| [10](ej5.cs#L10) | Guarda `""` en `nombre`. |
| [11](ej5.cs#L11) | Guarda `0` en `nota`. |
| [12](ej5.cs#L12) | Al llamar a `Copiar`, evalúa `(Estudiante)MemberwiseClone()`. |

<a id="ej5-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](ej5.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](ej5.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](ej5.cs#L18) | Guarda `new()` en `estudiantes`. |
| [19](ej5.cs#L19) | Guarda `new()` en `estudiante`. |
| [20](ej5.cs#L20) | Guarda `3` en `CANTIDAD`. |
| [21](ej5.cs#L21) | Guarda `0` en `i`. |
| [22](ej5.cs#L22) | Guarda `0` en `posicionMayor`. |
| [23](ej5.cs#L23) | Guarda `0` en `i`. |
| [24](ej5.cs#L24) | Repite el bloque mientras `i < CANTIDAD` se cumple. |
| [26](ej5.cs#L26) | Imprime `$"\nEstudiante {i + 1}"`. |
| [27](ej5.cs#L27) | Muestra sin cambiar de línea `"Matricula: "`. |
| [28](ej5.cs#L28) | Lee una línea completa para `estudiante.matricula`. |
| [29](ej5.cs#L29) | Muestra sin cambiar de línea `"Nombre: "`. |
| [30](ej5.cs#L30) | Lee una línea completa para `estudiante.nombre`. |
| [31](ej5.cs#L31) | Muestra sin cambiar de línea `"Nota: "`. |
| [32](ej5.cs#L32) | Lee el siguiente dato y lo convierte a número para `estudiante.nota`. |
| [33](ej5.cs#L33) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [34](ej5.cs#L34) | Ejecuta `estudiantes.Add(estudiante.Copiar())` con los valores disponibles en este punto. |
| [35](ej5.cs#L35) | Incrementa `i` en una unidad. |
| [37](ej5.cs#L37) | Imprime `"\nMatricula \| Nombre \| Nota"`. |
| [38](ej5.cs#L38) | Guarda `0` en `i`. |
| [39](ej5.cs#L39) | Repite el bloque mientras `i < estudiantes.Count` se cumple. |
| [41](ej5.cs#L41) | Imprime `$"{estudiantes[i].matricula} \| {estudiantes[i].nombre} \| {estudiantes[i].nota:g6}"`. |
| [42](ej5.cs#L42) | Toma esta rama si `estudiantes[i].nota > estudiantes[posicionMayor].nota` se cumple. |
| [44](ej5.cs#L44) | Guarda `i` en `posicionMayor`. |
| [46](ej5.cs#L46) | Incrementa `i` en una unidad. |
| [48](ej5.cs#L48) | Imprime `"\nEstudiante con la nota mayor:"`. |
| [49](ej5.cs#L49) | Imprime `$"{estudiantes[posicionMayor].nombre}"`. |
| [50](ej5.cs#L50) | Imprime `$"Nota: {estudiantes[posicionMayor].nota:g6}"`. |
| [51](ej5.cs#L51) | Termina aquí la función y devuelve `0`. |

Líneas [54–64](ej5.cs#L54): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [ej6.cs](ej6.cs)

Sigue los datos desde el mensaje «Valor de fila» hasta «| Suma».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea4.0/Ejemplos/ejemplosAI/ej6.cpp).

**Prueba:** comparación con C++. Entrada: `1 2 3 4 5 6`.

<a id="ej6-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ej6.cs#L2) | Habilita los tipos de `System`. |
| [3](ej6.cs#L3) | Habilita los tipos de `System.Linq`. |
| [5](ej6.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej6-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](ej6.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](ej6.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](ej6.cs#L10) | Guarda `2` en `FILAS`. |
| [11](ej6.cs#L11) | Guarda `3` en `COLUMNAS`. |
| [12](ej6.cs#L12) | Guarda `Enumerable.Range(0, FILAS).Select(_ => new double[COLUMNAS]).ToArray()` en `tabla`. |
| [13](ej6.cs#L13) | Guarda `0` en `sumaFila`. |
| [14](ej6.cs#L14) | Guarda `0` en `fila`. |
| [15](ej6.cs#L15) | Guarda `0` en `columna`. |
| [16](ej6.cs#L16) | Guarda `0` en `fila`. |
| [17](ej6.cs#L17) | Repite el bloque mientras `fila < FILAS` se cumple. |
| [19](ej6.cs#L19) | Guarda `0` en `columna`. |
| [20](ej6.cs#L20) | Repite el bloque mientras `columna < COLUMNAS` se cumple. |
| [22](ej6.cs#L22) | Muestra sin cambiar de línea `$"Valor de fila {fila + 1}, columna {columna + 1}: "`. |
| [23](ej6.cs#L23) | Lee el siguiente dato y lo convierte a número para `tabla[fila][columna]`. |
| [24](ej6.cs#L24) | Incrementa `columna` en una unidad. |
| [26](ej6.cs#L26) | Incrementa `fila` en una unidad. |
| [28](ej6.cs#L28) | Imprime `"\nTabla y suma de cada fila:"`. |
| [29](ej6.cs#L29) | Guarda `0` en `fila`. |
| [30](ej6.cs#L30) | Repite el bloque mientras `fila < FILAS` se cumple. |
| [32](ej6.cs#L32) | Guarda `0` en `sumaFila`. |
| [33](ej6.cs#L33) | Guarda `0` en `columna`. |
| [34](ej6.cs#L34) | Repite el bloque mientras `columna < COLUMNAS` se cumple. |
| [36](ej6.cs#L36) | Muestra sin cambiar de línea `$"{tabla[fila][columna]:g6} "`. |
| [37](ej6.cs#L37) | Añade al valor anterior de `sumaFila` la expresión `tabla[fila][columna]`. |
| [38](ej6.cs#L38) | Incrementa `columna` en una unidad. |
| [40](ej6.cs#L40) | Imprime `$"\| Suma: {sumaFila:g6}"`. |
| [41](ej6.cs#L41) | Incrementa `fila` en una unidad. |
| [43](ej6.cs#L43) | Termina aquí la función y devuelve `0`. |

Líneas [46–56](ej6.cs#L46): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).
