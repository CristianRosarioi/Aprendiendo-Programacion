# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [tarea1.cs](tarea1.cs)

Sigue los datos desde el mensaje «Ingrese un texto» hasta «Alfanumericos (letras y digitos)».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/tarea1.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz 123!`.

<a id="tarea1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](tarea1.cs#L2) | Habilita los tipos de `System`. |
| [4](tarea1.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](tarea1.cs#L6) | Guarda `""` en `texto`. |
| [7](tarea1.cs#L7) | Guarda `0` en `mayusculas`. |
| [8](tarea1.cs#L8) | Guarda `0` en `minusculas`. |
| [9](tarea1.cs#L9) | Guarda `0` en `digitos`. |
| [10](tarea1.cs#L10) | Guarda `0` en `puntuacion`. |
| [11](tarea1.cs#L11) | Guarda `0` en `alfanumericos`. |
| [12](tarea1.cs#L12) | Guarda `0` en `i`. |
| [13](tarea1.cs#L13) | Guarda `'\0'` en `caracter`. |

<a id="tarea1-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](tarea1.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](tarea1.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](tarea1.cs#L18) | Muestra sin cambiar de línea `"Ingrese un texto: "`. |
| [19](tarea1.cs#L19) | Lee una línea completa para `texto`. |
| [20](tarea1.cs#L20) | Guarda `0` en `i`. |
| [21](tarea1.cs#L21) | Repite el bloque mientras `i < texto.Length` se cumple. |
| [23](tarea1.cs#L23) | Guarda `texto[i]` en `caracter`. |
| [24](tarea1.cs#L24) | Toma esta rama si `char.IsUpper(caracter)` se cumple. |
| [26](tarea1.cs#L26) | Incrementa `mayusculas` en una unidad. |
| [28](tarea1.cs#L28) | Toma esta rama si `char.IsLower(caracter)` se cumple. |
| [30](tarea1.cs#L30) | Incrementa `minusculas` en una unidad. |
| [32](tarea1.cs#L32) | Toma esta rama si `char.IsAsciiDigit(caracter)` se cumple. |
| [34](tarea1.cs#L34) | Incrementa `digitos` en una unidad. |
| [36](tarea1.cs#L36) | Toma esta rama si `(!char.IsAsciiLetterOrDigit(caracter) && !char.IsWhiteSpace(caracter) && !char.IsControl(caracter))` se cumple. |
| [38](tarea1.cs#L38) | Incrementa `puntuacion` en una unidad. |
| [40](tarea1.cs#L40) | Toma esta rama si `char.IsAsciiLetterOrDigit(caracter)` se cumple. |
| [42](tarea1.cs#L42) | Incrementa `alfanumericos` en una unidad. |
| [44](tarea1.cs#L44) | Incrementa `i` en una unidad. |
| [46](tarea1.cs#L46) | Imprime `$"Mayusculas: {mayusculas}"`. |
| [47](tarea1.cs#L47) | Imprime `$"Minusculas: {minusculas}"`. |
| [48](tarea1.cs#L48) | Imprime `$"Digitos: {digitos}"`. |
| [49](tarea1.cs#L49) | Imprime `$"Signos de puntuacion: {puntuacion}"`. |
| [50](tarea1.cs#L50) | Imprime `$"Alfanumericos (letras y digitos): {alfanumericos}"`. |
| [51](tarea1.cs#L51) | Termina aquí la función y devuelve `0`. |

## [tarea2.cs](tarea2.cs)

Sigue los datos desde el mensaje «Ingrese su nombre y apellido».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/tarea2.cpp).

**Prueba:** comparación con C++. Entrada: `Ana Ruiz`.

<a id="tarea2-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](tarea2.cs#L2) | Habilita los tipos de `System`. |
| [4](tarea2.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](tarea2.cs#L6) | Guarda `""` en `nombreCompleto`. |
| [7](tarea2.cs#L7) | Guarda `0` en `letra`. |

<a id="tarea2-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](tarea2.cs#L9) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [11](tarea2.cs#L11) | Fija el punto como separador decimal en la lectura y la impresión. |
| [12](tarea2.cs#L12) | Muestra sin cambiar de línea `"Ingrese su nombre y apellido: "`. |
| [13](tarea2.cs#L13) | Lee una línea completa para `nombreCompleto`. |
| [14](tarea2.cs#L14) | Guarda `0` en `letra`. |
| [15](tarea2.cs#L15) | Repite el bloque mientras `letra != nombreCompleto.Length` se cumple. |
| [17](tarea2.cs#L17) | Imprime `$"{nombreCompleto[letra]}"`. |
| [18](tarea2.cs#L18) | Incrementa `letra` en una unidad. |
| [20](tarea2.cs#L20) | Termina aquí la función y devuelve `0`. |

## [tarea3.cs](tarea3.cs)

Sigue los datos desde el mensaje «Numero de factura» hasta «Monto neto».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/tarea3.cpp).

**Prueba:** comparación con C++. Entrada: `10 ↵ Ana Ruiz ↵ 01/01/2025 ↵ 125.50`.

<a id="tarea3-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](tarea3.cs#L2) | Habilita los tipos de `System`. |
| [4](tarea3.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](tarea3.cs#L6) | Define `class Factura`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](tarea3.cs#L8) | Guarda `0` en `factNumero`. |
| [9](tarea3.cs#L9) | Guarda `""` en `factCliente`. |
| [10](tarea3.cs#L10) | Guarda `""` en `factFecha`. |
| [11](tarea3.cs#L11) | Guarda `0` en `factMonto`. |
| [12](tarea3.cs#L12) | Guarda `0` en `factDescuento`. |
| [13](tarea3.cs#L13) | Guarda `0` en `factNeto`. |
| [16](tarea3.cs#L16) | Guarda `new()` en `factura`. |

<a id="tarea3-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](tarea3.cs#L18) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [20](tarea3.cs#L20) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](tarea3.cs#L21) | Muestra sin cambiar de línea `"Numero de factura: "`. |
| [22](tarea3.cs#L22) | Lee el siguiente dato y lo convierte a número para `factura.factNumero`. |
| [23](tarea3.cs#L23) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [24](tarea3.cs#L24) | Muestra sin cambiar de línea `"Cliente: "`. |
| [25](tarea3.cs#L25) | Lee una línea completa para `factura.factCliente`. |
| [26](tarea3.cs#L26) | Muestra sin cambiar de línea `"Fecha: "`. |
| [27](tarea3.cs#L27) | Lee una línea completa para `factura.factFecha`. |
| [28](tarea3.cs#L28) | Muestra sin cambiar de línea `"Monto bruto: "`. |
| [29](tarea3.cs#L29) | Lee el siguiente dato y lo convierte a número para `factura.factMonto`. |
| [30](tarea3.cs#L30) | Toma esta rama si `factura.factMonto >= 50000` se cumple. |
| [32](tarea3.cs#L32) | Guarda `factura.factMonto * 0.14` en `factura.factDescuento`. |
| [34](tarea3.cs#L34) | Toma esta rama si `if (factura.factMonto >= 30000)` se cumple. |
| [36](tarea3.cs#L36) | Guarda `factura.factMonto * 0.10` en `factura.factDescuento`. |
| [38](tarea3.cs#L38) | Toma esta rama si `if (factura.factMonto >= 20000)` se cumple. |
| [40](tarea3.cs#L40) | Guarda `factura.factMonto * 0.07` en `factura.factDescuento`. |
| [42](tarea3.cs#L42) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [44](tarea3.cs#L44) | Guarda `0` en `factura.factDescuento`. |
| [46](tarea3.cs#L46) | Guarda `factura.factMonto - factura.factDescuento` en `factura.factNeto`. |
| [47](tarea3.cs#L47) | Imprime `"\nDatos de la factura:"`. |
| [48](tarea3.cs#L48) | Imprime `$"Numero: {factura.factNumero}"`. |
| [49](tarea3.cs#L49) | Imprime `$"Cliente: {factura.factCliente}"`. |
| [50](tarea3.cs#L50) | Imprime `$"Fecha: {factura.factFecha}"`. |
| [51](tarea3.cs#L51) | Imprime `$"Monto bruto: {factura.factMonto:F2}"`. |
| [52](tarea3.cs#L52) | Imprime `$"Descuento: {factura.factDescuento:F2}"`. |
| [53](tarea3.cs#L53) | Imprime `$"Monto neto: {factura.factNeto:F2}"`. |
| [54](tarea3.cs#L54) | Termina aquí la función y devuelve `0`. |

Líneas [57–67](tarea3.cs#L57): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

## [tareaenaula.cs](tareaenaula.cs)

Sigue los datos desde el mensaje «Cuantos anos tienes?» hasta «Sabias que tu nombre tiene».
[Fuente de referencia](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/tareaenaula.cpp).

**Prueba:** comparación con C++. Entrada: `21 ↵ Ana ↵ F`.

<a id="tareaenaula-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](tareaenaula.cs#L2) | Habilita los tipos de `System`. |
| [4](tareaenaula.cs#L4) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [6](tareaenaula.cs#L6) | Guarda `0` en `edad`. |
| [7](tareaenaula.cs#L7) | Guarda `""` en `nombre`. |
| [8](tareaenaula.cs#L8) | Guarda `'\0'` en `sexo`. |
| [9](tareaenaula.cs#L9) | Guarda `'\0'` en `vocal`. |
| [10](tareaenaula.cs#L10) | Guarda `'\0'` en `letra`. |
| [11](tareaenaula.cs#L11) | Guarda `0` en `i`. |
| [12](tareaenaula.cs#L12) | Guarda `0` en `cantidad`. |

<a id="tareaenaula-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](tareaenaula.cs#L14) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](tareaenaula.cs#L16) | Fija el punto como separador decimal en la lectura y la impresión. |
| [17](tareaenaula.cs#L17) | Muestra sin cambiar de línea `"Cuantos anos tienes? "`. |
| [18](tareaenaula.cs#L18) | Lee el siguiente dato y lo convierte a número para `edad`. |
| [19](tareaenaula.cs#L19) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [20](tareaenaula.cs#L20) | Muestra sin cambiar de línea `"Cual es tu nombre completo? "`. |
| [21](tareaenaula.cs#L21) | Lee una línea completa para `nombre`. |
| [22](tareaenaula.cs#L22) | Muestra sin cambiar de línea `"Cual es tu sexo? [F o M] "`. |
| [23](tareaenaula.cs#L23) | Guarda `LeerLetra()` en `sexo`. |
| [24](tareaenaula.cs#L24) | Toma esta rama si `(sexo == 'F') \|\| (sexo == 'f')` se cumple. |
| [26](tareaenaula.cs#L26) | Toma esta rama si `edad >= 18` se cumple. |
| [28](tareaenaula.cs#L28) | Guarda `'i'` en `vocal`. |
| [30](tareaenaula.cs#L30) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [32](tareaenaula.cs#L32) | Guarda `'a'` en `vocal`. |
| [35](tareaenaula.cs#L35) | Toma esta rama si `if ((sexo == 'M') \|\| (sexo == 'm'))` se cumple. |
| [37](tareaenaula.cs#L37) | Toma esta rama si `edad >= 18` se cumple. |
| [39](tareaenaula.cs#L39) | Guarda `'e'` en `vocal`. |
| [41](tareaenaula.cs#L41) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [43](tareaenaula.cs#L43) | Guarda `'o'` en `vocal`. |
| [46](tareaenaula.cs#L46) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [48](tareaenaula.cs#L48) | Imprime `"Sexo no valido. Escriba F o M."`. |
| [49](tareaenaula.cs#L49) | Termina aquí la función y devuelve `0`. |
| [51](tareaenaula.cs#L51) | Guarda `0` en `i`. |
| [52](tareaenaula.cs#L52) | Repite el bloque mientras `i < nombre.Length` se cumple. |
| [54](tareaenaula.cs#L54) | Guarda `nombre[i]` en `letra`. |
| [55](tareaenaula.cs#L55) | Toma esta rama si `char.ToLowerInvariant(letra) == vocal` se cumple. |
| [57](tareaenaula.cs#L57) | Incrementa `cantidad` en una unidad. |
| [59](tareaenaula.cs#L59) | Incrementa `i` en una unidad. |
| [61](tareaenaula.cs#L61) | Imprime `$"Sabias que tu nombre tiene {cantidad} letras '{vocal}'?"`. |
| [62](tareaenaula.cs#L62) | Termina aquí la función y devuelve `0`. |

Líneas [65–74](tareaenaula.cs#L65): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="tareaenaula-l75"></a>

| Línea | Qué hace |
|---:|---|
| [75](tareaenaula.cs#L75) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [77](tareaenaula.cs#L77) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [78](tareaenaula.cs#L78) | Termina aquí la función y devuelve `(char)Console.Read()`. |
