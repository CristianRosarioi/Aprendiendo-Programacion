# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [copiar.cs](copiar.cs)

Copia un archivo byte por byte de contenido, incluidos los bytes nulos. No escribe la marca de fin de archivo.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/copiar.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="copiar-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](copiar.cs#L2) | Habilita los tipos de `System`. |
| [3](copiar.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](copiar.cs#L5) | Toma esta rama si `args.Length != 2` se cumple. |
| [7](copiar.cs#L7) | Imprime `"Uso: dotnet run --file copiar.cs -- origen destino"`. |
| [8](copiar.cs#L8) | Termina aquí la función y devuelve `1`. |
| [10](copiar.cs#L10) | Intenta la operación que puede fallar. |
| [12](copiar.cs#L12) | Ejecuta `File.Copy(args[0], args[1], overwrite: true)` con los valores disponibles en este punto. |
| [13](copiar.cs#L13) | Termina aquí la función y devuelve `0`. |
| [15](copiar.cs#L15) | Define qué ocurre en la ruta `catch (Exception error) when (error is IOException or UnauthorizedAccessException)`. |
| [17](copiar.cs#L17) | Imprime `error.Message`. |
| [18](copiar.cs#L18) | Termina aquí la función y devuelve `1`. |

## [u7ej01.cs](u7ej01.cs)

Este programa usa el objeto fstream para escribir data en un archivo.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej01.cpp).

**Prueba:** comparación con C++. Entrada: `clase.txt`.

<a id="u7ej01-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej01.cs#L2) | Habilita los tipos de `System`. |
| [3](u7ej01.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](u7ej01.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u7ej01-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u7ej01.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](u7ej01.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](u7ej01.cs#L10) | Guarda `null` en `dataFile`. |
| [11](u7ej01.cs#L11) | Guarda `""` en `archivoTXT`. |
| [12](u7ej01.cs#L12) | Muestra sin cambiar de línea `"Nombre del archivo: "`. |
| [13](u7ej01.cs#L13) | Lee una línea completa para `archivoTXT`. |
| [14](u7ej01.cs#L14) | Muestra sin cambiar de línea `"Abriendo archivo...\n"`. |
| [15](u7ej01.cs#L15) | Guarda `Abrir_w(archivoTXT)` en `dataFile`. |
| [18](u7ej01.cs#L18) | Muestra sin cambiar de línea `"Ahora escribiremos data en el archivo.\n"`. |
| [19](u7ej01.cs#L19) | Ejecuta `dataFile!.Write("Diany Martinez\n")` con los valores disponibles en este punto. |
| [20](u7ej01.cs#L20) | Ejecuta `dataFile!.Write("Jeyson Ortega\n")` con los valores disponibles en este punto. |
| [21](u7ej01.cs#L21) | Ejecuta `dataFile!.Write("Yeimy Jimenez\n")` con los valores disponibles en este punto. |
| [22](u7ej01.cs#L22) | Ejecuta `dataFile!.Write("Maria Duran\n")` con los valores disponibles en este punto. |
| [23](u7ej01.cs#L23) | Ejecuta `dataFile!.Write("Angel Grullon\n")` con los valores disponibles en este punto. |
| [24](u7ej01.cs#L24) | Ejecuta `dataFile?.Dispose()` con los valores disponibles en este punto. |
| [26](u7ej01.cs#L26) | Muestra sin cambiar de línea `"Fin.\n"`. |
| [27](u7ej01.cs#L27) | Termina aquí la función y devuelve `0`. |

<a id="u7ej01-l30"></a>

| Línea | Qué hace |
|---:|---|
| [30](u7ej01.cs#L30) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [32](u7ej01.cs#L32) | Intenta la operación que puede fallar. |
| [33](u7ej01.cs#L33) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [u7ej02.cs](u7ej02.cs)

********************************************************************************
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej02.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej02-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej02.cs#L2) | Habilita los tipos de `System`. |
| [3](u7ej02.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](u7ej02.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u7ej02-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u7ej02.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](u7ej02.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](u7ej02.cs#L10) | Guarda `null` en `dataFile`. |
| [11](u7ej02.cs#L11) | Muestra sin cambiar de línea `"Abriendo archivo...\n"`. |
| [13](u7ej02.cs#L13) | Guarda `Abrir_a("texto.txt")` en `dataFile`. |
| [14](u7ej02.cs#L14) | Muestra sin cambiar de línea `"Escribiendo mas data en el archivo.\n"`. |
| [15](u7ej02.cs#L15) | Ejecuta `dataFile!.Write("Canario\n")` con los valores disponibles en este punto. |
| [16](u7ej02.cs#L16) | Ejecuta `dataFile!.Write("Pico Cruzado\n")` con los valores disponibles en este punto. |
| [17](u7ej02.cs#L17) | Ejecuta `dataFile!.Write("Lechuza Cara Ceniza\n")` con los valores disponibles en este punto. |
| [18](u7ej02.cs#L18) | Ejecuta `dataFile!.Write("Cigua Palmera\n")` con los valores disponibles en este punto. |
| [19](u7ej02.cs#L19) | Muestra sin cambiar de línea `"Cerrando el archivo.\n"`. |
| [21](u7ej02.cs#L21) | Ejecuta `dataFile?.Dispose()` con los valores disponibles en este punto. |
| [22](u7ej02.cs#L22) | Muestra sin cambiar de línea `"Fin.\n"`. |
| [23](u7ej02.cs#L23) | Termina aquí la función y devuelve `0`. |

<a id="u7ej02-l26"></a>

| Línea | Qué hace |
|---:|---|
| [26](u7ej02.cs#L26) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [28](u7ej02.cs#L28) | Intenta la operación que puede fallar. |
| [29](u7ej02.cs#L29) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [u7ej03.cs](u7ej03.cs)

Sigue los datos desde el mensaje «Crea archivo ya que no existe» hasta «Archivo ya existe :)».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej03.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej03-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej03.cs#L2) | Habilita los tipos de `System`. |
| [3](u7ej03.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](u7ej03.cs#L5) | Guarda `"existe.txt"` en `nombre`. |
| [6](u7ej03.cs#L6) | Intenta la operación que puede fallar. |
| [8](u7ej03.cs#L8) | Abre el recurso con `using var flujo = new FileStream(nombre, FileMode.CreateNew, FileAccess.Write)` y asegura su cierre al salir del bloque. |
| [9](u7ej03.cs#L9) | Abre el recurso con `using var archivo = new StreamWriter(flujo)` y asegura su cierre al salir del bloque. |
| [10](u7ej03.cs#L10) | Imprime `"Crea archivo ya que no existe."`. |
| [11](u7ej03.cs#L11) | Ejecuta `archivo.WriteLine("Esta es una nueva linea.")` con los valores disponibles en este punto. |
| [13](u7ej03.cs#L13) | Define qué ocurre en la ruta `catch (IOException) when (File.Exists(nombre))`. |
| [15](u7ej03.cs#L15) | Imprime `"Archivo ya existe :)"`. |

## [u7ej04.cs](u7ej04.cs)

Sigue los datos desde el mensaje «Matricula» hasta «Desea continuar (S/N)?».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej04.cpp).

**Prueba:** comparación con C++. Entrada: `1 ↵ Ana Ruiz ↵ 3 N`.

<a id="u7ej04-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej04.cs#L2) | Habilita los tipos de `System`. |
| [3](u7ej04.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](u7ej04.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u7ej04.cs#L7) | Define `class Estudiante`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](u7ej04.cs#L9) | Guarda `""` en `matricula`. |
| [10](u7ej04.cs#L10) | Guarda `""` en `nombre`. |
| [11](u7ej04.cs#L11) | Guarda `0` en `carrera`. |

<a id="u7ej04-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](u7ej04.cs#L14) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](u7ej04.cs#L16) | Fija el punto como separador decimal en la lectura y la impresión. |
| [17](u7ej04.cs#L17) | Guarda `'\0'` en `continuar`. |
| [18](u7ej04.cs#L18) | Guarda `new()` en `e`. |
| [19](u7ej04.cs#L19) | Guarda `null` en `dataFile`. |
| [20](u7ej04.cs#L20) | Guarda `Abrir_a("estud1.txt")` en `dataFile`. |
| [21](u7ej04.cs#L21) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [23](u7ej04.cs#L23) | Muestra sin cambiar de línea `"Matricula: "`. |
| [24](u7ej04.cs#L24) | Lee una línea completa para `e.matricula`. |
| [25](u7ej04.cs#L25) | Muestra sin cambiar de línea `"Nombre   : "`. |
| [26](u7ej04.cs#L26) | Lee una línea completa para `e.nombre`. |
| [27](u7ej04.cs#L27) | Muestra sin cambiar de línea `"Carrera  : "`. |
| [28](u7ej04.cs#L28) | Lee el siguiente dato y lo convierte a número para `e.carrera`. |
| [29](u7ej04.cs#L29) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [30](u7ej04.cs#L30) | Ejecuta `dataFile!.Write($"{e.matricula,-15}{e.nombre,-35}{e.carrera,-10}\n")` con los valores disponibles en este punto. |
| [31](u7ej04.cs#L31) | Muestra sin cambiar de línea `"Desea continuar (S/N)? "`. |
| [32](u7ej04.cs#L32) | Guarda `LeerLetra()` en `continuar`. |
| [33](u7ej04.cs#L33) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [35](u7ej04.cs#L35) | Repite el bloque mientras `(continuar == 'S') \|\| (continuar == 's')` se cumple. |
| [36](u7ej04.cs#L36) | Ejecuta `dataFile?.Dispose()` con los valores disponibles en este punto. |
| [37](u7ej04.cs#L37) | Termina aquí la función y devuelve `0`. |

Líneas [40–49](u7ej04.cs#L40): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="u7ej04-l50"></a>

| Línea | Qué hace |
|---:|---|
| [50](u7ej04.cs#L50) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [52](u7ej04.cs#L52) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [53](u7ej04.cs#L53) | Termina aquí la función y devuelve `(char)Console.Read()`. |

<a id="u7ej04-l55"></a>

| Línea | Qué hace |
|---:|---|
| [55](u7ej04.cs#L55) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [57](u7ej04.cs#L57) | Intenta la operación que puede fallar. |
| [58](u7ej04.cs#L58) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [u7ej05.cs](u7ej05.cs)

Práctica u7ej05: sigue los argumentos, los valores iniciales y el resultado del código.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej05.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

Líneas [1–13](u7ej05.cs#L1): `// Práctica u7ej05: sigue los argumentos, los valores iniciales y el resultado del código.`. Las instrucciones se repiten en [u7ej04.cs, desde la línea 1](u7ej04.cs#L1); [leer la explicación línea por línea](EXPLICACIONES.md#u7ej04-l1).

<a id="u7ej05-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](u7ej05.cs#L14) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](u7ej05.cs#L16) | Fija el punto como separador decimal en la lectura y la impresión. |
| [17](u7ej05.cs#L17) | Guarda `""` en `linea`. |
| [18](u7ej05.cs#L18) | Guarda `new()` en `e`. |
| [19](u7ej05.cs#L19) | Guarda `null` en `dataFile`. |
| [20](u7ej05.cs#L20) | Guarda `Abrir_r("estud1.txt")` en `dataFile`. |
| [21](u7ej05.cs#L21) | Repite el bloque mientras `!(dataFile == null \|\| dataFile.EndOfStream)` se cumple. |
| [23](u7ej05.cs#L23) | Guarda `(dataFile?.ReadLine() ?? "")` en `linea`. |
| [24](u7ej05.cs#L24) | Imprime `$"{linea}"`. |
| [26](u7ej05.cs#L26) | Ejecuta `dataFile?.Dispose()` con los valores disponibles en este punto. |
| [27](u7ej05.cs#L27) | Termina aquí la función y devuelve `0`. |

<a id="u7ej05-l30"></a>

| Línea | Qué hace |
|---:|---|
| [30](u7ej05.cs#L30) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [32](u7ej05.cs#L32) | Intenta la operación que puede fallar. |
| [33](u7ej05.cs#L33) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [u7ej06.cs](u7ej06.cs)

Este programa usa una estructura para almacenar un registro en un archivo
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej06.cpp).

**Prueba:** comparación con C++. Entrada: `Ana ↵ 20 ↵ Calle ↵ Centro ↵ 000 ↵ N`.

<a id="u7ej06-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej06.cs#L2) | Habilita los tipos de `System.IO`. |
| [3](u7ej06.cs#L3) | Habilita los tipos de `System`. |
| [5](u7ej06.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u7ej06.cs#L7) | Define `class Info`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](u7ej06.cs#L9) | Guarda `""` en `nombre`. |
| [10](u7ej06.cs#L10) | Guarda `0` en `edad`. |
| [11](u7ej06.cs#L11) | Guarda `""` en `direccion1`. |
| [12](u7ej06.cs#L12) | Guarda `""` en `direccion2`. |
| [13](u7ej06.cs#L13) | Guarda `""` en `telefono`. |
| [16](u7ej06.cs#L16) | Guarda `51` en `NOMBRE_SIZE`. |
| [17](u7ej06.cs#L17) | Guarda `51` en `DIRECCION_SIZE`. |
| [18](u7ej06.cs#L18) | Guarda `14` en `TELEFONO_SIZE`. |

<a id="u7ej06-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](u7ej06.cs#L20) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [22](u7ej06.cs#L22) | Fija el punto como separador decimal en la lectura y la impresión. |
| [23](u7ej06.cs#L23) | Guarda `new()` en `personas`. |
| [25](u7ej06.cs#L25) | Guarda `'\0'` en `continuar`. |
| [27](u7ej06.cs#L27) | Guarda `null` en `archivoPersonas`. |
| [28](u7ej06.cs#L28) | Guarda `AbrirBinario("curso.dat", "a")` en `archivoPersonas`. |
| [29](u7ej06.cs#L29) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [32](u7ej06.cs#L32) | Muestra sin cambiar de línea `"Entre la siguiente informacion sobre una persona:\n"`. |
| [33](u7ej06.cs#L33) | Muestra sin cambiar de línea `"Nombre             : "`. |
| [34](u7ej06.cs#L34) | Lee una línea completa para `personas.nombre`. |
| [35](u7ej06.cs#L35) | Toma esta rama si `(personas.nombre.Length >= NOMBRE_SIZE) personas.nombre = personas.nombre[..(NOMBRE_SIZE - 1)]` se cumple. |
| [36](u7ej06.cs#L36) | Muestra sin cambiar de línea `"Edad               : "`. |
| [37](u7ej06.cs#L37) | Lee el siguiente dato y lo convierte a número para `personas.edad`. |
| [38](u7ej06.cs#L38) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [39](u7ej06.cs#L39) | Muestra sin cambiar de línea `"Direccion (linea 1): "`. |
| [40](u7ej06.cs#L40) | Lee una línea completa para `personas.direccion1`. |
| [41](u7ej06.cs#L41) | Toma esta rama si `(personas.direccion1.Length >= DIRECCION_SIZE) personas.direccion1 = personas.direccion1[..(DIRECCION_SIZE - 1)]` se cumple. |
| [42](u7ej06.cs#L42) | Muestra sin cambiar de línea `"Direccion (linea 2): "`. |
| [43](u7ej06.cs#L43) | Lee una línea completa para `personas.direccion2`. |
| [44](u7ej06.cs#L44) | Toma esta rama si `(personas.direccion2.Length >= DIRECCION_SIZE) personas.direccion2 = personas.direccion2[..(DIRECCION_SIZE - 1)]` se cumple. |
| [45](u7ej06.cs#L45) | Muestra sin cambiar de línea `"Telefono           : "`. |
| [46](u7ej06.cs#L46) | Lee una línea completa para `personas.telefono`. |
| [47](u7ej06.cs#L47) | Toma esta rama si `(personas.telefono.Length >= TELEFONO_SIZE) personas.telefono = personas.telefono[..(TELEFONO_SIZE - 1)]` se cumple. |
| [51](u7ej06.cs#L51) | Ejecuta `EscribirInfo(archivoPersonas, personas)` con los valores disponibles en este punto. |
| [52](u7ej06.cs#L52) | Muestra sin cambiar de línea `"Desea continuar? "`. |
| [53](u7ej06.cs#L53) | Guarda `LeerLetra()` en `continuar`. |
| [54](u7ej06.cs#L54) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [56](u7ej06.cs#L56) | Repite el bloque mientras `(continuar == 'S') \|\| (continuar == 's')` se cumple. |
| [58](u7ej06.cs#L58) | Ejecuta `archivoPersonas?.Dispose()` con los valores disponibles en este punto. |
| [59](u7ej06.cs#L59) | Termina aquí la función y devuelve `0`. |

Líneas [62–71](u7ej06.cs#L62): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="u7ej06-l72"></a>

| Línea | Qué hace |
|---:|---|
| [72](u7ej06.cs#L72) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [74](u7ej06.cs#L74) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [75](u7ej06.cs#L75) | Termina aquí la función y devuelve `(char)Console.Read()`. |

Líneas [77–86](u7ej06.cs#L77): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L137); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l137).

Líneas [87–93](u7ej06.cs#L87): `static byte[] TextoFijo(string texto, int longitud)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 147](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L147); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l147).

<a id="u7ej06-l94"></a>

| Línea | Qué hace |
|---:|---|
| [94](u7ej06.cs#L94) | Define `EscribirInfo` con los parámetros `FileStream? archivo, Info dato`. El cuerpo se ejecuta al invocarla. |
| [96](u7ej06.cs#L96) | Guarda `new byte[172]` en `bloque`. |
| [97](u7ej06.cs#L97) | Ejecuta `TextoFijo(dato.nombre, 51).CopyTo(bloque, 0)` con los valores disponibles en este punto. |
| [98](u7ej06.cs#L98) | Ejecuta `BitConverter.GetBytes(dato.edad).CopyTo(bloque, 52)` con los valores disponibles en este punto. |
| [99](u7ej06.cs#L99) | Ejecuta `TextoFijo(dato.direccion1, 51).CopyTo(bloque, 56)` con los valores disponibles en este punto. |
| [100](u7ej06.cs#L100) | Ejecuta `TextoFijo(dato.direccion2, 51).CopyTo(bloque, 107)` con los valores disponibles en este punto. |
| [101](u7ej06.cs#L101) | Ejecuta `TextoFijo(dato.telefono, 14).CopyTo(bloque, 158)` con los valores disponibles en este punto. |
| [102](u7ej06.cs#L102) | Ejecuta `archivo!.Write(bloque)` con los valores disponibles en este punto. |

## [u7ej07.cs](u7ej07.cs)

Este programa utiliza una estructura para leer un archivo binario
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej07.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

Líneas [1–19](u7ej07.cs#L1): `// Este programa utiliza una estructura para leer un archivo binario`. Las instrucciones se repiten en [u7ej06.cs, desde la línea 1](u7ej06.cs#L1); [leer la explicación línea por línea](EXPLICACIONES.md#u7ej06-l1).

<a id="u7ej07-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](u7ej07.cs#L20) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [22](u7ej07.cs#L22) | Fija el punto como separador decimal en la lectura y la impresión. |
| [23](u7ej07.cs#L23) | Guarda `new()` en `personas`. |
| [24](u7ej07.cs#L24) | Guarda `'\0'` en `continuar`. |
| [25](u7ej07.cs#L25) | Guarda `null` en `archivoPersonas`. |
| [26](u7ej07.cs#L26) | Guarda `false` en `finarchivoPersonas`. |
| [27](u7ej07.cs#L27) | Guarda `AbrirBinario("curso.dat", "r")` en `archivoPersonas`. |
| [29](u7ej07.cs#L29) | Toma esta rama si `archivoPersonas == null` se cumple. |
| [31](u7ej07.cs#L31) | Muestra sin cambiar de línea `"Error abriendo el archivo.\n"`. |
| [32](u7ej07.cs#L32) | Termina aquí la función y devuelve `0`. |
| [34](u7ej07.cs#L34) | Muestra sin cambiar de línea `"Aqui estan los registros en el archivo:\n\n"`. |
| [36](u7ej07.cs#L36) | Guarda `LeerInfo(archivoPersonas)` en `registroLeido0`. |
| [37](u7ej07.cs#L37) | Guarda `registroLeido0 == null` en `finarchivoPersonas`. |
| [38](u7ej07.cs#L38) | Toma esta rama si `registroLeido0 != null` se cumple. |
| [40](u7ej07.cs#L40) | Guarda `registroLeido0` en `personas`. |
| [43](u7ej07.cs#L43) | Repite el bloque mientras `!(finarchivoPersonas)` se cumple. |
| [46](u7ej07.cs#L46) | Muestra sin cambiar de línea `"Nombre             : "`. |
| [47](u7ej07.cs#L47) | Imprime `$"{personas.nombre}"`. |
| [48](u7ej07.cs#L48) | Muestra sin cambiar de línea `"Edad               : "`. |
| [49](u7ej07.cs#L49) | Imprime `$"{personas.edad}"`. |
| [50](u7ej07.cs#L50) | Muestra sin cambiar de línea `"Direccion (linea 1): "`. |
| [51](u7ej07.cs#L51) | Imprime `$"{personas.direccion1}"`. |
| [52](u7ej07.cs#L52) | Muestra sin cambiar de línea `"Direccion (linea 2): "`. |
| [53](u7ej07.cs#L53) | Imprime `$"{personas.direccion2}"`. |
| [54](u7ej07.cs#L54) | Muestra sin cambiar de línea `"Telefono           : "`. |
| [55](u7ej07.cs#L55) | Imprime `$"{personas.telefono}"`. |
| [57](u7ej07.cs#L57) | Muestra sin cambiar de línea `"\nPresione Enter para ver el proximo record.\n"`. |
| [58](u7ej07.cs#L58) | Guarda `(char)Console.Read()` en `continuar`. |
| [60](u7ej07.cs#L60) | Guarda `LeerInfo(archivoPersonas)` en `registroLeido1`. |
| [61](u7ej07.cs#L61) | Guarda `registroLeido1 == null` en `finarchivoPersonas`. |
| [62](u7ej07.cs#L62) | Toma esta rama si `registroLeido1 != null` se cumple. |
| [64](u7ej07.cs#L64) | Guarda `registroLeido1` en `personas`. |
| [67](u7ej07.cs#L67) | Muestra sin cambiar de línea `"Esa es toda la data en el archivo!\n"`. |
| [68](u7ej07.cs#L68) | Ejecuta `archivoPersonas?.Dispose()` con los valores disponibles en este punto. |
| [69](u7ej07.cs#L69) | Termina aquí la función y devuelve `0`. |

Líneas [72–81](u7ej07.cs#L72): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L137); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l137).

<a id="u7ej07-l82"></a>

| Línea | Qué hace |
|---:|---|
| [82](u7ej07.cs#L82) | Define `LeerInfo` con los parámetros `FileStream? archivo`. El cuerpo se ejecuta al invocarla. |
| [84](u7ej07.cs#L84) | Guarda `new byte[172]` en `bloque`. |
| [85](u7ej07.cs#L85) | Toma esta rama si `archivo == null \|\| archivo.ReadAtLeast(bloque, 172, false) != 172` se cumple. |
| [87](u7ej07.cs#L87) | Termina aquí la función y devuelve `null`. |
| [89](u7ej07.cs#L89) | Guarda `new Info()` en `dato`. |
| [90](u7ej07.cs#L90) | Guarda `System.Text.Encoding.UTF8.GetString(bloque, 0, 51).Split('\0')[0]` en `dato.nombre`. |
| [91](u7ej07.cs#L91) | Guarda `BitConverter.ToInt32(bloque, 52)` en `dato.edad`. |
| [92](u7ej07.cs#L92) | Guarda `System.Text.Encoding.UTF8.GetString(bloque, 56, 51).Split('\0')[0]` en `dato.direccion1`. |
| [93](u7ej07.cs#L93) | Guarda `System.Text.Encoding.UTF8.GetString(bloque, 107, 51).Split('\0')[0]` en `dato.direccion2`. |
| [94](u7ej07.cs#L94) | Guarda `System.Text.Encoding.UTF8.GetString(bloque, 158, 14).Split('\0')[0]` en `dato.telefono`. |
| [95](u7ej07.cs#L95) | Termina aquí la función y devuelve `dato`. |

## [u7ej08.cs](u7ej08.cs)

archivo en formato HTML
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej08.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej08-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej08.cs#L2) | Habilita los tipos de `System`. |
| [3](u7ej08.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](u7ej08.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u7ej08.cs#L7) | Define `class Info`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](u7ej08.cs#L9) | Guarda `""` en `nombre`. |
| [10](u7ej08.cs#L10) | Guarda `0` en `edad`. |
| [11](u7ej08.cs#L11) | Guarda `""` en `direccion1`. |
| [12](u7ej08.cs#L12) | Guarda `""` en `direccion2`. |
| [13](u7ej08.cs#L13) | Guarda `""` en `telefono`. |
| [16](u7ej08.cs#L16) | Guarda `51` en `NOMBRE_SIZE`. |
| [17](u7ej08.cs#L17) | Guarda `51` en `DIRECCION_SIZE`. |
| [18](u7ej08.cs#L18) | Guarda `14` en `TELEFONO_SIZE`. |

<a id="u7ej08-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](u7ej08.cs#L20) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [22](u7ej08.cs#L22) | Fija el punto como separador decimal en la lectura y la impresión. |
| [23](u7ej08.cs#L23) | Guarda `new()` en `personas`. |
| [24](u7ej08.cs#L24) | Guarda `'\0'` en `continuar`. |
| [25](u7ej08.cs#L25) | Guarda `null` en `archivoPersonas`. |
| [26](u7ej08.cs#L26) | Guarda `false` en `finarchivoPersonas`. |
| [27](u7ej08.cs#L27) | Guarda `null` en `htmlFile`. |
| [29](u7ej08.cs#L29) | Guarda `AbrirBinario("curso.dat", "r")` en `archivoPersonas`. |
| [30](u7ej08.cs#L30) | Guarda `Abrir_w("curso.html")` en `htmlFile`. |
| [31](u7ej08.cs#L31) | Toma esta rama si `archivoPersonas == null` se cumple. |
| [33](u7ej08.cs#L33) | Muestra sin cambiar de línea `"Error opening file. Program aborting.\n"`. |
| [34](u7ej08.cs#L34) | Termina aquí la función y devuelve `0`. |
| [36](u7ej08.cs#L36) | Muestra sin cambiar de línea `"Aqui estan los registros en el archivo:\n\n"`. |
| [37](u7ej08.cs#L37) | Guarda `LeerInfo(archivoPersonas)` en `registroLeido0`. |
| [38](u7ej08.cs#L38) | Guarda `registroLeido0 == null` en `finarchivoPersonas`. |
| [39](u7ej08.cs#L39) | Toma esta rama si `registroLeido0 != null` se cumple. |
| [41](u7ej08.cs#L41) | Guarda `registroLeido0` en `personas`. |
| [43](u7ej08.cs#L43) | Guarda `\"1\" cellpadding=\"1\">\n")` en `border`. |
| [44](u7ej08.cs#L44) | Ejecuta `htmlFile!.Write("<tr>\n")` con los valores disponibles en este punto. |
| [45](u7ej08.cs#L45) | Ejecuta `htmlFile!.Write("<th>Nombre</th><th>Edad</th><th>Direccion</th><th>Sector</th><th>Telefono</th>\n")` con los valores disponibles en este punto. |
| [46](u7ej08.cs#L46) | Ejecuta `htmlFile!.Write("</tr>\n")` con los valores disponibles en este punto. |
| [47](u7ej08.cs#L47) | Repite el bloque mientras `!(finarchivoPersonas)` se cumple. |
| [49](u7ej08.cs#L49) | Ejecuta `htmlFile!.Write("<tr>\n")` con los valores disponibles en este punto. |
| [50](u7ej08.cs#L50) | Ejecuta `htmlFile!.Write($"<td>{personas.nombre}</td><td>{personas.edad}</td><td>{personas.direccion1}</td><td>{personas.direccion2}</td><td>{personas.telefono}</td>\n")` con los valores disponibles en este punto. |
| [51](u7ej08.cs#L51) | Ejecuta `htmlFile!.Write("</tr>\n")` con los valores disponibles en este punto. |
| [52](u7ej08.cs#L52) | Guarda `LeerInfo(archivoPersonas)` en `registroLeido1`. |
| [53](u7ej08.cs#L53) | Guarda `registroLeido1 == null` en `finarchivoPersonas`. |
| [54](u7ej08.cs#L54) | Toma esta rama si `registroLeido1 != null` se cumple. |
| [56](u7ej08.cs#L56) | Guarda `registroLeido1` en `personas`. |
| [59](u7ej08.cs#L59) | Ejecuta `htmlFile!.Write("</table>")` con los valores disponibles en este punto. |
| [60](u7ej08.cs#L60) | Ejecuta `htmlFile?.Dispose()` con los valores disponibles en este punto. |
| [61](u7ej08.cs#L61) | Ejecuta `archivoPersonas?.Dispose()` con los valores disponibles en este punto. |
| [62](u7ej08.cs#L62) | Termina aquí la función y devuelve `0`. |

<a id="u7ej08-l65"></a>

| Línea | Qué hace |
|---:|---|
| [65](u7ej08.cs#L65) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [67](u7ej08.cs#L67) | Intenta la operación que puede fallar. |
| [68](u7ej08.cs#L68) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

Líneas [70–79](u7ej08.cs#L70): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L137); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l137).

Líneas [80–96](u7ej08.cs#L80): `static Info? LeerInfo(FileStream? archivo)`. Las instrucciones se repiten en [u7ej07.cs, desde la línea 82](u7ej07.cs#L82); [leer la explicación línea por línea](EXPLICACIONES.md#u7ej07-l82).

## [u7ej09.cs](u7ej09.cs)

Este programa demuestra el uso de la funcion seekg().
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej09.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej09-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej09.cs#L2) | Habilita los tipos de `System.IO`. |
| [3](u7ej09.cs#L3) | Habilita los tipos de `System`. |
| [5](u7ej09.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u7ej09-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u7ej09.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](u7ej09.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](u7ej09.cs#L10) | Guarda `'\0'` en `ch`. |
| [12](u7ej09.cs#L12) | Guarda `null` en `file`. |
| [13](u7ej09.cs#L13) | Guarda `AbrirBinario("letters.txt", "r")` en `file`. |
| [16](u7ej09.cs#L16) | Ejecuta `file!.Seek(5, SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [17](u7ej09.cs#L17) | Guarda `file!.ReadByte()` en `byteLeido1`. |
| [18](u7ej09.cs#L18) | Toma esta rama si `byteLeido1 >= 0` se cumple. |
| [20](u7ej09.cs#L20) | Guarda `(char)byteLeido1` en `ch`. |
| [22](u7ej09.cs#L22) | Imprime `$"5 bytes desde el inicio: {ch}"`. |
| [25](u7ej09.cs#L25) | Ejecuta `file!.Seek(-10, SeekOrigin.End)` con los valores disponibles en este punto. |
| [26](u7ej09.cs#L26) | Guarda `file!.ReadByte()` en `byteLeido2`. |
| [27](u7ej09.cs#L27) | Toma esta rama si `byteLeido2 >= 0` se cumple. |
| [29](u7ej09.cs#L29) | Guarda `(char)byteLeido2` en `ch`. |
| [31](u7ej09.cs#L31) | Imprime `$"10mo byte desde el fin: {ch}"`. |
| [34](u7ej09.cs#L34) | Ejecuta `file!.Seek(3, SeekOrigin.Current)` con los valores disponibles en este punto. |
| [35](u7ej09.cs#L35) | Guarda `file!.ReadByte()` en `byteLeido3`. |
| [36](u7ej09.cs#L36) | Toma esta rama si `byteLeido3 >= 0` se cumple. |
| [38](u7ej09.cs#L38) | Guarda `(char)byteLeido3` en `ch`. |
| [40](u7ej09.cs#L40) | Imprime `$"3 bytes desde la poscion actual: {ch}"`. |
| [41](u7ej09.cs#L41) | Ejecuta `file?.Dispose()` con los valores disponibles en este punto. |
| [42](u7ej09.cs#L42) | Termina aquí la función y devuelve `0`. |

Líneas [45–55](u7ej09.cs#L45): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L137); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l137).

## [u7ej10.cs](u7ej10.cs)

Este programa lee de forma aleatoria un registro en un archivo
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej10.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej10-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej10.cs#L2) | Habilita los tipos de `System.IO`. |
| [3](u7ej10.cs#L3) | Habilita los tipos de `System`. |
| [5](u7ej10.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u7ej10.cs#L7) | Define `class Info`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](u7ej10.cs#L9) | Guarda `""` en `name`. |
| [10](u7ej10.cs#L10) | Guarda `0` en `age`. |
| [11](u7ej10.cs#L11) | Guarda `""` en `address1`. |
| [12](u7ej10.cs#L12) | Guarda `""` en `address2`. |
| [13](u7ej10.cs#L13) | Guarda `""` en `phone`. |
| [16](u7ej10.cs#L16) | Guarda `51` en `NAME_SIZE`. |
| [17](u7ej10.cs#L17) | Guarda `51` en `ADDR_SIZE`. |
| [18](u7ej10.cs#L18) | Guarda `14` en `PHONE_SIZE`. |

<a id="u7ej10-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](u7ej10.cs#L20) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [22](u7ej10.cs#L22) | Fija el punto como separador decimal en la lectura y la impresión. |
| [23](u7ej10.cs#L23) | Guarda `new()` en `person`. |
| [24](u7ej10.cs#L24) | Guarda `null` en `people`. |
| [26](u7ej10.cs#L26) | Guarda `AbrirBinario("curso.dat", "r")` en `people`. |
| [28](u7ej10.cs#L28) | Toma esta rama si `people == null` se cumple. |
| [30](u7ej10.cs#L30) | Muestra sin cambiar de línea `"Error abriendo el archivo.  Fin del programa.\n"`. |
| [31](u7ej10.cs#L31) | Termina aquí la función y devuelve `0`. |
| [34](u7ej10.cs#L34) | Muestra sin cambiar de línea `"Record 1:\n"`. |
| [35](u7ej10.cs#L35) | Ejecuta `people!.Seek(byteNum(1), SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [36](u7ej10.cs#L36) | Guarda `LeerInfo(people)` en `registroLeido0`. |
| [37](u7ej10.cs#L37) | Toma esta rama si `registroLeido0 != null` se cumple. |
| [39](u7ej10.cs#L39) | Guarda `registroLeido0` en `person`. |
| [41](u7ej10.cs#L41) | Ejecuta `showRec(person)` con los valores disponibles en este punto. |
| [43](u7ej10.cs#L43) | Muestra sin cambiar de línea `"\nRecord 0:\n"`. |
| [44](u7ej10.cs#L44) | Ejecuta `people!.Seek(byteNum(0), SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [45](u7ej10.cs#L45) | Guarda `LeerInfo(people)` en `registroLeido1`. |
| [46](u7ej10.cs#L46) | Toma esta rama si `registroLeido1 != null` se cumple. |
| [48](u7ej10.cs#L48) | Guarda `registroLeido1` en `person`. |
| [50](u7ej10.cs#L50) | Ejecuta `showRec(person)` con los valores disponibles en este punto. |
| [52](u7ej10.cs#L52) | Ejecuta `people?.Dispose()` con los valores disponibles en este punto. |
| [53](u7ej10.cs#L53) | Termina aquí la función y devuelve `0`. |

<a id="u7ej10-l56"></a>

| Línea | Qué hace |
|---:|---|
| [56](u7ej10.cs#L56) | Define `byteNum` con los parámetros `int recNum`. El cuerpo se ejecuta al invocarla. |
| [58](u7ej10.cs#L58) | Termina aquí la función y devuelve `172 * recNum`. |

<a id="u7ej10-l61"></a>

| Línea | Qué hace |
|---:|---|
| [61](u7ej10.cs#L61) | Define `showRec` con los parámetros `Info record`. El cuerpo se ejecuta al invocarla. |
| [63](u7ej10.cs#L63) | Muestra sin cambiar de línea `"Nombre             : "`. |
| [64](u7ej10.cs#L64) | Imprime `$"{record.name}"`. |
| [65](u7ej10.cs#L65) | Muestra sin cambiar de línea `"Edad               : "`. |
| [66](u7ej10.cs#L66) | Imprime `$"{record.age}"`. |
| [67](u7ej10.cs#L67) | Muestra sin cambiar de línea `"Direccion (linea 1): "`. |
| [68](u7ej10.cs#L68) | Imprime `$"{record.address1}"`. |
| [69](u7ej10.cs#L69) | Muestra sin cambiar de línea `"Direccion (linea 2): "`. |
| [70](u7ej10.cs#L70) | Imprime `$"{record.address2}"`. |
| [71](u7ej10.cs#L71) | Muestra sin cambiar de línea `"Telefono           : "`. |
| [72](u7ej10.cs#L72) | Imprime `$"{record.phone}"`. |

Líneas [75–84](u7ej10.cs#L75): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L137); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l137).

<a id="u7ej10-l85"></a>

| Línea | Qué hace |
|---:|---|
| [85](u7ej10.cs#L85) | Define `LeerInfo` con los parámetros `FileStream? archivo`. El cuerpo se ejecuta al invocarla. |
| [87](u7ej10.cs#L87) | Guarda `new byte[172]` en `bloque`. |
| [88](u7ej10.cs#L88) | Toma esta rama si `archivo == null \|\| archivo.ReadAtLeast(bloque, 172, false) != 172` se cumple. |
| [90](u7ej10.cs#L90) | Termina aquí la función y devuelve `null`. |
| [92](u7ej10.cs#L92) | Guarda `new Info()` en `dato`. |
| [93](u7ej10.cs#L93) | Guarda `System.Text.Encoding.UTF8.GetString(bloque, 0, 51).Split('\0')[0]` en `dato.name`. |
| [94](u7ej10.cs#L94) | Guarda `BitConverter.ToInt32(bloque, 52)` en `dato.age`. |
| [95](u7ej10.cs#L95) | Guarda `System.Text.Encoding.UTF8.GetString(bloque, 56, 51).Split('\0')[0]` en `dato.address1`. |
| [96](u7ej10.cs#L96) | Guarda `System.Text.Encoding.UTF8.GetString(bloque, 107, 51).Split('\0')[0]` en `dato.address2`. |
| [97](u7ej10.cs#L97) | Guarda `System.Text.Encoding.UTF8.GetString(bloque, 158, 14).Split('\0')[0]` en `dato.phone`. |
| [98](u7ej10.cs#L98) | Termina aquí la función y devuelve `dato`. |

## [u7ej11.cs](u7ej11.cs)

Este programa demuestra el uso de la funcion tellg
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej11.cpp).

**Prueba:** comparación con C++. Entrada: `2 S 27 N`.

<a id="u7ej11-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej11.cs#L2) | Habilita los tipos de `System.IO`. |
| [3](u7ej11.cs#L3) | Habilita los tipos de `System`. |
| [5](u7ej11.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u7ej11-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u7ej11.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](u7ej11.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](u7ej11.cs#L10) | Guarda `0` en `offset`. |
| [12](u7ej11.cs#L12) | Guarda `0` en `numBytes`. |
| [14](u7ej11.cs#L14) | Guarda `'\0'` en `ch`. |
| [16](u7ej11.cs#L16) | Guarda `'\0'` en `again`. |
| [19](u7ej11.cs#L19) | Guarda `null` en `file`. |
| [20](u7ej11.cs#L20) | Guarda `AbrirBinario("letters.txt", "r")` en `file`. |
| [22](u7ej11.cs#L22) | Ejecuta `file!.Seek(0, SeekOrigin.End)` con los valores disponibles en este punto. |
| [23](u7ej11.cs#L23) | Guarda `file!.Position` en `numBytes`. |
| [24](u7ej11.cs#L24) | Muestra sin cambiar de línea `$"El archivo tiene {numBytes} bytes.\n"`. |
| [26](u7ej11.cs#L26) | Ejecuta `file!.Seek(0, SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [28](u7ej11.cs#L28) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [31](u7ej11.cs#L31) | Imprime `$"Posicion actual: {file!.Position}"`. |
| [33](u7ej11.cs#L33) | Muestra sin cambiar de línea `"Entre la posicion (offset) a la que quiere moverse desde el inicio: "`. |
| [34](u7ej11.cs#L34) | Lee el siguiente dato y lo convierte a número para `offset`. |
| [37](u7ej11.cs#L37) | Toma esta rama si `offset >= numBytes` se cumple. |
| [39](u7ej11.cs#L39) | Muestra sin cambiar de línea `"No puede leer una posicion luego del fin del archivo.\n"`. |
| [41](u7ej11.cs#L41) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [43](u7ej11.cs#L43) | Ejecuta `file!.Seek(offset, SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [44](u7ej11.cs#L44) | Guarda `file!.ReadByte()` en `byteLeido1`. |
| [45](u7ej11.cs#L45) | Toma esta rama si `byteLeido1 >= 0` se cumple. |
| [47](u7ej11.cs#L47) | Guarda `(char)byteLeido1` en `ch`. |
| [49](u7ej11.cs#L49) | Imprime `$"Caracter leido: {ch}"`. |
| [51](u7ej11.cs#L51) | Muestra sin cambiar de línea `"Leer otro caracter (S/N)? "`. |
| [52](u7ej11.cs#L52) | Guarda `LeerLetra()` en `again`. |
| [54](u7ej11.cs#L54) | Repite el bloque mientras `(again == 'S') \|\| (again == 's')` se cumple. |
| [57](u7ej11.cs#L57) | Ejecuta `file?.Dispose()` con los valores disponibles en este punto. |
| [58](u7ej11.cs#L58) | Termina aquí la función y devuelve `0`. |

Líneas [61–70](u7ej11.cs#L61): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="u7ej11-l71"></a>

| Línea | Qué hace |
|---:|---|
| [71](u7ej11.cs#L71) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [73](u7ej11.cs#L73) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [74](u7ej11.cs#L74) | Termina aquí la función y devuelve `(char)Console.Read()`. |

Líneas [76–86](u7ej11.cs#L76): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L137); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l137).

## [u7ej12.cs](u7ej12.cs)

Programa que agrega registros a un archivo (los registros no tendran datos)
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej12.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej12-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej12.cs#L2) | Habilita los tipos de `System.IO`. |
| [3](u7ej12.cs#L3) | Habilita los tipos de `System`. |
| [5](u7ej12.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u7ej12.cs#L7) | Define `class InventoryItem`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](u7ej12.cs#L9) | Guarda `""` en `desc`. |
| [10](u7ej12.cs#L10) | Guarda `0` en `qty`. |
| [11](u7ej12.cs#L11) | Guarda `0` en `price`. |
| [14](u7ej12.cs#L14) | Guarda `31` en `DESC_SIZE`. |
| [15](u7ej12.cs#L15) | Guarda `5` en `NUM_RECORDS`. |

<a id="u7ej12-l17"></a>

| Línea | Qué hace |
|---:|---|
| [17](u7ej12.cs#L17) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [19](u7ej12.cs#L19) | Fija el punto como separador decimal en la lectura y la impresión. |
| [21](u7ej12.cs#L21) | Guarda `new InventoryItem { desc = "", qty = 0, price = 0.0 }` en `record`. |
| [23](u7ej12.cs#L23) | Guarda `null` en `inventory`. |
| [24](u7ej12.cs#L24) | Guarda `AbrirBinario("invent.dat", "w")` en `inventory`. |
| [26](u7ej12.cs#L26) | Controla el índice con inicialización, condición de continuación y actualización: `int count = 0; count < NUM_RECORDS; count++`. |
| [28](u7ej12.cs#L28) | Imprime `$"Escribiendo el record {count}"`. |
| [29](u7ej12.cs#L29) | Ejecuta `EscribirInventoryItem(inventory, record)` con los valores disponibles en este punto. |
| [32](u7ej12.cs#L32) | Ejecuta `inventory?.Dispose()` con los valores disponibles en este punto. |
| [33](u7ej12.cs#L33) | Termina aquí la función y devuelve `0`. |

Líneas [36–45](u7ej12.cs#L36): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L137); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l137).

Líneas [46–52](u7ej12.cs#L46): `static byte[] TextoFijo(string texto, int longitud)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 147](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L147); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l147).

<a id="u7ej12-l53"></a>

| Línea | Qué hace |
|---:|---|
| [53](u7ej12.cs#L53) | Define `EscribirInventoryItem` con los parámetros `FileStream? archivo, InventoryItem dato`. El cuerpo se ejecuta al invocarla. |
| [55](u7ej12.cs#L55) | Guarda `new byte[48]` en `bloque`. |
| [56](u7ej12.cs#L56) | Ejecuta `TextoFijo(dato.desc, 31).CopyTo(bloque, 0)` con los valores disponibles en este punto. |
| [57](u7ej12.cs#L57) | Ejecuta `BitConverter.GetBytes(dato.qty).CopyTo(bloque, 32)` con los valores disponibles en este punto. |
| [58](u7ej12.cs#L58) | Ejecuta `BitConverter.GetBytes(dato.price).CopyTo(bloque, 40)` con los valores disponibles en este punto. |
| [59](u7ej12.cs#L59) | Ejecuta `archivo!.Write(bloque)` con los valores disponibles en este punto. |

## [u7ej13.cs](u7ej13.cs)

Este programa muestra el contenido del archivo de inventario
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej13.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej13-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej13.cs#L2) | Habilita los tipos de `System.IO`. |
| [3](u7ej13.cs#L3) | Habilita los tipos de `System`. |
| [5](u7ej13.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u7ej13.cs#L7) | Define `class InventoryItem`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](u7ej13.cs#L9) | Guarda `""` en `desc`. |
| [10](u7ej13.cs#L10) | Guarda `0` en `qty`. |
| [11](u7ej13.cs#L11) | Guarda `0` en `price`. |
| [14](u7ej13.cs#L14) | Guarda `31` en `DESC_SIZE`. |

<a id="u7ej13-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](u7ej13.cs#L16) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [18](u7ej13.cs#L18) | Fija el punto como separador decimal en la lectura y la impresión. |
| [19](u7ej13.cs#L19) | Guarda `new()` en `record`. |
| [22](u7ej13.cs#L22) | Guarda `null` en `inventory`. |
| [23](u7ej13.cs#L23) | Guarda `AbrirBinario("invent.dat", "r")` en `inventory`. |
| [24](u7ej13.cs#L24) | Guarda `false` en `fininventory`. |
| [27](u7ej13.cs#L27) | Guarda `LeerInventoryItem(inventory)` en `registroLeido0`. |
| [28](u7ej13.cs#L28) | Guarda `registroLeido0 == null` en `fininventory`. |
| [29](u7ej13.cs#L29) | Toma esta rama si `registroLeido0 != null` se cumple. |
| [31](u7ej13.cs#L31) | Guarda `registroLeido0` en `record`. |
| [36](u7ej13.cs#L36) | Repite el bloque mientras `!(fininventory)` se cumple. |
| [38](u7ej13.cs#L38) | Muestra sin cambiar de línea `"Descripcion: "`. |
| [39](u7ej13.cs#L39) | Imprime `$"{record.desc}"`. |
| [40](u7ej13.cs#L40) | Muestra sin cambiar de línea `"Cantidad   : "`. |
| [41](u7ej13.cs#L41) | Imprime `$"{record.qty}"`. |
| [42](u7ej13.cs#L42) | Muestra sin cambiar de línea `"Precio     : "`. |
| [43](u7ej13.cs#L43) | Imprime `$"{record.price:g6}\n"`. |
| [44](u7ej13.cs#L44) | Guarda `LeerInventoryItem(inventory)` en `registroLeido1`. |
| [45](u7ej13.cs#L45) | Guarda `registroLeido1 == null` en `fininventory`. |
| [46](u7ej13.cs#L46) | Toma esta rama si `registroLeido1 != null` se cumple. |
| [48](u7ej13.cs#L48) | Guarda `registroLeido1` en `record`. |
| [52](u7ej13.cs#L52) | Ejecuta `inventory?.Dispose()` con los valores disponibles en este punto. |
| [53](u7ej13.cs#L53) | Termina aquí la función y devuelve `0`. |

Líneas [56–65](u7ej13.cs#L56): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L137); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l137).

<a id="u7ej13-l66"></a>

| Línea | Qué hace |
|---:|---|
| [66](u7ej13.cs#L66) | Define `LeerInventoryItem` con los parámetros `FileStream? archivo`. El cuerpo se ejecuta al invocarla. |
| [68](u7ej13.cs#L68) | Guarda `new byte[48]` en `bloque`. |
| [69](u7ej13.cs#L69) | Toma esta rama si `archivo == null \|\| archivo.ReadAtLeast(bloque, 48, false) != 48` se cumple. |
| [71](u7ej13.cs#L71) | Termina aquí la función y devuelve `null`. |
| [73](u7ej13.cs#L73) | Guarda `new InventoryItem()` en `dato`. |
| [74](u7ej13.cs#L74) | Guarda `System.Text.Encoding.UTF8.GetString(bloque, 0, 31).Split('\0')[0]` en `dato.desc`. |
| [75](u7ej13.cs#L75) | Guarda `BitConverter.ToInt32(bloque, 32)` en `dato.qty`. |
| [76](u7ej13.cs#L76) | Guarda `BitConverter.ToDouble(bloque, 40)` en `dato.price`. |
| [77](u7ej13.cs#L77) | Termina aquí la función y devuelve `dato`. |

## [u7ej14.cs](u7ej14.cs)

Este programa permite al usuario editar un registro en especifico
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej14.cpp).

**Prueba:** comparación con C++. Entrada: `0 ↵ Goma ↵ 3 17.5`.

Líneas [1–15](u7ej14.cs#L1): `// Este programa permite al usuario editar un registro en especifico`. Las instrucciones se repiten en [u7ej13.cs, desde la línea 1](u7ej13.cs#L1); [leer la explicación línea por línea](EXPLICACIONES.md#u7ej13-l1).

<a id="u7ej14-l16"></a>

| Línea | Qué hace |
|---:|---|
| [16](u7ej14.cs#L16) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [18](u7ej14.cs#L18) | Fija el punto como separador decimal en la lectura y la impresión. |
| [19](u7ej14.cs#L19) | Guarda `new()` en `record`. |
| [21](u7ej14.cs#L21) | Guarda `0` en `recNum`. |
| [24](u7ej14.cs#L24) | Guarda `null` en `inventory`. |
| [25](u7ej14.cs#L25) | Guarda `AbrirBinario("invent.dat", "r+")` en `inventory`. |
| [27](u7ej14.cs#L27) | Muestra sin cambiar de línea `"Que record desea editar? "`. |
| [28](u7ej14.cs#L28) | Lee el siguiente dato y lo convierte a número para `recNum`. |
| [30](u7ej14.cs#L30) | Ejecuta `inventory!.Seek(recNum * 48, SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [31](u7ej14.cs#L31) | Guarda `LeerInventoryItem(inventory)` en `registroLeido0`. |
| [32](u7ej14.cs#L32) | Toma esta rama si `registroLeido0 != null` se cumple. |
| [34](u7ej14.cs#L34) | Guarda `registroLeido0` en `record`. |
| [37](u7ej14.cs#L37) | Muestra sin cambiar de línea `"Descripcion: "`. |
| [38](u7ej14.cs#L38) | Imprime `$"{record.desc}"`. |
| [39](u7ej14.cs#L39) | Muestra sin cambiar de línea `"Cantidad   : "`. |
| [40](u7ej14.cs#L40) | Imprime `$"{record.qty}"`. |
| [41](u7ej14.cs#L41) | Muestra sin cambiar de línea `"Precio     : "`. |
| [42](u7ej14.cs#L42) | Imprime `$"{record.price:g6}\n"`. |
| [44](u7ej14.cs#L44) | Muestra sin cambiar de línea `"Introduzca los nuevos datos:\n"`. |
| [45](u7ej14.cs#L45) | Muestra sin cambiar de línea `"Descripcion: "`. |
| [46](u7ej14.cs#L46) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [47](u7ej14.cs#L47) | Lee una línea completa para `record.desc`. |
| [48](u7ej14.cs#L48) | Toma esta rama si `(record.desc.Length >= DESC_SIZE) record.desc = record.desc[..(DESC_SIZE - 1)]` se cumple. |
| [49](u7ej14.cs#L49) | Muestra sin cambiar de línea `"Cantidad   : "`. |
| [50](u7ej14.cs#L50) | Lee el siguiente dato y lo convierte a número para `record.qty`. |
| [51](u7ej14.cs#L51) | Muestra sin cambiar de línea `"Precio     : "`. |
| [52](u7ej14.cs#L52) | Lee el siguiente dato y lo convierte a número para `record.price`. |
| [54](u7ej14.cs#L54) | Ejecuta `inventory!.Seek(recNum * 48, SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [56](u7ej14.cs#L56) | Ejecuta `EscribirInventoryItem(inventory, record)` con los valores disponibles en este punto. |
| [58](u7ej14.cs#L58) | Ejecuta `inventory?.Dispose()` con los valores disponibles en este punto. |
| [59](u7ej14.cs#L59) | Termina aquí la función y devuelve `0`. |

Líneas [62–71](u7ej14.cs#L62): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

Líneas [72–81](u7ej14.cs#L72): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L137); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l137).

Líneas [82–88](u7ej14.cs#L82): `static byte[] TextoFijo(string texto, int longitud)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 147](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L147); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l147).

Líneas [89–102](u7ej14.cs#L89): `static InventoryItem? LeerInventoryItem(FileStream? archivo)`. Las instrucciones se repiten en [u7ej13.cs, desde la línea 66](u7ej13.cs#L66); [leer la explicación línea por línea](EXPLICACIONES.md#u7ej13-l66).

Líneas [103–112](u7ej14.cs#L103): `static void EscribirInventoryItem(FileStream? archivo, InventoryItem dato)`. Las instrucciones se repiten en [u7ej12.cs, desde la línea 53](u7ej12.cs#L53); [leer la explicación línea por línea](EXPLICACIONES.md#u7ej12-l53).

## [u7ej15.cs](u7ej15.cs)

vacation packages.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej15.cpp).

**Prueba:** comparación con C++. Entrada: `reservas.dat ↵ 1 1 2 1 Y 5 x 6`.

<a id="u7ej15-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej15.cs#L2) | Habilita los tipos de `System.IO`. |
| [3](u7ej15.cs#L3) | Habilita los tipos de `System`. |
| [5](u7ej15.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u7ej15.cs#L7) | Define `class Package1`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](u7ej15.cs#L9) | Guarda `0` en `num`. |
| [10](u7ej15.cs#L10) | Guarda `0` en `beginners`. |
| [11](u7ej15.cs#L11) | Guarda `0` en `advanced`. |
| [12](u7ej15.cs#L12) | Guarda `0` en `needEquip`. |
| [13](u7ej15.cs#L13) | Guarda `0` en `baseCharges`. |
| [14](u7ej15.cs#L14) | Guarda `0` en `charges`. |
| [15](u7ej15.cs#L15) | Guarda `0` en `instruction`. |
| [16](u7ej15.cs#L16) | Guarda `0` en `equipment`. |
| [17](u7ej15.cs#L17) | Guarda `0` en `discount`. |
| [18](u7ej15.cs#L18) | Guarda `0` en `deposit`. |
| [21](u7ej15.cs#L21) | Define `class Package2`: agrupa los datos o comportamientos que se usarán juntos. |
| [23](u7ej15.cs#L23) | Guarda `0` en `num`. |
| [24](u7ej15.cs#L24) | Guarda `0` en `beginners`. |
| [25](u7ej15.cs#L25) | Guarda `0` en `advanced`. |
| [26](u7ej15.cs#L26) | Guarda `0` en `baseCharges`. |
| [27](u7ej15.cs#L27) | Guarda `0` en `charges`. |
| [28](u7ej15.cs#L28) | Guarda `0` en `instruction`. |
| [29](u7ej15.cs#L29) | Guarda `0` en `discount`. |
| [30](u7ej15.cs#L30) | Guarda `0` en `deposit`. |
| [33](u7ej15.cs#L33) | Define `class Package3`: agrupa los datos o comportamientos que se usarán juntos. |
| [35](u7ej15.cs#L35) | Guarda `0` en `num`. |
| [36](u7ej15.cs#L36) | Guarda `0` en `lodge1`. |
| [37](u7ej15.cs#L37) | Guarda `0` en `lodge2`. |
| [38](u7ej15.cs#L38) | Guarda `0` en `baseCharges`. |
| [39](u7ej15.cs#L39) | Guarda `0` en `charges`. |
| [40](u7ej15.cs#L40) | Guarda `0` en `discount`. |
| [41](u7ej15.cs#L41) | Guarda `0` en `lodging`. |
| [42](u7ej15.cs#L42) | Guarda `0` en `deposit`. |
| [45](u7ej15.cs#L45) | Define `class Package4`: agrupa los datos o comportamientos que se usarán juntos. |
| [47](u7ej15.cs#L47) | Guarda `0` en `num`. |
| [48](u7ej15.cs#L48) | Guarda `0` en `needEquip`. |
| [49](u7ej15.cs#L49) | Guarda `0` en `baseCharges`. |
| [50](u7ej15.cs#L50) | Guarda `0` en `charges`. |
| [51](u7ej15.cs#L51) | Guarda `0` en `equipment`. |
| [52](u7ej15.cs#L52) | Guarda `0` en `discount`. |
| [53](u7ej15.cs#L53) | Guarda `0` en `deposit`. |
| [56](u7ej15.cs#L56) | Define `class Pack`: agrupa los datos o comportamientos que se usarán juntos. |
| [58](u7ej15.cs#L58) | Guarda `new()` en `climb`. |
| [59](u7ej15.cs#L59) | Guarda `new()` en `scuba`. |
| [60](u7ej15.cs#L60) | Guarda `new()` en `sky`. |
| [61](u7ej15.cs#L61) | Guarda `new()` en `spel`. |
| [64](u7ej15.cs#L64) | Define `class Reservation`: agrupa los datos o comportamientos que se usarán juntos. |
| [66](u7ej15.cs#L66) | Guarda `0` en `packNum`. |
| [67](u7ej15.cs#L67) | Guarda `new()` en `packs`. |
| [70](u7ej15.cs#L70) | Guarda `350.0` en `CLIMB_RATE`. |
| [71](u7ej15.cs#L71) | Guarda `1000.0` en `SCUBA_RATE`. |
| [72](u7ej15.cs#L72) | Guarda `400.0` en `SKY_DIVE_RATE`. |
| [73](u7ej15.cs#L73) | Guarda `700.0` en `CAVE_RATE`. |
| [74](u7ej15.cs#L74) | Guarda `100.0` en `CLIMB_INSTRUCT`. |
| [75](u7ej15.cs#L75) | Guarda `100.0` en `SCUBA_INSTRUCT`. |
| [76](u7ej15.cs#L76) | Guarda `40.0` en `DAILY_CAMP_RENTAL`. |
| [77](u7ej15.cs#L77) | Guarda `65.0` en `DAY_LODGE_1`. |
| [78](u7ej15.cs#L78) | Guarda `120.0` en `DAY_LODGE_2`. |

<a id="u7ej15-l80"></a>

| Línea | Qué hace |
|---:|---|
| [80](u7ej15.cs#L80) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [82](u7ej15.cs#L82) | Fija el punto como separador decimal en la lectura y la impresión. |
| [83](u7ej15.cs#L83) | Guarda `0` en `selection`. |
| [84](u7ej15.cs#L84) | Guarda `new()` en `group`. |
| [85](u7ej15.cs#L85) | Guarda `null` en `file`. |
| [86](u7ej15.cs#L86) | Guarda `abrirReserva()` en `file`. |
| [87](u7ej15.cs#L87) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [89](u7ej15.cs#L89) | Guarda `menu()` en `selection`. |
| [90](u7ej15.cs#L90) | Toma esta rama si `selection == 1` se cumple. |
| [92](u7ej15.cs#L92) | Ejecuta `climbing(group)` con los valores disponibles en este punto. |
| [94](u7ej15.cs#L94) | Toma esta rama si `if (selection == 2)` se cumple. |
| [96](u7ej15.cs#L96) | Ejecuta `scuba(group)` con los valores disponibles en este punto. |
| [98](u7ej15.cs#L98) | Toma esta rama si `if (selection == 3)` se cumple. |
| [100](u7ej15.cs#L100) | Ejecuta `skyDive(group)` con los valores disponibles en este punto. |
| [102](u7ej15.cs#L102) | Toma esta rama si `if (selection == 4)` se cumple. |
| [104](u7ej15.cs#L104) | Ejecuta `spelunk(group)` con los valores disponibles en este punto. |
| [106](u7ej15.cs#L106) | Toma esta rama si `if (selection == 5)` se cumple. |
| [108](u7ej15.cs#L108) | Ejecuta `showRes(file)` con los valores disponibles en este punto. |
| [110](u7ej15.cs#L110) | Toma esta rama si `if (selection == 6)` se cumple. |
| [112](u7ej15.cs#L112) | Muestra sin cambiar de línea `"Exiting program.\n\n"`. |
| [114](u7ej15.cs#L114) | Toma esta rama si `selection < 5` se cumple. |
| [116](u7ej15.cs#L116) | Ejecuta `displayInfo(group)` con los valores disponibles en este punto. |
| [117](u7ej15.cs#L117) | Ejecuta `saveInfo(group, file)` con los valores disponibles en este punto. |
| [120](u7ej15.cs#L120) | Repite el bloque mientras `selection != 6` se cumple. |
| [121](u7ej15.cs#L121) | Ejecuta `file?.Dispose()` con los valores disponibles en este punto. |
| [122](u7ej15.cs#L122) | Termina aquí la función y devuelve `0`. |

<a id="u7ej15-l125"></a>

| Línea | Qué hace |
|---:|---|
| [125](u7ej15.cs#L125) | Define `abrirReserva` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [127](u7ej15.cs#L127) | Guarda `null` en `file`. |
| [128](u7ej15.cs#L128) | Guarda `256` en `SIZE`. |
| [129](u7ej15.cs#L129) | Guarda `""` en `fileName`. |
| [130](u7ej15.cs#L130) | Muestra sin cambiar de línea `"File name: "`. |
| [131](u7ej15.cs#L131) | Lee una línea completa para `fileName`. |
| [132](u7ej15.cs#L132) | Toma esta rama si `(fileName.Length >= SIZE) fileName = fileName[..(SIZE - 1)]` se cumple. |
| [133](u7ej15.cs#L133) | Guarda `AbrirBinario(fileName, "r+")` en `file`. |
| [134](u7ej15.cs#L134) | Toma esta rama si `file == null` se cumple. |
| [136](u7ej15.cs#L136) | Muestra sin cambiar de línea `$"Creating {fileName}...\n"`. |
| [138](u7ej15.cs#L138) | Guarda `AbrirBinario(fileName, "w")` en `file`. |
| [140](u7ej15.cs#L140) | Ejecuta `file?.Dispose()` con los valores disponibles en este punto. |
| [142](u7ej15.cs#L142) | Guarda `AbrirBinario(fileName, "r+")` en `file`. |
| [144](u7ej15.cs#L144) | Termina aquí la función y devuelve `file`. |

<a id="u7ej15-l147"></a>

| Línea | Qué hace |
|---:|---|
| [147](u7ej15.cs#L147) | Define `saveInfo` con los parámetros `Reservation group, FileStream? file`. El cuerpo se ejecuta al invocarla. |
| [149](u7ej15.cs#L149) | Guarda `'\0'` en `yorN`. |
| [150](u7ej15.cs#L150) | Muestra sin cambiar de línea `"Do you want to save this data? (Y/N) "`. |
| [151](u7ej15.cs#L151) | Guarda `LeerLetra()` en `yorN`. |
| [152](u7ej15.cs#L152) | Guarda `char.ToUpperInvariant(yorN)` en `yorN`. |
| [154](u7ej15.cs#L154) | Repite el bloque mientras `(yorN != 'Y') && (yorN != 'N')` se cumple. |
| [156](u7ej15.cs#L156) | Muestra sin cambiar de línea `"Please enter Y or N\n"`. |
| [157](u7ej15.cs#L157) | Guarda `LeerLetra()` en `yorN`. |
| [158](u7ej15.cs#L158) | Guarda `char.ToUpperInvariant(yorN)` en `yorN`. |
| [161](u7ej15.cs#L161) | Toma esta rama si `yorN == 'Y'` se cumple. |
| [163](u7ej15.cs#L163) | Muestra sin cambiar de línea `"Saving reservation data.\n"`. |
| [164](u7ej15.cs#L164) | Ejecuta `EscribirReservation(file, group)` con los valores disponibles en este punto. |
| [165](u7ej15.cs#L165) | Toma esta rama si `file == null` se cumple. |
| [167](u7ej15.cs#L167) | Muestra sin cambiar de línea `"Could not write to file!\n"`. |

<a id="u7ej15-l172"></a>

| Línea | Qué hace |
|---:|---|
| [172](u7ej15.cs#L172) | Define `menu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [174](u7ej15.cs#L174) | Guarda `0` en `choice`. |
| [175](u7ej15.cs#L175) | Muestra sin cambiar de línea `"High Adventure Travel Agency\n"`. |
| [176](u7ej15.cs#L176) | Muestra sin cambiar de línea `"----------------------------\n"`. |
| [177](u7ej15.cs#L177) | Muestra sin cambiar de línea `"1) Devil's Courthouse Adventure Weekend\n"`. |
| [178](u7ej15.cs#L178) | Muestra sin cambiar de línea `"2) Scuba Bahama\n"`. |
| [179](u7ej15.cs#L179) | Muestra sin cambiar de línea `"3) Sky Dive Colorado\n"`. |
| [180](u7ej15.cs#L180) | Muestra sin cambiar de línea `"4) Barron Cliff Spelunk\n"`. |
| [181](u7ej15.cs#L181) | Muestra sin cambiar de línea `"5) Show Booked Reservations\n"`. |
| [182](u7ej15.cs#L182) | Muestra sin cambiar de línea `"6) Exit Program\n\n"`. |
| [183](u7ej15.cs#L183) | Muestra sin cambiar de línea `"Enter 1, 2, 3, 4, 5, or 6: "`. |
| [184](u7ej15.cs#L184) | Lee el siguiente dato y lo convierte a número para `choice`. |
| [185](u7ej15.cs#L185) | Repite el bloque mientras `(choice < 1) \|\| (choice > 6)` se cumple. |
| [187](u7ej15.cs#L187) | Muestra sin cambiar de línea `"Invalid Selection\n"`. |
| [188](u7ej15.cs#L188) | Lee el siguiente dato y lo convierte a número para `choice`. |
| [190](u7ej15.cs#L190) | Termina aquí la función y devuelve `choice`. |

<a id="u7ej15-l193"></a>

| Línea | Qué hace |
|---:|---|
| [193](u7ej15.cs#L193) | Define `climbing` con los parámetros `Reservation group`. El cuerpo se ejecuta al invocarla. |
| [195](u7ej15.cs#L195) | Guarda `1` en `group.packNum`. |
| [196](u7ej15.cs#L196) | Muestra sin cambiar de línea `"\nDevil's Courthouse Adventure Weekend\n"`. |
| [197](u7ej15.cs#L197) | Muestra sin cambiar de línea `"------------------------------------\n"`. |
| [198](u7ej15.cs#L198) | Muestra sin cambiar de línea `"How many will be going who need an instructor? "`. |
| [199](u7ej15.cs#L199) | Lee el siguiente dato y lo convierte a número para `group.packs.climb.beginners`. |
| [200](u7ej15.cs#L200) | Muestra sin cambiar de línea `"How many advanced climbers will be going? "`. |
| [201](u7ej15.cs#L201) | Lee el siguiente dato y lo convierte a número para `group.packs.climb.advanced`. |
| [202](u7ej15.cs#L202) | Guarda `group.packs.climb.beginners + group.packs.climb.advanced` en `group.packs.climb.num`. |
| [203](u7ej15.cs#L203) | Muestra sin cambiar de línea `"How many will rent camping equipment? "`. |
| [204](u7ej15.cs#L204) | Lee el siguiente dato y lo convierte a número para `group.packs.climb.needEquip`. |
| [206](u7ej15.cs#L206) | Guarda `group.packs.climb.num * CLIMB_RATE` en `group.packs.climb.baseCharges`. |
| [207](u7ej15.cs#L207) | Guarda `group.packs.climb.baseCharges` en `group.packs.climb.charges`. |
| [209](u7ej15.cs#L209) | Toma esta rama si `group.packs.climb.num > 4` se cumple. |
| [211](u7ej15.cs#L211) | Guarda `group.packs.climb.charges * .1` en `group.packs.climb.discount`. |
| [212](u7ej15.cs#L212) | Resta del valor anterior de `group.packs.climb.charges` la expresión `group.packs.climb.discount`. |
| [214](u7ej15.cs#L214) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [216](u7ej15.cs#L216) | Guarda `0` en `group.packs.climb.discount`. |
| [219](u7ej15.cs#L219) | Guarda `group.packs.climb.beginners * CLIMB_INSTRUCT` en `group.packs.climb.instruction`. |
| [220](u7ej15.cs#L220) | Añade al valor anterior de `group.packs.climb.charges` la expresión `group.packs.climb.instruction`. |
| [222](u7ej15.cs#L222) | Guarda `group.packs.climb.needEquip * DAILY_CAMP_RENTAL * 4` en `group.packs.climb.equipment`. |
| [223](u7ej15.cs#L223) | Añade al valor anterior de `group.packs.climb.charges` la expresión `group.packs.climb.equipment`. |
| [225](u7ej15.cs#L225) | Guarda `group.packs.climb.charges / 2.0` en `group.packs.climb.deposit`. |

<a id="u7ej15-l228"></a>

| Línea | Qué hace |
|---:|---|
| [228](u7ej15.cs#L228) | Define `scuba` con los parámetros `Reservation group`. El cuerpo se ejecuta al invocarla. |
| [230](u7ej15.cs#L230) | Guarda `2` en `group.packNum`. |
| [231](u7ej15.cs#L231) | Muestra sin cambiar de línea `"\nScuba Bahama\n"`. |
| [232](u7ej15.cs#L232) | Muestra sin cambiar de línea `"------------------------------------\n"`. |
| [233](u7ej15.cs#L233) | Muestra sin cambiar de línea `"How many will be going who need an instructor? "`. |
| [234](u7ej15.cs#L234) | Lee el siguiente dato y lo convierte a número para `group.packs.scuba.beginners`. |
| [235](u7ej15.cs#L235) | Muestra sin cambiar de línea `"How many advanced scuba divers will be going? "`. |
| [236](u7ej15.cs#L236) | Lee el siguiente dato y lo convierte a número para `group.packs.scuba.advanced`. |
| [237](u7ej15.cs#L237) | Guarda `group.packs.scuba.beginners + group.packs.scuba.advanced` en `group.packs.scuba.num`. |
| [239](u7ej15.cs#L239) | Guarda `group.packs.scuba.num * SCUBA_RATE` en `group.packs.scuba.baseCharges`. |
| [240](u7ej15.cs#L240) | Guarda `group.packs.scuba.baseCharges` en `group.packs.scuba.charges`. |
| [242](u7ej15.cs#L242) | Toma esta rama si `group.packs.scuba.num > 4` se cumple. |
| [244](u7ej15.cs#L244) | Guarda `group.packs.scuba.charges * .1` en `group.packs.scuba.discount`. |
| [245](u7ej15.cs#L245) | Resta del valor anterior de `group.packs.scuba.charges` la expresión `group.packs.scuba.discount`. |
| [247](u7ej15.cs#L247) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [249](u7ej15.cs#L249) | Guarda `0` en `group.packs.scuba.discount`. |
| [252](u7ej15.cs#L252) | Guarda `group.packs.scuba.beginners * SCUBA_INSTRUCT` en `group.packs.scuba.instruction`. |
| [253](u7ej15.cs#L253) | Añade al valor anterior de `group.packs.scuba.charges` la expresión `group.packs.scuba.instruction`. |
| [255](u7ej15.cs#L255) | Guarda `group.packs.scuba.charges / 2.0` en `group.packs.scuba.deposit`. |

<a id="u7ej15-l258"></a>

| Línea | Qué hace |
|---:|---|
| [258](u7ej15.cs#L258) | Define `skyDive` con los parámetros `Reservation group`. El cuerpo se ejecuta al invocarla. |
| [260](u7ej15.cs#L260) | Guarda `3` en `group.packNum`. |
| [261](u7ej15.cs#L261) | Muestra sin cambiar de línea `"\nSky Dive Colorado\n"`. |
| [262](u7ej15.cs#L262) | Muestra sin cambiar de línea `"------------------------------------\n"`. |
| [263](u7ej15.cs#L263) | Muestra sin cambiar de línea `"How many will be going? "`. |
| [264](u7ej15.cs#L264) | Lee el siguiente dato y lo convierte a número para `group.packs.sky.num`. |
| [266](u7ej15.cs#L266) | Guarda `group.packs.sky.num * SKY_DIVE_RATE` en `group.packs.sky.baseCharges`. |
| [267](u7ej15.cs#L267) | Guarda `group.packs.sky.baseCharges` en `group.packs.sky.charges`. |
| [269](u7ej15.cs#L269) | Toma esta rama si `group.packs.sky.num > 4` se cumple. |
| [271](u7ej15.cs#L271) | Guarda `group.packs.sky.charges * .1` en `group.packs.sky.discount`. |
| [272](u7ej15.cs#L272) | Resta del valor anterior de `group.packs.sky.charges` la expresión `group.packs.sky.discount`. |
| [274](u7ej15.cs#L274) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [276](u7ej15.cs#L276) | Guarda `0` en `group.packs.sky.discount`. |
| [279](u7ej15.cs#L279) | Muestra sin cambiar de línea `"How may will stay at Wilderness Lodge? "`. |
| [280](u7ej15.cs#L280) | Lee el siguiente dato y lo convierte a número para `group.packs.sky.lodge1`. |
| [281](u7ej15.cs#L281) | Muestra sin cambiar de línea `"How many will stay at Luxury Inn? "`. |
| [282](u7ej15.cs#L282) | Lee el siguiente dato y lo convierte a número para `group.packs.sky.lodge2`. |
| [283](u7ej15.cs#L283) | Guarda `(group.packs.sky.lodge1 * DAY_LODGE_1) + (group.packs.sky.lodge2 * DAY_LODGE_2)` en `group.packs.sky.lodging`. |
| [284](u7ej15.cs#L284) | Añade al valor anterior de `group.packs.sky.charges` la expresión `group.packs.sky.lodging`. |
| [286](u7ej15.cs#L286) | Guarda `group.packs.sky.charges / 2.0` en `group.packs.sky.deposit`. |

<a id="u7ej15-l289"></a>

| Línea | Qué hace |
|---:|---|
| [289](u7ej15.cs#L289) | Define `spelunk` con los parámetros `Reservation group`. El cuerpo se ejecuta al invocarla. |
| [291](u7ej15.cs#L291) | Guarda `4` en `group.packNum`. |
| [292](u7ej15.cs#L292) | Muestra sin cambiar de línea `"\nBarron Cliff spelunk Weekend\n"`. |
| [293](u7ej15.cs#L293) | Muestra sin cambiar de línea `"------------------------------------\n"`. |
| [294](u7ej15.cs#L294) | Muestra sin cambiar de línea `"How many will be going? "`. |
| [295](u7ej15.cs#L295) | Lee el siguiente dato y lo convierte a número para `group.packs.spel.num`. |
| [296](u7ej15.cs#L296) | Muestra sin cambiar de línea `"How many will rent camping equipment? "`. |
| [297](u7ej15.cs#L297) | Lee el siguiente dato y lo convierte a número para `group.packs.spel.needEquip`. |
| [299](u7ej15.cs#L299) | Guarda `group.packs.spel.num * CAVE_RATE` en `group.packs.spel.baseCharges`. |
| [300](u7ej15.cs#L300) | Guarda `group.packs.spel.baseCharges` en `group.packs.spel.charges`. |
| [302](u7ej15.cs#L302) | Toma esta rama si `group.packs.spel.num > 4` se cumple. |
| [304](u7ej15.cs#L304) | Guarda `group.packs.spel.charges * .1` en `group.packs.spel.discount`. |
| [305](u7ej15.cs#L305) | Resta del valor anterior de `group.packs.spel.charges` la expresión `group.packs.spel.discount`. |
| [307](u7ej15.cs#L307) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [309](u7ej15.cs#L309) | Guarda `0` en `group.packs.spel.discount`. |
| [312](u7ej15.cs#L312) | Guarda `group.packs.spel.needEquip * DAILY_CAMP_RENTAL * 4` en `group.packs.spel.equipment`. |
| [313](u7ej15.cs#L313) | Añade al valor anterior de `group.packs.spel.charges` la expresión `group.packs.spel.equipment`. |
| [315](u7ej15.cs#L315) | Guarda `group.packs.spel.charges / 2.0` en `group.packs.spel.deposit`. |

<a id="u7ej15-l318"></a>

| Línea | Qué hace |
|---:|---|
| [318](u7ej15.cs#L318) | Define `displayInfo` con los parámetros `Reservation group`. El cuerpo se ejecuta al invocarla. |
| [320](u7ej15.cs#L320) | Toma esta rama si `group.packNum == 1` se cumple. |
| [322](u7ej15.cs#L322) | Ejecuta `displayPack1(group)` con los valores disponibles en este punto. |
| [324](u7ej15.cs#L324) | Toma esta rama si `if (group.packNum == 2)` se cumple. |
| [326](u7ej15.cs#L326) | Ejecuta `displayPack2(group)` con los valores disponibles en este punto. |
| [328](u7ej15.cs#L328) | Toma esta rama si `if (group.packNum == 3)` se cumple. |
| [330](u7ej15.cs#L330) | Ejecuta `displayPack3(group)` con los valores disponibles en este punto. |
| [332](u7ej15.cs#L332) | Toma esta rama si `if (group.packNum == 4)` se cumple. |
| [334](u7ej15.cs#L334) | Ejecuta `displayPack4(group)` con los valores disponibles en este punto. |
| [336](u7ej15.cs#L336) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [338](u7ej15.cs#L338) | Muestra sin cambiar de línea `"ERROR: Invalid package number.\n"`. |

<a id="u7ej15-l342"></a>

| Línea | Qué hace |
|---:|---|
| [342](u7ej15.cs#L342) | Define `displayPack1` con los parámetros `Reservation group`. El cuerpo se ejecuta al invocarla. |
| [344](u7ej15.cs#L344) | Muestra sin cambiar de línea `"Package: Devil's Courthouse Adventure Weekend\n"`. |
| [345](u7ej15.cs#L345) | Imprime `$"Number in party:  {group.packs.climb.num}"`. |
| [346](u7ej15.cs#L346) | Imprime `$"Base charges: ${group.packs.climb.baseCharges:F2}"`. |
| [347](u7ej15.cs#L347) | Imprime `$"Instruction cost: ${group.packs.climb.instruction:F2}"`. |
| [348](u7ej15.cs#L348) | Imprime `$"Equipment rental: ${group.packs.climb.equipment:F2}"`. |
| [349](u7ej15.cs#L349) | Imprime `$"Discount: ${group.packs.climb.discount:F2}"`. |
| [350](u7ej15.cs#L350) | Imprime `$"Total charges: ${group.packs.climb.charges:F2}"`. |
| [351](u7ej15.cs#L351) | Imprime `$"Required deposit: ${group.packs.climb.deposit:F2}\n"`. |

<a id="u7ej15-l354"></a>

| Línea | Qué hace |
|---:|---|
| [354](u7ej15.cs#L354) | Define `displayPack2` con los parámetros `Reservation group`. El cuerpo se ejecuta al invocarla. |
| [356](u7ej15.cs#L356) | Muestra sin cambiar de línea `"Package: Scuba Bahama\n"`. |
| [357](u7ej15.cs#L357) | Imprime `$"Number in party:  {group.packs.scuba.num}"`. |
| [358](u7ej15.cs#L358) | Imprime `$"Base charges: ${group.packs.scuba.baseCharges:F2}"`. |
| [359](u7ej15.cs#L359) | Imprime `$"Instruction cost: ${group.packs.scuba.instruction:F2}"`. |
| [360](u7ej15.cs#L360) | Imprime `$"Discount: ${group.packs.scuba.discount:F2}"`. |
| [361](u7ej15.cs#L361) | Imprime `$"Total charges: ${group.packs.scuba.charges:F2}"`. |
| [362](u7ej15.cs#L362) | Imprime `$"Required deposit: ${group.packs.scuba.deposit:F2}\n"`. |

<a id="u7ej15-l365"></a>

| Línea | Qué hace |
|---:|---|
| [365](u7ej15.cs#L365) | Define `displayPack3` con los parámetros `Reservation group`. El cuerpo se ejecuta al invocarla. |
| [367](u7ej15.cs#L367) | Muestra sin cambiar de línea `"Package: Sky Dive Colorado\n"`. |
| [368](u7ej15.cs#L368) | Imprime `$"Number in party:  {group.packs.sky.num}"`. |
| [369](u7ej15.cs#L369) | Imprime `$"Base charges: ${group.packs.sky.baseCharges:F2}"`. |
| [370](u7ej15.cs#L370) | Imprime `$"Lodging: ${group.packs.sky.lodging:F2}"`. |
| [371](u7ej15.cs#L371) | Imprime `$"Discount: ${group.packs.sky.discount:F2}"`. |
| [372](u7ej15.cs#L372) | Imprime `$"Total charges: ${group.packs.sky.charges:F2}"`. |
| [373](u7ej15.cs#L373) | Imprime `$"Required deposit: ${group.packs.sky.deposit:F2}\n"`. |

<a id="u7ej15-l376"></a>

| Línea | Qué hace |
|---:|---|
| [376](u7ej15.cs#L376) | Define `displayPack4` con los parámetros `Reservation group`. El cuerpo se ejecuta al invocarla. |
| [378](u7ej15.cs#L378) | Muestra sin cambiar de línea `"Package: Barron Cliff Spelunk\n"`. |
| [379](u7ej15.cs#L379) | Imprime `$"Number in party:  {group.packs.spel.num}"`. |
| [380](u7ej15.cs#L380) | Imprime `$"Base charges: ${group.packs.spel.baseCharges:F2}"`. |
| [381](u7ej15.cs#L381) | Imprime `$"Equipment rental: ${group.packs.spel.equipment:F2}"`. |
| [382](u7ej15.cs#L382) | Imprime `$"Discount: ${group.packs.spel.discount:F2}"`. |
| [383](u7ej15.cs#L383) | Imprime `$"Total charges: ${group.packs.spel.charges:F2}"`. |
| [384](u7ej15.cs#L384) | Imprime `$"Required deposit: ${group.packs.spel.deposit:F2}\n"`. |

<a id="u7ej15-l387"></a>

| Línea | Qué hace |
|---:|---|
| [387](u7ej15.cs#L387) | Define `showRes` con los parámetros `FileStream? file`. El cuerpo se ejecuta al invocarla. |
| [389](u7ej15.cs#L389) | Declara `bool finfile` para usar ese dato con el tipo indicado. |
| [390](u7ej15.cs#L390) | Guarda `new()` en `temp`. |
| [391](u7ej15.cs#L391) | Guarda `""` en `skip`. |
| [392](u7ej15.cs#L392) | Ejecuta `file!.Seek(0, SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [394](u7ej15.cs#L394) | Guarda `LeerReservation(file)` en `registroLeido0`. |
| [395](u7ej15.cs#L395) | Guarda `registroLeido0 == null` en `finfile`. |
| [396](u7ej15.cs#L396) | Toma esta rama si `registroLeido0 != null` se cumple. |
| [398](u7ej15.cs#L398) | Guarda `registroLeido0` en `temp`. |
| [400](u7ej15.cs#L400) | Repite el bloque mientras `!(finfile)` se cumple. |
| [402](u7ej15.cs#L402) | Ejecuta `displayInfo(temp)` con los valores disponibles en este punto. |
| [403](u7ej15.cs#L403) | Muestra sin cambiar de línea `"Type a character and press Enter to continue:"`. |
| [404](u7ej15.cs#L404) | Lee el siguiente dato para `skip`. |
| [405](u7ej15.cs#L405) | Guarda `LeerReservation(file)` en `registroLeido1`. |
| [406](u7ej15.cs#L406) | Guarda `registroLeido1 == null` en `finfile`. |
| [407](u7ej15.cs#L407) | Toma esta rama si `registroLeido1 != null` se cumple. |
| [409](u7ej15.cs#L409) | Guarda `registroLeido1` en `temp`. |
| [412](u7ej15.cs#L412) | Toma esta rama si `file == null` se cumple. |

Líneas [418–427](u7ej15.cs#L418): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="u7ej15-l428"></a>

| Línea | Qué hace |
|---:|---|
| [428](u7ej15.cs#L428) | Define `LeerLetra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [430](u7ej15.cs#L430) | Repite el bloque mientras `Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read(` se cumple. |
| [431](u7ej15.cs#L431) | Termina aquí la función y devuelve `(char)Console.Read()`. |

Líneas [433–442](u7ej15.cs#L433): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L137); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l137).

Líneas [443–449](u7ej15.cs#L443): `static byte[] TextoFijo(string texto, int longitud)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 147](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L147); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l147).

<a id="u7ej15-l450"></a>

| Línea | Qué hace |
|---:|---|
| [450](u7ej15.cs#L450) | Define `LeerReservation` con los parámetros `FileStream? archivo`. El cuerpo se ejecuta al invocarla. |
| [452](u7ej15.cs#L452) | Guarda `new byte[72]` en `bloque`. |
| [453](u7ej15.cs#L453) | Toma esta rama si `archivo == null \|\| archivo.ReadAtLeast(bloque, 72, false) != 72` se cumple. |
| [455](u7ej15.cs#L455) | Termina aquí la función y devuelve `null`. |
| [457](u7ej15.cs#L457) | Guarda `new Reservation()` en `dato`. |
| [458](u7ej15.cs#L458) | Guarda `BitConverter.ToInt32(bloque, 0)` en `dato.packNum`. |
| [459](u7ej15.cs#L459) | Toma esta rama si `dato.packNum == 1` se cumple. |
| [461](u7ej15.cs#L461) | Guarda `BitConverter.ToInt32(bloque, 0)` en `dato.packNum`. |
| [462](u7ej15.cs#L462) | Guarda `BitConverter.ToInt32(bloque, 8)` en `dato.packs.climb.num`. |
| [463](u7ej15.cs#L463) | Guarda `BitConverter.ToInt32(bloque, 12)` en `dato.packs.climb.beginners`. |
| [464](u7ej15.cs#L464) | Guarda `BitConverter.ToInt32(bloque, 16)` en `dato.packs.climb.advanced`. |
| [465](u7ej15.cs#L465) | Guarda `BitConverter.ToInt32(bloque, 20)` en `dato.packs.climb.needEquip`. |
| [466](u7ej15.cs#L466) | Guarda `BitConverter.ToDouble(bloque, 24)` en `dato.packs.climb.baseCharges`. |
| [467](u7ej15.cs#L467) | Guarda `BitConverter.ToDouble(bloque, 32)` en `dato.packs.climb.charges`. |
| [468](u7ej15.cs#L468) | Guarda `BitConverter.ToDouble(bloque, 40)` en `dato.packs.climb.instruction`. |
| [469](u7ej15.cs#L469) | Guarda `BitConverter.ToDouble(bloque, 48)` en `dato.packs.climb.equipment`. |
| [470](u7ej15.cs#L470) | Guarda `BitConverter.ToDouble(bloque, 56)` en `dato.packs.climb.discount`. |
| [471](u7ej15.cs#L471) | Guarda `BitConverter.ToDouble(bloque, 64)` en `dato.packs.climb.deposit`. |
| [473](u7ej15.cs#L473) | Toma esta rama si `dato.packNum == 2` se cumple. |
| [475](u7ej15.cs#L475) | Guarda `BitConverter.ToInt32(bloque, 0)` en `dato.packNum`. |
| [476](u7ej15.cs#L476) | Guarda `BitConverter.ToInt32(bloque, 8)` en `dato.packs.scuba.num`. |
| [477](u7ej15.cs#L477) | Guarda `BitConverter.ToInt32(bloque, 12)` en `dato.packs.scuba.beginners`. |
| [478](u7ej15.cs#L478) | Guarda `BitConverter.ToInt32(bloque, 16)` en `dato.packs.scuba.advanced`. |
| [479](u7ej15.cs#L479) | Guarda `BitConverter.ToDouble(bloque, 24)` en `dato.packs.scuba.baseCharges`. |
| [480](u7ej15.cs#L480) | Guarda `BitConverter.ToDouble(bloque, 32)` en `dato.packs.scuba.charges`. |
| [481](u7ej15.cs#L481) | Guarda `BitConverter.ToDouble(bloque, 40)` en `dato.packs.scuba.instruction`. |
| [482](u7ej15.cs#L482) | Guarda `BitConverter.ToDouble(bloque, 48)` en `dato.packs.scuba.discount`. |
| [483](u7ej15.cs#L483) | Guarda `BitConverter.ToDouble(bloque, 56)` en `dato.packs.scuba.deposit`. |
| [485](u7ej15.cs#L485) | Toma esta rama si `dato.packNum == 3` se cumple. |
| [487](u7ej15.cs#L487) | Guarda `BitConverter.ToInt32(bloque, 0)` en `dato.packNum`. |
| [488](u7ej15.cs#L488) | Guarda `BitConverter.ToInt32(bloque, 8)` en `dato.packs.sky.num`. |
| [489](u7ej15.cs#L489) | Guarda `BitConverter.ToInt32(bloque, 12)` en `dato.packs.sky.lodge1`. |
| [490](u7ej15.cs#L490) | Guarda `BitConverter.ToInt32(bloque, 16)` en `dato.packs.sky.lodge2`. |
| [491](u7ej15.cs#L491) | Guarda `BitConverter.ToDouble(bloque, 24)` en `dato.packs.sky.baseCharges`. |
| [492](u7ej15.cs#L492) | Guarda `BitConverter.ToDouble(bloque, 32)` en `dato.packs.sky.charges`. |
| [493](u7ej15.cs#L493) | Guarda `BitConverter.ToDouble(bloque, 40)` en `dato.packs.sky.discount`. |
| [494](u7ej15.cs#L494) | Guarda `BitConverter.ToDouble(bloque, 48)` en `dato.packs.sky.lodging`. |
| [495](u7ej15.cs#L495) | Guarda `BitConverter.ToDouble(bloque, 56)` en `dato.packs.sky.deposit`. |
| [497](u7ej15.cs#L497) | Toma esta rama si `dato.packNum == 4` se cumple. |
| [499](u7ej15.cs#L499) | Guarda `BitConverter.ToInt32(bloque, 0)` en `dato.packNum`. |
| [500](u7ej15.cs#L500) | Guarda `BitConverter.ToInt32(bloque, 8)` en `dato.packs.spel.num`. |
| [501](u7ej15.cs#L501) | Guarda `BitConverter.ToInt32(bloque, 12)` en `dato.packs.spel.needEquip`. |
| [502](u7ej15.cs#L502) | Guarda `BitConverter.ToDouble(bloque, 16)` en `dato.packs.spel.baseCharges`. |
| [503](u7ej15.cs#L503) | Guarda `BitConverter.ToDouble(bloque, 24)` en `dato.packs.spel.charges`. |
| [504](u7ej15.cs#L504) | Guarda `BitConverter.ToDouble(bloque, 32)` en `dato.packs.spel.equipment`. |
| [505](u7ej15.cs#L505) | Guarda `BitConverter.ToDouble(bloque, 40)` en `dato.packs.spel.discount`. |
| [506](u7ej15.cs#L506) | Guarda `BitConverter.ToDouble(bloque, 48)` en `dato.packs.spel.deposit`. |
| [508](u7ej15.cs#L508) | Termina aquí la función y devuelve `dato`. |

<a id="u7ej15-l511"></a>

| Línea | Qué hace |
|---:|---|
| [511](u7ej15.cs#L511) | Define `EscribirReservation` con los parámetros `FileStream? archivo, Reservation dato`. El cuerpo se ejecuta al invocarla. |
| [513](u7ej15.cs#L513) | Guarda `new byte[72]` en `bloque`. |
| [514](u7ej15.cs#L514) | Toma esta rama si `dato.packNum == 1` se cumple. |
| [516](u7ej15.cs#L516) | Ejecuta `BitConverter.GetBytes(dato.packNum).CopyTo(bloque, 0)` con los valores disponibles en este punto. |
| [517](u7ej15.cs#L517) | Ejecuta `BitConverter.GetBytes(dato.packs.climb.num).CopyTo(bloque, 8)` con los valores disponibles en este punto. |
| [518](u7ej15.cs#L518) | Ejecuta `BitConverter.GetBytes(dato.packs.climb.beginners).CopyTo(bloque, 12)` con los valores disponibles en este punto. |
| [519](u7ej15.cs#L519) | Ejecuta `BitConverter.GetBytes(dato.packs.climb.advanced).CopyTo(bloque, 16)` con los valores disponibles en este punto. |
| [520](u7ej15.cs#L520) | Ejecuta `BitConverter.GetBytes(dato.packs.climb.needEquip).CopyTo(bloque, 20)` con los valores disponibles en este punto. |
| [521](u7ej15.cs#L521) | Ejecuta `BitConverter.GetBytes(dato.packs.climb.baseCharges).CopyTo(bloque, 24)` con los valores disponibles en este punto. |
| [522](u7ej15.cs#L522) | Ejecuta `BitConverter.GetBytes(dato.packs.climb.charges).CopyTo(bloque, 32)` con los valores disponibles en este punto. |
| [523](u7ej15.cs#L523) | Ejecuta `BitConverter.GetBytes(dato.packs.climb.instruction).CopyTo(bloque, 40)` con los valores disponibles en este punto. |
| [524](u7ej15.cs#L524) | Ejecuta `BitConverter.GetBytes(dato.packs.climb.equipment).CopyTo(bloque, 48)` con los valores disponibles en este punto. |
| [525](u7ej15.cs#L525) | Ejecuta `BitConverter.GetBytes(dato.packs.climb.discount).CopyTo(bloque, 56)` con los valores disponibles en este punto. |
| [526](u7ej15.cs#L526) | Ejecuta `BitConverter.GetBytes(dato.packs.climb.deposit).CopyTo(bloque, 64)` con los valores disponibles en este punto. |
| [528](u7ej15.cs#L528) | Toma esta rama si `dato.packNum == 2` se cumple. |
| [530](u7ej15.cs#L530) | Ejecuta `BitConverter.GetBytes(dato.packNum).CopyTo(bloque, 0)` con los valores disponibles en este punto. |
| [531](u7ej15.cs#L531) | Ejecuta `BitConverter.GetBytes(dato.packs.scuba.num).CopyTo(bloque, 8)` con los valores disponibles en este punto. |
| [532](u7ej15.cs#L532) | Ejecuta `BitConverter.GetBytes(dato.packs.scuba.beginners).CopyTo(bloque, 12)` con los valores disponibles en este punto. |
| [533](u7ej15.cs#L533) | Ejecuta `BitConverter.GetBytes(dato.packs.scuba.advanced).CopyTo(bloque, 16)` con los valores disponibles en este punto. |
| [534](u7ej15.cs#L534) | Ejecuta `BitConverter.GetBytes(dato.packs.scuba.baseCharges).CopyTo(bloque, 24)` con los valores disponibles en este punto. |
| [535](u7ej15.cs#L535) | Ejecuta `BitConverter.GetBytes(dato.packs.scuba.charges).CopyTo(bloque, 32)` con los valores disponibles en este punto. |
| [536](u7ej15.cs#L536) | Ejecuta `BitConverter.GetBytes(dato.packs.scuba.instruction).CopyTo(bloque, 40)` con los valores disponibles en este punto. |
| [537](u7ej15.cs#L537) | Ejecuta `BitConverter.GetBytes(dato.packs.scuba.discount).CopyTo(bloque, 48)` con los valores disponibles en este punto. |
| [538](u7ej15.cs#L538) | Ejecuta `BitConverter.GetBytes(dato.packs.scuba.deposit).CopyTo(bloque, 56)` con los valores disponibles en este punto. |
| [540](u7ej15.cs#L540) | Toma esta rama si `dato.packNum == 3` se cumple. |
| [542](u7ej15.cs#L542) | Ejecuta `BitConverter.GetBytes(dato.packNum).CopyTo(bloque, 0)` con los valores disponibles en este punto. |
| [543](u7ej15.cs#L543) | Ejecuta `BitConverter.GetBytes(dato.packs.sky.num).CopyTo(bloque, 8)` con los valores disponibles en este punto. |
| [544](u7ej15.cs#L544) | Ejecuta `BitConverter.GetBytes(dato.packs.sky.lodge1).CopyTo(bloque, 12)` con los valores disponibles en este punto. |
| [545](u7ej15.cs#L545) | Ejecuta `BitConverter.GetBytes(dato.packs.sky.lodge2).CopyTo(bloque, 16)` con los valores disponibles en este punto. |
| [546](u7ej15.cs#L546) | Ejecuta `BitConverter.GetBytes(dato.packs.sky.baseCharges).CopyTo(bloque, 24)` con los valores disponibles en este punto. |
| [547](u7ej15.cs#L547) | Ejecuta `BitConverter.GetBytes(dato.packs.sky.charges).CopyTo(bloque, 32)` con los valores disponibles en este punto. |
| [548](u7ej15.cs#L548) | Ejecuta `BitConverter.GetBytes(dato.packs.sky.discount).CopyTo(bloque, 40)` con los valores disponibles en este punto. |
| [549](u7ej15.cs#L549) | Ejecuta `BitConverter.GetBytes(dato.packs.sky.lodging).CopyTo(bloque, 48)` con los valores disponibles en este punto. |
| [550](u7ej15.cs#L550) | Ejecuta `BitConverter.GetBytes(dato.packs.sky.deposit).CopyTo(bloque, 56)` con los valores disponibles en este punto. |
| [552](u7ej15.cs#L552) | Toma esta rama si `dato.packNum == 4` se cumple. |
| [554](u7ej15.cs#L554) | Ejecuta `BitConverter.GetBytes(dato.packNum).CopyTo(bloque, 0)` con los valores disponibles en este punto. |
| [555](u7ej15.cs#L555) | Ejecuta `BitConverter.GetBytes(dato.packs.spel.num).CopyTo(bloque, 8)` con los valores disponibles en este punto. |
| [556](u7ej15.cs#L556) | Ejecuta `BitConverter.GetBytes(dato.packs.spel.needEquip).CopyTo(bloque, 12)` con los valores disponibles en este punto. |
| [557](u7ej15.cs#L557) | Ejecuta `BitConverter.GetBytes(dato.packs.spel.baseCharges).CopyTo(bloque, 16)` con los valores disponibles en este punto. |
| [558](u7ej15.cs#L558) | Ejecuta `BitConverter.GetBytes(dato.packs.spel.charges).CopyTo(bloque, 24)` con los valores disponibles en este punto. |
| [559](u7ej15.cs#L559) | Ejecuta `BitConverter.GetBytes(dato.packs.spel.equipment).CopyTo(bloque, 32)` con los valores disponibles en este punto. |
| [560](u7ej15.cs#L560) | Ejecuta `BitConverter.GetBytes(dato.packs.spel.discount).CopyTo(bloque, 40)` con los valores disponibles en este punto. |
| [561](u7ej15.cs#L561) | Ejecuta `BitConverter.GetBytes(dato.packs.spel.deposit).CopyTo(bloque, 48)` con los valores disponibles en este punto. |
| [563](u7ej15.cs#L563) | Ejecuta `archivo!.Write(bloque)` con los valores disponibles en este punto. |

## [u7ej16.cs](u7ej16.cs)

Sigue los datos desde el mensaje «Abriendo archivo» hasta «Fin del programa».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej16.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej16-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej16.cs#L2) | Habilita los tipos de `System`. |
| [3](u7ej16.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](u7ej16.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u7ej16-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u7ej16.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](u7ej16.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](u7ej16.cs#L10) | Guarda `null` en `dataFile`. |
| [11](u7ej16.cs#L11) | Muestra sin cambiar de línea `"Abriendo archivo...\n"`. |
| [12](u7ej16.cs#L12) | Guarda `Abrir_w("libros.txt")` en `dataFile`. |
| [13](u7ej16.cs#L13) | Muestra sin cambiar de línea `"Escribiendo en el archivo...\n"`. |
| [14](u7ej16.cs#L14) | Ejecuta `dataFile!.Write("Expert Oracle PL/SQL\n")` con los valores disponibles en este punto. |
| [15](u7ej16.cs#L15) | Ejecuta `dataFile!.Write("Ruby On Rails\n")` con los valores disponibles en este punto. |
| [16](u7ej16.cs#L16) | Ejecuta `dataFile!.Write("Database Design Solutions\n")` con los valores disponibles en este punto. |
| [17](u7ej16.cs#L17) | Ejecuta `dataFile!.Write("Starting Out C++\n")` con los valores disponibles en este punto. |
| [18](u7ej16.cs#L18) | Ejecuta `dataFile!.Write("Oracle PL/SQL Best Practices\n")` con los valores disponibles en este punto. |
| [19](u7ej16.cs#L19) | Muestra sin cambiar de línea `"Cerrando archivo...\n"`. |
| [20](u7ej16.cs#L20) | Ejecuta `dataFile?.Dispose()` con los valores disponibles en este punto. |
| [21](u7ej16.cs#L21) | Muestra sin cambiar de línea `"Fin del programa.\n"`. |
| [22](u7ej16.cs#L22) | Termina aquí la función y devuelve `0`. |

<a id="u7ej16-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](u7ej16.cs#L25) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [27](u7ej16.cs#L27) | Intenta la operación que puede fallar. |
| [28](u7ej16.cs#L28) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [u7ej17.cs](u7ej17.cs)

Sigue los datos desde el mensaje «Abriendo archivo» hasta «Fin del programa».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej17.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej17-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej17.cs#L2) | Habilita los tipos de `System`. |
| [3](u7ej17.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](u7ej17.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u7ej17-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u7ej17.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](u7ej17.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](u7ej17.cs#L10) | Guarda `null` en `dataFile`. |
| [11](u7ej17.cs#L11) | Guarda `""` en `linea`. |
| [12](u7ej17.cs#L12) | Muestra sin cambiar de línea `"Abriendo archivo...\n\n"`. |
| [13](u7ej17.cs#L13) | Guarda `Abrir_r("libros.txt")` en `dataFile`. |
| [14](u7ej17.cs#L14) | Toma esta rama si `dataFile == null` se cumple. |
| [16](u7ej17.cs#L16) | Muestra sin cambiar de línea `"Error al abrir el archivo.\n"`. |
| [17](u7ej17.cs#L17) | Muestra sin cambiar de línea `"Puede que el archivo no exista.\n"`. |
| [19](u7ej17.cs#L19) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [21](u7ej17.cs#L21) | Muestra sin cambiar de línea `"Leyendo el archivo...\n"`. |
| [22](u7ej17.cs#L22) | Repite el bloque mientras `!(dataFile == null \|\| dataFile.EndOfStream)` se cumple. |
| [24](u7ej17.cs#L24) | Guarda `(dataFile?.ReadLine() ?? "")` en `linea`. |
| [25](u7ej17.cs#L25) | Imprime `$"{linea}"`. |
| [27](u7ej17.cs#L27) | Muestra sin cambiar de línea `"Cerrando archivo...\n"`. |
| [28](u7ej17.cs#L28) | Ejecuta `dataFile?.Dispose()` con los valores disponibles en este punto. |
| [30](u7ej17.cs#L30) | Muestra sin cambiar de línea `"Fin del programa.\n"`. |
| [31](u7ej17.cs#L31) | Termina aquí la función y devuelve `0`. |

<a id="u7ej17-l34"></a>

| Línea | Qué hace |
|---:|---|
| [34](u7ej17.cs#L34) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [36](u7ej17.cs#L36) | Intenta la operación que puede fallar. |
| [37](u7ej17.cs#L37) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [u7ej18.cs](u7ej18.cs)

Sigue los datos desde el mensaje «Titulo» hasta «Desea agregar otra cancion (s/n)?».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej18.cpp).

**Prueba:** comparación con C++. Entrada: `Curso ↵ 120 ↵ N`.

<a id="u7ej18-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej18.cs#L2) | Habilita los tipos de `System.IO`. |
| [3](u7ej18.cs#L3) | Habilita los tipos de `System`. |
| [5](u7ej18.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u7ej18.cs#L7) | Define `class Track`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](u7ej18.cs#L9) | Guarda `0` en `trackId`. |
| [10](u7ej18.cs#L10) | Guarda `""` en `titulo`. |
| [11](u7ej18.cs#L11) | Guarda `0` en `duracion`. |

<a id="u7ej18-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](u7ej18.cs#L14) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](u7ej18.cs#L16) | Fija el punto como separador decimal en la lectura y la impresión. |
| [17](u7ej18.cs#L17) | Guarda `new()` en `track`. |
| [18](u7ej18.cs#L18) | Guarda `'\0'` en `continuar`. |
| [19](u7ej18.cs#L19) | Guarda `null` en `musicFile`. |
| [20](u7ej18.cs#L20) | Guarda `0` en `contador`. |
| [21](u7ej18.cs#L21) | Guarda `AbrirBinario("musica.dat", "w")` en `musicFile`. |
| [22](u7ej18.cs#L22) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [24](u7ej18.cs#L24) | Guarda `contador` en `track.trackId`. |
| [25](u7ej18.cs#L25) | Incrementa `contador` en una unidad. |
| [26](u7ej18.cs#L26) | Muestra sin cambiar de línea `"Titulo         : "`. |
| [27](u7ej18.cs#L27) | Lee una línea completa para `track.titulo`. |
| [28](u7ej18.cs#L28) | Toma esta rama si `(track.titulo.Length >= 40) track.titulo = track.titulo[..(40 - 1)]` se cumple. |
| [29](u7ej18.cs#L29) | Muestra sin cambiar de línea `"Duracion (segs): "`. |
| [30](u7ej18.cs#L30) | Lee el siguiente dato y lo convierte a número para `track.duracion`. |
| [31](u7ej18.cs#L31) | Ejecuta `EscribirTrack(musicFile, track)` con los valores disponibles en este punto. |
| [32](u7ej18.cs#L32) | Muestra sin cambiar de línea `"\nDesea agregar otra cancion (s/n)? "`. |
| [33](u7ej18.cs#L33) | Guarda `(char)Console.Read()` en `continuar`. |
| [35](u7ej18.cs#L35) | Repite el bloque mientras `char.ToUpperInvariant(continuar) == 'S'` se cumple. |
| [36](u7ej18.cs#L36) | Ejecuta `musicFile?.Dispose()` con los valores disponibles en este punto. |
| [37](u7ej18.cs#L37) | Termina aquí la función y devuelve `0`. |

Líneas [40–49](u7ej18.cs#L40): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

Líneas [50–59](u7ej18.cs#L50): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L137); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l137).

Líneas [60–66](u7ej18.cs#L60): `static byte[] TextoFijo(string texto, int longitud)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 147](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L147); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l147).

<a id="u7ej18-l67"></a>

| Línea | Qué hace |
|---:|---|
| [67](u7ej18.cs#L67) | Define `EscribirTrack` con los parámetros `FileStream? archivo, Track dato`. El cuerpo se ejecuta al invocarla. |
| [69](u7ej18.cs#L69) | Guarda `new byte[48]` en `bloque`. |
| [70](u7ej18.cs#L70) | Ejecuta `BitConverter.GetBytes(dato.trackId).CopyTo(bloque, 0)` con los valores disponibles en este punto. |
| [71](u7ej18.cs#L71) | Ejecuta `TextoFijo(dato.titulo, 40).CopyTo(bloque, 4)` con los valores disponibles en este punto. |
| [72](u7ej18.cs#L72) | Ejecuta `BitConverter.GetBytes(dato.duracion).CopyTo(bloque, 44)` con los valores disponibles en este punto. |
| [73](u7ej18.cs#L73) | Ejecuta `archivo!.Write(bloque)` con los valores disponibles en este punto. |

## [u7ej19.cs](u7ej19.cs)

Sigue los datos desde el mensaje «Entre datos de contacto (0 - Salir)» hasta «Nombre».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej19.cpp).

**Prueba:** comparación con C++. Entrada: `Ana ↵ 19 ↵ 0`.

<a id="u7ej19-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej19.cs#L2) | Habilita los tipos de `System.IO`. |
| [3](u7ej19.cs#L3) | Habilita los tipos de `System`. |
| [5](u7ej19.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u7ej19.cs#L7) | Define `class Contacto`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](u7ej19.cs#L9) | Guarda `""` en `nombre`. |
| [10](u7ej19.cs#L10) | Guarda `0` en `edad`. |

<a id="u7ej19-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](u7ej19.cs#L13) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](u7ej19.cs#L15) | Fija el punto como separador decimal en la lectura y la impresión. |
| [16](u7ej19.cs#L16) | Guarda `new()` en `contc`. |
| [17](u7ej19.cs#L17) | Guarda `null` en `datos`. |
| [18](u7ej19.cs#L18) | Guarda `AbrirBinario("contacto.dat", "a")` en `datos`. |
| [19](u7ej19.cs#L19) | Muestra sin cambiar de línea `"Entre datos de contacto (0 - Salir):\n"`. |
| [20](u7ej19.cs#L20) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [22](u7ej19.cs#L22) | Muestra sin cambiar de línea `"\nNombre: "`. |
| [23](u7ej19.cs#L23) | Lee una línea completa para `contc.nombre`. |
| [24](u7ej19.cs#L24) | Toma esta rama si `(contc.nombre.Length >= 30) contc.nombre = contc.nombre[..(30 - 1)]` se cumple. |
| [25](u7ej19.cs#L25) | Toma esta rama si `string.CompareOrdinal(contc.nombre, "0") == 0` se cumple. |
| [27](u7ej19.cs#L27) | Sale del ciclo o de la alternativa actual. |
| [29](u7ej19.cs#L29) | Muestra sin cambiar de línea `"Edad  : "`. |
| [30](u7ej19.cs#L30) | Lee el siguiente dato y lo convierte a número para `contc.edad`. |
| [31](u7ej19.cs#L31) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [32](u7ej19.cs#L32) | Ejecuta `EscribirContacto(datos, contc)` con los valores disponibles en este punto. |
| [34](u7ej19.cs#L34) | Repite el bloque mientras `true` se cumple. |
| [35](u7ej19.cs#L35) | Ejecuta `datos?.Dispose()` con los valores disponibles en este punto. |
| [36](u7ej19.cs#L36) | Termina aquí la función y devuelve `0`. |

Líneas [39–48](u7ej19.cs#L39): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

Líneas [49–58](u7ej19.cs#L49): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L137); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l137).

Líneas [59–65](u7ej19.cs#L59): `static byte[] TextoFijo(string texto, int longitud)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 147](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L147); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l147).

<a id="u7ej19-l66"></a>

| Línea | Qué hace |
|---:|---|
| [66](u7ej19.cs#L66) | Define `EscribirContacto` con los parámetros `FileStream? archivo, Contacto dato`. El cuerpo se ejecuta al invocarla. |
| [68](u7ej19.cs#L68) | Guarda `new byte[36]` en `bloque`. |
| [69](u7ej19.cs#L69) | Ejecuta `TextoFijo(dato.nombre, 30).CopyTo(bloque, 0)` con los valores disponibles en este punto. |
| [70](u7ej19.cs#L70) | Ejecuta `BitConverter.GetBytes(dato.edad).CopyTo(bloque, 32)` con los valores disponibles en este punto. |
| [71](u7ej19.cs#L71) | Ejecuta `archivo!.Write(bloque)` con los valores disponibles en este punto. |

## [u7ej20.cs](u7ej20.cs)

Sigue los datos desde el mensaje «Presione cualquier tecla para listar los contactos».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej20.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

Líneas [1–12](u7ej20.cs#L1): `// Sigue los datos desde el mensaje «Presione cualquier tecla para listar los contactos».`. Las instrucciones se repiten en [u7ej19.cs, desde la línea 1](u7ej19.cs#L1); [leer la explicación línea por línea](EXPLICACIONES.md#u7ej19-l1).

<a id="u7ej20-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](u7ej20.cs#L13) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [15](u7ej20.cs#L15) | Fija el punto como separador decimal en la lectura y la impresión. |
| [16](u7ej20.cs#L16) | Guarda `new()` en `contc`. |
| [17](u7ej20.cs#L17) | Guarda `null` en `datos`. |
| [18](u7ej20.cs#L18) | Guarda `AbrirBinario("contacto.dat", "r")` en `datos`. |
| [19](u7ej20.cs#L19) | Guarda `false` en `findatos`. |
| [20](u7ej20.cs#L20) | Muestra sin cambiar de línea `"Presione cualquier tecla para listar los contactos:"`. |
| [21](u7ej20.cs#L21) | Imprime `"\n"`. |
| [22](u7ej20.cs#L22) | Guarda `LeerContacto(datos)` en `registroLeido0`. |
| [23](u7ej20.cs#L23) | Guarda `registroLeido0 == null` en `findatos`. |
| [24](u7ej20.cs#L24) | Toma esta rama si `registroLeido0 != null` se cumple. |
| [26](u7ej20.cs#L26) | Guarda `registroLeido0` en `contc`. |
| [28](u7ej20.cs#L28) | Repite el bloque mientras `!(findatos)` se cumple. |
| [30](u7ej20.cs#L30) | Imprime `$"{contc.nombre,-30}\t{contc.edad,5}"`. |
| [31](u7ej20.cs#L31) | Guarda `LeerContacto(datos)` en `registroLeido1`. |
| [32](u7ej20.cs#L32) | Guarda `registroLeido1 == null` en `findatos`. |
| [33](u7ej20.cs#L33) | Toma esta rama si `registroLeido1 != null` se cumple. |
| [35](u7ej20.cs#L35) | Guarda `registroLeido1` en `contc`. |
| [38](u7ej20.cs#L38) | Ejecuta `datos?.Dispose()` con los valores disponibles en este punto. |
| [39](u7ej20.cs#L39) | Termina aquí la función y devuelve `0`. |

Líneas [42–51](u7ej20.cs#L42): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L137); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l137).

<a id="u7ej20-l52"></a>

| Línea | Qué hace |
|---:|---|
| [52](u7ej20.cs#L52) | Define `LeerContacto` con los parámetros `FileStream? archivo`. El cuerpo se ejecuta al invocarla. |
| [54](u7ej20.cs#L54) | Guarda `new byte[36]` en `bloque`. |
| [55](u7ej20.cs#L55) | Toma esta rama si `archivo == null \|\| archivo.ReadAtLeast(bloque, 36, false) != 36` se cumple. |
| [57](u7ej20.cs#L57) | Termina aquí la función y devuelve `null`. |
| [59](u7ej20.cs#L59) | Guarda `new Contacto()` en `dato`. |
| [60](u7ej20.cs#L60) | Guarda `System.Text.Encoding.UTF8.GetString(bloque, 0, 30).Split('\0')[0]` en `dato.nombre`. |
| [61](u7ej20.cs#L61) | Guarda `(int)BitConverter.ToUInt32(bloque, 32)` en `dato.edad`. |
| [62](u7ej20.cs#L62) | Termina aquí la función y devuelve `dato`. |

## [u7ej21.cs](u7ej21.cs)

Sigue los datos desde el mensaje «La 3ra fecha es» hasta «Fecha».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej21.cpp).

**Prueba:** comparación con C++. Entrada: `20261206`.

<a id="u7ej21-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej21.cs#L2) | Habilita los tipos de `System.IO`. |
| [3](u7ej21.cs#L3) | Habilita los tipos de `System`. |
| [5](u7ej21.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="u7ej21-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](u7ej21.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](u7ej21.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](u7ej21.cs#L10) | Guarda `8` en `BYTES_READ_WRITE`. |
| [11](u7ej21.cs#L11) | Guarda `""` en `fecha`. |
| [12](u7ej21.cs#L12) | Guarda `0` en `bytes`. |
| [13](u7ej21.cs#L13) | Guarda `0` en `skip`. |
| [14](u7ej21.cs#L14) | Guarda `null` en `file`. |
| [15](u7ej21.cs#L15) | Guarda `AbrirBinario("fechas.txt", "r+")` en `file`. |
| [16](u7ej21.cs#L16) | Ejecuta `file!.Seek(16, SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [17](u7ej21.cs#L17) | Guarda `new System.IO.BinaryReader(file!, System.Text.Encoding.UTF8, true).ReadBytes(BYTES_READ_WRITE)` en `bloque1`. |
| [18](u7ej21.cs#L18) | Toma esta rama si `bloque1.Length == BYTES_READ_WRITE` se cumple. |
| [20](u7ej21.cs#L20) | Guarda `System.Text.Encoding.UTF8.GetString(bloque1).Split('\0')[0]` en `fecha`. |
| [22](u7ej21.cs#L22) | Imprime `$"La 3ra fecha es: {fecha}"`. |
| [23](u7ej21.cs#L23) | Ejecuta `file!.Seek((long)((6 * BYTES_READ_WRITE)), SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [24](u7ej21.cs#L24) | Guarda `new System.IO.BinaryReader(file!, System.Text.Encoding.UTF8, true).ReadBytes(BYTES_READ_WRITE)` en `bloque2`. |
| [25](u7ej21.cs#L25) | Toma esta rama si `bloque2.Length == BYTES_READ_WRITE` se cumple. |
| [27](u7ej21.cs#L27) | Guarda `System.Text.Encoding.UTF8.GetString(bloque2).Split('\0')[0]` en `fecha`. |
| [29](u7ej21.cs#L29) | Imprime `$"La 7ma fecha es: {fecha}"`. |
| [30](u7ej21.cs#L30) | Ejecuta `file!.Seek(0, SeekOrigin.End)` con los valores disponibles en este punto. |
| [31](u7ej21.cs#L31) | Guarda `file!.Position` en `bytes`. |
| [32](u7ej21.cs#L32) | Muestra sin cambiar de línea `$"\nEl archivo tiene {bytes} bytes.\n"`. |
| [33](u7ej21.cs#L33) | Muestra sin cambiar de línea `"\nEntre una nueva fecha (YYYYMMDD): "`. |
| [34](u7ej21.cs#L34) | Lee una línea completa para `fecha`. |
| [35](u7ej21.cs#L35) | Toma esta rama si `(fecha.Length >= 9) fecha = fecha[..(9 - 1)]` se cumple. |
| [36](u7ej21.cs#L36) | Ejecuta `file!.Write(TextoFijo(fecha, BYTES_READ_WRITE))` con los valores disponibles en este punto. |
| [37](u7ej21.cs#L37) | Añade al valor anterior de `bytes` la expresión `BYTES_READ_WRITE`. |
| [38](u7ej21.cs#L38) | Ejecuta `file!.Seek(0, SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [39](u7ej21.cs#L39) | Guarda `0` en `skip`. |
| [40](u7ej21.cs#L40) | Repite el bloque mientras `(skip * BYTES_READ_WRITE) != bytes` se cumple. |
| [42](u7ej21.cs#L42) | Ejecuta `file!.Seek(skip * BYTES_READ_WRITE, SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [43](u7ej21.cs#L43) | Guarda `new System.IO.BinaryReader(file!, System.Text.Encoding.UTF8, true).ReadBytes(BYTES_READ_WRITE)` en `bloque3`. |
| [44](u7ej21.cs#L44) | Toma esta rama si `bloque3.Length == BYTES_READ_WRITE` se cumple. |
| [46](u7ej21.cs#L46) | Guarda `System.Text.Encoding.UTF8.GetString(bloque3).Split('\0')[0]` en `fecha`. |
| [48](u7ej21.cs#L48) | Incrementa `skip` en una unidad. |
| [49](u7ej21.cs#L49) | Imprime `$"Fecha {skip}: {fecha}"`. |
| [51](u7ej21.cs#L51) | Ejecuta `file?.Dispose()` con los valores disponibles en este punto. |
| [52](u7ej21.cs#L52) | Termina aquí la función y devuelve `0`. |

Líneas [55–64](u7ej21.cs#L55): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L137); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l137).

Líneas [65–72](u7ej21.cs#L65): `static byte[] TextoFijo(string texto, int longitud)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 147](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L147); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l147).

## [u7ej22.cs](u7ej22.cs)

Sigue los datos desde el mensaje «Ubicaciones [0 - para salir]» hasta «Longitud».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej22.cpp).

**Prueba:** comparación con C++. Entrada: `Sur ↵ 18.5 -69 ↵ 0`.

<a id="u7ej22-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej22.cs#L2) | Habilita los tipos de `System.IO`. |
| [3](u7ej22.cs#L3) | Habilita los tipos de `System`. |
| [5](u7ej22.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u7ej22.cs#L7) | Define `class Ubicacion`: agrupa los datos o comportamientos que se usarán juntos. |
| [9](u7ej22.cs#L9) | Guarda `""` en `nombre`. |
| [10](u7ej22.cs#L10) | Guarda `0` en `latitud`. |
| [11](u7ej22.cs#L11) | Guarda `0` en `longitud`. |

<a id="u7ej22-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](u7ej22.cs#L14) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](u7ej22.cs#L16) | Fija el punto como separador decimal en la lectura y la impresión. |
| [17](u7ej22.cs#L17) | Guarda `new()` en `lugar`. |
| [18](u7ej22.cs#L18) | Guarda `null` en `ubicaciones`. |
| [19](u7ej22.cs#L19) | Guarda `AbrirBinario("lugar.dat", "w")` en `ubicaciones`. |
| [20](u7ej22.cs#L20) | Muestra sin cambiar de línea `"Ubicaciones [0 - para salir]\n\n"`. |
| [21](u7ej22.cs#L21) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [23](u7ej22.cs#L23) | Muestra sin cambiar de línea `"Lugar   : "`. |
| [24](u7ej22.cs#L24) | Lee una línea completa para `lugar.nombre`. |
| [25](u7ej22.cs#L25) | Toma esta rama si `(lugar.nombre.Length >= 40) lugar.nombre = lugar.nombre[..(40 - 1)]` se cumple. |
| [26](u7ej22.cs#L26) | Toma esta rama si `string.CompareOrdinal(lugar.nombre, "0") == 0` se cumple. |
| [28](u7ej22.cs#L28) | Sale del ciclo o de la alternativa actual. |
| [30](u7ej22.cs#L30) | Muestra sin cambiar de línea `"Latitud : "`. |
| [31](u7ej22.cs#L31) | Lee el siguiente dato y lo convierte a número para `lugar.latitud`. |
| [32](u7ej22.cs#L32) | Muestra sin cambiar de línea `"Longitud: "`. |
| [33](u7ej22.cs#L33) | Lee el siguiente dato y lo convierte a número para `lugar.longitud`. |
| [34](u7ej22.cs#L34) | Ejecuta `Console.Read()` con los valores disponibles en este punto. |
| [35](u7ej22.cs#L35) | Ejecuta `EscribirUbicacion(ubicaciones, lugar)` con los valores disponibles en este punto. |
| [37](u7ej22.cs#L37) | Repite el bloque mientras `true` se cumple. |
| [38](u7ej22.cs#L38) | Ejecuta `ubicaciones?.Dispose()` con los valores disponibles en este punto. |
| [39](u7ej22.cs#L39) | Termina aquí la función y devuelve `0`. |

Líneas [42–51](u7ej22.cs#L42): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

Líneas [52–61](u7ej22.cs#L52): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L137); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l137).

Líneas [62–68](u7ej22.cs#L62): `static byte[] TextoFijo(string texto, int longitud)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 147](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L147); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l147).

<a id="u7ej22-l69"></a>

| Línea | Qué hace |
|---:|---|
| [69](u7ej22.cs#L69) | Define `EscribirUbicacion` con los parámetros `FileStream? archivo, Ubicacion dato`. El cuerpo se ejecuta al invocarla. |
| [71](u7ej22.cs#L71) | Guarda `new byte[56]` en `bloque`. |
| [72](u7ej22.cs#L72) | Ejecuta `TextoFijo(dato.nombre, 40).CopyTo(bloque, 0)` con los valores disponibles en este punto. |
| [73](u7ej22.cs#L73) | Ejecuta `BitConverter.GetBytes(dato.latitud).CopyTo(bloque, 40)` con los valores disponibles en este punto. |
| [74](u7ej22.cs#L74) | Ejecuta `BitConverter.GetBytes(dato.longitud).CopyTo(bloque, 48)` con los valores disponibles en este punto. |
| [75](u7ej22.cs#L75) | Ejecuta `archivo!.Write(bloque)` con los valores disponibles en este punto. |

## [u7ej23.cs](u7ej23.cs)

Sigue byteNumero, muestraUbicacion en el programa y observa la salida «Existe».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej23.cpp).

**Prueba:** comparación con C++. Entrada: `2 1 0`.

Líneas [1–13](u7ej23.cs#L1): `// Sigue byteNumero, muestraUbicacion en el programa y observa la salida «Existe».`. Las instrucciones se repiten en [u7ej22.cs, desde la línea 1](u7ej22.cs#L1); [leer la explicación línea por línea](EXPLICACIONES.md#u7ej22-l1).

<a id="u7ej23-l14"></a>

| Línea | Qué hace |
|---:|---|
| [14](u7ej23.cs#L14) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [16](u7ej23.cs#L16) | Fija el punto como separador decimal en la lectura y la impresión. |
| [17](u7ej23.cs#L17) | Guarda `new()` en `lugar`. |
| [18](u7ej23.cs#L18) | Guarda `null` en `ubicaciones`. |
| [19](u7ej23.cs#L19) | Guarda `0` en `bytes`. |
| [20](u7ej23.cs#L20) | Guarda `0` en `pos`. |
| [21](u7ej23.cs#L21) | Guarda `AbrirBinario("lugar.dat", "r")` en `ubicaciones`. |
| [22](u7ej23.cs#L22) | Toma esta rama si `ubicaciones != null` se cumple. |
| [24](u7ej23.cs#L24) | Ejecuta `ubicaciones!.Seek(0, SeekOrigin.End)` con los valores disponibles en este punto. |
| [25](u7ej23.cs#L25) | Guarda `ubicaciones!.Position` en `bytes`. |
| [26](u7ej23.cs#L26) | Muestra sin cambiar de línea `$"Existen {bytes / 56} ubicaciones, cual desea visualizar (1 - {bytes / 56})? [0 - Salir]\n\n"`. |
| [27](u7ej23.cs#L27) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [29](u7ej23.cs#L29) | Muestra sin cambiar de línea `"Ubicacion No.: "`. |
| [30](u7ej23.cs#L30) | Lee el siguiente dato y lo convierte a número para `pos`. |
| [31](u7ej23.cs#L31) | Toma esta rama si `pos == 0` se cumple. |
| [33](u7ej23.cs#L33) | Sale del ciclo o de la alternativa actual. |
| [35](u7ej23.cs#L35) | Toma esta rama si `if ((pos > bytes / 56) \|\| (pos < 0))` se cumple. |
| [37](u7ej23.cs#L37) | Muestra sin cambiar de línea `"Numero de ubicacion incorrecto.\n\n"`. |
| [38](u7ej23.cs#L38) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [40](u7ej23.cs#L40) | Ejecuta `ubicaciones!.Seek(byteNumero(pos), SeekOrigin.Begin)` con los valores disponibles en este punto. |
| [41](u7ej23.cs#L41) | Guarda `LeerUbicacion(ubicaciones)` en `registroLeido0`. |
| [42](u7ej23.cs#L42) | Toma esta rama si `registroLeido0 != null` se cumple. |
| [44](u7ej23.cs#L44) | Guarda `registroLeido0` en `lugar`. |
| [46](u7ej23.cs#L46) | Ejecuta `muestraUbicacion(lugar)` con los valores disponibles en este punto. |
| [48](u7ej23.cs#L48) | Repite el bloque mientras `true` se cumple. |
| [50](u7ej23.cs#L50) | Ejecuta `ubicaciones?.Dispose()` con los valores disponibles en este punto. |
| [51](u7ej23.cs#L51) | Termina aquí la función y devuelve `0`. |

<a id="u7ej23-l54"></a>

| Línea | Qué hace |
|---:|---|
| [54](u7ej23.cs#L54) | Define `byteNumero` con los parámetros `int recNumero`. El cuerpo se ejecuta al invocarla. |
| [56](u7ej23.cs#L56) | Termina aquí la función y devuelve `56 * (recNumero - 1)`. |

<a id="u7ej23-l59"></a>

| Línea | Qué hace |
|---:|---|
| [59](u7ej23.cs#L59) | Define `muestraUbicacion` con los parámetros `Ubicacion record`. El cuerpo se ejecuta al invocarla. |
| [61](u7ej23.cs#L61) | Imprime `$"{record.nombre} -> Latitud: {record.latitud:g6} Longitud: {record.longitud:g6}\n"`. |

Líneas [64–73](u7ej23.cs#L64): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

Líneas [74–83](u7ej23.cs#L74): `static FileStream? AbrirBinario(string nombre, string modo)`. Las instrucciones se repiten en [abescrdir1.cs, desde la línea 137](../../../Tarea5.0/Archivos/INF510_archivos1/abescrdir1.cs#L137); [leer la explicación línea por línea](../../../Tarea5.0/Archivos/INF510_archivos1/EXPLICACIONES.md#abescrdir1-l137).

<a id="u7ej23-l84"></a>

| Línea | Qué hace |
|---:|---|
| [84](u7ej23.cs#L84) | Define `LeerUbicacion` con los parámetros `FileStream? archivo`. El cuerpo se ejecuta al invocarla. |
| [86](u7ej23.cs#L86) | Guarda `new byte[56]` en `bloque`. |
| [87](u7ej23.cs#L87) | Toma esta rama si `archivo == null \|\| archivo.ReadAtLeast(bloque, 56, false) != 56` se cumple. |
| [89](u7ej23.cs#L89) | Termina aquí la función y devuelve `null`. |
| [91](u7ej23.cs#L91) | Guarda `new Ubicacion()` en `dato`. |
| [92](u7ej23.cs#L92) | Guarda `System.Text.Encoding.UTF8.GetString(bloque, 0, 40).Split('\0')[0]` en `dato.nombre`. |
| [93](u7ej23.cs#L93) | Guarda `BitConverter.ToDouble(bloque, 40)` en `dato.latitud`. |
| [94](u7ej23.cs#L94) | Guarda `BitConverter.ToDouble(bloque, 48)` en `dato.longitud`. |
| [95](u7ej23.cs#L95) | Termina aquí la función y devuelve `dato`. |

## [u7ej24.cs](u7ej24.cs)

Sigue getRandomNumber, writeNumber, openFile, closeFile en el programa y observa la salida «Escribiendo numeros».
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/Ejemplos/UNIDAD_7_-_Ejemplos/u7ej24.cpp).

**Prueba:** comparación con C++; sin datos por teclado.

<a id="u7ej24-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](u7ej24.cs#L2) | Habilita los tipos de `System`. |
| [3](u7ej24.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](u7ej24.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [7](u7ej24.cs#L7) | Guarda `10` en `TOTAL_NUMBER`. |
| [8](u7ej24.cs#L8) | Guarda `100` en `LIMIT_NUMBER`. |

<a id="u7ej24-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](u7ej24.cs#L10) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [12](u7ej24.cs#L12) | Fija el punto como separador decimal en la lectura y la impresión. |
| [13](u7ej24.cs#L13) | Guarda `null` en `oddFile`. |
| [14](u7ej24.cs#L14) | Guarda `null` en `evenFile`. |
| [15](u7ej24.cs#L15) | Guarda `abrirNumeros("impares.txt")` en `oddFile`. |
| [16](u7ej24.cs#L16) | Guarda `abrirNumeros("pares.txt")` en `evenFile`. |
| [17](u7ej24.cs#L17) | Guarda `0` en `number`. |
| [19](u7ej24.cs#L19) | Muestra sin cambiar de línea `"Escribiendo numeros:\n\n"`. |
| [20](u7ej24.cs#L20) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < TOTAL_NUMBER; i++`. |
| [22](u7ej24.cs#L22) | Guarda `getRandomNumber()` en `number`. |
| [23](u7ej24.cs#L23) | Muestra sin cambiar de línea `$"{number}  "`. |
| [24](u7ej24.cs#L24) | Toma esta rama si `number % 2 == 0` se cumple. |
| [26](u7ej24.cs#L26) | Ejecuta `writeNumber(evenFile, number)` con los valores disponibles en este punto. |
| [28](u7ej24.cs#L28) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [30](u7ej24.cs#L30) | Ejecuta `writeNumber(oddFile, number)` con los valores disponibles en este punto. |
| [33](u7ej24.cs#L33) | Ejecuta `closeFile(oddFile)` con los valores disponibles en este punto. |
| [34](u7ej24.cs#L34) | Ejecuta `closeFile(evenFile)` con los valores disponibles en este punto. |
| [35](u7ej24.cs#L35) | Imprime `"\n\nTerminado!"`. |
| [36](u7ej24.cs#L36) | Termina aquí la función y devuelve `0`. |

<a id="u7ej24-l39"></a>

| Línea | Qué hace |
|---:|---|
| [39](u7ej24.cs#L39) | Define `getRandomNumber` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [41](u7ej24.cs#L41) | Termina aquí la función y devuelve `Random.Shared.Next() % LIMIT_NUMBER + 1`. |

<a id="u7ej24-l44"></a>

| Línea | Qué hace |
|---:|---|
| [44](u7ej24.cs#L44) | Define `writeNumber` con los parámetros `StreamWriter? file, int number`. El cuerpo se ejecuta al invocarla. |
| [46](u7ej24.cs#L46) | Ejecuta `file!.Write($"{number}\n")` con los valores disponibles en este punto. |

<a id="u7ej24-l49"></a>

| Línea | Qué hace |
|---:|---|
| [49](u7ej24.cs#L49) | Define `abrirNumeros` con los parámetros `string fileName`. El cuerpo se ejecuta al invocarla. |
| [51](u7ej24.cs#L51) | Guarda `null` en `file`. |
| [52](u7ej24.cs#L52) | Guarda `Abrir_w(fileName)` en `file`. |
| [53](u7ej24.cs#L53) | Termina aquí la función y devuelve `file`. |

<a id="u7ej24-l56"></a>

| Línea | Qué hace |
|---:|---|
| [56](u7ej24.cs#L56) | Define `closeFile` con los parámetros `StreamWriter? file`. El cuerpo se ejecuta al invocarla. |
| [58](u7ej24.cs#L58) | Ejecuta `file?.Dispose()` con los valores disponibles en este punto. |

<a id="u7ej24-l61"></a>

| Línea | Qué hace |
|---:|---|
| [61](u7ej24.cs#L61) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [63](u7ej24.cs#L63) | Intenta la operación que puede fallar. |
| [64](u7ej24.cs#L64) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
