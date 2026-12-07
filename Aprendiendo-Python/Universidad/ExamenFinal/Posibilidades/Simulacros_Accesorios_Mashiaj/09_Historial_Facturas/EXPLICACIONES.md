# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [09_Historial_Facturas.py](09_Historial_Facturas.py)

POSIBILIDAD 09: Guardar todas las facturas completas Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Cambia recibo.txt a ios::app para conservar facturas detalladas; ventas.txt sigue conservando una fila por venta.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/09_Historial_Facturas/09_Historial_Facturas.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000`.

Líneas [1–11](09_Historial_Facturas.py#L1): `# POSIBILIDAD 09: Guardar todas las facturas completas Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Cambia recibo.txt a ios::app para conservar facturas detalladas; ventas.txt sigue conservando una fila por venta.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 1](../../../AccMashEtapa6.py#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

Líneas [12–81](09_Historial_Facturas.py#L12): `def main():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 12](../../../AccMashEtapa6.py#L12); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l12).

Líneas [82–132](09_Historial_Facturas.py#L82): `def validarUsuario():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 82](../../../AccMashEtapa6.py#L82); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l82).

Líneas [133–185](09_Historial_Facturas.py#L133): `def cargarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 133](../../../AccMashEtapa6.py#L133); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l133).

<a id="09-historial-facturas-l186"></a>

| Línea | Qué hace |
|---:|---|
| [186](09_Historial_Facturas.py#L186) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [187](09_Historial_Facturas.py#L187) | Imprime `"==============================================================="`. |
| [188](09_Historial_Facturas.py#L188) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [189](09_Historial_Facturas.py#L189) | Imprime `"                     Tu perfumeria preferida"`. |
| [190](09_Historial_Facturas.py#L190) | Imprime `"==============================================================="`. |

Líneas [192–201](09_Historial_Facturas.py#L192): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../../../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l192).

<a id="09-historial-facturas-l202"></a>

| Línea | Qué hace |
|---:|---|
| [202](09_Historial_Facturas.py#L202) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [203](09_Historial_Facturas.py#L203) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [204](09_Historial_Facturas.py#L204) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [205](09_Historial_Facturas.py#L205) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="09-historial-facturas-l207"></a>

| Línea | Qué hace |
|---:|---|
| [207](09_Historial_Facturas.py#L207) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [208](09_Historial_Facturas.py#L208) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [209](09_Historial_Facturas.py#L209) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [210](09_Historial_Facturas.py#L210) | Termina aquí la función y devuelve `0`. |

<a id="09-historial-facturas-l212"></a>

| Línea | Qué hace |
|---:|---|
| [212](09_Historial_Facturas.py#L212) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [213](09_Historial_Facturas.py#L213) | Guarda `0.0` en `itbis`. |
| [214](09_Historial_Facturas.py#L214) | Guarda `subtotal * 0.18` en `itbis`. |
| [215](09_Historial_Facturas.py#L215) | Termina aquí la función y devuelve `itbis`. |

<a id="09-historial-facturas-l217"></a>

| Línea | Qué hace |
|---:|---|
| [217](09_Historial_Facturas.py#L217) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [218](09_Historial_Facturas.py#L218) | Guarda `0` en `subtotal`. |
| [219](09_Historial_Facturas.py#L219) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [220](09_Historial_Facturas.py#L220) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [221](09_Historial_Facturas.py#L221) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="09-historial-facturas-l223"></a>

| Línea | Qué hace |
|---:|---|
| [223](09_Historial_Facturas.py#L223) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [224](09_Historial_Facturas.py#L224) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [226–250](09_Historial_Facturas.py#L226): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../../../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l226).

Líneas [251–284](09_Historial_Facturas.py#L251): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 251](../../../AccMashEtapa6.py#L251); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l251).

Líneas [285–326](09_Historial_Facturas.py#L285): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../../../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l285).

<a id="09-historial-facturas-l327"></a>

| Línea | Qué hace |
|---:|---|
| [327](09_Historial_Facturas.py#L327) | Define `guardarRecibo` con los parámetros `cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha`. El cuerpo se ejecuta al invocarla. |
| [329](09_Historial_Facturas.py#L329) | Guarda `abrir_a("recibo.txt")` en `archivo`. |
| [331](09_Historial_Facturas.py#L331) | Toma esta rama si `archivo is None` se cumple. |
| [332](09_Historial_Facturas.py#L332) | Imprime `"Error al abrir el archivo recibo.txt"`. |
| [333](09_Historial_Facturas.py#L333) | Termina aquí la función. |
| [334](09_Historial_Facturas.py#L334) | Guarda `0` en `subtotal`. |
| [335](09_Historial_Facturas.py#L335) | Guarda `0.0` en `itbis`. |
| [336](09_Historial_Facturas.py#L336) | Guarda `0.0` en `totalGeneral`. |
| [337](09_Historial_Facturas.py#L337) | Guarda `0.0` en `importe`. |
| [338](09_Historial_Facturas.py#L338) | Guarda `0` en `totalUnidades`. |
| [340](09_Historial_Facturas.py#L340) | Guarda `\n")` en `archivo.write("\n\n==============================================================`. |
| [341](09_Historial_Facturas.py#L341) | Ejecuta `archivo.write("                       ACCESORIOS MASHIAJ\n")` con los valores disponibles en este punto. |
| [342](09_Historial_Facturas.py#L342) | Ejecuta `archivo.write("                         FACTURA DE COMPRA\n")` con los valores disponibles en este punto. |
| [343](09_Historial_Facturas.py#L343) | Guarda `\n")` en `archivo.write("==============================================================`. |
| [345](09_Historial_Facturas.py#L345) | Ejecuta `archivo.write(f"Numero de recibo: {numeroRecibo}\n")` con los valores disponibles en este punto. |
| [346](09_Historial_Facturas.py#L346) | Ejecuta `archivo.write(f"Fecha: {fecha}\n")` con los valores disponibles en este punto. |
| [347](09_Historial_Facturas.py#L347) | Ejecuta `archivo.write(f"Usuario: {usuarioActivo}\n")` con los valores disponibles en este punto. |
| [348](09_Historial_Facturas.py#L348) | Ejecuta `archivo.write(f"Perfil: {perfilActivo}\n")` con los valores disponibles en este punto. |
| [350](09_Historial_Facturas.py#L350) | Ejecuta `archivo.write(f"Nombre del cliente: {nombreCliente}\n")` con los valores disponibles en este punto. |
| [351](09_Historial_Facturas.py#L351) | Ejecuta `archivo.write(f"Numero de telefono: {telefonoCliente}\n")` con los valores disponibles en este punto. |
| [352](09_Historial_Facturas.py#L352) | Ejecuta `archivo.write("\n")` con los valores disponibles en este punto. |
| [353](09_Historial_Facturas.py#L353) | Ejecuta `archivo.write(f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}\n")` con los valores disponibles en este punto. |
| [354](09_Historial_Facturas.py#L354) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [356](09_Historial_Facturas.py#L356) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [358](09_Historial_Facturas.py#L358) | Toma esta rama si `cantidades[i] > 0` se cumple. |
| [359](09_Historial_Facturas.py#L359) | Guarda `cantidades[i] * obtenerPrecio(i + 1)` en `importe`. |
| [360](09_Historial_Facturas.py#L360) | Ejecuta `archivo.write(f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}\n")` con los valores disponibles en este punto. |
| [361](09_Historial_Facturas.py#L361) | Añade al valor anterior de `subtotal` la expresión `importe`. |
| [362](09_Historial_Facturas.py#L362) | Añade al valor anterior de `totalUnidades` la expresión `cantidades[i]`. |
| [364](09_Historial_Facturas.py#L364) | Guarda `calcularITBIS(subtotal)` en `itbis`. |
| [366](09_Historial_Facturas.py#L366) | Guarda `subtotal + itbis` en `totalGeneral`. |
| [367](09_Historial_Facturas.py#L367) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [368](09_Historial_Facturas.py#L368) | Ejecuta `archivo.write(f"Total de unidades: {totalUnidades}\n")` con los valores disponibles en este punto. |
| [369](09_Historial_Facturas.py#L369) | Ejecuta `archivo.write(f"Subtotal: RD$ {subtotal:.2f}\n")` con los valores disponibles en este punto. |
| [370](09_Historial_Facturas.py#L370) | Ejecuta `archivo.write(f"ITBIS (18%): RD$ {itbis:.2f}\n")` con los valores disponibles en este punto. |
| [371](09_Historial_Facturas.py#L371) | Ejecuta `archivo.write("------------------------------------------------------------------------\n")` con los valores disponibles en este punto. |
| [372](09_Historial_Facturas.py#L372) | Ejecuta `archivo.write(f"TOTAL GENERAL: RD$ {totalGeneral:.2f}\n")` con los valores disponibles en este punto. |
| [373](09_Historial_Facturas.py#L373) | Guarda `\n")` en `archivo.write("==============================================================`. |
| [374](09_Historial_Facturas.py#L374) | Ejecuta `archivo.write("Gracias por comprar en Accesorios Mashiaj.\n")` con los valores disponibles en este punto. |
| [376](09_Historial_Facturas.py#L376) | Toma esta rama si `archivo is not None` se cumple. |
| [377](09_Historial_Facturas.py#L377) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [378](09_Historial_Facturas.py#L378) | Imprime `"\nFactura agregada al historial de recibo.txt"`. |

Líneas [380–398](09_Historial_Facturas.py#L380): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 380](../../../AccMashEtapa6.py#L380); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l380).

Líneas [399–405](09_Historial_Facturas.py#L399): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [406–413](09_Historial_Facturas.py#L406): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [414–423](09_Historial_Facturas.py#L414): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="09-historial-facturas-l424"></a>

| Línea | Qué hace |
|---:|---|
| [424](09_Historial_Facturas.py#L424) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [425](09_Historial_Facturas.py#L425) | Guarda `leer_caracter()` en `inicial`. |
| [426](09_Historial_Facturas.py#L426) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [427](09_Historial_Facturas.py#L427) | Termina aquí la función y devuelve `""`. |
| [428](09_Historial_Facturas.py#L428) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="09-historial-facturas-l430"></a>

| Línea | Qué hace |
|---:|---|
| [430](09_Historial_Facturas.py#L430) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [431](09_Historial_Facturas.py#L431) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="09-historial-facturas-l433"></a>

| Línea | Qué hace |
|---:|---|
| [433](09_Historial_Facturas.py#L433) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [434](09_Historial_Facturas.py#L434) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [435](09_Historial_Facturas.py#L435) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [437–451](09_Historial_Facturas.py#L437): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="09-historial-facturas-l452"></a>

| Línea | Qué hace |
|---:|---|
| [452](09_Historial_Facturas.py#L452) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [453](09_Historial_Facturas.py#L453) | Intenta la operación que puede fallar. |
| [454](09_Historial_Facturas.py#L454) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [455](09_Historial_Facturas.py#L455) | Define qué ocurre en la ruta `except OSError`. |
| [456](09_Historial_Facturas.py#L456) | Termina aquí la función y devuelve `None`. |

<a id="09-historial-facturas-l458"></a>

| Línea | Qué hace |
|---:|---|
| [458](09_Historial_Facturas.py#L458) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [459](09_Historial_Facturas.py#L459) | Intenta la operación que puede fallar. |
| [460](09_Historial_Facturas.py#L460) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [461](09_Historial_Facturas.py#L461) | Define qué ocurre en la ruta `except OSError`. |
| [462](09_Historial_Facturas.py#L462) | Termina aquí la función y devuelve `None`. |

<a id="09-historial-facturas-l464"></a>

| Línea | Qué hace |
|---:|---|
| [464](09_Historial_Facturas.py#L464) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [465](09_Historial_Facturas.py#L465) | Ejecuta el programa principal y entrega su código de salida al sistema. |
