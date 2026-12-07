# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [02_Tres_Intentos_Login.cs](02_Tres_Intentos_Login.cs)

POSIBILIDAD 02: Tres oportunidades de inicio de sesion Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Pide credenciales hasta 3 veces; si falla las tres, el programa finaliza.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/02_Tres_Intentos_Login/02_Tres_Intentos_Login.cpp).

**Prueba:** comparación con C++. Entrada: `otro ↵ clave ↵ demo ↵ prueba ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000`.

Líneas [1–14](02_Tres_Intentos_Login.cs#L1): `// POSIBILIDAD 02: Tres oportunidades de inicio de sesion Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Pide credenciales hasta 3 veces; si falla las tres, el programa finaliza.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 1](../../../AccMashEtapa6.cs#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

Líneas [15–104](02_Tres_Intentos_Login.cs#L15): `static int Main()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 15](../../../AccMashEtapa6.cs#L15); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l15).

<a id="02-tres-intentos-login-l105"></a>

| Línea | Qué hace |
|---:|---|
| [105](02_Tres_Intentos_Login.cs#L105) | Define `validarUsuario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [107](02_Tres_Intentos_Login.cs#L107) | Guarda `""` en `Usuario`. |
| [108](02_Tres_Intentos_Login.cs#L108) | Guarda `""` en `Clave`. |
| [109](02_Tres_Intentos_Login.cs#L109) | Guarda `""` en `usuarioGuardado`. |
| [110](02_Tres_Intentos_Login.cs#L110) | Guarda `""` en `claveGuardada`. |
| [111](02_Tres_Intentos_Login.cs#L111) | Guarda `""` en `perfilGuardado`. |
| [112](02_Tres_Intentos_Login.cs#L112) | Controla el índice con inicialización, condición de continuación y actualización: `int intento = 1; intento <= 3; intento++`. |
| [114](02_Tres_Intentos_Login.cs#L114) | Imprime `$"\nIntento {intento} de 3"`. |
| [115](02_Tres_Intentos_Login.cs#L115) | Muestra sin cambiar de línea `"Introduzca su Usuario: "`. |
| [116](02_Tres_Intentos_Login.cs#L116) | Lee una línea completa para `Usuario`. |
| [117](02_Tres_Intentos_Login.cs#L117) | Muestra sin cambiar de línea `"Introduzca su Clave: "`. |
| [118](02_Tres_Intentos_Login.cs#L118) | Lee una línea completa para `Clave`. |
| [119](02_Tres_Intentos_Login.cs#L119) | Guarda `Abrir_r("usuarios.txt")` en `archivo`. |
| [120](02_Tres_Intentos_Login.cs#L120) | Toma esta rama si `archivo == null` se cumple. |
| [122](02_Tres_Intentos_Login.cs#L122) | Imprime `"Error al abrir usuarios.txt"`. |
| [123](02_Tres_Intentos_Login.cs#L123) | Termina aquí la función y devuelve `false`. |
| [126](02_Tres_Intentos_Login.cs#L126) | Repite el bloque mientras `true` se cumple. |
| [128](02_Tres_Intentos_Login.cs#L128) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [129](02_Tres_Intentos_Login.cs#L129) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [131](02_Tres_Intentos_Login.cs#L131) | Guarda `lineaLeida1` en `usuarioGuardado`. |
| [133](02_Tres_Intentos_Login.cs#L133) | Toma esta rama si `lineaLeida1 == null` se cumple. |
| [135](02_Tres_Intentos_Login.cs#L135) | Sale del ciclo o de la alternativa actual. |
| [137](02_Tres_Intentos_Login.cs#L137) | Toma esta rama si `usuarioGuardado != ""` se cumple. |
| [139](02_Tres_Intentos_Login.cs#L139) | Guarda `archivo?.ReadLine()` en `lineaLeida2`. |
| [140](02_Tres_Intentos_Login.cs#L140) | Toma esta rama si `lineaLeida2 != null` se cumple. |
| [142](02_Tres_Intentos_Login.cs#L142) | Guarda `lineaLeida2` en `claveGuardada`. |
| [144](02_Tres_Intentos_Login.cs#L144) | Toma esta rama si `lineaLeida2 == null` se cumple. |
| [146](02_Tres_Intentos_Login.cs#L146) | Sale del ciclo o de la alternativa actual. |
| [148](02_Tres_Intentos_Login.cs#L148) | Guarda `archivo?.ReadLine()` en `lineaLeida3`. |
| [149](02_Tres_Intentos_Login.cs#L149) | Toma esta rama si `lineaLeida3 != null` se cumple. |
| [151](02_Tres_Intentos_Login.cs#L151) | Guarda `lineaLeida3` en `perfilGuardado`. |
| [153](02_Tres_Intentos_Login.cs#L153) | Toma esta rama si `lineaLeida3 == null` se cumple. |
| [155](02_Tres_Intentos_Login.cs#L155) | Guarda `""` en `perfilGuardado`. |
| [157](02_Tres_Intentos_Login.cs#L157) | Toma esta rama si `perfilGuardado == ""` se cumple. |
| [159](02_Tres_Intentos_Login.cs#L159) | Guarda `"Vendedor"` en `perfilGuardado`. |
| [161](02_Tres_Intentos_Login.cs#L161) | Toma esta rama si `(Usuario == usuarioGuardado) && (Clave == claveGuardada)` se cumple. |
| [163](02_Tres_Intentos_Login.cs#L163) | Guarda `usuarioGuardado` en `usuarioActivo`. |
| [164](02_Tres_Intentos_Login.cs#L164) | Guarda `perfilGuardado` en `perfilActivo`. |
| [165](02_Tres_Intentos_Login.cs#L165) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [166](02_Tres_Intentos_Login.cs#L166) | Imprime `"\nAcceso exitoso."`. |
| [167](02_Tres_Intentos_Login.cs#L167) | Termina aquí la función y devuelve `true`. |
| [171](02_Tres_Intentos_Login.cs#L171) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [172](02_Tres_Intentos_Login.cs#L172) | Imprime `"Usuario o clave incorrectos."`. |
| [173](02_Tres_Intentos_Login.cs#L173) | Toma esta rama si `intento < 3` se cumple. |
| [175](02_Tres_Intentos_Login.cs#L175) | Imprime `$"Intentos disponibles: {(3 - intento)}"`. |
| [178](02_Tres_Intentos_Login.cs#L178) | Imprime `"\nHa agotado los 3 intentos. Acceso bloqueado."`. |
| [179](02_Tres_Intentos_Login.cs#L179) | Imprime `"El programa finalizara."`. |
| [180](02_Tres_Intentos_Login.cs#L180) | Termina aquí la función y devuelve `false`. |

Líneas [183–263](02_Tres_Intentos_Login.cs#L183): `static bool cargarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 177](../../../AccMashEtapa6.cs#L177); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l177).

Líneas [264–271](02_Tres_Intentos_Login.cs#L264): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [272–285](02_Tres_Intentos_Login.cs#L272): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [286–294](02_Tres_Intentos_Login.cs#L286): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [295–303](02_Tres_Intentos_Login.cs#L295): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [304–310](02_Tres_Intentos_Login.cs#L304): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [311–320](02_Tres_Intentos_Login.cs#L311): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="02-tres-intentos-login-l321"></a>

| Línea | Qué hace |
|---:|---|
| [321](02_Tres_Intentos_Login.cs#L321) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [323](02_Tres_Intentos_Login.cs#L323) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [326–363](02_Tres_Intentos_Login.cs#L326): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 320](../../../AccMashEtapa6.cs#L320); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l320).

Líneas [364–409](02_Tres_Intentos_Login.cs#L364): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 358](../../../AccMashEtapa6.cs#L358); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l358).

Líneas [410–457](02_Tres_Intentos_Login.cs#L410): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [458–517](02_Tres_Intentos_Login.cs#L458): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../../../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l452).

Líneas [518–536](02_Tres_Intentos_Login.cs#L518): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l512).

Líneas [537–546](02_Tres_Intentos_Login.cs#L537): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="02-tres-intentos-login-l547"></a>

| Línea | Qué hace |
|---:|---|
| [547](02_Tres_Intentos_Login.cs#L547) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [548–557](02_Tres_Intentos_Login.cs#L548): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="02-tres-intentos-login-l558"></a>

| Línea | Qué hace |
|---:|---|
| [558](02_Tres_Intentos_Login.cs#L558) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [560](02_Tres_Intentos_Login.cs#L560) | Intenta la operación que puede fallar. |
| [561](02_Tres_Intentos_Login.cs#L561) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="02-tres-intentos-login-l563"></a>

| Línea | Qué hace |
|---:|---|
| [563](02_Tres_Intentos_Login.cs#L563) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [565](02_Tres_Intentos_Login.cs#L565) | Intenta la operación que puede fallar. |
| [566](02_Tres_Intentos_Login.cs#L566) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="02-tres-intentos-login-l568"></a>

| Línea | Qué hace |
|---:|---|
| [568](02_Tres_Intentos_Login.cs#L568) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [570](02_Tres_Intentos_Login.cs#L570) | Intenta la operación que puede fallar. |
| [571](02_Tres_Intentos_Login.cs#L571) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
