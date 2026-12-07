# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [ConsultarUsuario.cs](ConsultarUsuario.cs)

Sigue consultarUsuario en el programa y observa la salida «Introduzca su Usuario».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/EjercSabado21/ConsultarUsuario.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba`.

<a id="consultarusuario-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ConsultarUsuario.cs#L2) | Habilita los tipos de `System`. |
| [3](ConsultarUsuario.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](ConsultarUsuario.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="consultarusuario-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](ConsultarUsuario.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](ConsultarUsuario.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](ConsultarUsuario.cs#L10) | Guarda `""` en `Usuario`. |
| [11](ConsultarUsuario.cs#L11) | Guarda `""` en `Clave`. |
| [12](ConsultarUsuario.cs#L12) | Muestra sin cambiar de línea `"\nIntroduzca su Usuario: "`. |
| [13](ConsultarUsuario.cs#L13) | Lee una línea completa para `Usuario`. |
| [14](ConsultarUsuario.cs#L14) | Muestra sin cambiar de línea `"Introduzca su Clave: "`. |
| [15](ConsultarUsuario.cs#L15) | Lee una línea completa para `Clave`. |
| [17](ConsultarUsuario.cs#L17) | Ejecuta `consultarUsuario(Usuario, Clave)` con los valores disponibles en este punto. |
| [18](ConsultarUsuario.cs#L18) | Termina aquí la función y devuelve `0`. |

<a id="consultarusuario-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](ConsultarUsuario.cs#L21) | Define `consultarUsuario` con los parámetros `string Usuario, string Clave`. El cuerpo se ejecuta al invocarla. |
| [24](ConsultarUsuario.cs#L24) | Guarda `Abrir_r("USUARIO.txt")` en `archivo`. |
| [25](ConsultarUsuario.cs#L25) | Toma esta rama si `archivo == null` se cumple. |
| [27](ConsultarUsuario.cs#L27) | Imprime `"Error al abrir el archivo USUARIO.txt"`. |
| [28](ConsultarUsuario.cs#L28) | Termina aquí la función. |
| [30](ConsultarUsuario.cs#L30) | Guarda `""` en `usuarioGuardado`. |
| [31](ConsultarUsuario.cs#L31) | Guarda `""` en `claveGuardada`. |
| [32](ConsultarUsuario.cs#L32) | Guarda `false` en `encontrado`. |
| [34](ConsultarUsuario.cs#L34) | Repite el bloque mientras `true` se cumple. |
| [36](ConsultarUsuario.cs#L36) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [37](ConsultarUsuario.cs#L37) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [39](ConsultarUsuario.cs#L39) | Guarda `lineaLeida1` en `usuarioGuardado`. |
| [41](ConsultarUsuario.cs#L41) | Toma esta rama si `lineaLeida1 == null` se cumple. |
| [43](ConsultarUsuario.cs#L43) | Sale del ciclo o de la alternativa actual. |
| [46](ConsultarUsuario.cs#L46) | Toma esta rama si `usuarioGuardado != ""` se cumple. |
| [49](ConsultarUsuario.cs#L49) | Guarda `archivo?.ReadLine()` en `lineaLeida2`. |
| [50](ConsultarUsuario.cs#L50) | Toma esta rama si `lineaLeida2 != null` se cumple. |
| [52](ConsultarUsuario.cs#L52) | Guarda `lineaLeida2` en `claveGuardada`. |
| [54](ConsultarUsuario.cs#L54) | Toma esta rama si `lineaLeida2 == null` se cumple. |
| [56](ConsultarUsuario.cs#L56) | Sale del ciclo o de la alternativa actual. |
| [59](ConsultarUsuario.cs#L59) | Toma esta rama si `(Usuario == usuarioGuardado) && (Clave == claveGuardada)` se cumple. |
| [61](ConsultarUsuario.cs#L61) | Guarda `true` en `encontrado`. |
| [62](ConsultarUsuario.cs#L62) | Sale del ciclo o de la alternativa actual. |
| [67](ConsultarUsuario.cs#L67) | Toma esta rama si `encontrado` se cumple. |
| [69](ConsultarUsuario.cs#L69) | Imprime `"\nSu acceso ha sido exitoso."`. |
| [71](ConsultarUsuario.cs#L71) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [73](ConsultarUsuario.cs#L73) | Imprime `"\nUsuario o clave incorrectos. Acceso denegado."`. |
| [76](ConsultarUsuario.cs#L76) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="consultarusuario-l79"></a>

| Línea | Qué hace |
|---:|---|
| [79](ConsultarUsuario.cs#L79) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [81](ConsultarUsuario.cs#L81) | Intenta la operación que puede fallar. |
| [82](ConsultarUsuario.cs#L82) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [GuardarUsuario.cs](GuardarUsuario.cs)

Sigue guardarUsuario en el programa y observa la salida «Introduzca su Usuario».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/EjercSabado21/GuardarUsuario.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba`.

<a id="guardarusuario-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](GuardarUsuario.cs#L2) | Habilita los tipos de `System`. |
| [3](GuardarUsuario.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](GuardarUsuario.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

<a id="guardarusuario-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](GuardarUsuario.cs#L7) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](GuardarUsuario.cs#L9) | Fija el punto como separador decimal en la lectura y la impresión. |
| [10](GuardarUsuario.cs#L10) | Guarda `""` en `Usuario`. |
| [11](GuardarUsuario.cs#L11) | Guarda `""` en `Clave`. |
| [12](GuardarUsuario.cs#L12) | Muestra sin cambiar de línea `"\nIntroduzca su Usuario: "`. |
| [13](GuardarUsuario.cs#L13) | Lee una línea completa para `Usuario`. |
| [14](GuardarUsuario.cs#L14) | Muestra sin cambiar de línea `"Introduzca su Clave: "`. |
| [15](GuardarUsuario.cs#L15) | Lee una línea completa para `Clave`. |
| [16](GuardarUsuario.cs#L16) | Ejecuta `guardarUsuario(Usuario, Clave)` con los valores disponibles en este punto. |
| [17](GuardarUsuario.cs#L17) | Termina aquí la función y devuelve `0`. |

<a id="guardarusuario-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](GuardarUsuario.cs#L20) | Define `guardarUsuario` con los parámetros `string Usuario, string Clave`. El cuerpo se ejecuta al invocarla. |
| [22](GuardarUsuario.cs#L22) | Guarda `Abrir_a("USUARIO.txt")` en `archivo`. |
| [23](GuardarUsuario.cs#L23) | Ejecuta `archivo!.Write($"{Usuario}\n")` con los valores disponibles en este punto. |
| [24](GuardarUsuario.cs#L24) | Ejecuta `archivo!.Write($"{Clave}\n\n")` con los valores disponibles en este punto. |
| [25](GuardarUsuario.cs#L25) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="guardarusuario-l28"></a>

| Línea | Qué hace |
|---:|---|
| [28](GuardarUsuario.cs#L28) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [30](GuardarUsuario.cs#L30) | Intenta la operación que puede fallar. |
| [31](GuardarUsuario.cs#L31) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
