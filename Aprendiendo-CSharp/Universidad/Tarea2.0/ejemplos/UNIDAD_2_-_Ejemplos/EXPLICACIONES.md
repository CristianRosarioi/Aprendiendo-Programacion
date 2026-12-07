# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [u2ej01.cs](u2ej01.cs)

Sigue los datos desde el mensaje «Soy mayor de edad» hasta «Fin del programa».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej01.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej01-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej01.cs#L2) | Habilita los tipos de `System`. |
| [4](u2ej01.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u2ej01-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u2ej01.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u2ej01.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u2ej01.cs#L9) | Guarda `13` en `edad`. |
| [10](u2ej01.cs#L10) | Toma esta rama si `edad >= 18` se cumple. |
| [12](u2ej01.cs#L12) | Imprime `"Soy mayor de edad."`. |
| [14](u2ej01.cs#L14) | Imprime `"Fin del programa."`. |
| [15](u2ej01.cs#L15) | Termina aquí la función y devuelve `0`. |

## [u2ej02.cs](u2ej02.cs)

Sigue los datos desde el mensaje «Usted ha ganado un incentivo especial» hasta «Las ventas fuero».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej02.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej02-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej02.cs#L2) | Habilita los tipos de `System`. |
| [4](u2ej02.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u2ej02-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u2ej02.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u2ej02.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u2ej02.cs#L9) | Guarda `325350.00` en `ventas`. |
| [10](u2ej02.cs#L10) | Guarda `0` en `incentivo`. |
| [11](u2ej02.cs#L11) | Guarda `4` en `TASA_INCENTIVO`. |
| [12](u2ej02.cs#L12) | Toma esta rama si `ventas >= 500000.0` se cumple. |
| [14](u2ej02.cs#L14) | Guarda `ventas * (TASA_INCENTIVO / 100.0)` en `incentivo`. |
| [15](u2ej02.cs#L15) | Imprime `$"Usted ha ganado un incentivo especial.\nEl monto de su incentivo es: {incentivo:g6}"`. |
| [17](u2ej02.cs#L17) | Imprime `$"Las ventas fueron: {ventas:g6}"`. |
| [18](u2ej02.cs#L18) | Termina aquí la función y devuelve `0`. |

## [u2ej03.cs](u2ej03.cs)

Sigue los datos desde el mensaje «Velocidad dentro del limite permitido» hasta «ALTO!».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej03.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej03-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej03.cs#L2) | Habilita los tipos de `System`. |
| [4](u2ej03.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u2ej03-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u2ej03.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u2ej03.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u2ej03.cs#L9) | Guarda `130.0` en `velocidad`. |
| [10](u2ej03.cs#L10) | Guarda `100.0` en `VELOCIDAD_PERMITIDA`. |
| [11](u2ej03.cs#L11) | Toma esta rama si `velocidad <= VELOCIDAD_PERMITIDA` se cumple. |
| [13](u2ej03.cs#L13) | Imprime `"Velocidad dentro del limite permitido."`. |
| [15](u2ej03.cs#L15) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [17](u2ej03.cs#L17) | Muestra sin cambiar de línea `"ALTO!\nDebe corregir su velocidad!\n"`. |
| [19](u2ej03.cs#L19) | Termina aquí la función y devuelve `0`. |

## [u2ej04.cs](u2ej04.cs)

Práctica u2ej04: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej04.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej04-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej04.cs#L2) | Habilita los tipos de `System`. |
| [4](u2ej04.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u2ej04-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u2ej04.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u2ej04.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u2ej04.cs#L9) | Guarda `3700` en `velocidad`. |
| [10](u2ej04.cs#L10) | Guarda `""` en `mensaje`. |
| [11](u2ej04.cs#L11) | Toma esta rama si `(velocidad >= 0) && (velocidad < 300)` se cumple. |
| [13](u2ej04.cs#L13) | Guarda `"Es un Automovil"` en `mensaje`. |
| [15](u2ej04.cs#L15) | Toma esta rama si `if ((velocidad >= 300) && (velocidad < 500))` se cumple. |
| [17](u2ej04.cs#L17) | Guarda `"Es un Helicoptero"` en `mensaje`. |
| [19](u2ej04.cs#L19) | Toma esta rama si `if ((velocidad >= 500) && (velocidad < 1200))` se cumple. |
| [21](u2ej04.cs#L21) | Guarda `"Es un Barco"` en `mensaje`. |
| [23](u2ej04.cs#L23) | Toma esta rama si `if ((velocidad >= 1200) && (velocidad < 2000))` se cumple. |
| [25](u2ej04.cs#L25) | Guarda `"Es un Avion"` en `mensaje`. |
| [27](u2ej04.cs#L27) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [29](u2ej04.cs#L29) | Guarda `"Waooo! es Superman!!"` en `mensaje`. |
| [31](u2ej04.cs#L31) | Imprime `$"{mensaje}"`. |
| [32](u2ej04.cs#L32) | Termina aquí la función y devuelve `0`. |

## [u2ej05.cs](u2ej05.cs)

Sigue los datos desde el mensaje «Entre un numero» hasta «El numero es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej05.cpp).

**Prueba:** comparación con C++. Entrada: `-2`.

<a id="u2ej05-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej05.cs#L2) | Habilita los tipos de `System`. |
| [4](u2ej05.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u2ej05-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u2ej05.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u2ej05.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u2ej05.cs#L9) | Guarda `0` en `numero`. |
| [10](u2ej05.cs#L10) | Guarda `""` en `mensaje`. |
| [11](u2ej05.cs#L11) | Muestra sin cambiar de línea `"Entre un numero: "`. |
| [12](u2ej05.cs#L12) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [13](u2ej05.cs#L13) | Guarda `((numero > 0) ? "Positivo" : "Negativo o Cero")` en `mensaje`. |
| [14](u2ej05.cs#L14) | Imprime `$"El numero es {mensaje}"`. |
| [15](u2ej05.cs#L15) | Termina aquí la función y devuelve `0`. |

Líneas [18–28](u2ej05.cs#L18): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u2ej06.cs](u2ej06.cs)

Sigue los datos desde el mensaje «Entre un numero» hasta «Negativo o Cero».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej06.cpp).

**Prueba:** comparación con C++. Entrada: `0`.

<a id="u2ej06-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej06.cs#L2) | Habilita los tipos de `System`. |
| [4](u2ej06.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u2ej06-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u2ej06.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u2ej06.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u2ej06.cs#L9) | Guarda `0` en `numero`. |
| [10](u2ej06.cs#L10) | Muestra sin cambiar de línea `"Entre un numero: "`. |
| [11](u2ej06.cs#L11) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [12](u2ej06.cs#L12) | Toma esta rama si `numero > 0` se cumple. |
| [14](u2ej06.cs#L14) | Muestra sin cambiar de línea `"Positivo"`. |
| [16](u2ej06.cs#L16) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [18](u2ej06.cs#L18) | Muestra sin cambiar de línea `"Negativo o Cero"`. |
| [20](u2ej06.cs#L20) | Termina aquí la función y devuelve `0`. |

Líneas [23–33](u2ej06.cs#L23): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u2ej07.cs](u2ej07.cs)

Sigue los datos desde el mensaje «Entre el numero del mes [1-12]» hasta «Numero de mes incorrecto».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej07.cpp).

**Prueba:** comparación con C++. Entrada: `2`.

<a id="u2ej07-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej07.cs#L2) | Habilita los tipos de `System`. |
| [4](u2ej07.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u2ej07-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u2ej07.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u2ej07.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u2ej07.cs#L9) | Guarda `0` en `mes`. |
| [10](u2ej07.cs#L10) | Muestra sin cambiar de línea `"Entre el numero del mes [1-12]: "`. |
| [11](u2ej07.cs#L11) | Lee el siguiente dato y lo convierte a número para `mes`. |
| [12](u2ej07.cs#L12) | Toma esta rama si `mes == 1 \|\| mes == 3 \|\| mes == 5 \|\| mes == 7 \|\| mes == 8 \|\| mes == 10 \|\| mes == 12` se cumple. |
| [14](u2ej07.cs#L14) | Imprime `"Tiene 31 dias."`. |
| [16](u2ej07.cs#L16) | Toma esta rama si `if (mes == 2)` se cumple. |
| [18](u2ej07.cs#L18) | Imprime `"Tiene 28 dias."`. |
| [20](u2ej07.cs#L20) | Toma esta rama si `if (mes == 4 \|\| mes == 6 \|\| mes == 9 \|\| mes == 11)` se cumple. |
| [22](u2ej07.cs#L22) | Imprime `"Tiene 30 dias."`. |
| [24](u2ej07.cs#L24) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [26](u2ej07.cs#L26) | Imprime `"Numero de mes incorrecto."`. |
| [28](u2ej07.cs#L28) | Termina aquí la función y devuelve `0`. |

Líneas [31–41](u2ej07.cs#L31): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u2ej08.cs](u2ej08.cs)

Sigue los datos desde el mensaje «Primavera» hasta «Parametro invalido».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej08.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej08-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej08.cs#L2) | Habilita los tipos de `System`. |
| [4](u2ej08.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u2ej08-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u2ej08.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u2ej08.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u2ej08.cs#L9) | Guarda `3` en `estacion`. |
| [10](u2ej08.cs#L10) | Toma esta rama si `estacion == 1` se cumple. |
| [12](u2ej08.cs#L12) | Imprime `"Primavera"`. |
| [14](u2ej08.cs#L14) | Toma esta rama si `if (estacion == 2)` se cumple. |
| [16](u2ej08.cs#L16) | Imprime `"Verano"`. |
| [18](u2ej08.cs#L18) | Toma esta rama si `if (estacion == 3)` se cumple. |
| [20](u2ej08.cs#L20) | Imprime `"Otono"`. |
| [22](u2ej08.cs#L22) | Toma esta rama si `if (estacion == 4)` se cumple. |
| [24](u2ej08.cs#L24) | Imprime `"Invierno"`. |
| [26](u2ej08.cs#L26) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [28](u2ej08.cs#L28) | Imprime `"Parametro invalido."`. |
| [30](u2ej08.cs#L30) | Termina aquí la función y devuelve `0`. |

## [u2ej09.cs](u2ej09.cs)

Sigue los datos desde el mensaje «contador».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej09.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej09-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej09.cs#L2) | Habilita los tipos de `System`. |
| [4](u2ej09.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u2ej09-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u2ej09.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u2ej09.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u2ej09.cs#L9) | Guarda `10` en `contador`. |
| [10](u2ej09.cs#L10) | Repite el bloque mientras `contador > 0` se cumple. |
| [12](u2ej09.cs#L12) | Imprime `$"contador = {contador}"`. |
| [13](u2ej09.cs#L13) | Decrementa `contador` en una unidad. |
| [15](u2ej09.cs#L15) | Termina aquí la función y devuelve `0`. |

## [u2ej10.cs](u2ej10.cs)

Práctica u2ej10: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej10.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej10-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej10.cs#L2) | Habilita los tipos de `System`. |
| [4](u2ej10.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u2ej10-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u2ej10.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u2ej10.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u2ej10.cs#L9) | Guarda `(char)(65)` en `letra`. |
| [10](u2ej10.cs#L10) | Repite el bloque mientras `letra < 91` se cumple. |
| [12](u2ej10.cs#L12) | Muestra sin cambiar de línea `$"{letra} "`. |
| [13](u2ej10.cs#L13) | Incrementa `letra` en una unidad. |
| [15](u2ej10.cs#L15) | Termina la línea de salida. |
| [16](u2ej10.cs#L16) | Termina aquí la función y devuelve `0`. |

## [u2ej11.cs](u2ej11.cs)

Sigue los datos desde el mensaje «Desea continuar» hasta «Fin del programa».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej11.cpp).

**Prueba:** comparación con C++. Entrada: `s n`.

<a id="u2ej11-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej11.cs#L2) | Habilita los tipos de `System`. |
| [4](u2ej11.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u2ej11-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u2ej11.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u2ej11.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u2ej11.cs#L9) | Guarda `'\0'` en `seguir`. |
| [10](u2ej11.cs#L10) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [12](u2ej11.cs#L12) | Muestra sin cambiar de línea `"Desea continuar: "`. |
| [13](u2ej11.cs#L13) | Guarda `LeerLetra()` en `seguir`. |
| [15](u2ej11.cs#L15) | Repite el bloque mientras `(seguir == 's') \|\| (seguir == 'S')` se cumple. |
| [16](u2ej11.cs#L16) | Imprime `"Fin del programa."`. |
| [17](u2ej11.cs#L17) | Termina aquí la función y devuelve `0`. |

Líneas [20–29](u2ej11.cs#L20): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="u2ej11-l30"></a>

| Línea | Qué hace |
|---:|---|
| [30](u2ej11.cs#L30) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [32](u2ej11.cs#L32) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [33](u2ej11.cs#L33) | Termina aquí la función y devuelve `(char)Console.Read()`. |

## [u2ej12.cs](u2ej12.cs)

Sigue los datos desde el mensaje «Entre un numero positivo» hasta «Numero introducido».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej12.cpp).

**Prueba:** comparación con C++. Entrada: `-2 7`.

<a id="u2ej12-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej12.cs#L2) | Habilita los tipos de `System`. |
| [4](u2ej12.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u2ej12-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u2ej12.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u2ej12.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u2ej12.cs#L9) | Guarda `0` en `numero`. |
| [10](u2ej12.cs#L10) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [12](u2ej12.cs#L12) | Muestra sin cambiar de línea `"Entre un numero positivo: "`. |
| [13](u2ej12.cs#L13) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [14](u2ej12.cs#L14) | Toma esta rama si `numero <= 0` se cumple. |
| [16](u2ej12.cs#L16) | Muestra sin cambiar de línea `"\nNumero invalido.  Intentelo de nuevo.\n\n"`. |
| [19](u2ej12.cs#L19) | Repite el bloque mientras `numero <= 0` se cumple. |
| [20](u2ej12.cs#L20) | Imprime `$"Numero introducido: {numero}"`. |
| [21](u2ej12.cs#L21) | Termina aquí la función y devuelve `0`. |

Líneas [24–34](u2ej12.cs#L24): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u2ej13.cs](u2ej13.cs)

Práctica u2ej13: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej13.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej13-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej13.cs#L2) | Habilita los tipos de `System`. |
| [4](u2ej13.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u2ej13-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u2ej13.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u2ej13.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u2ej13.cs#L9) | Guarda `5` en `tabla`. |
| [10](u2ej13.cs#L10) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 1; i <= 10; i++`. |
| [12](u2ej13.cs#L12) | Imprime `$"5 X {i} = {(5 * i)}"`. |
| [14](u2ej13.cs#L14) | Termina aquí la función y devuelve `0`. |

## [u2ej14.cs](u2ej14.cs)

Sigue los datos desde el mensaje «Entre un numero» hasta «El factorial de».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej14.cpp).

**Prueba:** comparación con C++. Entrada: `4`.

<a id="u2ej14-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej14.cs#L2) | Habilita los tipos de `System`. |
| [4](u2ej14.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u2ej14-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u2ej14.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u2ej14.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u2ej14.cs#L9) | Guarda `0` en `numero`. |
| [10](u2ej14.cs#L10) | Guarda `1` en `factorial`. |
| [11](u2ej14.cs#L11) | Muestra sin cambiar de línea `"Entre un numero: "`. |
| [12](u2ej14.cs#L12) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [13](u2ej14.cs#L13) | Controla el índice con inicialización, condición de continuación y actualización: `int cnt = 1; cnt <= numero; cnt++`. |
| [15](u2ej14.cs#L15) | Multiplica el valor de `factorial` usando `cnt`. |
| [17](u2ej14.cs#L17) | Imprime `$"El factorial de {numero} es: {factorial}"`. |
| [18](u2ej14.cs#L18) | Termina aquí la función y devuelve `0`. |

Líneas [21–31](u2ej14.cs#L21): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u2ej15.cs](u2ej15.cs)

Sigue los datos desde el mensaje «Entre un numero >= cero» hasta «El factorial de».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej15.cpp).

**Prueba:** comparación con C++. Entrada: `-2 4`.

<a id="u2ej15-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej15.cs#L2) | Habilita los tipos de `System`. |
| [4](u2ej15.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u2ej15-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u2ej15.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u2ej15.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u2ej15.cs#L9) | Guarda `0` en `numero`. |
| [10](u2ej15.cs#L10) | Guarda `1` en `factorial`. |
| [11](u2ej15.cs#L11) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [13](u2ej15.cs#L13) | Muestra sin cambiar de línea `"Entre un numero >= cero: "`. |
| [14](u2ej15.cs#L14) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [16](u2ej15.cs#L16) | Repite el bloque mientras `numero < 0` se cumple. |
| [17](u2ej15.cs#L17) | Controla el índice con inicialización, condición de continuación y actualización: `int cnt = 1; cnt <= numero; cnt++`. |
| [19](u2ej15.cs#L19) | Multiplica el valor de `factorial` usando `cnt`. |
| [21](u2ej15.cs#L21) | Imprime `$"El factorial de {numero} es: {factorial}"`. |
| [22](u2ej15.cs#L22) | Termina aquí la función y devuelve `0`. |

Líneas [25–35](u2ej15.cs#L25): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [u2ej16.cs](u2ej16.cs)

Sigue los datos desde el mensaje «No tirare papeles en el curso».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej16.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej16-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej16.cs#L2) | Habilita los tipos de `System`. |
| [4](u2ej16.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u2ej16-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u2ej16.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u2ej16.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u2ej16.cs#L9) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 500; i++`. |
| [11](u2ej16.cs#L11) | Muestra sin cambiar de línea `"No tirare papeles en el curso.\n"`. |
| [13](u2ej16.cs#L13) | Termina aquí la función y devuelve `0`. |

## [u2ej17.cs](u2ej17.cs)

Sigue los datos desde el mensaje «Entre la palabra magica (en mayusculas)».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej17.cpp).

**Prueba:** comparación con C++. Entrada: `NO ↵ SESAMO`.

<a id="u2ej17-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej17.cs#L2) | Habilita los tipos de `System`. |
| [4](u2ej17.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u2ej17-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u2ej17.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u2ej17.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u2ej17.cs#L9) | Guarda `""` en `palabra`. |
| [10](u2ej17.cs#L10) | Guarda `"SESAMO"` en `PALABRA_MAGICA`. |
| [11](u2ej17.cs#L11) | Guarda `0` en `intentos`. |
| [12](u2ej17.cs#L12) | Repite el bloque mientras `true` se cumple. |
| [14](u2ej17.cs#L14) | Muestra sin cambiar de línea `"Entre la palabra magica (en mayusculas): "`. |
| [15](u2ej17.cs#L15) | Lee una línea completa para `palabra`. |
| [16](u2ej17.cs#L16) | Incrementa `intentos` en una unidad. |
| [17](u2ej17.cs#L17) | Toma esta rama si `palabra == PALABRA_MAGICA` se cumple. |
| [19](u2ej17.cs#L19) | Sale del ciclo o de la alternativa actual. |
| [22](u2ej17.cs#L22) | Imprime `$"\nNecesitaste {intentos} para acertar la palabra magica."`. |
| [23](u2ej17.cs#L23) | Termina aquí la función y devuelve `0`. |

## [u2ej18.cs](u2ej18.cs)

Sigue los datos desde el mensaje «Contador» hasta «Fin del programa».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej18.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej18-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej18.cs#L2) | Habilita los tipos de `System`. |
| [4](u2ej18.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u2ej18-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](u2ej18.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](u2ej18.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](u2ej18.cs#L9) | Guarda `0` en `contador`. |
| [10](u2ej18.cs#L10) | Guarda `20` en `LIMITE`. |
| [11](u2ej18.cs#L11) | Incrementa `contador` en una unidad. |
| [12](u2ej18.cs#L12) | Repite el bloque mientras `contador <= LIMITE` se cumple. |
| [14](u2ej18.cs#L14) | Toma esta rama si `contador % 3 == 0` se cumple. |
| [16](u2ej18.cs#L16) | Incrementa `contador` en una unidad. |
| [17](u2ej18.cs#L17) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [19](u2ej18.cs#L19) | Imprime `$"Contador: {contador}"`. |
| [20](u2ej18.cs#L20) | Incrementa `contador` en una unidad. |
| [22](u2ej18.cs#L22) | Imprime `"Fin del programa."`. |
| [23](u2ej18.cs#L23) | Termina aquí la función y devuelve `0`. |
