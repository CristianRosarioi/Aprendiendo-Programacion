# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [GuardarUsuario.cs](GuardarUsuario.cs)

Programa independiente: añade una cuenta ficticia con el perfil elegido.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/03_Proyecto_Modular/GuardarUsuario.cpp).

**Prueba:** comparación con C++. Entrada: `practica ↵ solo-demostracion ↵ 2`.

<a id="guardarusuario-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](GuardarUsuario.cs#L2) | Habilita los tipos de `System`. |
| [3](GuardarUsuario.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](GuardarUsuario.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

Líneas [7–39](GuardarUsuario.cs#L7): `static int Main()`. Las instrucciones se repiten en [GuardarUsuario.cs, desde la línea 7](../../GuardarUsuario.cs#L7); [leer la explicación línea por línea](../../EXPLICACIONES.md#guardarusuario-l7).

Líneas [40–54](GuardarUsuario.cs#L40): `static void guardarUsuario(string Usuario, string Clave, string Perfil)`. Las instrucciones se repiten en [GuardarUsuario.cs, desde la línea 40](../../GuardarUsuario.cs#L40); [leer la explicación línea por línea](../../EXPLICACIONES.md#guardarusuario-l40).

Líneas [55–64](GuardarUsuario.cs#L55): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="guardarusuario-l65"></a>

| Línea | Qué hace |
|---:|---|
| [65](GuardarUsuario.cs#L65) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [67](GuardarUsuario.cs#L67) | Intenta la operación que puede fallar. |
| [68](GuardarUsuario.cs#L68) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [clientes.cs](clientes.cs)

Guarda el nombre y teléfono del comprador en el archivo de clientes.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/03_Proyecto_Modular/clientes.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="clientes-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](clientes.cs#L2) | Habilita los tipos de `System`. |
| [3](clientes.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](clientes.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](clientes.cs#L6) | Completa la definición con `partial class Programa`. |

Líneas [8–26](clientes.cs#L8): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l512).

## [datos.cs](datos.cs)

Elementos compartidos por los módulos de este ejercicio.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/03_Proyecto_Modular/datos.h).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="datos-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](datos.cs#L2) | Habilita los tipos de `System`. |
| [3](datos.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](datos.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](datos.cs#L6) | Completa la definición con `partial class Programa`. |
| [8](datos.cs#L8) | Guarda `20` en `MAX_PRODUCTOS`. |
| [9](datos.cs#L9) | Guarda `Enumerable.Repeat("", MAX_PRODUCTOS).ToArray()` en `nombresPerfumes`. |
| [10](datos.cs#L10) | Guarda `new double[MAX_PRODUCTOS]` en `preciosPerfumes`. |
| [11](datos.cs#L11) | Guarda `0` en `totalProductos`. |
| [12](datos.cs#L12) | Guarda `""` en `usuarioActivo`. |
| [13](datos.cs#L13) | Guarda `""` en `perfilActivo`. |

Líneas [15–24](datos.cs#L15): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="datos-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](datos.cs#L25) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [26–35](datos.cs#L26): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="datos-l36"></a>

| Línea | Qué hace |
|---:|---|
| [36](datos.cs#L36) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [38](datos.cs#L38) | Intenta la operación que puede fallar. |
| [39](datos.cs#L39) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="datos-l41"></a>

| Línea | Qué hace |
|---:|---|
| [41](datos.cs#L41) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [43](datos.cs#L43) | Intenta la operación que puede fallar. |
| [44](datos.cs#L44) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="datos-l46"></a>

| Línea | Qué hace |
|---:|---|
| [46](datos.cs#L46) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [48](datos.cs#L48) | Intenta la operación que puede fallar. |
| [49](datos.cs#L49) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [facturas.cs](facturas.cs)

Presenta los importes de la venta y escribe el recibo detallado.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/03_Proyecto_Modular/facturas.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

Líneas [1–7](facturas.cs#L1): `// Presenta los importes de la venta y escribe el recibo detallado.`. Las instrucciones se repiten en [clientes.cs, desde la línea 1](clientes.cs#L1); [leer la explicación línea por línea](EXPLICACIONES.md#clientes-l1).

Líneas [8–55](facturas.cs#L8): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [56–115](facturas.cs#L56): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l452).

## [main.cs](main.cs)

Coordina el inicio de sesión, el pedido y la facturación mediante los módulos de este directorio.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/03_Proyecto_Modular/main.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 3 1 0 2 0 ↵ Ana Ruiz ↵ 000`.

Líneas [1–7](main.cs#L1): `// Coordina el inicio de sesión, el pedido y la facturación mediante los módulos de este directorio.`. Las instrucciones se repiten en [clientes.cs, desde la línea 1](clientes.cs#L1); [leer la explicación línea por línea](EXPLICACIONES.md#clientes-l1).

Líneas [8–97](main.cs#L8): `static int Main()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 15](../../AccMashEtapa6.cs#L15); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l15).

## [productos.cs](productos.cs)

Carga el catálogo y consulta el nombre y el precio de cada producto.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/03_Proyecto_Modular/productos.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

Líneas [1–7](productos.cs#L1): `// Carga el catálogo y consulta el nombre y el precio de cada producto.`. Las instrucciones se repiten en [clientes.cs, desde la línea 1](clientes.cs#L1); [leer la explicación línea por línea](EXPLICACIONES.md#clientes-l1).

<a id="productos-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](productos.cs#L8) | Define `cargarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](productos.cs#L10) | Guarda `Abrir_r("menu.txt")` en `archivo`. |
| [11](productos.cs#L11) | Toma esta rama si `archivo == null` se cumple. |
| [13](productos.cs#L13) | Imprime `"Error al abrir el archivo menu.txt"`. |
| [14](productos.cs#L14) | Termina aquí la función y devuelve `false`. |
| [17](productos.cs#L17) | Repite el bloque mientras `true` se cumple. |
| [19](productos.cs#L19) | Guarda `totalProductos < MAX_PRODUCTOS` en `condicion2`. |
| [20](productos.cs#L20) | Toma esta rama si `condicion2` se cumple. |
| [22](productos.cs#L22) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [23](productos.cs#L23) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [25](productos.cs#L25) | Guarda `lineaLeida1` en `nombresPerfumes[totalProductos]`. |
| [27](productos.cs#L27) | Guarda `lineaLeida1 != null` en `condicion2`. |
| [29](productos.cs#L29) | Toma esta rama si `!(condicion2)` se cumple. |
| [31](productos.cs#L31) | Sale del ciclo o de la alternativa actual. |
| [34](productos.cs#L34) | Toma esta rama si `nombresPerfumes[totalProductos] == ""` se cumple. |
| [36](productos.cs#L36) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [39](productos.cs#L39) | Guarda `true` en `datoValido3`. |
| [40](productos.cs#L40) | Intenta la operación que puede fallar. |
| [42](productos.cs#L42) | Guarda `double.Parse(PalabraArchivo(archivo))` en `preciosPerfumes[totalProductos]`. |
| [44](productos.cs#L44) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [46](productos.cs#L46) | Guarda `false` en `datoValido3`. |
| [48](productos.cs#L48) | Toma esta rama si `(!(datoValido3)) \|\| (preciosPerfumes[totalProductos] <= 0)` se cumple. |
| [50](productos.cs#L50) | Imprime `"Error en los datos del archivo menu.txt"`. |
| [51](productos.cs#L51) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [52](productos.cs#L52) | Termina aquí la función y devuelve `false`. |
| [54](productos.cs#L54) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [55](productos.cs#L55) | Incrementa `totalProductos` en una unidad. |
| [57](productos.cs#L57) | Toma esta rama si `totalProductos == MAX_PRODUCTOS` se cumple. |
| [59](productos.cs#L59) | Guarda `""` en `extra`. |
| [61](productos.cs#L61) | Repite el bloque mientras `true` se cumple. |
| [63](productos.cs#L63) | Guarda `archivo?.ReadLine()` en `lineaLeida4`. |
| [64](productos.cs#L64) | Toma esta rama si `lineaLeida4 != null` se cumple. |
| [66](productos.cs#L66) | Guarda `lineaLeida4` en `extra`. |
| [68](productos.cs#L68) | Toma esta rama si `lineaLeida4 == null` se cumple. |
| [70](productos.cs#L70) | Sale del ciclo o de la alternativa actual. |
| [72](productos.cs#L72) | Toma esta rama si `extra != ""` se cumple. |
| [74](productos.cs#L74) | Imprime `$"Error: menu.txt permite un maximo de {MAX_PRODUCTOS} productos."`. |
| [75](productos.cs#L75) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [76](productos.cs#L76) | Termina aquí la función y devuelve `false`. |
| [80](productos.cs#L80) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [81](productos.cs#L81) | Toma esta rama si `totalProductos == 0` se cumple. |
| [83](productos.cs#L83) | Imprime `"El archivo menu.txt no contiene productos."`. |
| [84](productos.cs#L84) | Termina aquí la función y devuelve `false`. |
| [86](productos.cs#L86) | Termina aquí la función y devuelve `true`. |

Líneas [89–96](productos.cs#L89): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [97–110](productos.cs#L97): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [111–119](productos.cs#L111): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [120–128](productos.cs#L120): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l289).

## [usuarios.cs](usuarios.cs)

Lee las credenciales ficticias y conserva el usuario y perfil de la sesión.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/03_Proyecto_Modular/usuarios.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

Líneas [1–7](usuarios.cs#L1): `// Lee las credenciales ficticias y conserva el usuario y perfil de la sesión.`. Las instrucciones se repiten en [clientes.cs, desde la línea 1](clientes.cs#L1); [leer la explicación línea por línea](EXPLICACIONES.md#clientes-l1).

<a id="usuarios-l8"></a>

| Línea | Qué hace |
|---:|---|
| [8](usuarios.cs#L8) | Define `validarUsuario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [10](usuarios.cs#L10) | Guarda `""` en `Usuario`. |
| [11](usuarios.cs#L11) | Guarda `""` en `Clave`. |
| [12](usuarios.cs#L12) | Guarda `""` en `usuarioGuardado`. |
| [13](usuarios.cs#L13) | Guarda `""` en `claveGuardada`. |
| [14](usuarios.cs#L14) | Guarda `""` en `perfilGuardado`. |
| [15](usuarios.cs#L15) | Muestra sin cambiar de línea `"\nIntroduzca su Usuario: "`. |
| [16](usuarios.cs#L16) | Lee una línea completa para `Usuario`. |
| [17](usuarios.cs#L17) | Muestra sin cambiar de línea `"Introduzca su Clave: "`. |
| [18](usuarios.cs#L18) | Lee una línea completa para `Clave`. |
| [20](usuarios.cs#L20) | Guarda `Abrir_r("usuarios.txt")` en `archivo`. |
| [21](usuarios.cs#L21) | Toma esta rama si `archivo == null` se cumple. |
| [23](usuarios.cs#L23) | Imprime `"Error al abrir el archivo usuarios.txt"`. |
| [24](usuarios.cs#L24) | Termina aquí la función y devuelve `false`. |
| [27](usuarios.cs#L27) | Repite el bloque mientras `true` se cumple. |
| [29](usuarios.cs#L29) | Guarda `archivo?.ReadLine()` en `lineaLeida5`. |
| [30](usuarios.cs#L30) | Toma esta rama si `lineaLeida5 != null` se cumple. |
| [32](usuarios.cs#L32) | Guarda `lineaLeida5` en `usuarioGuardado`. |
| [34](usuarios.cs#L34) | Toma esta rama si `lineaLeida5 == null` se cumple. |
| [36](usuarios.cs#L36) | Sale del ciclo o de la alternativa actual. |
| [39](usuarios.cs#L39) | Toma esta rama si `usuarioGuardado != ""` se cumple. |
| [41](usuarios.cs#L41) | Guarda `archivo?.ReadLine()` en `lineaLeida6`. |
| [42](usuarios.cs#L42) | Toma esta rama si `lineaLeida6 != null` se cumple. |
| [44](usuarios.cs#L44) | Guarda `lineaLeida6` en `claveGuardada`. |
| [46](usuarios.cs#L46) | Toma esta rama si `lineaLeida6 == null` se cumple. |
| [48](usuarios.cs#L48) | Sale del ciclo o de la alternativa actual. |
| [51](usuarios.cs#L51) | Guarda `archivo?.ReadLine()` en `lineaLeida7`. |
| [52](usuarios.cs#L52) | Toma esta rama si `lineaLeida7 != null` se cumple. |
| [54](usuarios.cs#L54) | Guarda `lineaLeida7` en `perfilGuardado`. |
| [56](usuarios.cs#L56) | Toma esta rama si `lineaLeida7 == null` se cumple. |
| [58](usuarios.cs#L58) | Guarda `""` en `perfilGuardado`. |
| [60](usuarios.cs#L60) | Toma esta rama si `perfilGuardado == ""` se cumple. |
| [62](usuarios.cs#L62) | Guarda `"Vendedor"` en `perfilGuardado`. |
| [65](usuarios.cs#L65) | Toma esta rama si `(Usuario == usuarioGuardado) && (Clave == claveGuardada)` se cumple. |
| [67](usuarios.cs#L67) | Guarda `usuarioGuardado` en `usuarioActivo`. |
| [68](usuarios.cs#L68) | Guarda `perfilGuardado` en `perfilActivo`. |
| [69](usuarios.cs#L69) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [70](usuarios.cs#L70) | Imprime `"\nAcceso exitoso."`. |
| [71](usuarios.cs#L71) | Termina aquí la función y devuelve `true`. |
| [75](usuarios.cs#L75) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |
| [76](usuarios.cs#L76) | Imprime `"\nUsuario o clave incorrectos. Acceso denegado."`. |
| [77](usuarios.cs#L77) | Termina aquí la función y devuelve `false`. |

## [ventas.cs](ventas.cs)

Calcula los importes, asigna un número al recibo y registra la venta.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/03_Proyecto_Modular/ventas.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

Líneas [1–7](ventas.cs#L1): `// Calcula los importes, asigna un número al recibo y registra la venta.`. Las instrucciones se repiten en [clientes.cs, desde la línea 1](clientes.cs#L1); [leer la explicación línea por línea](EXPLICACIONES.md#clientes-l1).

Líneas [8–14](ventas.cs#L8): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [15–24](ventas.cs#L15): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="ventas-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](ventas.cs#L25) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [27](ventas.cs#L27) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [30–67](ventas.cs#L30): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 320](../../AccMashEtapa6.cs#L320); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l320).

Líneas [68–113](ventas.cs#L68): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 358](../../AccMashEtapa6.cs#L358); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l358).
