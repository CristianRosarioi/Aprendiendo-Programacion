# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [Tarea1.cs](Tarea1.cs)

Sigue los datos desde el mensaje «ingrese el prime numero» hasta «el residuo es».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/Tarea1.cpp).

**Prueba:** comparación con C++. Entrada: `7 3`.

<a id="tarea1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea1.cs#L2) | Habilita los tipos de `System`. |
| [4](Tarea1.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="tarea1-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Tarea1.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Tarea1.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Tarea1.cs#L9) | Guarda `0` en `num1`. |
| [10](Tarea1.cs#L10) | Guarda `0` en `num2`. |
| [11](Tarea1.cs#L11) | Muestra sin cambiar de línea `"ingrese el prime numero: "`. |
| [12](Tarea1.cs#L12) | Lee el siguiente dato y lo convierte a número para `num1`. |
| [13](Tarea1.cs#L13) | Muestra sin cambiar de línea `"ingrese el sefundo numero: "`. |
| [14](Tarea1.cs#L14) | Lee el siguiente dato y lo convierte a número para `num2`. |
| [15](Tarea1.cs#L15) | Imprime `$"la suma es: {num1 + num2}"`. |
| [16](Tarea1.cs#L16) | Imprime `$"la resta es:{num1 - num2}"`. |
| [17](Tarea1.cs#L17) | Imprime `$"la multiplicacion es:{num1 * num2}"`. |
| [18](Tarea1.cs#L18) | Imprime `$"la division es:{num1 / num2}"`. |
| [19](Tarea1.cs#L19) | Imprime `$"el residuo es:{num1 % num2}"`. |
| [20](Tarea1.cs#L20) | Termina aquí la función y devuelve `0`. |

Líneas [23–33](Tarea1.cs#L23): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Tarea2.cs](Tarea2.cs)

Sigue los datos desde el mensaje «Ingrese el primer numero» hasta «El promedio es».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/Tarea2.cpp).

**Prueba:** comparación con C++. Entrada: `5 6 7`.

<a id="tarea2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea2.cs#L2) | Habilita los tipos de `System`. |
| [4](Tarea2.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="tarea2-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Tarea2.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Tarea2.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Tarea2.cs#L9) | Guarda `0` en `num1`. |
| [10](Tarea2.cs#L10) | Guarda `0` en `num2`. |
| [11](Tarea2.cs#L11) | Guarda `0` en `num3`. |
| [12](Tarea2.cs#L12) | Guarda `0` en `promedio`. |
| [13](Tarea2.cs#L13) | Muestra sin cambiar de línea `"Ingrese el primer numero: "`. |
| [14](Tarea2.cs#L14) | Lee el siguiente dato y lo convierte a número para `num1`. |
| [15](Tarea2.cs#L15) | Muestra sin cambiar de línea `"Ingrese el segundo numero: "`. |
| [16](Tarea2.cs#L16) | Lee el siguiente dato y lo convierte a número para `num2`. |
| [17](Tarea2.cs#L17) | Muestra sin cambiar de línea `"Ingrese el tercer numero: "`. |
| [18](Tarea2.cs#L18) | Lee el siguiente dato y lo convierte a número para `num3`. |
| [19](Tarea2.cs#L19) | Guarda `(num1 + num2 + num3) / 3` en `promedio`. |
| [20](Tarea2.cs#L20) | Imprime `$"El promedio es: {promedio:g6}"`. |
| [21](Tarea2.cs#L21) | Termina aquí la función y devuelve `0`. |

Líneas [24–34](Tarea2.cs#L24): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [Tarea3.cs](Tarea3.cs)

Escribir un programa que le solicite al usuario introducir su nombre (utilice una variable tipo char -arreglo de char [30]- para almacenar el valor) y la edad (puede almacenarla en una variable tipo int) e imprima “Hola nombre, usted tiene XX años”, donde nombre representa el dato leído por teclado y XX la edad. Considere que la persona puede tener dos nombres (ver cin.getline() y cin.ignore()).
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea1.0/Tarea3.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz ↵ 21`.

<a id="tarea3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](Tarea3.cs#L2) | Habilita los tipos de `System`. |
| [4](Tarea3.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="tarea3-l6"></a>

| Línea | Qué hace |
|---:|---|
| [6](Tarea3.cs#L6) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [8](Tarea3.cs#L8) | Fija el punto como separador decimal en la lectura y la impresión. |
| [9](Tarea3.cs#L9) | Guarda `""` en `nombre`. |
| [10](Tarea3.cs#L10) | Guarda `0` en `edad`. |
| [11](Tarea3.cs#L11) | Muestra sin cambiar de línea `"Ingrese su nombre: "`. |
| [12](Tarea3.cs#L12) | Lee una línea completa para `nombre`. |
| [13](Tarea3.cs#L13) | Toma esta rama si `(nombre.Length >= 30) nombre = nombre[..(30 - 1)]` se cumple. |
| [15](Tarea3.cs#L15) | Muestra sin cambiar de línea `"Ingrese su edad: "`. |
| [16](Tarea3.cs#L16) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [17](Tarea3.cs#L17) | Imprime `$"Hola {nombre}, usted tiene {edad} años."`. |
| [18](Tarea3.cs#L18) | Termina aquí la función y devuelve `0`. |

Líneas [21–31](Tarea3.cs#L21): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).
