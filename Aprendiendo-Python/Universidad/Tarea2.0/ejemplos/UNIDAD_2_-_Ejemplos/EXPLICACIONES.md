# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [u2ej01.py](u2ej01.py)

Sigue los datos desde el mensaje «Soy mayor de edad» hasta «Fin del programa».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej01.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej01-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej01.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u2ej01.py#L3) | Guarda `13` en `edad`. |
| [4](u2ej01.py#L4) | Toma esta rama si `edad >= 18` se cumple. |
| [5](u2ej01.py#L5) | Imprime `"Soy mayor de edad."`. |
| [6](u2ej01.py#L6) | Imprime `"Fin del programa."`. |
| [7](u2ej01.py#L7) | Termina aquí la función y devuelve `0`. |

<a id="u2ej01-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](u2ej01.py#L9) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [10](u2ej01.py#L10) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u2ej02.py](u2ej02.py)

Sigue los datos desde el mensaje «Usted ha ganado un incentivo especial» hasta «Las ventas fuero».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej02.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej02-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej02.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u2ej02.py#L3) | Guarda `325350.00` en `ventas`. |
| [4](u2ej02.py#L4) | Guarda `0` en `incentivo`. |
| [5](u2ej02.py#L5) | Guarda `4` en `TASA_INCENTIVO`. |
| [6](u2ej02.py#L6) | Toma esta rama si `ventas >= 500000.0` se cumple. |
| [7](u2ej02.py#L7) | Guarda `ventas * (TASA_INCENTIVO / 100.0)` en `incentivo`. |
| [8](u2ej02.py#L8) | Imprime `f"Usted ha ganado un incentivo especial.\nEl monto de su incentivo es: {incentivo:.6g}"`. |
| [9](u2ej02.py#L9) | Imprime `f"Las ventas fueron: {ventas:.6g}"`. |
| [10](u2ej02.py#L10) | Termina aquí la función y devuelve `0`. |

<a id="u2ej02-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](u2ej02.py#L12) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [13](u2ej02.py#L13) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u2ej03.py](u2ej03.py)

Sigue los datos desde el mensaje «Velocidad dentro del limite permitido» hasta «ALTO!».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej03.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej03-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej03.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u2ej03.py#L3) | Guarda `130.0` en `velocidad`. |
| [4](u2ej03.py#L4) | Guarda `100.0` en `VELOCIDAD_PERMITIDA`. |
| [5](u2ej03.py#L5) | Toma esta rama si `velocidad <= VELOCIDAD_PERMITIDA` se cumple. |
| [6](u2ej03.py#L6) | Imprime `"Velocidad dentro del limite permitido."`. |
| [7](u2ej03.py#L7) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [8](u2ej03.py#L8) | Muestra sin cambiar de línea `"ALTO!\nDebe corregir su velocidad!\n"`. |
| [9](u2ej03.py#L9) | Termina aquí la función y devuelve `0`. |

<a id="u2ej03-l11"></a>

| Línea | Qué hace |
|---:|---|
| [11](u2ej03.py#L11) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [12](u2ej03.py#L12) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u2ej04.py](u2ej04.py)

Práctica u2ej04: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej04.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej04-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej04.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u2ej04.py#L3) | Guarda `3700` en `velocidad`. |
| [4](u2ej04.py#L4) | Guarda `""` en `mensaje`. |
| [5](u2ej04.py#L5) | Toma esta rama si `velocidad >= 0) and (velocidad < 300` se cumple. |
| [6](u2ej04.py#L6) | Guarda `"Es un Automovil"` en `mensaje`. |
| [7](u2ej04.py#L7) | Toma esta rama si `velocidad >= 300) and (velocidad < 500` se cumple. |
| [8](u2ej04.py#L8) | Guarda `"Es un Helicoptero"` en `mensaje`. |
| [9](u2ej04.py#L9) | Toma esta rama si `velocidad >= 500) and (velocidad < 1200` se cumple. |
| [10](u2ej04.py#L10) | Guarda `"Es un Barco"` en `mensaje`. |
| [11](u2ej04.py#L11) | Toma esta rama si `velocidad >= 1200) and (velocidad < 2000` se cumple. |
| [12](u2ej04.py#L12) | Guarda `"Es un Avion"` en `mensaje`. |
| [13](u2ej04.py#L13) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [14](u2ej04.py#L14) | Guarda `"Waooo! es Superman!!"` en `mensaje`. |
| [15](u2ej04.py#L15) | Imprime `f"{mensaje}"`. |
| [16](u2ej04.py#L16) | Termina aquí la función y devuelve `0`. |

<a id="u2ej04-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](u2ej04.py#L18) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [19](u2ej04.py#L19) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u2ej05.py](u2ej05.py)

Sigue los datos desde el mensaje «Entre un numero» hasta «El numero es».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej05.cpp).

**Prueba:** comparación con C++. Entrada: `-2`.

<a id="u2ej05-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej05.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u2ej05-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u2ej05.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u2ej05.py#L5) | Guarda `0` en `numero`. |
| [6](u2ej05.py#L6) | Guarda `""` en `mensaje`. |
| [7](u2ej05.py#L7) | Muestra sin cambiar de línea `"Entre un numero: "`. |
| [8](u2ej05.py#L8) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [9](u2ej05.py#L9) | Guarda `("Positivo" if (numero > 0) else "Negativo o Cero")` en `mensaje`. |
| [10](u2ej05.py#L10) | Imprime `f"El numero es {mensaje}"`. |
| [11](u2ej05.py#L11) | Termina aquí la función y devuelve `0`. |

<a id="u2ej05-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](u2ej05.py#L13) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](u2ej05.py#L14) | Termina aquí la función y devuelve `next(palabras)`. |
| [16](u2ej05.py#L16) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u2ej05-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](u2ej05.py#L18) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [19](u2ej05.py#L19) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u2ej06.py](u2ej06.py)

Sigue los datos desde el mensaje «Entre un numero» hasta «Negativo o Cero».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej06.cpp).

**Prueba:** comparación con C++. Entrada: `0`.

<a id="u2ej06-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej06.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u2ej06-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u2ej06.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u2ej06.py#L5) | Guarda `0` en `numero`. |
| [6](u2ej06.py#L6) | Muestra sin cambiar de línea `"Entre un numero: "`. |
| [7](u2ej06.py#L7) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [8](u2ej06.py#L8) | Toma esta rama si `numero > 0` se cumple. |
| [9](u2ej06.py#L9) | Muestra sin cambiar de línea `"Positivo"`. |
| [10](u2ej06.py#L10) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [11](u2ej06.py#L11) | Muestra sin cambiar de línea `"Negativo o Cero"`. |
| [12](u2ej06.py#L12) | Termina aquí la función y devuelve `0`. |

<a id="u2ej06-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](u2ej06.py#L14) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](u2ej06.py#L15) | Termina aquí la función y devuelve `next(palabras)`. |
| [17](u2ej06.py#L17) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u2ej06-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](u2ej06.py#L19) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [20](u2ej06.py#L20) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u2ej07.py](u2ej07.py)

Sigue los datos desde el mensaje «Entre el numero del mes [1-12]» hasta «Numero de mes incorrecto».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej07.cpp).

**Prueba:** comparación con C++. Entrada: `2`.

<a id="u2ej07-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej07.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u2ej07-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u2ej07.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u2ej07.py#L5) | Guarda `0` en `mes`. |
| [6](u2ej07.py#L6) | Muestra sin cambiar de línea `"Entre el numero del mes [1-12]: "`. |
| [7](u2ej07.py#L7) | Lee el siguiente dato y lo convierte a número para `mes`. |
| [8](u2ej07.py#L8) | Toma esta rama si `mes == 1 or mes == 3 or mes == 5 or mes == 7 or mes == 8 or mes == 10 or mes == 12` se cumple. |
| [9](u2ej07.py#L9) | Imprime `"Tiene 31 dias."`. |
| [10](u2ej07.py#L10) | Toma esta rama si `mes == 2` se cumple. |
| [11](u2ej07.py#L11) | Imprime `"Tiene 28 dias."`. |
| [12](u2ej07.py#L12) | Toma esta rama si `mes == 4 or mes == 6 or mes == 9 or mes == 11` se cumple. |
| [13](u2ej07.py#L13) | Imprime `"Tiene 30 dias."`. |
| [14](u2ej07.py#L14) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [15](u2ej07.py#L15) | Imprime `"Numero de mes incorrecto."`. |
| [16](u2ej07.py#L16) | Termina aquí la función y devuelve `0`. |

<a id="u2ej07-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](u2ej07.py#L18) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [19](u2ej07.py#L19) | Termina aquí la función y devuelve `next(palabras)`. |
| [21](u2ej07.py#L21) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u2ej07-l23"></a>

| Línea | Qué hace |
|---:|---|
| [23](u2ej07.py#L23) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [24](u2ej07.py#L24) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u2ej08.py](u2ej08.py)

Sigue los datos desde el mensaje «Primavera» hasta «Parametro invalido».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej08.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej08-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej08.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u2ej08.py#L3) | Guarda `3` en `estacion`. |
| [4](u2ej08.py#L4) | Toma esta rama si `estacion == 1` se cumple. |
| [5](u2ej08.py#L5) | Imprime `"Primavera"`. |
| [6](u2ej08.py#L6) | Toma esta rama si `estacion == 2` se cumple. |
| [7](u2ej08.py#L7) | Imprime `"Verano"`. |
| [8](u2ej08.py#L8) | Toma esta rama si `estacion == 3` se cumple. |
| [9](u2ej08.py#L9) | Imprime `"Otono"`. |
| [10](u2ej08.py#L10) | Toma esta rama si `estacion == 4` se cumple. |
| [11](u2ej08.py#L11) | Imprime `"Invierno"`. |
| [12](u2ej08.py#L12) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [13](u2ej08.py#L13) | Imprime `"Parametro invalido."`. |
| [14](u2ej08.py#L14) | Termina aquí la función y devuelve `0`. |

<a id="u2ej08-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](u2ej08.py#L16) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [17](u2ej08.py#L17) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u2ej09.py](u2ej09.py)

Sigue los datos desde el mensaje «contador».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej09.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej09-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej09.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u2ej09.py#L3) | Guarda `10` en `contador`. |
| [4](u2ej09.py#L4) | Repite el bloque mientras `contador > 0` se cumple. |
| [5](u2ej09.py#L5) | Imprime `f"contador = {contador}"`. |
| [6](u2ej09.py#L6) | Resta del valor anterior de `contador` la expresión `1`. |
| [7](u2ej09.py#L7) | Termina aquí la función y devuelve `0`. |

<a id="u2ej09-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](u2ej09.py#L9) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [10](u2ej09.py#L10) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u2ej10.py](u2ej10.py)

Práctica u2ej10: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej10.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej10-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej10.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u2ej10.py#L3) | Guarda `chr(65)` en `letra`. |
| [4](u2ej10.py#L4) | Repite el bloque mientras `ord(letra) < 91` se cumple. |
| [5](u2ej10.py#L5) | Muestra sin cambiar de línea `f"{letra} "`. |
| [6](u2ej10.py#L6) | Guarda `chr(ord(letra) + 1)` en `letra`. |
| [7](u2ej10.py#L7) | Termina la línea de salida. |
| [8](u2ej10.py#L8) | Termina aquí la función y devuelve `0`. |

<a id="u2ej10-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](u2ej10.py#L10) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [11](u2ej10.py#L11) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u2ej11.py](u2ej11.py)

Sigue los datos desde el mensaje «Desea continuar» hasta «Fin del programa».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej11.cpp).

**Prueba:** comparación con C++. Entrada: `s n`.

<a id="u2ej11-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej11.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u2ej11-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u2ej11.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u2ej11.py#L5) | Guarda `""` en `seguir`. |
| [6](u2ej11.py#L6) | Repite el bloque mientras `True` se cumple. |
| [7](u2ej11.py#L7) | Muestra sin cambiar de línea `"Desea continuar: "`. |
| [8](u2ej11.py#L8) | Lee el siguiente dato para `seguir`. |
| [9](u2ej11.py#L9) | Toma esta rama si `not ((seguir == 's') or (seguir == 'S'))` se cumple. |
| [10](u2ej11.py#L10) | Sale del ciclo o de la alternativa actual. |
| [11](u2ej11.py#L11) | Imprime `"Fin del programa."`. |
| [12](u2ej11.py#L12) | Termina aquí la función y devuelve `0`. |
| [15](u2ej11.py#L15) | Guarda `""` en `pendiente`. |

Líneas [17–23](u2ej11.py#L17): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../ExamenFinal/AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l399).

Líneas [24–32](u2ej11.py#L24): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../ExamenFinal/AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l406).

<a id="u2ej11-l33"></a>

| Línea | Qué hace |
|---:|---|
| [33](u2ej11.py#L33) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [34](u2ej11.py#L34) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u2ej12.py](u2ej12.py)

Sigue los datos desde el mensaje «Entre un numero positivo» hasta «Numero introducido».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej12.cpp).

**Prueba:** comparación con C++. Entrada: `-2 7`.

<a id="u2ej12-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej12.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u2ej12-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u2ej12.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u2ej12.py#L5) | Guarda `0` en `numero`. |
| [6](u2ej12.py#L6) | Repite el bloque mientras `True` se cumple. |
| [7](u2ej12.py#L7) | Muestra sin cambiar de línea `"Entre un numero positivo: "`. |
| [8](u2ej12.py#L8) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [9](u2ej12.py#L9) | Toma esta rama si `numero <= 0` se cumple. |
| [10](u2ej12.py#L10) | Muestra sin cambiar de línea `"\nNumero invalido.  Intentelo de nuevo.\n\n"`. |
| [11](u2ej12.py#L11) | Toma esta rama si `not (numero <= 0)` se cumple. |
| [12](u2ej12.py#L12) | Sale del ciclo o de la alternativa actual. |
| [13](u2ej12.py#L13) | Imprime `f"Numero introducido: {numero}"`. |
| [14](u2ej12.py#L14) | Termina aquí la función y devuelve `0`. |

<a id="u2ej12-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](u2ej12.py#L16) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](u2ej12.py#L17) | Termina aquí la función y devuelve `next(palabras)`. |
| [19](u2ej12.py#L19) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u2ej12-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](u2ej12.py#L21) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [22](u2ej12.py#L22) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u2ej13.py](u2ej13.py)

Práctica u2ej13: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej13.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej13-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej13.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u2ej13.py#L3) | Guarda `5` en `tabla`. |
| [4](u2ej13.py#L4) | Recorre `i in range(1, 10 + 1)`; el límite final de `range` queda fuera del recorrido. |
| [5](u2ej13.py#L5) | Imprime `f"5 X {i} = {(5 * i)}"`. |
| [6](u2ej13.py#L6) | Termina aquí la función y devuelve `0`. |

<a id="u2ej13-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](u2ej13.py#L8) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [9](u2ej13.py#L9) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u2ej14.py](u2ej14.py)

Sigue los datos desde el mensaje «Entre un numero» hasta «El factorial de».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej14.cpp).

**Prueba:** comparación con C++. Entrada: `4`.

<a id="u2ej14-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej14.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u2ej14-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u2ej14.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u2ej14.py#L5) | Guarda `0` en `numero`. |
| [6](u2ej14.py#L6) | Guarda `1` en `factorial`. |
| [7](u2ej14.py#L7) | Muestra sin cambiar de línea `"Entre un numero: "`. |
| [8](u2ej14.py#L8) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [9](u2ej14.py#L9) | Recorre `cnt in range(1, numero + 1)`; el límite final de `range` queda fuera del recorrido. |
| [10](u2ej14.py#L10) | Multiplica el valor de `factorial` usando `cnt`. |
| [11](u2ej14.py#L11) | Imprime `f"El factorial de {numero} es: {factorial}"`. |
| [12](u2ej14.py#L12) | Termina aquí la función y devuelve `0`. |

<a id="u2ej14-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](u2ej14.py#L14) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](u2ej14.py#L15) | Termina aquí la función y devuelve `next(palabras)`. |
| [17](u2ej14.py#L17) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u2ej14-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](u2ej14.py#L19) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [20](u2ej14.py#L20) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u2ej15.py](u2ej15.py)

Sigue los datos desde el mensaje «Entre un numero >= cero» hasta «El factorial de».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej15.cpp).

**Prueba:** comparación con C++. Entrada: `-2 4`.

<a id="u2ej15-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej15.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

<a id="u2ej15-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](u2ej15.py#L4) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [5](u2ej15.py#L5) | Guarda `0` en `numero`. |
| [6](u2ej15.py#L6) | Guarda `1` en `factorial`. |
| [7](u2ej15.py#L7) | Repite el bloque mientras `True` se cumple. |
| [8](u2ej15.py#L8) | Muestra sin cambiar de línea `"Entre un numero >= cero: "`. |
| [9](u2ej15.py#L9) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [10](u2ej15.py#L10) | Toma esta rama si `not (numero < 0)` se cumple. |
| [11](u2ej15.py#L11) | Sale del ciclo o de la alternativa actual. |
| [12](u2ej15.py#L12) | Recorre `cnt in range(1, numero + 1)`; el límite final de `range` queda fuera del recorrido. |
| [13](u2ej15.py#L13) | Multiplica el valor de `factorial` usando `cnt`. |
| [14](u2ej15.py#L14) | Imprime `f"El factorial de {numero} es: {factorial}"`. |
| [15](u2ej15.py#L15) | Termina aquí la función y devuelve `0`. |

<a id="u2ej15-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](u2ej15.py#L17) | Define `leer_palabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [18](u2ej15.py#L18) | Termina aquí la función y devuelve `next(palabras)`. |
| [20](u2ej15.py#L20) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |

<a id="u2ej15-l22"></a>

| Línea | Qué hace |
|---:|---|
| [22](u2ej15.py#L22) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [23](u2ej15.py#L23) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u2ej16.py](u2ej16.py)

Sigue los datos desde el mensaje «No tirare papeles en el curso».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej16.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej16-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej16.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u2ej16.py#L3) | Recorre `i in range(0, 500)`; el límite final de `range` queda fuera del recorrido. |
| [4](u2ej16.py#L4) | Muestra sin cambiar de línea `"No tirare papeles en el curso.\n"`. |
| [5](u2ej16.py#L5) | Termina aquí la función y devuelve `0`. |

<a id="u2ej16-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u2ej16.py#L7) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [8](u2ej16.py#L8) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u2ej17.py](u2ej17.py)

Sigue los datos desde el mensaje «Entre la palabra magica (en mayusculas)».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej17.cpp).

**Prueba:** comparación con C++. Entrada: `NO ↵ SESAMO`.

<a id="u2ej17-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej17.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u2ej17.py#L3) | Guarda `""` en `palabra`. |
| [4](u2ej17.py#L4) | Guarda `"SESAMO"` en `PALABRA_MAGICA`. |
| [5](u2ej17.py#L5) | Guarda `0` en `intentos`. |
| [6](u2ej17.py#L6) | Repite el bloque mientras `True` se cumple. |
| [7](u2ej17.py#L7) | Muestra sin cambiar de línea `"Entre la palabra magica (en mayusculas): "`. |
| [8](u2ej17.py#L8) | Lee una línea completa para `palabra`. |
| [9](u2ej17.py#L9) | Añade al valor anterior de `intentos` la expresión `1`. |
| [10](u2ej17.py#L10) | Toma esta rama si `palabra == PALABRA_MAGICA` se cumple. |
| [11](u2ej17.py#L11) | Sale del ciclo o de la alternativa actual. |
| [12](u2ej17.py#L12) | Imprime `f"\nNecesitaste {intentos} para acertar la palabra magica."`. |
| [13](u2ej17.py#L13) | Termina aquí la función y devuelve `0`. |

<a id="u2ej17-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](u2ej17.py#L15) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [16](u2ej17.py#L16) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [u2ej18.py](u2ej18.py)

Sigue los datos desde el mensaje «Contador» hasta «Fin del programa».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea2.0/ejemplos/UNIDAD_2_-_Ejemplos/u2ej18.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u2ej18-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](u2ej18.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](u2ej18.py#L3) | Guarda `0` en `contador`. |
| [4](u2ej18.py#L4) | Guarda `20` en `LIMITE`. |
| [5](u2ej18.py#L5) | Añade al valor anterior de `contador` la expresión `1`. |
| [6](u2ej18.py#L6) | Repite el bloque mientras `contador <= LIMITE` se cumple. |
| [7](u2ej18.py#L7) | Toma esta rama si `contador % 3 == 0` se cumple. |
| [8](u2ej18.py#L8) | Añade al valor anterior de `contador` la expresión `1`. |
| [9](u2ej18.py#L9) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [10](u2ej18.py#L10) | Imprime `f"Contador: {contador}"`. |
| [11](u2ej18.py#L11) | Añade al valor anterior de `contador` la expresión `1`. |
| [12](u2ej18.py#L12) | Imprime `"Fin del programa."`. |
| [13](u2ej18.py#L13) | Termina aquí la función y devuelve `0`. |

<a id="u2ej18-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](u2ej18.py#L15) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [16](u2ej18.py#L16) | Ejecuta el programa principal y entrega su código de salida al sistema. |
