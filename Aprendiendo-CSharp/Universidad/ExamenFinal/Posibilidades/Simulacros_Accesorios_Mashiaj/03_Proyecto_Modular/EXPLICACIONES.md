# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [GuardarUsuario.cs](GuardarUsuario.cs)

Programa independiente: añade una cuenta ficticia con el perfil elegido.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/03_Proyecto_Modular/GuardarUsuario.cpp).

**Prueba:** comparación con C++. Entrada: `practica ↵ solo-demostracion ↵ 2`.

<a id="guardarusuario-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](GuardarUsuario.cs#L2) | Habilita los tipos de `System`. |
| [3](GuardarUsuario.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](GuardarUsuario.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

Líneas [7–39](GuardarUsuario.cs#L7): `static int Main()`. Las instrucciones se repiten en [GuardarUsuario.cs, desde la línea 7](../../../GuardarUsuario.cs#L7); [leer la explicación línea por línea](../../../EXPLICACIONES.md#guardarusuario-l7).

Líneas [40–54](GuardarUsuario.cs#L40): `static void guardarUsuario(string Usuario, string Clave, string Perfil)`. Las instrucciones se repiten en [GuardarUsuario.cs, desde la línea 40](../../../GuardarUsuario.cs#L40); [leer la explicación línea por línea](../../../EXPLICACIONES.md#guardarusuario-l40).

Líneas [55–64](GuardarUsuario.cs#L55): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="guardarusuario-l65"></a>

| Línea | Qué hace |
|---:|---|
| [65](GuardarUsuario.cs#L65) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [67](GuardarUsuario.cs#L67) | Intenta la operación que puede fallar. |
| [68](GuardarUsuario.cs#L68) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

## [clientes.cs](clientes.cs)

Guarda el nombre y teléfono del comprador en el archivo de clientes.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/03_Proyecto_Modular/clientes.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

Líneas [1–7](clientes.cs#L1): `// Guarda el nombre y teléfono del comprador en el archivo de clientes.`. Las instrucciones se repiten en [clientes.cs, desde la línea 1](../../03_Proyecto_Modular/clientes.cs#L1); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#clientes-l1).

Líneas [8–26](clientes.cs#L8): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l512).

## [datos.cs](datos.cs)

Elementos compartidos por los módulos de este ejercicio.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/03_Proyecto_Modular/datos.h).

Este módulo se comprueba al ejecutar el programa principal del directorio.

Líneas [1–14](datos.cs#L1): `// Elementos compartidos por los módulos de este ejercicio.`. Las instrucciones se repiten en [datos.cs, desde la línea 1](../../03_Proyecto_Modular/datos.cs#L1); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#datos-l1).

Líneas [15–24](datos.cs#L15): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="datos-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](datos.cs#L25) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [26–35](datos.cs#L26): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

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
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/03_Proyecto_Modular/facturas.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

Líneas [1–7](facturas.cs#L1): `// Presenta los importes de la venta y escribe el recibo detallado.`. Las instrucciones se repiten en [clientes.cs, desde la línea 1](../../03_Proyecto_Modular/clientes.cs#L1); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#clientes-l1).

Líneas [8–55](facturas.cs#L8): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [56–115](facturas.cs#L56): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../../../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l452).

## [main.cs](main.cs)

Coordina el inicio de sesión, el pedido y la facturación mediante los módulos de este directorio.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/03_Proyecto_Modular/main.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 3 1 0 2 0 ↵ Ana Ruiz ↵ 000`.

Líneas [1–7](main.cs#L1): `// Coordina el inicio de sesión, el pedido y la facturación mediante los módulos de este directorio.`. Las instrucciones se repiten en [clientes.cs, desde la línea 1](../../03_Proyecto_Modular/clientes.cs#L1); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#clientes-l1).

Líneas [8–97](main.cs#L8): `static int Main()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 15](../../../AccMashEtapa6.cs#L15); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l15).

## [productos.cs](productos.cs)

Carga el catálogo y consulta el nombre y el precio de cada producto.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/03_Proyecto_Modular/productos.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

Líneas [1–7](productos.cs#L1): `// Carga el catálogo y consulta el nombre y el precio de cada producto.`. Las instrucciones se repiten en [clientes.cs, desde la línea 1](../../03_Proyecto_Modular/clientes.cs#L1); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#clientes-l1).

Líneas [8–88](productos.cs#L8): `static bool cargarMenu()`. Las instrucciones se repiten en [productos.cs, desde la línea 8](../../03_Proyecto_Modular/productos.cs#L8); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#productos-l8).

Líneas [89–96](productos.cs#L89): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [97–110](productos.cs#L97): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [111–119](productos.cs#L111): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [120–128](productos.cs#L120): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l289).

## [usuarios.cs](usuarios.cs)

Lee las credenciales ficticias y conserva el usuario y perfil de la sesión.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/03_Proyecto_Modular/usuarios.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

Líneas [1–7](usuarios.cs#L1): `// Lee las credenciales ficticias y conserva el usuario y perfil de la sesión.`. Las instrucciones se repiten en [clientes.cs, desde la línea 1](../../03_Proyecto_Modular/clientes.cs#L1); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#clientes-l1).

Líneas [8–79](usuarios.cs#L8): `static bool validarUsuario()`. Las instrucciones se repiten en [usuarios.cs, desde la línea 8](../../03_Proyecto_Modular/usuarios.cs#L8); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#usuarios-l8).

## [ventas.cs](ventas.cs)

Calcula los importes, asigna un número al recibo y registra la venta.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/03_Proyecto_Modular/ventas.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

Líneas [1–7](ventas.cs#L1): `// Calcula los importes, asigna un número al recibo y registra la venta.`. Las instrucciones se repiten en [clientes.cs, desde la línea 1](../../03_Proyecto_Modular/clientes.cs#L1); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#clientes-l1).

Líneas [8–14](ventas.cs#L8): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [15–24](ventas.cs#L15): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="ventas-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](ventas.cs#L25) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [27](ventas.cs#L27) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [30–67](ventas.cs#L30): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 320](../../../AccMashEtapa6.cs#L320); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l320).

Líneas [68–113](ventas.cs#L68): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 358](../../../AccMashEtapa6.cs#L358); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l358).
