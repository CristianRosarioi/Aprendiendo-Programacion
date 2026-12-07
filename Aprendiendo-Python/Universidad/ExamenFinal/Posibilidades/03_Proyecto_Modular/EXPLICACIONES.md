# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [GuardarUsuario.py](GuardarUsuario.py)

Programa independiente: añade una cuenta ficticia con el perfil elegido.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/03_Proyecto_Modular/GuardarUsuario.cpp).

**Prueba:** comparación con C++. Entrada: `practica ↵ solo-demostracion ↵ 2`.

<a id="guardarusuario-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](GuardarUsuario.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

Líneas [4–27](GuardarUsuario.py#L4): `def main():`. Las instrucciones se repiten en [GuardarUsuario.py, desde la línea 4](../../GuardarUsuario.py#L4); [leer la explicación línea por línea](../../EXPLICACIONES.md#guardarusuario-l4).

Líneas [28–42](GuardarUsuario.py#L28): `def guardarUsuario(Usuario, Clave, Perfil):`. Las instrucciones se repiten en [GuardarUsuario.py, desde la línea 28](../../GuardarUsuario.py#L28); [leer la explicación línea por línea](../../EXPLICACIONES.md#guardarusuario-l28).

Líneas [43–49](GuardarUsuario.py#L43): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [50–57](GuardarUsuario.py#L50): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [58–67](GuardarUsuario.py#L58): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="guardarusuario-l68"></a>

| Línea | Qué hace |
|---:|---|
| [68](GuardarUsuario.py#L68) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [69](GuardarUsuario.py#L69) | Guarda `leer_caracter()` en `inicial`. |
| [70](GuardarUsuario.py#L70) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [71](GuardarUsuario.py#L71) | Termina aquí la función y devuelve `""`. |
| [72](GuardarUsuario.py#L72) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="guardarusuario-l74"></a>

| Línea | Qué hace |
|---:|---|
| [74](GuardarUsuario.py#L74) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [75](GuardarUsuario.py#L75) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="guardarusuario-l77"></a>

| Línea | Qué hace |
|---:|---|
| [77](GuardarUsuario.py#L77) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [78](GuardarUsuario.py#L78) | Intenta la operación que puede fallar. |
| [79](GuardarUsuario.py#L79) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [80](GuardarUsuario.py#L80) | Define qué ocurre en la ruta `except OSError`. |
| [81](GuardarUsuario.py#L81) | Termina aquí la función y devuelve `None`. |

<a id="guardarusuario-l83"></a>

| Línea | Qué hace |
|---:|---|
| [83](GuardarUsuario.py#L83) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [84](GuardarUsuario.py#L84) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [clientes.py](clientes.py)

Guarda el nombre y teléfono del comprador en el archivo de clientes.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/03_Proyecto_Modular/clientes.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="clientes-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](clientes.py#L2) | Carga `from datos import abrir_a` para usar sus funciones o tipos en este archivo. |

<a id="clientes-l4"></a>

| Línea | Qué hace |
|---:|---|
| [4](clientes.py#L4) | Define `guardarCliente` con los parámetros `nombreCliente, telefonoCliente`. El cuerpo se ejecuta al invocarla. |
| [6](clientes.py#L6) | Guarda `abrir_a("cliente.txt")` en `archivo`. |
| [8](clientes.py#L8) | Toma esta rama si `archivo is None` se cumple. |
| [9](clientes.py#L9) | Imprime `"Error al abrir el archivo cliente.txt"`. |
| [10](clientes.py#L10) | Termina aquí la función. |
| [12](clientes.py#L12) | Ejecuta `archivo.write("DATOS DEL CLIENTE\n")` con los valores disponibles en este punto. |
| [13](clientes.py#L13) | Ejecuta `archivo.write(f"Nombre: {nombreCliente}\n")` con los valores disponibles en este punto. |
| [14](clientes.py#L14) | Ejecuta `archivo.write(f"Telefono: {telefonoCliente}\n\n")` con los valores disponibles en este punto. |
| [16](clientes.py#L16) | Toma esta rama si `archivo is not None` se cumple. |
| [17](clientes.py#L17) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [18](clientes.py#L18) | Imprime `"\nDatos del cliente guardados en cliente.txt"`. |

## [datos.py](datos.py)

Elementos compartidos por los módulos de este ejercicio.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/03_Proyecto_Modular/datos.h).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="datos-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](datos.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [4](datos.py#L4) | Guarda `20` en `MAX_PRODUCTOS`. |
| [6](datos.py#L6) | Guarda `[""] * MAX_PRODUCTOS` en `nombresPerfumes`. |
| [8](datos.py#L8) | Guarda `[0.0] * MAX_PRODUCTOS` en `preciosPerfumes`. |
| [10](datos.py#L10) | Guarda `0` en `totalProductos`. |
| [12](datos.py#L12) | Guarda `""` en `usuarioActivo`. |
| [14](datos.py#L14) | Guarda `""` en `perfilActivo`. |
| [16](datos.py#L16) | Guarda `""` en `pendiente`. |

Líneas [18–24](datos.py#L18): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [25–32](datos.py#L25): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [33–42](datos.py#L33): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="datos-l43"></a>

| Línea | Qué hace |
|---:|---|
| [43](datos.py#L43) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [44](datos.py#L44) | Guarda `leer_caracter()` en `inicial`. |
| [45](datos.py#L45) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [46](datos.py#L46) | Termina aquí la función y devuelve `""`. |
| [47](datos.py#L47) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="datos-l49"></a>

| Línea | Qué hace |
|---:|---|
| [49](datos.py#L49) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [50](datos.py#L50) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="datos-l52"></a>

| Línea | Qué hace |
|---:|---|
| [52](datos.py#L52) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [53](datos.py#L53) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [54](datos.py#L54) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [56–70](datos.py#L56): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="datos-l71"></a>

| Línea | Qué hace |
|---:|---|
| [71](datos.py#L71) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [72](datos.py#L72) | Intenta la operación que puede fallar. |
| [73](datos.py#L73) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [74](datos.py#L74) | Define qué ocurre en la ruta `except OSError`. |
| [75](datos.py#L75) | Termina aquí la función y devuelve `None`. |

<a id="datos-l77"></a>

| Línea | Qué hace |
|---:|---|
| [77](datos.py#L77) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [78](datos.py#L78) | Intenta la operación que puede fallar. |
| [79](datos.py#L79) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [80](datos.py#L80) | Define qué ocurre en la ruta `except OSError`. |
| [81](datos.py#L81) | Termina aquí la función y devuelve `None`. |

<a id="datos-l83"></a>

| Línea | Qué hace |
|---:|---|
| [83](datos.py#L83) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [84](datos.py#L84) | Intenta la operación que puede fallar. |
| [85](datos.py#L85) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [86](datos.py#L86) | Define qué ocurre en la ruta `except OSError`. |
| [87](datos.py#L87) | Termina aquí la función y devuelve `None`. |

## [facturas.py](facturas.py)

Presenta los importes de la venta y escribe el recibo detallado.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/03_Proyecto_Modular/facturas.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="facturas-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](facturas.py#L2) | Carga `import datos` para usar sus funciones o tipos en este archivo. |
| [3](facturas.py#L3) | Carga `from datos import abrir_w` para usar sus funciones o tipos en este archivo. |
| [4](facturas.py#L4) | Carga `from productos import obtenerPerfume, obtenerPrecio` para usar sus funciones o tipos en este archivo. |
| [5](facturas.py#L5) | Carga `from ventas import calcularITBIS` para usar sus funciones o tipos en este archivo. |

<a id="facturas-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](facturas.py#L7) | Define `mostrarFactura` con los parámetros `cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha`. El cuerpo se ejecuta al invocarla. |
| [8](facturas.py#L8) | Guarda `0` en `subtotal`. |
| [9](facturas.py#L9) | Guarda `0.0` en `itbis`. |
| [10](facturas.py#L10) | Guarda `0.0` en `totalGeneral`. |
| [11](facturas.py#L11) | Guarda `0.0` en `importe`. |
| [12](facturas.py#L12) | Guarda `0` en `totalUnidades`. |
| [13](facturas.py#L13) | Imprime `"\n\n========================================================================"`. |
| [14](facturas.py#L14) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [15](facturas.py#L15) | Imprime `"                         FACTURA DE COMPRA"`. |
| [16](facturas.py#L16) | Imprime `"========================================================================"`. |
| [18](facturas.py#L18) | Imprime `f"Numero de recibo: {numeroRecibo}"`. |
| [19](facturas.py#L19) | Imprime `f"Fecha: {fecha}"`. |
| [20](facturas.py#L20) | Imprime `f"Usuario: {datos.usuarioActivo}"`. |
| [21](facturas.py#L21) | Imprime `f"Perfil: {datos.perfilActivo}"`. |
| [23](facturas.py#L23) | Imprime `f"Nombre del cliente: {nombreCliente}"`. |
| [24](facturas.py#L24) | Imprime `f"Numero de telefono: {telefonoCliente}"`. |
| [25](facturas.py#L25) | Termina la línea de salida. |
| [26](facturas.py#L26) | Imprime `f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}"`. |
| [27](facturas.py#L27) | Imprime `"------------------------------------------------------------------------"`. |
| [29](facturas.py#L29) | Recorre `i in range(0, datos.totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [31](facturas.py#L31) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [32](facturas.py#L32) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [33](facturas.py#L33) | Imprime `f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}"`. |
| [34](facturas.py#L34) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [35](facturas.py#L35) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [37](facturas.py#L37) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [39](facturas.py#L39) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [40](facturas.py#L40) | Imprime `"------------------------------------------------------------------------"`. |
| [41](facturas.py#L41) | Imprime `f"Total de unidades: {totalUnidades}"`. |
| [42](facturas.py#L42) | Imprime `f"Subtotal: RD$ {subtotal:.2f}"`. |
| [43](facturas.py#L43) | Imprime `f"ITBIS (18%): RD$ {itbis:.2f}"`. |
| [44](facturas.py#L44) | Imprime `"------------------------------------------------------------------------"`. |
| [45](facturas.py#L45) | Imprime `f"TOTAL GENERAL: RD$ {totalGeneral:.2f}"`. |
| [46](facturas.py#L46) | Imprime `"========================================================================"`. |
| [47](facturas.py#L47) | Imprime `"Gracias por comprar en Accesorios Mashiaj."`. |

<a id="facturas-l49"></a>

| Línea | Qué hace |
|---:|---|
| [49](facturas.py#L49) | Define `guardarRecibo` con los parámetros `cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha`. El cuerpo se ejecuta al invocarla. |
| [51](facturas.py#L51) | Guarda `abrir_w("recibo.txt")` en `archivo`. |
| [53](facturas.py#L53) | Toma esta rama si `archivo is None` se cumple. |
| [54](facturas.py#L54) | Imprime `"Error al abrir el archivo recibo.txt"`. |
| [55](facturas.py#L55) | Termina aquí la función. |
| [56](facturas.py#L56) | Guarda `0` en `subtotal`. |
| [57](facturas.py#L57) | Guarda `0.0` en `itbis`. |
| [58](facturas.py#L58) | Guarda `0.0` en `totalGeneral`. |
| [59](facturas.py#L59) | Guarda `0.0` en `importe`. |
| [60](facturas.py#L60) | Guarda `0` en `totalUnidades`. |
| [62](facturas.py#L62) | Guarda `\n")` en `archivo.write("\n\n==============================================================`. |
| [63](facturas.py#L63) | Ejecuta `archivo.write("                       ACCESORIOS MASHIAJ\n")` con los valores disponibles en este punto. |
| [64](facturas.py#L64) | Ejecuta `archivo.write("                         FACTURA DE COMPRA\n")` con los valores disponibles en este punto. |
| [65](facturas.py#L65) | Guarda `\n")` en `archivo.write("==============================================================`. |
| [67](facturas.py#L67) | Ejecuta `archivo.write(f"Numero de recibo: {numeroRecibo}\n")` con los valores disponibles en este punto. |
| [68](facturas.py#L68) | Ejecuta `archivo.write(f"Fecha: {fecha}\n")` con los valores disponibles en este punto. |
| [69](facturas.py#L69) | Ejecuta `archivo.write(f"Usuario: {datos.usuarioActivo}\n")` con los valores disponibles en este punto. |
| [70](facturas.py#L70) | Ejecuta `archivo.write(f"Perfil: {datos.perfilActivo}\n")` con los valores disponibles en este punto. |
| [72](facturas.py#L72) | Ejecuta `archivo.write(f"Nombre del cliente: {nombreCliente}\n")` con los valores disponibles en este punto. |
| [73](facturas.py#L73) | Ejecuta `archivo.write(f"Numero de telefono: {telefonoCliente}\n")` con los valores disponibles en este punto. |
| [74](facturas.py#L74) | Ejecuta `archivo.write("\n")` con los valores disponibles en este punto. |
| [75](facturas.py#L75) | Ejecuta `archivo.write(f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}\n")` con los valores disponibles en este punto. |
| [76](facturas.py#L76) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [78](facturas.py#L78) | Recorre `i in range(0, datos.totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [80](facturas.py#L80) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [81](facturas.py#L81) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [82](facturas.py#L82) | Ejecuta `archivo.write(f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}\n")` con los valores disponibles en este punto. |
| [83](facturas.py#L83) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [84](facturas.py#L84) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [86](facturas.py#L86) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [88](facturas.py#L88) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [89](facturas.py#L89) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [90](facturas.py#L90) | Ejecuta `archivo.write(f"Total de unidades: {totalUnidades}\n")` con los valores disponibles en este punto. |
| [91](facturas.py#L91) | Ejecuta `archivo.write(f"Subtotal: RD$ {subtotal:.2f}\n")` con los valores disponibles en este punto. |
| [92](facturas.py#L92) | Ejecuta `archivo.write(f"ITBIS (18%): RD$ {itbis:.2f}\n")` con los valores disponibles en este punto. |
| [93](facturas.py#L93) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [94](facturas.py#L94) | Ejecuta `archivo.write(f"TOTAL GENERAL: RD$ {totalGeneral:.2f}\n")` con los valores disponibles en este punto. |
| [95](facturas.py#L95) | Guarda `\n")` en `archivo.write("==============================================================`. |
| [96](facturas.py#L96) | Ejecuta `archivo.write("Gracias por comprar en Accesorios Mashiaj.\n")` con los valores disponibles en este punto. |
| [98](facturas.py#L98) | Toma esta rama si `archivo is not None` se cumple. |
| [99](facturas.py#L99) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [100](facturas.py#L100) | Imprime `"\nFactura guardada en recibo.txt"`. |

## [main.py](main.py)

Coordina el inicio de sesión, el pedido y la facturación mediante los módulos de este directorio.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/03_Proyecto_Modular/main.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 3 1 0 2 0 ↵ Ana Ruiz ↵ 000`.

<a id="main-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](main.py#L2) | Carga `import datos` para usar sus funciones o tipos en este archivo. |
| [3](main.py#L3) | Carga `from clientes import guardarCliente` para usar sus funciones o tipos en este archivo. |
| [4](main.py#L4) | Carga `from datos import descartar_linea, leer_linea_consola, leer_palabra` para usar sus funciones o tipos en este archivo. |
| [5](main.py#L5) | Carga `from facturas import guardarRecibo, mostrarFactura` para usar sus funciones o tipos en este archivo. |
| [6](main.py#L6) | Carga `from productos import cargarMenu, mostrarMenu, mostrarNegocio, obtenerPerfume, obtenerPrecio` para usar sus funciones o tipos en este archivo. |
| [7](main.py#L7) | Carga `from usuarios import validarUsuario` para usar sus funciones o tipos en este archivo. |
| [8](main.py#L8) | Carga `from ventas import calcularTotalVenta, guardarVenta, obtenerFecha, obtenerNumeroRecibo` para usar sus funciones o tipos en este archivo. |

<a id="main-l10"></a>

| Línea | Qué hace |
|---:|---|
| [10](main.py#L10) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [11](main.py#L11) | Guarda `0` en `opcion`. |
| [12](main.py#L12) | Guarda `0` en `cantidad`. |
| [14](main.py#L14) | Guarda `""` en `nombreCliente`. |
| [15](main.py#L15) | Guarda `""` en `telefonoCliente`. |
| [17](main.py#L17) | Guarda `[0] * datos.MAX_PRODUCTOS` en `cantidades`. |
| [19](main.py#L19) | Toma esta rama si `not validarUsuario()` se cumple. |
| [20](main.py#L20) | Termina aquí la función y devuelve `0`. |
| [22](main.py#L22) | Toma esta rama si `not cargarMenu()` se cumple. |
| [23](main.py#L23) | Termina aquí la función y devuelve `0`. |
| [24](main.py#L24) | Ejecuta `mostrarNegocio()` con los valores disponibles en este punto. |
| [26](main.py#L26) | Imprime `f"Usuario: {datos.usuarioActivo}"`. |
| [27](main.py#L27) | Imprime `f"Perfil: {datos.perfilActivo}"`. |
| [28](main.py#L28) | Repite el bloque mientras `True` se cumple. |
| [29](main.py#L29) | Ejecuta `mostrarMenu()` con los valores disponibles en este punto. |
| [30](main.py#L30) | Muestra sin cambiar de línea `f"\nSeleccione una opcion (0-{datos.totalProductos}): "`. |
| [31](main.py#L31) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [33](main.py#L33) | Repite el bloque mientras `opcion < 0) or (opcion > datos.totalProductos` se cumple. |
| [34](main.py#L34) | Muestra sin cambiar de línea `f"Opcion invalida. Seleccione del 0 al {datos.totalProductos}: "`. |
| [35](main.py#L35) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [36](main.py#L36) | Toma esta rama si `opcion != 0` se cumple. |
| [37](main.py#L37) | Imprime `f"\nPerfume seleccionado: {obtenerPerfume(opcion)}"`. |
| [38](main.py#L38) | Imprime `f"Precio: RD$ {obtenerPrecio(opcion):.2f}"`. |
| [39](main.py#L39) | Muestra sin cambiar de línea `"Cantidad que desea comprar: "`. |
| [40](main.py#L40) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [42](main.py#L42) | Repite el bloque mientras `cantidad <= 0` se cumple. |
| [43](main.py#L43) | Muestra sin cambiar de línea `"Cantidad invalida. Introduzca una cantidad mayor que 0: "`. |
| [44](main.py#L44) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [46](main.py#L46) | Añade al valor anterior de `1]` la expresión `cantidad`. |
| [47](main.py#L47) | Imprime `"\nProducto agregado a su pedido."`. |
| [48](main.py#L48) | Imprime `"Puede seguir comprando o elegir 0 para finalizar."`. |
| [49](main.py#L49) | Toma esta rama si `opcion == 0` se cumple. |
| [50](main.py#L50) | Sale del ciclo o de la alternativa actual. |
| [52](main.py#L52) | Guarda `0` en `totalUnidades`. |
| [53](main.py#L53) | Recorre `i in range(0, datos.totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [54](main.py#L54) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [55](main.py#L55) | Toma esta rama si `totalUnidades == 0` se cumple. |
| [56](main.py#L56) | Imprime `"\nNo se realizo ninguna compra."`. |
| [57](main.py#L57) | Termina aquí la función y devuelve `0`. |
| [59](main.py#L59) | Ejecuta `descartar_linea()` con los valores disponibles en este punto. |
| [60](main.py#L60) | Muestra sin cambiar de línea `"\nIntroduzca el nombre del cliente: "`. |
| [61](main.py#L61) | Lee una línea completa para `nombreCliente`. |
| [62](main.py#L62) | Muestra sin cambiar de línea `"Introduzca el numero de telefono: "`. |
| [63](main.py#L63) | Lee una línea completa para `telefonoCliente`. |
| [65](main.py#L65) | Guarda `obtenerNumeroRecibo()` en `numeroRecibo`. |
| [66](main.py#L66) | Guarda `obtenerFecha()` en `fecha`. |
| [68](main.py#L68) | Guarda `calcularTotalVenta(cantidades)` en `totalVenta`. |
| [70](main.py#L70) | Toma esta rama si `not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta))` se cumple. |
| [71](main.py#L71) | Termina aquí la función y devuelve `0`. |
| [73](main.py#L73) | Ejecuta `mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [75](main.py#L75) | Ejecuta `guardarCliente(nombreCliente, telefonoCliente)` con los valores disponibles en este punto. |
| [77](main.py#L77) | Ejecuta `guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha)` con los valores disponibles en este punto. |
| [78](main.py#L78) | Termina aquí la función y devuelve `0`. |

<a id="main-l80"></a>

| Línea | Qué hace |
|---:|---|
| [80](main.py#L80) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [81](main.py#L81) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [productos.py](productos.py)

Carga el catálogo y consulta el nombre y el precio de cada producto.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/03_Proyecto_Modular/productos.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="productos-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](productos.py#L2) | Carga `import datos` para usar sus funciones o tipos en este archivo. |
| [3](productos.py#L3) | Carga `from datos import abrir_r, leer_linea, palabra_archivo` para usar sus funciones o tipos en este archivo. |

<a id="productos-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](productos.py#L5) | Define `cargarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](productos.py#L6) | Guarda `abrir_r("menu.txt")` en `archivo`. |
| [7](productos.py#L7) | Toma esta rama si `archivo is None` se cumple. |
| [8](productos.py#L8) | Imprime `"Error al abrir el archivo menu.txt"`. |
| [9](productos.py#L9) | Termina aquí la función y devuelve `False`. |
| [11](productos.py#L11) | Repite el bloque mientras `True` se cumple. |
| [12](productos.py#L12) | Guarda `datos.totalProductos < datos.MAX_PRODUCTOS` en `condicion2`. |
| [13](productos.py#L13) | Toma esta rama si `condicion2` se cumple. |
| [14](productos.py#L14) | Lee una línea completa para `lineaLeida1`. |
| [15](productos.py#L15) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [16](productos.py#L16) | Guarda `lineaLeida1` en `datos.nombresPerfumes[datos.totalProductos]`. |
| [17](productos.py#L17) | Guarda `lineaLeida1 is not None` en `condicion2`. |
| [18](productos.py#L18) | Toma esta rama si `not condicion2` se cumple. |
| [19](productos.py#L19) | Sale del ciclo o de la alternativa actual. |
| [21](productos.py#L21) | Toma esta rama si `datos.nombresPerfumes[datos.totalProductos] == ""` se cumple. |
| [22](productos.py#L22) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [24](productos.py#L24) | Guarda `True` en `datoValido3`. |
| [25](productos.py#L25) | Intenta la operación que puede fallar. |
| [26](productos.py#L26) | Guarda `float(palabra_archivo(archivo))` en `datos.preciosPerfumes[datos.totalProductos]`. |
| [27](productos.py#L27) | Define qué ocurre en la ruta `except (ValueError, EOFError, StopIteration)`. |
| [28](productos.py#L28) | Guarda `False` en `datoValido3`. |
| [29](productos.py#L29) | Toma esta rama si `not (datoValido3)) or (datos.preciosPerfumes[datos.totalProductos] <= 0` se cumple. |
| [30](productos.py#L30) | Imprime `"Error en los datos del archivo menu.txt"`. |
| [31](productos.py#L31) | Toma esta rama si `archivo is not None` se cumple. |
| [32](productos.py#L32) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [33](productos.py#L33) | Termina aquí la función y devuelve `False`. |
| [34](productos.py#L34) | Ejecuta `archivo.readline()` con los valores disponibles en este punto. |
| [35](productos.py#L35) | Añade al valor anterior de `datos.totalProductos` la expresión `1`. |
| [36](productos.py#L36) | Toma esta rama si `datos.totalProductos == datos.MAX_PRODUCTOS` se cumple. |
| [37](productos.py#L37) | Guarda `""` en `extra`. |
| [39](productos.py#L39) | Repite el bloque mientras `True` se cumple. |
| [40](productos.py#L40) | Lee una línea completa para `lineaLeida4`. |
| [41](productos.py#L41) | Toma esta rama si `lineaLeida4 is not None` se cumple. |
| [42](productos.py#L42) | Guarda `lineaLeida4` en `extra`. |
| [43](productos.py#L43) | Toma esta rama si `lineaLeida4 is None` se cumple. |
| [44](productos.py#L44) | Sale del ciclo o de la alternativa actual. |
| [45](productos.py#L45) | Toma esta rama si `extra != ""` se cumple. |
| [46](productos.py#L46) | Imprime `f"Error: menu.txt permite un maximo de {datos.MAX_PRODUCTOS} productos."`. |
| [47](productos.py#L47) | Toma esta rama si `archivo is not None` se cumple. |
| [48](productos.py#L48) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [49](productos.py#L49) | Termina aquí la función y devuelve `False`. |
| [50](productos.py#L50) | Toma esta rama si `archivo is not None` se cumple. |
| [51](productos.py#L51) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [52](productos.py#L52) | Toma esta rama si `datos.totalProductos == 0` se cumple. |
| [53](productos.py#L53) | Imprime `"El archivo menu.txt no contiene productos."`. |
| [54](productos.py#L54) | Termina aquí la función y devuelve `False`. |
| [55](productos.py#L55) | Termina aquí la función y devuelve `True`. |

<a id="productos-l57"></a>

| Línea | Qué hace |
|---:|---|
| [57](productos.py#L57) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [58](productos.py#L58) | Imprime `"==============================================================="`. |
| [59](productos.py#L59) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [60](productos.py#L60) | Imprime `"                     Tu perfumeria preferida"`. |
| [61](productos.py#L61) | Imprime `"==============================================================="`. |

<a id="productos-l63"></a>

| Línea | Qué hace |
|---:|---|
| [63](productos.py#L63) | Define `mostrarMenu` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [64](productos.py#L64) | Imprime `"\n                      MENU DE PERFUMES\n"`. |
| [65](productos.py#L65) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [66](productos.py#L66) | Imprime `f"\| {"Opcion":<6} \| {"Perfume":<40} \| {"Precio RD$":>10} \|"`. |
| [67](productos.py#L67) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [68](productos.py#L68) | Recorre `i in range(1, datos.totalProductos + 1)`; el límite final de `range` queda fuera del recorrido. |
| [69](productos.py#L69) | Imprime `f"\| {i:<6} \| {obtenerPerfume(i):<40} \| {obtenerPrecio(i):>10.2f} \|"`. |
| [70](productos.py#L70) | Imprime `"+--------+------------------------------------------+------------+"`. |
| [71](productos.py#L71) | Imprime `"0. Finalizar compra"`. |

<a id="productos-l73"></a>

| Línea | Qué hace |
|---:|---|
| [73](productos.py#L73) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [74](productos.py#L74) | Toma esta rama si `opcion >= 1) and (opcion <= datos.totalProductos` se cumple. |
| [75](productos.py#L75) | Termina aquí la función y devuelve `datos.nombresPerfumes[opcion - 1]`. |
| [76](productos.py#L76) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="productos-l78"></a>

| Línea | Qué hace |
|---:|---|
| [78](productos.py#L78) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [79](productos.py#L79) | Toma esta rama si `opcion >= 1) and (opcion <= datos.totalProductos` se cumple. |
| [80](productos.py#L80) | Termina aquí la función y devuelve `datos.preciosPerfumes[opcion - 1]`. |
| [81](productos.py#L81) | Termina aquí la función y devuelve `0`. |

## [usuarios.py](usuarios.py)

Lee las credenciales ficticias y conserva el usuario y perfil de la sesión.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/03_Proyecto_Modular/usuarios.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="usuarios-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](usuarios.py#L2) | Carga `import datos` para usar sus funciones o tipos en este archivo. |
| [3](usuarios.py#L3) | Carga `from datos import abrir_r, leer_linea, leer_linea_consola` para usar sus funciones o tipos en este archivo. |

<a id="usuarios-l5"></a>

| Línea | Qué hace |
|---:|---|
| [5](usuarios.py#L5) | Define `validarUsuario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [6](usuarios.py#L6) | Guarda `""` en `Usuario`. |
| [7](usuarios.py#L7) | Guarda `""` en `Clave`. |
| [8](usuarios.py#L8) | Guarda `""` en `usuarioGuardado`. |
| [9](usuarios.py#L9) | Guarda `""` en `claveGuardada`. |
| [10](usuarios.py#L10) | Guarda `""` en `perfilGuardado`. |
| [11](usuarios.py#L11) | Muestra sin cambiar de línea `"\nIntroduzca su Usuario: "`. |
| [12](usuarios.py#L12) | Lee una línea completa para `Usuario`. |
| [13](usuarios.py#L13) | Muestra sin cambiar de línea `"Introduzca su Clave: "`. |
| [14](usuarios.py#L14) | Lee una línea completa para `Clave`. |
| [16](usuarios.py#L16) | Guarda `abrir_r("usuarios.txt")` en `archivo`. |
| [17](usuarios.py#L17) | Toma esta rama si `archivo is None` se cumple. |
| [18](usuarios.py#L18) | Imprime `"Error al abrir el archivo usuarios.txt"`. |
| [19](usuarios.py#L19) | Termina aquí la función y devuelve `False`. |
| [21](usuarios.py#L21) | Repite el bloque mientras `True` se cumple. |
| [22](usuarios.py#L22) | Lee una línea completa para `lineaLeida5`. |
| [23](usuarios.py#L23) | Toma esta rama si `lineaLeida5 is not None` se cumple. |
| [24](usuarios.py#L24) | Guarda `lineaLeida5` en `usuarioGuardado`. |
| [25](usuarios.py#L25) | Toma esta rama si `lineaLeida5 is None` se cumple. |
| [26](usuarios.py#L26) | Sale del ciclo o de la alternativa actual. |
| [28](usuarios.py#L28) | Toma esta rama si `usuarioGuardado != ""` se cumple. |
| [29](usuarios.py#L29) | Lee una línea completa para `lineaLeida6`. |
| [30](usuarios.py#L30) | Toma esta rama si `lineaLeida6 is not None` se cumple. |
| [31](usuarios.py#L31) | Guarda `lineaLeida6` en `claveGuardada`. |
| [32](usuarios.py#L32) | Toma esta rama si `lineaLeida6 is None` se cumple. |
| [33](usuarios.py#L33) | Sale del ciclo o de la alternativa actual. |
| [35](usuarios.py#L35) | Lee una línea completa para `lineaLeida7`. |
| [36](usuarios.py#L36) | Toma esta rama si `lineaLeida7 is not None` se cumple. |
| [37](usuarios.py#L37) | Guarda `lineaLeida7` en `perfilGuardado`. |
| [38](usuarios.py#L38) | Toma esta rama si `lineaLeida7 is None` se cumple. |
| [39](usuarios.py#L39) | Guarda `""` en `perfilGuardado`. |
| [40](usuarios.py#L40) | Toma esta rama si `perfilGuardado == ""` se cumple. |
| [41](usuarios.py#L41) | Guarda `"Vendedor"` en `perfilGuardado`. |
| [43](usuarios.py#L43) | Toma esta rama si `Usuario == usuarioGuardado) and (Clave == claveGuardada` se cumple. |
| [44](usuarios.py#L44) | Guarda `usuarioGuardado` en `datos.usuarioActivo`. |
| [45](usuarios.py#L45) | Guarda `perfilGuardado` en `datos.perfilActivo`. |
| [46](usuarios.py#L46) | Toma esta rama si `archivo is not None` se cumple. |
| [47](usuarios.py#L47) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [48](usuarios.py#L48) | Imprime `"\nAcceso exitoso."`. |
| [49](usuarios.py#L49) | Termina aquí la función y devuelve `True`. |
| [50](usuarios.py#L50) | Toma esta rama si `archivo is not None` se cumple. |
| [51](usuarios.py#L51) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [52](usuarios.py#L52) | Imprime `"\nUsuario o clave incorrectos. Acceso denegado."`. |
| [53](usuarios.py#L53) | Termina aquí la función y devuelve `False`. |

## [ventas.py](ventas.py)

Calcula los importes, asigna un número al recibo y registra la venta.
[Fuente de referencia](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/03_Proyecto_Modular/ventas.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="ventas-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](ventas.py#L2) | Carga `import datos` para usar sus funciones o tipos en este archivo. |
| [3](ventas.py#L3) | Carga `import datetime` para usar sus funciones o tipos en este archivo. |
| [4](ventas.py#L4) | Carga `from datos import abrir_a, abrir_r, leer_linea, palabra_archivo` para usar sus funciones o tipos en este archivo. |
| [5](ventas.py#L5) | Carga `from productos import obtenerPrecio` para usar sus funciones o tipos en este archivo. |

<a id="ventas-l7"></a>

| Línea | Qué hace |
|---:|---|
| [7](ventas.py#L7) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [8](ventas.py#L8) | Guarda `0.0` en `itbis`. |
| [9](ventas.py#L9) | Guarda `subtotal * 0.18` en `itbis`. |
| [10](ventas.py#L10) | Termina aquí la función y devuelve `itbis`. |

<a id="ventas-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](ventas.py#L12) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [13](ventas.py#L13) | Guarda `0` en `subtotal`. |
| [14](ventas.py#L14) | Recorre `i in range(0, datos.totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [15](ventas.py#L15) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [16](ventas.py#L16) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="ventas-l18"></a>

| Línea | Qué hace |
|---:|---|
| [18](ventas.py#L18) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [19](ventas.py#L19) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [21–45](ventas.py#L21): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../../EXPLICACIONES.md#accmashetapa6-l226).

<a id="ventas-l46"></a>

| Línea | Qué hace |
|---:|---|
| [46](ventas.py#L46) | Define `guardarVenta` con los parámetros `numeroRecibo, nombreCliente, fecha, totalVenta`. El cuerpo se ejecuta al invocarla. |
| [47](ventas.py#L47) | Guarda `True` en `archivoVacio`. |
| [48](ventas.py#L48) | Guarda `""` en `primeraLinea`. |
| [50](ventas.py#L50) | Guarda `abrir_r("ventas.txt")` en `lectura`. |
| [51](ventas.py#L51) | Toma esta rama si `lectura is not None` se cumple. |
| [52](ventas.py#L52) | Lee una línea completa para `lineaLeida9`. |
| [53](ventas.py#L53) | Toma esta rama si `lineaLeida9 is not None` se cumple. |
| [54](ventas.py#L54) | Guarda `lineaLeida9` en `primeraLinea`. |
| [55](ventas.py#L55) | Toma esta rama si `lineaLeida9 is not None` se cumple. |
| [56](ventas.py#L56) | Guarda `False` en `archivoVacio`. |
| [57](ventas.py#L57) | Toma esta rama si `lectura is not None` se cumple. |
| [58](ventas.py#L58) | Ejecuta `lectura.close()` con los valores disponibles en este punto. |
| [60](ventas.py#L60) | Guarda `abrir_a("ventas.txt")` en `archivo`. |
| [61](ventas.py#L61) | Toma esta rama si `archivo is None` se cumple. |
| [62](ventas.py#L62) | Imprime `"Error al abrir el archivo ventas.txt"`. |
| [63](ventas.py#L63) | Termina aquí la función y devuelve `False`. |
| [65](ventas.py#L65) | Toma esta rama si `archivoVacio` se cumple. |
| [66](ventas.py#L66) | Ejecuta `archivo.write(f"{"Recibo":<12}{"Usuario (perfil)":<27}{"Nombre del cliente":<30}{"Fecha":<14}Total con ITBIS\n")` con los valores disponibles en este punto. |
| [67](ventas.py#L67) | Ejecuta `archivo.write("------------------------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [69](ventas.py#L69) | Guarda `datos.usuarioActivo + " (" + datos.perfilActivo + ")"` en `usuarioPerfil`. |
| [70](ventas.py#L70) | Ejecuta `archivo.write(f"{numeroRecibo:<12}{usuarioPerfil:<27}{nombreCliente:<30}{fecha:<14}{totalVenta:.2f}\n")` con los valores disponibles en este punto. |
| [71](ventas.py#L71) | Guarda `archivo is not None` en `guardado`. |
| [72](ventas.py#L72) | Toma esta rama si `archivo is not None` se cumple. |
| [73](ventas.py#L73) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [74](ventas.py#L74) | Toma esta rama si `not guardado` se cumple. |
| [75](ventas.py#L75) | Imprime `"Error al guardar la venta en ventas.txt"`. |
| [76](ventas.py#L76) | Termina aquí la función y devuelve `False`. |
| [77](ventas.py#L77) | Imprime `f"\nVenta No. {numeroRecibo} registrada en ventas.txt"`. |
| [78](ventas.py#L78) | Termina aquí la función y devuelve `True`. |
