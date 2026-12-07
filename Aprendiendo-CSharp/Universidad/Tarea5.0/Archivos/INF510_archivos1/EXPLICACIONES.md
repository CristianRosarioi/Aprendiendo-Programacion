# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [abescrdir1.cs](abescrdir1.cs)

Sigue los datos desde el mensaje «> Escritura directa sobre registros en el archivo ced.bi» hasta «> OTRO REGISTRO A ESCRIBIR ?, S/N».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cpp).

**Prueba:** comparación con C++. Entrada: `1 11 ↵ Sol ↵ Paz ↵ F N`.

<a id="abescrdir1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](abescrdir1.cs#L2) | Habilita los tipos de `System.IO`. |
| [3](abescrdir1.cs#L3) | Habilita los tipos de `System`. |
| [5](abescrdir1.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](abescrdir1.cs#L7) | Define `class Cedulado`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](abescrdir1.cs#L9) | Guarda `0` en `cedula`. |
| [10](abescrdir1.cs#L10) | Guarda `""` en `nombre`. |
| [11](abescrdir1.cs#L11) | Guarda `""` en `apellido`. |
| [12](abescrdir1.cs#L12) | Guarda `'\0'` en `sexo`. |

<a id="abescrdir1-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](abescrdir1.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](abescrdir1.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](abescrdir1.cs#L18) | Guarda `true` en `lecturaCorrecta`. |
| [19](abescrdir1.cs#L19) | Muestra sin cambiar de línea `$"\n\n=> Escritura directa sobre registros en el archivo ced.bin \n\n\n=> El Tamano del registro es {72} …`. |
| [20](abescrdir1.cs#L20) | Guarda `null` en `flujo`. |
| [21](abescrdir1.cs#L21) | Guarda `AbrirBinario("ced.bin", "r+")` en `flujo`. |
| [22](abescrdir1.cs#L22) | Toma esta rama si `flujo == null` se cumple. |
| [24](abescrdir1.cs#L24) | Muestra sin cambiar de línea `"\n=> El archivo no se pudo abrir, termina ejecucion\n\n "`. |
| [25](abescrdir1.cs#L25) | Ejecuta `Environment.Exit(1)` con los valores disponibles en este punto. |
| [27](abescrdir1.cs#L27) | Guarda `0` en `longarchivo`. |
| [29](abescrdir1.cs#L29) | Ejecuta `flujo!.Seek(0, SeekOrigin.End)` con los valores disponibles en este punto. |
| [33](abescrdir1.cs#L33) | Guarda `flujo!.Position` en `longarchivo`. |
| [34](abescrdir1.cs#L34) | Imprime `$"\n\n=> El  tamano ACTUAL del archivo ES DE : {longarchivo} bytes"`. |
| [35](abescrdir1.cs#L35) | Guarda `new()` en `c`. |
| [36](abescrdir1.cs#L36) | Guarda `'\0'` en `respuesta`. |
| [37](abescrdir1.cs#L37) | Guarda `0` en `numreg`. |
| [38](abescrdir1.cs#L38) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [41](abescrdir1.cs#L41) | Muestra sin cambiar de línea `$"\n\n=> El total actual de registros es de: {longarchivo / 72}\n\n=> Entre el numero del registro a escr…`. |
| [42](abescrdir1.cs#L42) | Guarda `true` en `lecturaCorrecta`. |
| [43](abescrdir1.cs#L43) | Intenta la operación que puede fallar. |
| [45](abescrdir1.cs#L45) | Lee el siguiente dato y lo convierte a número para `numreg`. |
| [47](abescrdir1.cs#L47) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [49](abescrdir1.cs#L49) | Guarda `false` en `lecturaCorrecta`. |
| [52](abescrdir1.cs#L52) | Toma esta rama si `(numreg <= 0) \|\| (!lecturaCorrecta)` se cumple. |
| [54](abescrdir1.cs#L54) | Muestra sin cambiar de línea `"\n\n=> Error en el dato, Termina ejecucion!!\n\n\n=> Pulse una tecla... "`. |
| [55](abescrdir1.cs#L55) | Termina la línea de salida. |
| [56](abescrdir1.cs#L56) | Ejecuta `Environment.Exit(1)` con los valores disponibles en este punto. |
| [58](abescrdir1.cs#L58) | Toma esta rama si `if (numreg > longarchivo / 72)` se cumple. |
| [60](abescrdir1.cs#L60) | Muestra sin cambiar de línea `"\n\n=> Error en el dato, Termina ejecucion!!\n\n\n=> Pulse una tecla... "`. |
| [61](abescrdir1.cs#L61) | Termina la línea de salida. |
| [62](abescrdir1.cs#L62) | Ejecuta `Environment.Exit(1)` con los valores disponibles en este punto. |
| [64](abescrdir1.cs#L64) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [66](abescrdir1.cs#L66) | Muestra sin cambiar de línea `"\n\n=> El registro existe y se procede a capturar\n   los datos para su reescritura o modificacion =>\n\n"`. |
| [69](abescrdir1.cs#L69) | Muestra sin cambiar de línea `" \n=> Entre la cedula del registro a escribir: "`. |
| [70](abescrdir1.cs#L70) | Guarda `true` en `lecturaCorrecta`. |
| [71](abescrdir1.cs#L71) | Intenta la operación que puede fallar. |
| [73](abescrdir1.cs#L73) | Lee el siguiente dato y lo convierte a número para `c.cedula`. |
| [75](abescrdir1.cs#L75) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [77](abescrdir1.cs#L77) | Guarda `false` en `lecturaCorrecta`. |
| [79](abescrdir1.cs#L79) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [80](abescrdir1.cs#L80) | Muestra sin cambiar de línea `"    Nombre : "`. |
| [81](abescrdir1.cs#L81) | Lee una línea completa para `c.nombre`. |
| [82](abescrdir1.cs#L82) | Toma esta rama si `(c.nombre.Length >= 30) c.nombre = c.nombre[..(30 - 1)]` se cumple. |
| [83](abescrdir1.cs#L83) | Muestra sin cambiar de línea `"  Apellido : "`. |
| [84](abescrdir1.cs#L84) | Lee una línea completa para `c.apellido`. |
| [85](abescrdir1.cs#L85) | Toma esta rama si `(c.apellido.Length >= 30) c.apellido = c.apellido[..(30 - 1)]` se cumple. |
| [86](abescrdir1.cs#L86) | Muestra sin cambiar de línea `"    Sexo, M/F:  "`. |
| [87](abescrdir1.cs#L87) | Guarda `true` en `lecturaCorrecta`. |
| [88](abescrdir1.cs#L88) | Intenta la operación que puede fallar. |
| [90](abescrdir1.cs#L90) | Guarda `LeerLetra()` en `c.sexo`. |
| [92](abescrdir1.cs#L92) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [94](abescrdir1.cs#L94) | Guarda `false` en `lecturaCorrecta`. |
| [96](abescrdir1.cs#L96) | Toma esta rama si `!lecturaCorrecta` se cumple. |
| [98](abescrdir1.cs#L98) | Muestra sin cambiar de línea `"ERROR!!, pulse ENTER: "`. |
| [99](abescrdir1.cs#L99) | Ejecuta `Environment.Exit(1)` con los valores disponibles en este punto. |
| [102](abescrdir1.cs#L102) | Ejecuta `flujo!.Seek(((numreg - 1) * 72), SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [104](abescrdir1.cs#L104) | Ejecuta `EscribirCedulado(flujo, c)` con los valores disponibles en este punto. |
| [105](abescrdir1.cs#L105) | Muestra sin cambiar de línea `"\n\n=> OTRO REGISTRO A ESCRIBIR ?, S/N:  "`. |
| [106](abescrdir1.cs#L106) | Guarda `true` en `lecturaCorrecta`. |
| [107](abescrdir1.cs#L107) | Intenta la operación que puede fallar. |
| [109](abescrdir1.cs#L109) | Guarda `LeerLetra()` en `respuesta`. |
| [111](abescrdir1.cs#L111) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [113](abescrdir1.cs#L113) | Guarda `false` en `lecturaCorrecta`. |
| [116](abescrdir1.cs#L116) | Repite el bloque mientras `(respuesta == 'S') \|\| (respuesta == 's')` se cumple. |
| [117](abescrdir1.cs#L117) | Ejecuta `flujo?.Dispose()` con los valores disponibles en este punto. |
| [118](abescrdir1.cs#L118) | Muestra sin cambiar de línea `"\n\n"`. |
| [119](abescrdir1.cs#L119) | Termina aquí la función y devuelve `0`. |

Líneas [122–131](abescrdir1.cs#L122): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="abescrdir1-l132"></a>

| Línea | Qué hace |
|---:|---|
| [132](abescrdir1.cs#L132) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [134](abescrdir1.cs#L134) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [135](abescrdir1.cs#L135) | Termina aquí la función y devuelve `(char)Console.Read()`. |

<a id="abescrdir1-l137"></a>

| Línea | Qué hace |
|---:|---|
| [137](abescrdir1.cs#L137) | Define `AbrirBinario` con los parámetros `string nombre, string modo`. El cuerpo se ejecuta al invocarla. |
| [139](abescrdir1.cs#L139) | Intenta la operación que puede fallar. |
| [141](abescrdir1.cs#L141) | Guarda `modo == "a" ? FileMode.Append : modo == "w" ? FileMode.Create : FileMode.Open` en `apertura`. |
| [142](abescrdir1.cs#L142) | Guarda `modo == "r" ? FileAccess.Read : modo == "r+" ? FileAccess.ReadWrite : FileAccess.Write` en `acceso`. |
| [143](abescrdir1.cs#L143) | Termina aquí la función y devuelve `new FileStream(nombre, apertura, acceso)`. |
| [145](abescrdir1.cs#L145) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="abescrdir1-l147"></a>

| Línea | Qué hace |
|---:|---|
| [147](abescrdir1.cs#L147) | Ejecuta `static byte[] TextoFijo(string texto, int longitud)` con los valores disponibles en este punto. |
| [149](abescrdir1.cs#L149) | Guarda `new byte[longitud]` en `resultado`. |
| [150](abescrdir1.cs#L150) | Guarda `System.Text.Encoding.UTF8.GetBytes(texto)` en `origen`. |
| [151](abescrdir1.cs#L151) | Ejecuta `Array.Copy(origen, resultado, Math.Min(origen.Length, longitud))` con los valores disponibles en este punto. |
| [152](abescrdir1.cs#L152) | Termina aquí la función y devuelve `resultado`. |

<a id="abescrdir1-l154"></a>

| Línea | Qué hace |
|---:|---|
| [154](abescrdir1.cs#L154) | Define `EscribirCedulado` con los parámetros `FileStream? archivo, Cedulado dato`. El cuerpo se ejecuta al invocarla. |
| [156](abescrdir1.cs#L156) | Guarda `new byte[72]` en `bloque`. |
| [157](abescrdir1.cs#L157) | Ejecuta `BitConverter.GetBytes(dato.cedula).CopyTo(bloque, 0)` con los valores disponibles en este punto. |
| [158](abescrdir1.cs#L158) | Ejecuta `TextoFijo(dato.nombre, 30).CopyTo(bloque, 8)` con los valores disponibles en este punto. |
| [159](abescrdir1.cs#L159) | Ejecuta `TextoFijo(dato.apellido, 30).CopyTo(bloque, 38)` con los valores disponibles en este punto. |
| [160](abescrdir1.cs#L160) | Ejecuta `TextoFijo(dato.sexo.ToString(), 1).CopyTo(bloque, 68)` con los valores disponibles en este punto. |
| [161](abescrdir1.cs#L161) | Ejecuta `archivo!.Write(bloque)` con los valores disponibles en este punto. |

## [abescrlect0.cs](abescrlect0.cs)

Sigue los datos desde el mensaje «ERROR ABRIENDO EL ARCHIVO DE TEXTO».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/abescrlect0.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="abescrlect0-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](abescrlect0.cs#L2) | Habilita los tipos de `System.IO`. |
| [3](abescrlect0.cs#L3) | Habilita los tipos de `System`. |
| [5](abescrlect0.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="abescrlect0-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](abescrlect0.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](abescrlect0.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](abescrlect0.cs#L10) | Guarda `'F'` en `car`. |
| [11](abescrlect0.cs#L11) | Guarda `null` en `escr_leer`. |
| [12](abescrlect0.cs#L12) | Guarda `AbrirBinario("arch3.dat", "r+")` en `escr_leer`. |
| [13](abescrlect0.cs#L13) | Toma esta rama si `escr_leer != null` se cumple. |
| [15](abescrlect0.cs#L15) | Ejecuta `escr_leer!.WriteByte((byte)car)` con los valores disponibles en este punto. |
| [17](abescrlect0.cs#L17) | Ejecuta `escr_leer!.Seek(0, SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [19](abescrlect0.cs#L19) | Guarda `escr_leer!.ReadByte()` en `byteLeido1`. |
| [20](abescrlect0.cs#L20) | Toma esta rama si `byteLeido1 >= 0` se cumple. |
| [22](abescrlect0.cs#L22) | Guarda `(char)byteLeido1` en `car`. |
| [25](abescrlect0.cs#L25) | Imprime `$"\n{car}"`. |
| [28](abescrlect0.cs#L28) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [30](abescrlect0.cs#L30) | Muestra sin cambiar de línea `"\nERROR ABRIENDO EL ARCHIVO DE TEXTO\n"`. |
| [31](abescrlect0.cs#L31) | Ejecuta `Environment.Exit(1)` con los valores disponibles en este punto. |
| [33](abescrlect0.cs#L33) | Ejecuta `escr_leer?.Dispose()` con los valores disponibles en este punto. |
| [34](abescrlect0.cs#L34) | Termina aquí la función y devuelve `0`. |

Líneas [37–47](abescrlect0.cs#L37): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](abescrdir1.cs#L137); [leer la explicación línea por línea](EXPLICACIONES.md#abescrdir1-l137).

## [abescrlect0a.cs](abescrlect0a.cs)

Sigue los datos desde el mensaje «ERROR ABRIENDO EL ARCHIVO DE TEXTO».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/abescrlect0a.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="abescrlect0a-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](abescrlect0a.cs#L2) | Habilita los tipos de `System.IO`. |
| [3](abescrlect0a.cs#L3) | Habilita los tipos de `System`. |
| [5](abescrlect0a.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="abescrlect0a-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](abescrlect0a.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](abescrlect0a.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](abescrlect0a.cs#L10) | Guarda `"Archivos binarios solo como texto."` en `texto`. |
| [11](abescrlect0a.cs#L11) | Guarda `""` en `cad`. |
| [12](abescrlect0a.cs#L12) | Guarda `null` en `escr_leer`. |
| [13](abescrlect0a.cs#L13) | Guarda `AbrirBinario("arch4.bin", "r+")` en `escr_leer`. |
| [14](abescrlect0a.cs#L14) | Toma esta rama si `escr_leer != null` se cumple. |
| [16](abescrlect0a.cs#L16) | Ejecuta `escr_leer!.Write(TextoFijo(texto, 35))` con los valores disponibles en este punto. |
| [17](abescrlect0a.cs#L17) | Ejecuta `escr_leer!.Seek(0, SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [18](abescrlect0a.cs#L18) | Guarda `new System.IO.BinaryReader(escr_leer!, System.Text.Encoding.UTF8, true).ReadBytes(35)` en `bloque1`. |
| [19](abescrlect0a.cs#L19) | Toma esta rama si `bloque1.Length == 35` se cumple. |
| [21](abescrlect0a.cs#L21) | Guarda `System.Text.Encoding.UTF8.GetString(bloque1).Split('\0')[0]` en `cad`. |
| [23](abescrlect0a.cs#L23) | Imprime `$"{cad}"`. |
| [25](abescrlect0a.cs#L25) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [27](abescrlect0a.cs#L27) | Muestra sin cambiar de línea `"\nERROR ABRIENDO EL ARCHIVO DE TEXTO\n"`. |
| [28](abescrlect0a.cs#L28) | Ejecuta `Environment.Exit(1)` con los valores disponibles en este punto. |
| [30](abescrlect0a.cs#L30) | Ejecuta `escr_leer?.Dispose()` con los valores disponibles en este punto. |
| [31](abescrlect0a.cs#L31) | Termina aquí la función y devuelve `0`. |

Líneas [34–43](abescrlect0a.cs#L34): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](abescrdir1.cs#L137); [leer la explicación línea por línea](EXPLICACIONES.md#abescrdir1-l137).

Líneas [44–51](abescrlect0a.cs#L44): `static byte[] TextoFijo(string texto, int longitud)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 147](abescrdir1.cs#L147); [leer la explicación línea por línea](EXPLICACIONES.md#abescrdir1-l147).

## [abescrlect0b.cs](abescrlect0b.cs)

Sigue los datos desde el mensaje «ERROR ABRIENDO EL ARCHIVO DE TEXTO».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/abescrlect0b.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="abescrlect0b-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](abescrlect0b.cs#L2) | Habilita los tipos de `System.IO`. |
| [3](abescrlect0b.cs#L3) | Habilita los tipos de `System`. |
| [5](abescrlect0b.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="abescrlect0b-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](abescrlect0b.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](abescrlect0b.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](abescrlect0b.cs#L10) | Guarda `123.456` en `num`. |
| [11](abescrlect0b.cs#L11) | Guarda `0` en `x`. |
| [12](abescrlect0b.cs#L12) | Guarda `null` en `escr_leer`. |
| [13](abescrlect0b.cs#L13) | Guarda `AbrirBinario("arch4.bin", "r+")` en `escr_leer`. |
| [14](abescrlect0b.cs#L14) | Toma esta rama si `escr_leer != null` se cumple. |
| [16](abescrlect0b.cs#L16) | Ejecuta `escr_leer!.Write(BitConverter.GetBytes(num))` con los valores disponibles en este punto. |
| [17](abescrlect0b.cs#L17) | Ejecuta `escr_leer!.Seek(0, SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [18](abescrlect0b.cs#L18) | Guarda `new System.IO.BinaryReader(escr_leer!, System.Text.Encoding.UTF8, true).ReadBytes(8)` en `bloque1`. |
| [19](abescrlect0b.cs#L19) | Toma esta rama si `bloque1.Length == 8` se cumple. |
| [21](abescrlect0b.cs#L21) | Guarda `BitConverter.ToDouble(bloque1)` en `x`. |
| [23](abescrlect0b.cs#L23) | Imprime `$"{x:g6}"`. |
| [25](abescrlect0b.cs#L25) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [27](abescrlect0b.cs#L27) | Muestra sin cambiar de línea `"\nERROR ABRIENDO EL ARCHIVO DE TEXTO\n"`. |
| [28](abescrlect0b.cs#L28) | Ejecuta `Environment.Exit(1)` con los valores disponibles en este punto. |
| [30](abescrlect0b.cs#L30) | Ejecuta `escr_leer?.Dispose()` con los valores disponibles en este punto. |
| [31](abescrlect0b.cs#L31) | Termina aquí la función y devuelve `0`. |

Líneas [34–44](abescrlect0b.cs#L34): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](abescrdir1.cs#L137); [leer la explicación línea por línea](EXPLICACIONES.md#abescrdir1-l137).

## [abescrsec1.cs](abescrsec1.cs)

Sigue los datos desde el mensaje «> ESCRITURA DE REGISTROS EN EL ARCHIVO BINARIO ced.bi» hasta «¿ OTRO REGISTRO A PROCESAR ? S/N».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/abescrsec1.cpp).

**Prueba:** comparación con C++. Entrada: `11 ↵ Sol ↵ Paz ↵ F N`.

Líneas [1–14](abescrsec1.cs#L1): `// Sigue los datos desde el mensaje «> ESCRITURA DE REGISTROS EN EL ARCHIVO BINARIO ced.bi» hasta «¿ OTRO REGISTRO A PROCESAR ? S/N».`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 1](abescrdir1.cs#L1); [leer la explicación línea por línea](EXPLICACIONES.md#abescrdir1-l1).

<a id="abescrsec1-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](abescrsec1.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](abescrsec1.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](abescrsec1.cs#L18) | Guarda `'\0'` en `respuesta`. |
| [19](abescrsec1.cs#L19) | Imprime `$"\n\n=> ESCRITURA DE REGISTROS EN EL ARCHIVO BINARIO ced.bin \n\n=> El Tamano del registro es {72} bytes "`. |
| [20](abescrsec1.cs#L20) | Guarda `null` en `Escritura`. |
| [21](abescrsec1.cs#L21) | Guarda `AbrirBinario("ced.bin", "w")` en `Escritura`. |
| [23](abescrsec1.cs#L23) | Toma esta rama si `Escritura == null` se cumple. |
| [25](abescrsec1.cs#L25) | Muestra sin cambiar de línea `"\n=> ERROR !, Archivo no exite, termina el proceso\n\n=> Pulse una tecla para continuar... "`. |
| [26](abescrsec1.cs#L26) | Muestra sin cambiar de línea `"\n\n"`. |
| [27](abescrsec1.cs#L27) | Ejecuta `Environment.Exit(1)` con los valores disponibles en este punto. |
| [29](abescrsec1.cs#L29) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [32](abescrsec1.cs#L32) | Guarda `new()` en `c1`. |
| [33](abescrsec1.cs#L33) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [36](abescrsec1.cs#L36) | Muestra sin cambiar de línea `"\nCEDULA: "`. |
| [37](abescrsec1.cs#L37) | Lee el siguiente dato y lo convierte a número para `c1.cedula`. |
| [38](abescrsec1.cs#L38) | Muestra sin cambiar de línea `"\nNOMBRE: "`. |
| [39](abescrsec1.cs#L39) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [40](abescrsec1.cs#L40) | Lee una línea completa para `c1.nombre`. |
| [41](abescrsec1.cs#L41) | Toma esta rama si `(c1.nombre.Length >= 30) c1.nombre = c1.nombre[..(30 - 1)]` se cumple. |
| [42](abescrsec1.cs#L42) | Muestra sin cambiar de línea `"\nAPELLIDO: "`. |
| [43](abescrsec1.cs#L43) | Lee una línea completa para `c1.apellido`. |
| [44](abescrsec1.cs#L44) | Toma esta rama si `(c1.apellido.Length >= 30) c1.apellido = c1.apellido[..(30 - 1)]` se cumple. |
| [45](abescrsec1.cs#L45) | Muestra sin cambiar de línea `"\nSEXO [M/F]:  "`. |
| [46](abescrsec1.cs#L46) | Guarda `LeerLetra()` en `c1.sexo`. |
| [48](abescrsec1.cs#L48) | Ejecuta `EscribirCedulado(Escritura, c1)` con los valores disponibles en este punto. |
| [49](abescrsec1.cs#L49) | Muestra sin cambiar de línea `"\n\n ¿ OTRO REGISTRO A PROCESAR ? S/N:  "`. |
| [50](abescrsec1.cs#L50) | Guarda `LeerLetra()` en `respuesta`. |
| [52](abescrsec1.cs#L52) | Repite el bloque mientras `(respuesta == 'S') \|\| (respuesta == 's')` se cumple. |
| [55](abescrsec1.cs#L55) | Ejecuta `Escritura?.Dispose()` con los valores disponibles en este punto. |
| [57](abescrsec1.cs#L57) | Termina aquí la función y devuelve `0`. |

Líneas [60–69](abescrsec1.cs#L60): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="abescrsec1-l70"></a>

| Línea | Qué hace |
|---:|---|
| [70](abescrsec1.cs#L70) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [72](abescrsec1.cs#L72) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [73](abescrsec1.cs#L73) | Termina aquí la función y devuelve `(char)Console.Read()`. |

Líneas [75–84](abescrsec1.cs#L75): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](abescrdir1.cs#L137); [leer la explicación línea por línea](EXPLICACIONES.md#abescrdir1-l137).

Líneas [85–91](abescrsec1.cs#L85): `static byte[] TextoFijo(string texto, int longitud)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 147](abescrdir1.cs#L147); [leer la explicación línea por línea](EXPLICACIONES.md#abescrdir1-l147).

Líneas [92–102](abescrsec1.cs#L92): `static void EscribirCedulado(FileStream? archivo, Cedulado dato)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 154](abescrdir1.cs#L154); [leer la explicación línea por línea](EXPLICACIONES.md#abescrdir1-l154).

## [ablectdir1.cs](ablectdir1.cs)

Sigue los datos desde el mensaje «LECTURA DIRECTA DE ced.da» hasta «> OTRO REGISTRO A PROCESAR ?, S/N».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/ablectdir1.cpp).

**Prueba:** comparación con C++. Entrada: `1 N`.

<a id="ablectdir1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ablectdir1.cs#L2) | Habilita los tipos de `System.IO`. |
| [3](ablectdir1.cs#L3) | Habilita los tipos de `System`. |
| [5](ablectdir1.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](ablectdir1.cs#L7) | Define `class Cedulado`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](ablectdir1.cs#L9) | Guarda `0` en `cedula`. |
| [10](ablectdir1.cs#L10) | Guarda `""` en `nombre`. |
| [11](ablectdir1.cs#L11) | Guarda `""` en `apellido`. |
| [12](ablectdir1.cs#L12) | Guarda `'\0'` en `sexo`. |
| [15](ablectdir1.cs#L15) | Guarda `0` en `posicion`. |

<a id="ablectdir1-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](ablectdir1.cs#L17) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [19](ablectdir1.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [20](ablectdir1.cs#L20) | Guarda `true` en `lecturaCorrecta`. |
| [21](ablectdir1.cs#L21) | Imprime `"\n LECTURA DIRECTA DE ced.dat"`. |
| [23](ablectdir1.cs#L23) | Guarda `null` en `Lectura`. |
| [24](ablectdir1.cs#L24) | Guarda `AbrirBinario("ced.bin", "r")` en `Lectura`. |
| [25](ablectdir1.cs#L25) | Guarda `false` en `finLectura`. |
| [26](ablectdir1.cs#L26) | Toma esta rama si `Lectura == null` se cumple. |
| [28](ablectdir1.cs#L28) | Imprime `"ERROR!, Archivo no existe, termina proceso, Pulse ENTER"`. |
| [29](ablectdir1.cs#L29) | Ejecuta `Environment.Exit(1)` con los valores disponibles en este punto. |
| [31](ablectdir1.cs#L31) | Guarda `0` en `longarchivo`. |
| [32](ablectdir1.cs#L32) | Ejecuta `Lectura!.Seek(0, SeekOrigin.End)` con los valores disponibles en este punto. |
| [34](ablectdir1.cs#L34) | Guarda `Lectura!.Position` en `longarchivo`. |
| [35](ablectdir1.cs#L35) | Ejecuta `Lectura!.Seek(0, SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [37](ablectdir1.cs#L37) | Imprime `$"\n\n=> El Tamano del archivo a leer es de: {longarchivo} bytes\n\n\n=> El total actual de registros es …`. |
| [39](ablectdir1.cs#L39) | Guarda `'\0'` en `respuesta`. |
| [40](ablectdir1.cs#L40) | Guarda `0` en `numreg`. |
| [41](ablectdir1.cs#L41) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [44](ablectdir1.cs#L44) | Muestra sin cambiar de línea `" \n\n=> Entre el numero del registro a leer: "`. |
| [45](ablectdir1.cs#L45) | Guarda `true` en `lecturaCorrecta`. |
| [46](ablectdir1.cs#L46) | Intenta la operación que puede fallar. |
| [48](ablectdir1.cs#L48) | Lee el siguiente dato y lo convierte a número para `numreg`. |
| [50](ablectdir1.cs#L50) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [52](ablectdir1.cs#L52) | Guarda `false` en `lecturaCorrecta`. |
| [55](ablectdir1.cs#L55) | Toma esta rama si `(numreg <= 0) \|\| (!lecturaCorrecta)` se cumple. |
| [57](ablectdir1.cs#L57) | Muestra sin cambiar de línea `"\n\n=> Error en el dato, Termina ejecucion!!\n\n\n=> Pulse una tecla... "`. |
| [58](ablectdir1.cs#L58) | Termina la línea de salida. |
| [59](ablectdir1.cs#L59) | Ejecuta `Environment.Exit(1)` con los valores disponibles en este punto. |
| [61](ablectdir1.cs#L61) | Toma esta rama si `if (numreg > longarchivo / 72)` se cumple. |
| [63](ablectdir1.cs#L63) | Muestra sin cambiar de línea `"\n\n=> Error en el dato, Termina ejecucion!!\n\n\n=> Pulse una tecla... "`. |
| [64](ablectdir1.cs#L64) | Termina la línea de salida. |
| [65](ablectdir1.cs#L65) | Ejecuta `Environment.Exit(1)` con los valores disponibles en este punto. |
| [67](ablectdir1.cs#L67) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [72](ablectdir1.cs#L72) | Ejecuta `Lectura!.Seek((numreg - 1) * 72, SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [74](ablectdir1.cs#L74) | Guarda `new()` en `c`. |
| [75](ablectdir1.cs#L75) | Toma esta rama si `(long)(Lectura!.Position) < longarchivo` se cumple. |
| [78](ablectdir1.cs#L78) | Guarda `LeerCedulado(Lectura)` en `registroLeido0`. |
| [79](ablectdir1.cs#L79) | Guarda `registroLeido0 == null` en `finLectura`. |
| [80](ablectdir1.cs#L80) | Toma esta rama si `registroLeido0 != null` se cumple. |
| [82](ablectdir1.cs#L82) | Guarda `registroLeido0` en `c`. |
| [85](ablectdir1.cs#L85) | Imprime `$"\n  Cedula: {c.cedula}\n  Nombre: {c.nombre}\nApellido: {c.apellido}\n    Sexo: {c.sexo}"`. |
| [87](ablectdir1.cs#L87) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [89](ablectdir1.cs#L89) | Muestra sin cambiar de línea `"\nNo mas registro, voy a terminar"`. |
| [90](ablectdir1.cs#L90) | Ejecuta `Environment.Exit(1)` con los valores disponibles en este punto. |
| [92](ablectdir1.cs#L92) | Muestra sin cambiar de línea `"\n\n=> OTRO REGISTRO A PROCESAR ?, S/N:  "`. |
| [93](ablectdir1.cs#L93) | Guarda `true` en `lecturaCorrecta`. |
| [94](ablectdir1.cs#L94) | Intenta la operación que puede fallar. |
| [96](ablectdir1.cs#L96) | Guarda `LeerLetra()` en `respuesta`. |
| [98](ablectdir1.cs#L98) | Define qué ocurre en la ruta `catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)`. |
| [100](ablectdir1.cs#L100) | Guarda `false` en `lecturaCorrecta`. |
| [103](ablectdir1.cs#L103) | Repite el bloque mientras `((!(finLectura)) && (respuesta == 'S')) \|\| (respuesta == 's')` se cumple. |
| [104](ablectdir1.cs#L104) | Ejecuta `Lectura?.Dispose()` con los valores disponibles en este punto. |
| [105](ablectdir1.cs#L105) | Termina aquí la función y devuelve `0`. |

Líneas [108–117](ablectdir1.cs#L108): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="ablectdir1-l118"></a>

| Línea | Qué hace |
|---:|---|
| [118](ablectdir1.cs#L118) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [120](ablectdir1.cs#L120) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [121](ablectdir1.cs#L121) | Termina aquí la función y devuelve `(char)Console.Read()`. |

Líneas [123–132](ablectdir1.cs#L123): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](abescrdir1.cs#L137); [leer la explicación línea por línea](EXPLICACIONES.md#abescrdir1-l137).

<a id="ablectdir1-l133"></a>

| Línea | Qué hace |
|---:|---|
| [133](ablectdir1.cs#L133) | Define `LeerCedulado` con los parámetros `FileStream? archivo`. El cuerpo se ejecuta al invocarla. |
| [135](ablectdir1.cs#L135) | Guarda `new byte[72]` en `bloque`. |
| [136](ablectdir1.cs#L136) | Toma esta rama si `archivo == null \|\| archivo.ReadAtLeast(bloque, 72, false) != 72` se cumple. |
| [138](ablectdir1.cs#L138) | Termina aquí la función y devuelve `null`. |
| [140](ablectdir1.cs#L140) | Guarda `new Cedulado()` en `dato`. |
| [141](ablectdir1.cs#L141) | Guarda `(long)BitConverter.ToUInt64(bloque, 0)` en `dato.cedula`. |
| [142](ablectdir1.cs#L142) | Guarda `System.Text.Encoding.UTF8.GetString(bloque, 8, 30).Split('\0')[0]` en `dato.nombre`. |
| [143](ablectdir1.cs#L143) | Guarda `System.Text.Encoding.UTF8.GetString(bloque, 38, 30).Split('\0')[0]` en `dato.apellido`. |
| [144](ablectdir1.cs#L144) | Guarda `(char)bloque[68]` en `dato.sexo`. |
| [145](ablectdir1.cs#L145) | Termina aquí la función y devuelve `dato`. |

## [ablectsec1.cs](ablectsec1.cs)

Sigue los datos desde el mensaje «LECTURA SECUENCIAL DE ARCHIVO BINARIO» hasta «Apellido».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/ablectsec1.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

Líneas [1–14](ablectsec1.cs#L1): `// Sigue los datos desde el mensaje «LECTURA SECUENCIAL DE ARCHIVO BINARIO» hasta «Apellido».`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 1](abescrdir1.cs#L1); [leer la explicación línea por línea](EXPLICACIONES.md#abescrdir1-l1).

<a id="ablectsec1-l15"></a>

| Línea | Qué hace |
|---:|---|
| [15](ablectsec1.cs#L15) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [17](ablectsec1.cs#L17) | Fija el punto como separador decimal en la lectura y la impresión. |
| [18](ablectsec1.cs#L18) | Muestra sin cambiar de línea `"\n LECTURA SECUENCIAL DE ARCHIVO BINARIO\n\n"`. |
| [19](ablectsec1.cs#L19) | Guarda `null` en `Lectura`. |
| [20](ablectsec1.cs#L20) | Guarda `AbrirBinario("ced.bin", "r")` en `Lectura`. |
| [21](ablectsec1.cs#L21) | Guarda `false` en `finLectura`. |
| [22](ablectsec1.cs#L22) | Toma esta rama si `Lectura == null` se cumple. |
| [24](ablectsec1.cs#L24) | Muestra sin cambiar de línea `"\n=> ERROR !, Archivo no exite, termina el proceso\n\n=> Pulse una tecla para continuar... "`. |
| [25](ablectsec1.cs#L25) | Muestra sin cambiar de línea `"\n\n"`. |
| [26](ablectsec1.cs#L26) | Ejecuta `Environment.Exit(1)` con los valores disponibles en este punto. |
| [28](ablectsec1.cs#L28) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [31](ablectsec1.cs#L31) | Guarda `new()` en `c1`. |
| [32](ablectsec1.cs#L32) | Guarda `LeerCedulado(Lectura)` en `registroLeido0`. |
| [33](ablectsec1.cs#L33) | Guarda `registroLeido0 == null` en `finLectura`. |
| [34](ablectsec1.cs#L34) | Toma esta rama si `registroLeido0 != null` se cumple. |
| [36](ablectsec1.cs#L36) | Guarda `registroLeido0` en `c1`. |
| [39](ablectsec1.cs#L39) | Repite el bloque mientras `!(finLectura)` se cumple. |
| [42](ablectsec1.cs#L42) | Imprime `$" Cedula No.: {c1.cedula}"`. |
| [43](ablectsec1.cs#L43) | Imprime `$"     Nombre: {c1.nombre}"`. |
| [44](ablectsec1.cs#L44) | Imprime `$"   Apellido: {c1.apellido}"`. |
| [45](ablectsec1.cs#L45) | Imprime `$"       Sexo: {c1.sexo}"`. |
| [46](ablectsec1.cs#L46) | Imprime `"-------------------------------------"`. |
| [48](ablectsec1.cs#L48) | Guarda `LeerCedulado(Lectura)` en `registroLeido1`. |
| [49](ablectsec1.cs#L49) | Guarda `registroLeido1 == null` en `finLectura`. |
| [50](ablectsec1.cs#L50) | Toma esta rama si `registroLeido1 != null` se cumple. |
| [52](ablectsec1.cs#L52) | Guarda `registroLeido1` en `c1`. |
| [58](ablectsec1.cs#L58) | Ejecuta `Lectura?.Dispose()` con los valores disponibles en este punto. |
| [59](ablectsec1.cs#L59) | Termina aquí la función y devuelve `0`. |

Líneas [62–71](ablectsec1.cs#L62): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](abescrdir1.cs#L137); [leer la explicación línea por línea](EXPLICACIONES.md#abescrdir1-l137).

Líneas [72–87](ablectsec1.cs#L72): `static Cedulado? LeerCedulado(FileStream? archivo)`. Las instrucciones se repiten en [ablectdir1.cs, desde la línea 133](ablectdir1.cs#L133); [leer la explicación línea por línea](EXPLICACIONES.md#ablectdir1-l133).

## [asescr0.cs](asescr0.cs)

Práctica asescr0: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asescr0.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="asescr0-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asescr0.cs#L2) | Habilita los tipos de `System`. |
| [3](asescr0.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](asescr0.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="asescr0-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](asescr0.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](asescr0.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](asescr0.cs#L10) | Guarda `Abrir_w("fff.dat")` en `escribir`. |
| [11](asescr0.cs#L11) | Ejecuta `escribir!.Write("\nEscritura de archivo de texto\n")` con los valores disponibles en este punto. |
| [12](asescr0.cs#L12) | Ejecuta `escribir!.Write("\nUsando los recursos de fstream\n")` con los valores disponibles en este punto. |
| [13](asescr0.cs#L13) | Ejecuta `escribir?.Dispose()` con los valores disponibles en este punto. |
| [14](asescr0.cs#L14) | Termina aquí la función y devuelve `0`. |

<a id="asescr0-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](asescr0.cs#L17) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [19](asescr0.cs#L19) | Intenta la operación que puede fallar. |
| [20](asescr0.cs#L20) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [asescr0a.cs](asescr0a.cs)

Demuestra la creación exclusiva de un archivo: si ya existe, no se reemplaza.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asescr0a.cpp).

**Prueba:** comprobación de la adaptación; sin datos por teclado.

<a id="asescr0a-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asescr0a.cs#L2) | Habilita los tipos de `System.IO`. |
| [4](asescr0a.cs#L4) | Intenta la operación que puede fallar. |
| [6](asescr0a.cs#L6) | Abre el recurso con `using var flujo = new FileStream("arch1.dat", FileMode.CreateNew, FileAccess.Write)` y asegura su cierre al salir del bloque. |
| [7](asescr0a.cs#L7) | Abre el recurso con `using var archivo = new StreamWriter(flujo)` y asegura su cierre al salir del bloque. |
| [8](asescr0a.cs#L8) | Ejecuta `archivo.Write("\nEscritura de archivo de texto\n")` con los valores disponibles en este punto. |
| [10](asescr0a.cs#L10) | Define qué ocurre en la ruta `catch (IOException) when (File.Exists("arch1.dat"))`. |

## [asescr0b.cs](asescr0b.cs)

Escribe diez valores de ancho cinco al inicio de un archivo existente sin borrar los bytes siguientes.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asescr0b.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="asescr0b-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asescr0b.cs#L2) | Habilita los tipos de `System`. |
| [3](asescr0b.cs#L3) | Habilita los tipos de `System.Globalization`. |
| [4](asescr0b.cs#L4) | Habilita los tipos de `System.IO`. |
| [5](asescr0b.cs#L5) | Habilita los tipos de `System.Text`. |
| [7](asescr0b.cs#L7) | Toma esta rama si `File.Exists("salida.dat")` se cumple. |
| [9](asescr0b.cs#L9) | Abre el recurso con `using var archivo = new FileStream("salida.dat", FileMode.Open, FileAccess.Write)` y asegura su cierre al salir del bloque. |
| [10](asescr0b.cs#L10) | Abre el recurso con `using var salida = new StreamWriter(archivo, Encoding.ASCII)` y asegura su cierre al salir del bloque. |
| [11](asescr0b.cs#L11) | Guarda `new float[10]` en `numeros`. |
| [12](asescr0b.cs#L12) | Ejecuta `Array.Fill(numeros, 5.5f)` con los valores disponibles en este punto. |
| [13](asescr0b.cs#L13) | Controla el índice con inicialización, condición de continuación y actualización: `int k = 0; k < numeros.Length; k++`. |
| [15](asescr0b.cs#L15) | Guarda `numeros[k] + 1.5 * k` en `valor`. |
| [16](asescr0b.cs#L16) | Ejecuta `salida.Write(valor.ToString("g2", CultureInfo.InvariantCulture).PadLeft(5))` con los valores disponibles en este punto. |
| [19](asescr0b.cs#L19) | Imprime `"\nEL ARCHIVO salida.dat YA ESTA CREADO...\n\nPUEDES VER SU CONTENIDO CON type salida.dat\n"`. |

## [asescr1.cs](asescr1.cs)

Crea un archivo de registros si el nombre está disponible; un archivo anterior se conserva.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asescr1.cpp).

**Prueba:** comprobación de la adaptación. Entrada: `grupo.txt ↵ 1 ↵ Ana ↵ Ruiz ↵ 9 ↵ N`.

<a id="asescr1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asescr1.cs#L2) | Habilita los tipos de `System`. |
| [3](asescr1.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](asescr1.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](asescr1.cs#L7) | Guarda `""` en `matricula`. |
| [8](asescr1.cs#L8) | Guarda `""` en `nombre`. |
| [9](asescr1.cs#L9) | Guarda `""` en `apellido`. |
| [10](asescr1.cs#L10) | Guarda `""` en `indice`. |

<a id="asescr1-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](asescr1.cs#L12) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [14](asescr1.cs#L14) | Fija el punto como separador decimal en la lectura y la impresión. |
| [15](asescr1.cs#L15) | Guarda `""` en `NombreDeArchivo`. |
| [17](asescr1.cs#L17) | Imprime `"\n CREACION DE ARCHIVO DE TEXTO"`. |
| [18](asescr1.cs#L18) | Muestra sin cambiar de línea `"\n  Entre el nombre del archivo:  "`. |
| [19](asescr1.cs#L19) | Lee el siguiente dato para `NombreDeArchivo`. |
| [20](asescr1.cs#L20) | Guarda `Abrir_a(NombreDeArchivo)` en `Escritura`. |
| [21](asescr1.cs#L21) | Toma esta rama si `Escritura == null` se cumple. |
| [23](asescr1.cs#L23) | Muestra sin cambiar de línea `"\n ERROR! NO SE PUDO ABRIR EL ARCHIVO, SE ABORTA EL PROCESO\n\nPulse ENTER para continuar "`. |
| [24](asescr1.cs#L24) | Ejecuta `Environment.Exit(0)` con los valores disponibles en este punto. |
| [26](asescr1.cs#L26) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [28](asescr1.cs#L28) | Imprime `"\nEL ARCHIVO SE ABRIO EXITOSAMENTE\nSE PROCEDE A CAPTURAR LA INFORMACION PARA SU ESCRITURA"`. |
| [30](asescr1.cs#L30) | Guarda `'\0'` en `resp`. |
| [31](asescr1.cs#L31) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [33](asescr1.cs#L33) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [34](asescr1.cs#L34) | Muestra sin cambiar de línea `"\nMATRICULA: "`. |
| [35](asescr1.cs#L35) | Lee una línea completa para `matricula`. |
| [36](asescr1.cs#L36) | Muestra sin cambiar de línea `"\nNOMBRE: "`. |
| [37](asescr1.cs#L37) | Lee una línea completa para `nombre`. |
| [38](asescr1.cs#L38) | Muestra sin cambiar de línea `"\nAPELLIDO: "`. |
| [39](asescr1.cs#L39) | Lee una línea completa para `apellido`. |
| [40](asescr1.cs#L40) | Muestra sin cambiar de línea `"\nINDICE [1.0-10.0]):  "`. |
| [41](asescr1.cs#L41) | Lee una línea completa para `indice`. |
| [45](asescr1.cs#L45) | Ejecuta `Escritura!.Write($"{matricula} {nombre} {apellido} {indice}\n")` con los valores disponibles en este punto. |
| [46](asescr1.cs#L46) | Muestra sin cambiar de línea `"\n\n ¿ OTRO REGISTRO A PROCESAR ? S/N:  "`. |
| [47](asescr1.cs#L47) | Guarda `LeerLetra()` en `resp`. |
| [49](asescr1.cs#L49) | Repite el bloque mientras `(resp == 'S') \|\| (resp == 's')` se cumple. |
| [51](asescr1.cs#L51) | Ejecuta `Escritura?.Dispose()` con los valores disponibles en este punto. |
| [52](asescr1.cs#L52) | Imprime `$"\n\nREGISTROS ESCRITOS EXITOSAMENTE, VERIFIQUE CON\ntype {NombreDeArchivo}\n"`. |
| [53](asescr1.cs#L53) | Termina aquí la función y devuelve `0`. |

Líneas [56–65](asescr1.cs#L56): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="asescr1-l66"></a>

| Línea | Qué hace |
|---:|---|
| [66](asescr1.cs#L66) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [68](asescr1.cs#L68) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [69](asescr1.cs#L69) | Termina aquí la función y devuelve `(char)Console.Read()`. |

<a id="asescr1-l71"></a>

| Línea | Qué hace |
|---:|---|
| [71](asescr1.cs#L71) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [73](asescr1.cs#L73) | Intenta la operación que puede fallar. |
| [74](asescr1.cs#L74) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [asescrlect0.cs](asescrlect0.cs)

Práctica asescrlect0: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asescrlect0.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="asescrlect0-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asescrlect0.cs#L2) | Habilita los tipos de `System`. |
| [3](asescrlect0.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](asescrlect0.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](asescrlect0.cs#L7) | Guarda `""` en `linea`. |

<a id="asescrlect0-l9"></a>

| Línea | Qué hace |
|---:|---|
| [9](asescrlect0.cs#L9) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [11](asescrlect0.cs#L11) | Fija el punto como separador decimal en la lectura y la impresión. |
| [13](asescrlect0.cs#L13) | Guarda `"Hotel Estudiantes"` en `nombre`. |
| [14](asescrlect0.cs#L14) | Guarda `103` en `hab`. |
| [15](asescrlect0.cs#L15) | Guarda `(float)(265.09)` en `precio`. |
| [17](asescrlect0.cs#L17) | Guarda `Abrir_a("Hoteles.txt")` en `escritor`. |
| [18](asescrlect0.cs#L18) | Toma esta rama si `escritor == null` se cumple. |
| [20](asescrlect0.cs#L20) | Imprime `"\nError !! "`. |
| [21](asescrlect0.cs#L21) | Ejecuta `Environment.Exit(0)` con los valores disponibles en este punto. |
| [23](asescrlect0.cs#L23) | Ejecuta `escritor!.Write($"{nombre} {hab} {precio:g6}\n")` con los valores disponibles en este punto. |
| [24](asescrlect0.cs#L24) | Ejecuta `escritor?.Dispose()` con los valores disponibles en este punto. |
| [26](asescrlect0.cs#L26) | Guarda `Abrir_r("Hoteles.txt")` en `lector`. |
| [27](asescrlect0.cs#L27) | Toma esta rama si `lector == null` se cumple. |
| [29](asescrlect0.cs#L29) | Imprime `"\nError !! "`. |
| [30](asescrlect0.cs#L30) | Ejecuta `Environment.Exit(0)` con los valores disponibles en este punto. |
| [33](asescrlect0.cs#L33) | Repite el bloque mientras `!(lector == null \|\| lector.EndOfStream)` se cumple. |
| [35](asescrlect0.cs#L35) | Guarda `(lector?.ReadLine() ?? "")` en `linea`. |
| [36](asescrlect0.cs#L36) | Muestra sin cambiar de línea `$"\n{linea}"`. |
| [38](asescrlect0.cs#L38) | Ejecuta `lector?.Dispose()` con los valores disponibles en este punto. |
| [39](asescrlect0.cs#L39) | Imprime `"\n"`. |
| [40](asescrlect0.cs#L40) | Termina aquí la función y devuelve `0`. |

<a id="asescrlect0-l43"></a>

| Línea | Qué hace |
|---:|---|
| [43](asescrlect0.cs#L43) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [45](asescrlect0.cs#L45) | Intenta la operación que puede fallar. |
| [46](asescrlect0.cs#L46) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="asescrlect0-l48"></a>

| Línea | Qué hace |
|---:|---|
| [48](asescrlect0.cs#L48) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [50](asescrlect0.cs#L50) | Intenta la operación que puede fallar. |
| [51](asescrlect0.cs#L51) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [asleer0a.cs](asleer0a.cs)

Práctica asleer0a: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asleer0a.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="asleer0a-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asleer0a.cs#L2) | Habilita los tipos de `System`. |
| [3](asleer0a.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](asleer0a.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="asleer0a-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](asleer0a.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](asleer0a.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](asleer0a.cs#L10) | Guarda `""` en `palabra`. |
| [11](asleer0a.cs#L11) | Guarda `Abrir_r("fff.dat")` en `leer`. |
| [12](asleer0a.cs#L12) | Repite el bloque mientras `!(leer == null \|\| leer.EndOfStream)` se cumple. |
| [14](asleer0a.cs#L14) | Guarda `PalabraArchivo(leer)` en `palabra`. |
| [16](asleer0a.cs#L16) | Imprime `$"{palabra}"`. |
| [19](asleer0a.cs#L19) | Ejecuta `leer?.Dispose()` con los valores disponibles en este punto. |
| [20](asleer0a.cs#L20) | Termina aquí la función y devuelve `0`. |

Líneas [23–32](asleer0a.cs#L23): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../ExamenFinal/AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../ExamenFinal/EXPLICACIONES.md#accmashetapa6-l542).

<a id="asleer0a-l33"></a>

| Línea | Qué hace |
|---:|---|
| [33](asleer0a.cs#L33) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [35](asleer0a.cs#L35) | Intenta la operación que puede fallar. |
| [36](asleer0a.cs#L36) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [asleer0b.cs](asleer0b.cs)

Lee cada carácter una vez. En el original se consulta eof antes de leer y se imprime por segunda vez el último carácter.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asleer0b.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="asleer0b-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asleer0b.cs#L2) | Habilita los tipos de `System.IO`. |
| [3](asleer0b.cs#L3) | Habilita los tipos de `System`. |
| [5](asleer0b.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="asleer0b-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](asleer0b.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](asleer0b.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](asleer0b.cs#L10) | Guarda `null` en `leer`. |
| [11](asleer0b.cs#L11) | Guarda `AbrirBinario("arch1.dat", "r")` en `leer`. |
| [12](asleer0b.cs#L12) | Guarda `false` en `finleer`. |
| [13](asleer0b.cs#L13) | Guarda `'\0'` en `car`. |
| [14](asleer0b.cs#L14) | Repite el bloque mientras `true` se cumple. |
| [16](asleer0b.cs#L16) | Guarda `leer!.ReadByte()` en `byteLeido1`. |
| [17](asleer0b.cs#L17) | Guarda `byteLeido1 == -1` en `finleer`. |
| [18](asleer0b.cs#L18) | Toma esta rama si `byteLeido1 >= 0` se cumple. |
| [20](asleer0b.cs#L20) | Guarda `(char)byteLeido1` en `car`. |
| [22](asleer0b.cs#L22) | Toma esta rama si `finleer` se cumple. |
| [24](asleer0b.cs#L24) | Sale del ciclo o de la alternativa actual. |
| [26](asleer0b.cs#L26) | Muestra sin cambiar de línea `$"{car}"`. |
| [28](asleer0b.cs#L28) | Ejecuta `leer?.Dispose()` con los valores disponibles en este punto. |
| [29](asleer0b.cs#L29) | Termina aquí la función y devuelve `0`. |

Líneas [32–42](asleer0b.cs#L32): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](abescrdir1.cs#L137); [leer la explicación línea por línea](EXPLICACIONES.md#abescrdir1-l137).

## [asleer0c.cs](asleer0c.cs)

Práctica asleer0c: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asleer0c.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="asleer0c-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asleer0c.cs#L2) | Habilita los tipos de `System`. |
| [3](asleer0c.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](asleer0c.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="asleer0c-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](asleer0c.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](asleer0c.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](asleer0c.cs#L10) | Guarda `""` en `linea`. |
| [11](asleer0c.cs#L11) | Guarda `Abrir_r("fff.dat")` en `leer`. |
| [12](asleer0c.cs#L12) | Repite el bloque mientras `!(leer == null \|\| leer.EndOfStream)` se cumple. |
| [14](asleer0c.cs#L14) | Guarda `(leer?.ReadLine() ?? "")` en `linea`. |
| [15](asleer0c.cs#L15) | Imprime `$"{linea}"`. |
| [18](asleer0c.cs#L18) | Ejecuta `leer?.Dispose()` con los valores disponibles en este punto. |
| [19](asleer0c.cs#L19) | Termina aquí la función y devuelve `0`. |

<a id="asleer0c-l22"></a>

| Línea | Qué hace |
|---:|---|
| [22](asleer0c.cs#L22) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [24](asleer0c.cs#L24) | Intenta la operación que puede fallar. |
| [25](asleer0c.cs#L25) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [asleer0d.cs](asleer0d.cs)

Sigue los datos desde el mensaje «ERROR ABRIENDO EL ARCHIVO DE TEXTO».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asleer0d.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="asleer0d-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asleer0d.cs#L2) | Habilita los tipos de `System`. |
| [3](asleer0d.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](asleer0d.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="asleer0d-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](asleer0d.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](asleer0d.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](asleer0d.cs#L10) | Guarda `""` en `line`. |
| [11](asleer0d.cs#L11) | Guarda `Abrir_r("fff.dat")` en `leer`. |
| [12](asleer0d.cs#L12) | Toma esta rama si `leer != null` se cumple. |
| [14](asleer0d.cs#L14) | Repite el bloque mientras `!(leer == null \|\| leer.EndOfStream)` se cumple. |
| [17](asleer0d.cs#L17) | Guarda `(leer?.ReadLine() ?? "")` en `line`. |
| [18](asleer0d.cs#L18) | Imprime `$"{line}"`. |
| [21](asleer0d.cs#L21) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [23](asleer0d.cs#L23) | Muestra sin cambiar de línea `"\nERROR ABRIENDO EL ARCHIVO DE TEXTO\n"`. |
| [24](asleer0d.cs#L24) | Ejecuta `Environment.Exit(1)` con los valores disponibles en este punto. |
| [26](asleer0d.cs#L26) | Ejecuta `leer?.Dispose()` con los valores disponibles en este punto. |
| [27](asleer0d.cs#L27) | Termina aquí la función y devuelve `0`. |

<a id="asleer0d-l30"></a>

| Línea | Qué hace |
|---:|---|
| [30](asleer0d.cs#L30) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [32](asleer0d.cs#L32) | Intenta la operación que puede fallar. |
| [33](asleer0d.cs#L33) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [asleer1.cs](asleer1.cs)

Práctica asleer1: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asleer1.cpp).

**Prueba:** comparación con C++. Entrada: `fff.dat`.

<a id="asleer1-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asleer1.cs#L2) | Habilita los tipos de `System`. |
| [3](asleer1.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](asleer1.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="asleer1-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](asleer1.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](asleer1.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](asleer1.cs#L10) | Guarda `""` en `linea`. |
| [11](asleer1.cs#L11) | Guarda `""` en `NombreArchivo`. |
| [12](asleer1.cs#L12) | Muestra sin cambiar de línea `"\n\nEntre el nombre del archivo de texto a leer: "`. |
| [13](asleer1.cs#L13) | Lee el siguiente dato para `NombreArchivo`. |
| [14](asleer1.cs#L14) | Guarda `null` en `lee`. |
| [15](asleer1.cs#L15) | Guarda `Abrir_r(NombreArchivo)` en `lee`. |
| [17](asleer1.cs#L17) | Toma esta rama si `lee == null` se cumple. |
| [19](asleer1.cs#L19) | Imprime `"\nError !! "`. |
| [20](asleer1.cs#L20) | Ejecuta `Environment.Exit(0)` con los valores disponibles en este punto. |
| [22](asleer1.cs#L22) | Repite el bloque mientras `!(lee == null \|\| lee.EndOfStream)` se cumple. |
| [24](asleer1.cs#L24) | Toma esta rama si `(lee == null) \|\| (lee == null)` se cumple. |
| [26](asleer1.cs#L26) | Muestra sin cambiar de línea `"\nError durante lectura de archivo"`. |
| [27](asleer1.cs#L27) | Sale del ciclo o de la alternativa actual. |
| [29](asleer1.cs#L29) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [32](asleer1.cs#L32) | Guarda `(lee?.ReadLine() ?? "")` en `linea`. |
| [34](asleer1.cs#L34) | Muestra sin cambiar de línea `$"\n{linea}"`. |
| [37](asleer1.cs#L37) | Ejecuta `lee?.Dispose()` con los valores disponibles en este punto. |
| [38](asleer1.cs#L38) | Termina aquí la función y devuelve `0`. |

Líneas [41–50](asleer1.cs#L41): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="asleer1-l51"></a>

| Línea | Qué hace |
|---:|---|
| [51](asleer1.cs#L51) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [53](asleer1.cs#L53) | Intenta la operación que puede fallar. |
| [54](asleer1.cs#L54) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [asput0.cs](asput0.cs)

Sigue los datos desde el mensaje «> Entre un caracter, para terminar CTRL+Z».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_archivos1/asput0.cpp).

**Prueba:** comparación con C++. Entrada: `ABC 7`.

<a id="asput0-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](asput0.cs#L2) | Habilita los tipos de `System`. |
| [3](asput0.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](asput0.cs#L5) | Imprime `"\n=> Entre un caracter, para terminar CTRL+Z:\n"`. |
| [6](asput0.cs#L6) | Abre el recurso con `using var archivo = new StreamWriter("ggg.dat")` y asegura su cierre al salir del bloque. |
| [7](asput0.cs#L7) | Declara `int codigo` para usar ese dato con el tipo indicado. |
| [8](asput0.cs#L8) | Repite el bloque mientras `(codigo = Console.Read()) >= 0` se cumple. |
| [10](asput0.cs#L10) | Guarda `(char)codigo` en `caracter`. |
| [11](asput0.cs#L11) | Toma esta rama si `!char.IsWhiteSpace(caracter)) archivo.Write(caracter` se cumple. |
