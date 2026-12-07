# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [GuardarUsuario.py](GuardarUsuario.py)

Programa independiente: añade una cuenta ficticia con el perfil elegido.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/03_Proyecto_Modular/GuardarUsuario.cpp).

**Prueba:** comparación con C++. Entrada: `practica ↵ solo-demostracion ↵ 2`.

<a id="guardarusuario-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](GuardarUsuario.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |

Líneas [4–27](GuardarUsuario.py#L4): `def main():`. Las instrucciones se repiten en [GuardarUsuario.py, desde la línea 4](../../../GuardarUsuario.py#L4); [leer la explicación línea por línea](../../../EXPLICACIONES.md#guardarusuario-l4).

Líneas [28–42](GuardarUsuario.py#L28): `def guardarUsuario(Usuario, Clave, Perfil):`. Las instrucciones se repiten en [GuardarUsuario.py, desde la línea 28](../../../GuardarUsuario.py#L28); [leer la explicación línea por línea](../../../EXPLICACIONES.md#guardarusuario-l28).

Líneas [43–49](GuardarUsuario.py#L43): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [50–57](GuardarUsuario.py#L50): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [58–67](GuardarUsuario.py#L58): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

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
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/03_Proyecto_Modular/clientes.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="clientes-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](clientes.py#L2) | Carga `from datos import abrir_a` para usar sus funciones o tipos en este archivo. |

Líneas [4–18](clientes.py#L4): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [clientes.py, desde la línea 4](../../03_Proyecto_Modular/clientes.py#L4); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#clientes-l4).

## [datos.py](datos.py)

Elementos compartidos por los módulos de este ejercicio.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/03_Proyecto_Modular/datos.h).

Este módulo se comprueba al ejecutar el programa principal del directorio.

Líneas [1–17](datos.py#L1): `# Elementos compartidos por los módulos de este ejercicio.`. Las instrucciones se repiten en [datos.py, desde la línea 1](../../03_Proyecto_Modular/datos.py#L1); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#datos-l1).

Líneas [18–24](datos.py#L18): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [25–32](datos.py#L25): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [33–42](datos.py#L33): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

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

Líneas [56–70](datos.py#L56): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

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
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/03_Proyecto_Modular/facturas.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="facturas-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](facturas.py#L2) | Carga `import datos` para usar sus funciones o tipos en este archivo. |
| [3](facturas.py#L3) | Carga `from datos import abrir_w` para usar sus funciones o tipos en este archivo. |
| [4](facturas.py#L4) | Carga `from productos import obtenerPerfume, obtenerPrecio` para usar sus funciones o tipos en este archivo. |
| [5](facturas.py#L5) | Carga `from ventas import calcularITBIS` para usar sus funciones o tipos en este archivo. |

Líneas [7–48](facturas.py#L7): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [facturas.py, desde la línea 7](../../03_Proyecto_Modular/facturas.py#L7); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#facturas-l7).

Líneas [49–100](facturas.py#L49): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [facturas.py, desde la línea 49](../../03_Proyecto_Modular/facturas.py#L49); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#facturas-l49).

## [main.py](main.py)

Coordina el inicio de sesión, el pedido y la facturación mediante los módulos de este directorio.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/03_Proyecto_Modular/main.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 3 1 0 2 0 ↵ Ana Ruiz ↵ 000`.

Líneas [1–9](main.py#L1): `# Coordina el inicio de sesión, el pedido y la facturación mediante los módulos de este directorio.`. Las instrucciones se repiten en [main.py, desde la línea 1](../../03_Proyecto_Modular/main.py#L1); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#main-l1).

Líneas [10–79](main.py#L10): `def main():`. Las instrucciones se repiten en [main.py, desde la línea 10](../../03_Proyecto_Modular/main.py#L10); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#main-l10).

<a id="main-l80"></a>

| Línea | Qué hace |
|---:|---|
| [80](main.py#L80) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [81](main.py#L81) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [productos.py](productos.py)

Carga el catálogo y consulta el nombre y el precio de cada producto.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/03_Proyecto_Modular/productos.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="productos-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](productos.py#L2) | Carga `import datos` para usar sus funciones o tipos en este archivo. |
| [3](productos.py#L3) | Carga `from datos import abrir_r, leer_linea, palabra_archivo` para usar sus funciones o tipos en este archivo. |

Líneas [5–56](productos.py#L5): `def cargarMenu():`. Las instrucciones se repiten en [productos.py, desde la línea 5](../../03_Proyecto_Modular/productos.py#L5); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#productos-l5).

<a id="productos-l57"></a>

| Línea | Qué hace |
|---:|---|
| [57](productos.py#L57) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [58](productos.py#L58) | Imprime `"==============================================================="`. |
| [59](productos.py#L59) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [60](productos.py#L60) | Imprime `"                     Tu perfumeria preferida"`. |
| [61](productos.py#L61) | Imprime `"==============================================================="`. |

Líneas [63–72](productos.py#L63): `def mostrarMenu():`. Las instrucciones se repiten en [productos.py, desde la línea 63](../../03_Proyecto_Modular/productos.py#L63); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#productos-l63).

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
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/03_Proyecto_Modular/usuarios.cpp).

Este módulo se comprueba al ejecutar el programa principal del directorio.

<a id="usuarios-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](usuarios.py#L2) | Carga `import datos` para usar sus funciones o tipos en este archivo. |
| [3](usuarios.py#L3) | Carga `from datos import abrir_r, leer_linea, leer_linea_consola` para usar sus funciones o tipos en este archivo. |

Líneas [5–53](usuarios.py#L5): `def validarUsuario():`. Las instrucciones se repiten en [usuarios.py, desde la línea 5](../../03_Proyecto_Modular/usuarios.py#L5); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#usuarios-l5).

## [ventas.py](ventas.py)

Calcula los importes, asigna un número al recibo y registra la venta.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/03_Proyecto_Modular/ventas.cpp).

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

Líneas [21–45](ventas.py#L21): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../../../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l226).

Líneas [46–78](ventas.py#L46): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [ventas.py, desde la línea 46](../../03_Proyecto_Modular/ventas.py#L46); [leer la explicación línea por línea](../../03_Proyecto_Modular/EXPLICACIONES.md#ventas-l46).
