# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Ej1.cs](Ej1.cs)

Sigue los datos desde el mensaje «Valor de numero» hasta «Direccion de numero». Las ubicaciones se muestran como etiquetas de variable e índice.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej1.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ej1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej1.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej1.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej1-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej1.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Ej1.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Ej1.cs#L9) | Guarda `new int[] { 25 }` en `numero`. |
| [10](Ej1.cs#L10) | Imprime `$"Valor de numero: {numero[0]}"`. |
| [11](Ej1.cs#L11) | Imprime `$"Direccion de numero: numero[{0}]"`. |
| [12](Ej1.cs#L12) | Termina aquí la función y devuelve `0`. |

## [Ej10.cs](Ej10.cs)

Sigue los datos desde el mensaje «Nombre» hasta «Estado: Reprobado».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej10.cpp).

**Prueba:** comparación con C++. Entrada: `Ana 18 75`.

Líneas [1–12](Ej10.cs#L1): `// Sigue los datos desde el mensaje «Nombre» hasta «Estado: Reprobado».`. Las instrucciones se repiten en [Ej8.cs, desde la línea 1](../../../Tarea5.0/Ejemplos/EjemplosAI/Ej8.cs#L1); [leer la explicación línea por línea](../../../Tarea5.0/Ejemplos/EjemplosAI/EXPLICACIONES.md#ej8-l1).

<a id="ej10-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](Ej10.cs#L13) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](Ej10.cs#L15) | Fija el punto como separador decimal en la lectura y la impresión. |
| [16](Ej10.cs#L16) | Guarda `new Estudiante[] { new Estudiante() }` en `alumno`. |
| [18](Ej10.cs#L18) | Guarda `alumno` en `ptr`. |
| [20](Ej10.cs#L20) | Muestra sin cambiar de línea `"Nombre: "`. |
| [21](Ej10.cs#L21) | Lee el siguiente dato para `ptr[0].nombre`. |
| [22](Ej10.cs#L22) | Muestra sin cambiar de línea `"Edad: "`. |
| [23](Ej10.cs#L23) | Lee el siguiente dato y lo convierte a número para `ptr[0].edad`. |
| [24](Ej10.cs#L24) | Muestra sin cambiar de línea `"Nota: "`. |
| [25](Ej10.cs#L25) | Lee el siguiente dato y lo convierte a número para `ptr[0].nota`. |
| [27](Ej10.cs#L27) | Imprime `"\nDATOS DEL ESTUDIANTE"`. |
| [28](Ej10.cs#L28) | Imprime `$"Nombre: {ptr[0].nombre}"`. |
| [29](Ej10.cs#L29) | Imprime `$"Edad: {ptr[0].edad}"`. |
| [30](Ej10.cs#L30) | Imprime `$"Nota: {ptr[0].nota:g6}"`. |
| [32](Ej10.cs#L32) | Toma esta rama si `ptr[0].nota >= 70` se cumple. |
| [34](Ej10.cs#L34) | Imprime `"Estado: Aprobado"`. |
| [36](Ej10.cs#L36) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [38](Ej10.cs#L38) | Imprime `"Estado: Reprobado"`. |
| [40](Ej10.cs#L40) | Termina aquí la función y devuelve `0`. |

Líneas [43–53](Ej10.cs#L43): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Ej2.cs](Ej2.cs)

Sigue los datos desde el mensaje «Direccion de edad» hasta «Valor apuntado por ptr». Las ubicaciones se muestran como etiquetas de variable e índice.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej2.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="ej2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej2.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej2.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej2-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej2.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Ej2.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Ej2.cs#L9) | Guarda `new int[] { 20 }` en `edad`. |
| [10](Ej2.cs#L10) | Guarda `edad` en `ptr`. |
| [11](Ej2.cs#L11) | Imprime `$"Edad: {edad[0]}"`. |
| [12](Ej2.cs#L12) | Imprime `$"Direccion de edad: edad[{0}]"`. |
| [13](Ej2.cs#L13) | Imprime `$"Contenido de ptr: edad[{0}]"`. |
| [14](Ej2.cs#L14) | Imprime `$"Valor apuntado por ptr: {ptr[0]}"`. |
| [15](Ej2.cs#L15) | Termina aquí la función y devuelve `0`. |

## [Ej3.cs](Ej3.cs)

Sigue los datos desde el mensaje «Valor original» hasta «Valor final».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej3.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="ej3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej3.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej3.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej3-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej3.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Ej3.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Ej3.cs#L9) | Guarda `new int[] { 10 }` en `numero`. |
| [10](Ej3.cs#L10) | Guarda `numero` en `ptr`. |
| [11](Ej3.cs#L11) | Imprime `$"Valor original: {numero[0]}"`. |
| [12](Ej3.cs#L12) | Guarda `50` en `ptr[0]`. |
| [13](Ej3.cs#L13) | Imprime `$"Nuevo valor: {numero[0]}"`. |
| [14](Ej3.cs#L14) | Añade al valor anterior de `ptr[0]` la expresión `10`. |
| [15](Ej3.cs#L15) | Imprime `$"Valor final: {numero[0]}"`. |
| [16](Ej3.cs#L16) | Termina aquí la función y devuelve `0`. |

## [Ej4.cs](Ej4.cs)

Sigue los datos desde el mensaje «NUMEROS DEL ARREGLO».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej4.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="ej4-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej4.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej4.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej4-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej4.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Ej4.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Ej4.cs#L9) | Guarda `{ 10, 20, 30, 40, 50 }` en `numeros`. |
| [10](Ej4.cs#L10) | Guarda `numeros` en `ptr`. |
| [11](Ej4.cs#L11) | Imprime `"NUMEROS DEL ARREGLO"`. |
| [12](Ej4.cs#L12) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 5; i++`. |
| [14](Ej4.cs#L14) | Imprime `$"{ptr[i]}"`. |
| [16](Ej4.cs#L16) | Termina aquí la función y devuelve `0`. |

## [Ej5.cs](Ej5.cs)

Sigue los datos desde el mensaje «Primer valor» hasta «Arreglo completo».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej5.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="ej5-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej5.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej5.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej5-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej5.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Ej5.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Ej5.cs#L9) | Guarda `{ 10, 20, 30 }` en `numeros`. |
| [10](Ej5.cs#L10) | Guarda `numeros` en `ptr`. |
| [11](Ej5.cs#L11) | Guarda `0` en `indicePtr`. |
| [12](Ej5.cs#L12) | Imprime `$"Primer valor: {ptr[indicePtr]}"`. |
| [14](Ej5.cs#L14) | Incrementa `indicePtr` en una unidad. |
| [15](Ej5.cs#L15) | Imprime `$"Segundo valor: {ptr[indicePtr]}"`. |
| [17](Ej5.cs#L17) | Incrementa `ptr[indicePtr]` en una unidad. |
| [18](Ej5.cs#L18) | Imprime `$"Segundo valor aumentado: {ptr[indicePtr]}"`. |
| [19](Ej5.cs#L19) | Imprime `"Arreglo completo: "`. |
| [20](Ej5.cs#L20) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 3; i++`. |
| [22](Ej5.cs#L22) | Muestra sin cambiar de línea `$"{numeros[i]} "`. |
| [24](Ej5.cs#L24) | Termina la línea de salida. |
| [25](Ej5.cs#L25) | Termina aquí la función y devuelve `0`. |

## [Ej6.cs](Ej6.cs)

Sigue duplicarNumero en el programa y observa la salida «Introduzca un numero».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej6.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="ej6-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej6.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej6.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej6-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej6.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Ej6.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Ej6.cs#L9) | Guarda `new int[] { 0 }` en `valor`. |
| [10](Ej6.cs#L10) | Muestra sin cambiar de línea `"Introduzca un numero: "`. |
| [11](Ej6.cs#L11) | Lee el siguiente dato y lo convierte a número para `valor[0]`. |
| [12](Ej6.cs#L12) | Imprime `$"Antes: {valor[0]}"`. |
| [13](Ej6.cs#L13) | Ejecuta `duplicarNumero(valor)` con los valores disponibles en este punto. |
| [14](Ej6.cs#L14) | Imprime `$"Despues: {valor[0]}"`. |
| [15](Ej6.cs#L15) | Termina aquí la función y devuelve `0`. |

<a id="ej6-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](Ej6.cs#L18) | Define `duplicarNumero` con los parámetros `int[] numero`. El cuerpo se ejecuta al invocarla. |
| [20](Ej6.cs#L20) | Guarda `numero[0] * 2` en `numero[0]`. |

Líneas [23–33](Ej6.cs#L23): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Ej7.cs](Ej7.cs)

Sigue intercambiar en el programa y observa la salida «ANTES DEL INTERCAMBIO».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej7.cpp).

**Prueba:** comparación con C++. Entrada: `4 2 6 4 9 3 8 7 6 5 4 3 2 1`.

<a id="ej7-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej7.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej7.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej7-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej7.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Ej7.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Ej7.cs#L9) | Guarda `new int[] { 10 }` en `numero1`. |
| [10](Ej7.cs#L10) | Guarda `new int[] { 20 }` en `numero2`. |
| [11](Ej7.cs#L11) | Imprime `"ANTES DEL INTERCAMBIO"`. |
| [12](Ej7.cs#L12) | Imprime `$"Numero 1: {numero1[0]}"`. |
| [13](Ej7.cs#L13) | Imprime `$"Numero 2: {numero2[0]}"`. |
| [14](Ej7.cs#L14) | Ejecuta `intercambiar(numero1, numero2)` con los valores disponibles en este punto. |
| [15](Ej7.cs#L15) | Imprime `"\nDESPUES DEL INTERCAMBIO"`. |
| [16](Ej7.cs#L16) | Imprime `$"Numero 1: {numero1[0]}"`. |
| [17](Ej7.cs#L17) | Imprime `$"Numero 2: {numero2[0]}"`. |
| [18](Ej7.cs#L18) | Termina aquí la función y devuelve `0`. |

<a id="ej7-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](Ej7.cs#L21) | Define `intercambiar` con los parámetros `int[] a, int[] b`. El cuerpo se ejecuta al invocarla. |
| [23](Ej7.cs#L23) | Guarda `0` en `temporal`. |
| [24](Ej7.cs#L24) | Guarda `a[0]` en `temporal`. |
| [25](Ej7.cs#L25) | Guarda `b[0]` en `a[0]`. |
| [26](Ej7.cs#L26) | Guarda `temporal` en `b[0]`. |

## [Ej8.cs](Ej8.cs)

Sigue los datos desde el mensaje «Valor almacenado» hasta «Nuevo valor».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej8.cpp).

**Prueba:** comparación con C++. Entrada: `9`.

<a id="ej8-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej8.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej8.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej8-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej8.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Ej8.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Ej8.cs#L9) | Guarda `Array.Empty<int>()` en `numero`. |
| [11](Ej8.cs#L11) | Guarda `new int[1]` en `numero`. |
| [13](Ej8.cs#L13) | Guarda `100` en `numero[0]`. |
| [14](Ej8.cs#L14) | Imprime `$"Valor almacenado: {numero[0]}"`. |
| [16](Ej8.cs#L16) | Guarda `250` en `numero[0]`. |
| [17](Ej8.cs#L17) | Imprime `$"Nuevo valor: {numero[0]}"`. |
| [20](Ej8.cs#L20) | Guarda `Array.Empty<int>()` en `numero`. |
| [21](Ej8.cs#L21) | Termina aquí la función y devuelve `0`. |

## [Ej9.cs](Ej9.cs)

Sigue calcularPromedio en el programa y observa la salida «Cuantos estudiantes desea registrar?».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Ej9.cpp).

**Prueba:** comparación con C++. Entrada: `3 90 80 70`.

<a id="ej9-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Ej9.cs#L2) | Habilita los tipos de `System`. |
| [4](Ej9.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="ej9-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Ej9.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Ej9.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Ej9.cs#L9) | Guarda `0` en `cantidad`. |
| [10](Ej9.cs#L10) | Guarda `0` en `promedio`. |
| [11](Ej9.cs#L11) | Guarda `Array.Empty<double>()` en `notas`. |
| [12](Ej9.cs#L12) | Muestra sin cambiar de línea `"Cuantos estudiantes desea registrar? "`. |
| [13](Ej9.cs#L13) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [14](Ej9.cs#L14) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [16](Ej9.cs#L16) | Muestra sin cambiar de línea `"Cantidad invalida: "`. |
| [17](Ej9.cs#L17) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [20](Ej9.cs#L20) | Guarda `new double[cantidad]` en `notas`. |
| [22](Ej9.cs#L22) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [24](Ej9.cs#L24) | Muestra sin cambiar de línea `$"Introduzca la nota {i + 1}: "`. |
| [25](Ej9.cs#L25) | Lee el siguiente dato y lo convierte a número para `notas[i]`. |
| [28](Ej9.cs#L28) | Guarda `calcularPromedio(notas, cantidad)` en `promedio`. |
| [29](Ej9.cs#L29) | Imprime `$"\nPromedio general: {promedio:F2}"`. |
| [32](Ej9.cs#L32) | Guarda `Array.Empty<double>()` en `notas`. |
| [33](Ej9.cs#L33) | Termina aquí la función y devuelve `0`. |

<a id="ej9-l36"></a>

| Línea | Qué hace |
|---:|---|
| [36](Ej9.cs#L36) | Define `calcularPromedio` con los parámetros `double[] notas, int cantidad`. El cuerpo se ejecuta al invocarla. |
| [38](Ej9.cs#L38) | Guarda `0` en `suma`. |
| [39](Ej9.cs#L39) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [41](Ej9.cs#L41) | Añade al valor anterior de `suma` la expresión `notas[i]`. |
| [43](Ej9.cs#L43) | Termina aquí la función y devuelve `suma / cantidad`. |

Líneas [46–56](Ej9.cs#L46): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).
