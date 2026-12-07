# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [16_Historial_Cambios_Precios.py](16_Historial_Cambios_Precios.py)

VERSION 10 - PANEL DE ADMINISTRACION COMPLETO. A diferencia de la etapa 6, el Dueno puede agregar, cambiar y eliminar productos, manejar existencias y precios, crear/editar usuarios, ver reportes, consultar ventas y clientes. El Vendedor solo vende y consulta el inventario. Ambos pueden cambiar su propia clave. Los datos siguen en archivos .txt.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/16_Historial_Cambios_Precios/16_Historial_Cambios_Precios.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 3 ↵ 3 ↵ 1 ↵ 90 ↵ 10 ↵ 0 ↵ 0`.

Líneas [1–17](16_Historial_Cambios_Precios.py#L1): `# VERSION 10 - PANEL DE ADMINISTRACION COMPLETO. A diferencia de la etapa 6, el Dueno puede agregar, cambiar y eliminar productos, manejar existencias y precios, crear/editar usuarios, ver reportes, consultar ventas y clientes. El Vendedor solo vende y consulta el inventario. Ambos pueden cambiar su propia clave. Los datos siguen en archivos .txt.`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 1](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L1); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l1).

Líneas [18–33](16_Historial_Cambios_Precios.py#L18): `def main():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 18](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L18); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l18).

Líneas [34–52](16_Historial_Cambios_Precios.py#L34): `def leerEntero(mensaje, minimo, maximo):`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 34](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L34); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l34).

Líneas [53–71](16_Historial_Cambios_Precios.py#L53): `def leerPrecio(mensaje):`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 53](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L53); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l53).

Líneas [72–82](16_Historial_Cambios_Precios.py#L72): `def leerTexto(mensaje, maximo):`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 72](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L72); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l72).

Líneas [83–131](16_Historial_Cambios_Precios.py#L83): `def cargarUsuarios():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 83](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L83); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l83).

Líneas [132–145](16_Historial_Cambios_Precios.py#L132): `def guardarUsuarios():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 132](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L132); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l132).

<a id="16-historial-cambios-precios-l146"></a>

| Línea | Qué hace |
|---:|---|
| [146](16_Historial_Cambios_Precios.py#L146) | Define `buscarUsuario` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [147](16_Historial_Cambios_Precios.py#L147) | Recorre `i in range(0, totalUsuarios)`; el límite final de `range` queda fuera del recorrido. |
| [148](16_Historial_Cambios_Precios.py#L148) | Toma esta rama si `nombresUsuarios[i] == nombre` se cumple. |
| [149](16_Historial_Cambios_Precios.py#L149) | Termina aquí la función y devuelve `i`. |
| [150](16_Historial_Cambios_Precios.py#L150) | Termina aquí la función y devuelve `-1`. |

Líneas [152–158](16_Historial_Cambios_Precios.py#L152): `def contarDuenos():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 152](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L152); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l152).

Líneas [159–178](16_Historial_Cambios_Precios.py#L159): `def validarUsuario():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 159](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L159); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l159).

Líneas [179–230](16_Historial_Cambios_Precios.py#L179): `def cargarMenu():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 179](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L179); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l179).

Líneas [231–266](16_Historial_Cambios_Precios.py#L231): `def cargarInventario():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 231](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L231); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l231).

Líneas [267–279](16_Historial_Cambios_Precios.py#L267): `def guardarInventario():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 267](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L267); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l267).

Líneas [280–292](16_Historial_Cambios_Precios.py#L280): `def guardarMenuArchivo():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 280](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L280); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l280).

Líneas [293–299](16_Historial_Cambios_Precios.py#L293): `def registrarAccion(accion):`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 293](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L293); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l293).

Líneas [300–342](16_Historial_Cambios_Precios.py#L300): `def menuPrincipal():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 300](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L300); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l300).

Líneas [343–398](16_Historial_Cambios_Precios.py#L343): `def realizarVenta():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 343](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L343); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l343).

Líneas [399–405](16_Historial_Cambios_Precios.py#L399): `def mostrarInventario():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 399](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L399); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l399).

Líneas [406–415](16_Historial_Cambios_Precios.py#L406): `def mostrarExistenciasBajas():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 406](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L406); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l406).

Líneas [416–424](16_Historial_Cambios_Precios.py#L416): `def mostrarValorInventario():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 416](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L416); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l416).

<a id="16-historial-cambios-precios-l425"></a>

| Línea | Qué hace |
|---:|---|
| [425](16_Historial_Cambios_Precios.py#L425) | Define `administrarProductos` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [426](16_Historial_Cambios_Precios.py#L426) | Las asignaciones actualizan `totalProductos` del módulo y no crean otra variable local. |
| [427](16_Historial_Cambios_Precios.py#L427) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [428](16_Historial_Cambios_Precios.py#L428) | Imprime `"Acceso denegado."`. |
| [429](16_Historial_Cambios_Precios.py#L429) | Termina aquí la función. |
| [430](16_Historial_Cambios_Precios.py#L430) | Guarda `0` en `opcion`. |
| [431](16_Historial_Cambios_Precios.py#L431) | Repite el bloque mientras `True` se cumple. |
| [432](16_Historial_Cambios_Precios.py#L432) | Imprime `"\n========= ADMINISTRAR PRODUCTOS ========="`. |
| [433](16_Historial_Cambios_Precios.py#L433) | Imprime `"1. Ver inventario"`. |
| [434](16_Historial_Cambios_Precios.py#L434) | Imprime `"2. Agregar producto"`. |
| [435](16_Historial_Cambios_Precios.py#L435) | Imprime `"3. Cambiar precio"`. |
| [436](16_Historial_Cambios_Precios.py#L436) | Imprime `"4. Recibir mercancia (sumar existencias)"`. |
| [437](16_Historial_Cambios_Precios.py#L437) | Imprime `"5. Ajustar existencias"`. |
| [438](16_Historial_Cambios_Precios.py#L438) | Imprime `"6. Cambiar nombre de producto"`. |
| [439](16_Historial_Cambios_Precios.py#L439) | Imprime `"7. Eliminar producto sin existencias"`. |
| [440](16_Historial_Cambios_Precios.py#L440) | Imprime `"8. Consultar existencias bajas"`. |
| [441](16_Historial_Cambios_Precios.py#L441) | Imprime `"9. Valor del inventario"`. |
| [442](16_Historial_Cambios_Precios.py#L442) | Imprime `"10. Ver historial de precios"`. |
| [443](16_Historial_Cambios_Precios.py#L443) | Imprime `"0. Volver"`. |
| [444](16_Historial_Cambios_Precios.py#L444) | Guarda `leerEntero("Opcion: ", 0, 10)` en `opcion`. |
| [445](16_Historial_Cambios_Precios.py#L445) | Toma esta rama si `opcion == 0` se cumple. |
| [446](16_Historial_Cambios_Precios.py#L446) | Sale del ciclo o de la alternativa actual. |
| [447](16_Historial_Cambios_Precios.py#L447) | Toma esta rama si `opcion == 1` se cumple. |
| [448](16_Historial_Cambios_Precios.py#L448) | Ejecuta `mostrarInventario()` con los valores disponibles en este punto. |
| [449](16_Historial_Cambios_Precios.py#L449) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [450](16_Historial_Cambios_Precios.py#L450) | Toma esta rama si `opcion == 8` se cumple. |
| [451](16_Historial_Cambios_Precios.py#L451) | Ejecuta `mostrarExistenciasBajas()` con los valores disponibles en este punto. |
| [452](16_Historial_Cambios_Precios.py#L452) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [453](16_Historial_Cambios_Precios.py#L453) | Toma esta rama si `opcion == 9` se cumple. |
| [454](16_Historial_Cambios_Precios.py#L454) | Ejecuta `mostrarValorInventario()` con los valores disponibles en este punto. |
| [455](16_Historial_Cambios_Precios.py#L455) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [456](16_Historial_Cambios_Precios.py#L456) | Toma esta rama si `opcion == 10` se cumple. |
| [457](16_Historial_Cambios_Precios.py#L457) | Ejecuta `mostrarHistorialPrecios()` con los valores disponibles en este punto. |
| [458](16_Historial_Cambios_Precios.py#L458) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [459](16_Historial_Cambios_Precios.py#L459) | Toma esta rama si `opcion == 2` se cumple. |
| [460](16_Historial_Cambios_Precios.py#L460) | Toma esta rama si `totalProductos >= MAX_PRODUCTOS` se cumple. |
| [461](16_Historial_Cambios_Precios.py#L461) | Imprime `"Limite de productos alcanzado."`. |
| [462](16_Historial_Cambios_Precios.py#L462) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [463](16_Historial_Cambios_Precios.py#L463) | Guarda `leerTexto("Nombre del perfume: ", 40)` en `nombre`. |
| [464](16_Historial_Cambios_Precios.py#L464) | Guarda `False` en `repetido`. |
| [465](16_Historial_Cambios_Precios.py#L465) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [466](16_Historial_Cambios_Precios.py#L466) | Toma esta rama si `nombresPerfumes[i] == nombre` se cumple. |
| [467](16_Historial_Cambios_Precios.py#L467) | Guarda `True` en `repetido`. |
| [468](16_Historial_Cambios_Precios.py#L468) | Toma esta rama si `repetido` se cumple. |
| [469](16_Historial_Cambios_Precios.py#L469) | Imprime `"Ese perfume ya existe."`. |
| [470](16_Historial_Cambios_Precios.py#L470) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [471](16_Historial_Cambios_Precios.py#L471) | Guarda `leerPrecio("Precio: RD$ ")` en `precio`. |
| [472](16_Historial_Cambios_Precios.py#L472) | Guarda `leerEntero("Existencias iniciales: ", 0, 1000000)` en `stock`. |
| [473](16_Historial_Cambios_Precios.py#L473) | Guarda `nombre` en `nombresPerfumes[totalProductos]`. |
| [474](16_Historial_Cambios_Precios.py#L474) | Guarda `precio` en `preciosPerfumes[totalProductos]`. |
| [475](16_Historial_Cambios_Precios.py#L475) | Guarda `stock` en `existencias[totalProductos]`. |
| [476](16_Historial_Cambios_Precios.py#L476) | Añade al valor anterior de `totalProductos` la expresión `1`. |
| [477](16_Historial_Cambios_Precios.py#L477) | Toma esta rama si `guardarMenuArchivo()) and (guardarInventario()` se cumple. |
| [478](16_Historial_Cambios_Precios.py#L478) | Imprime `"Producto agregado y guardado."`. |
| [479](16_Historial_Cambios_Precios.py#L479) | Ejecuta `registrarAccion("Creo producto " + nombre)` con los valores disponibles en este punto. |
| [480](16_Historial_Cambios_Precios.py#L480) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [481](16_Historial_Cambios_Precios.py#L481) | Imprime `"Revise menu.txt e inventario.txt."`. |
| [482](16_Historial_Cambios_Precios.py#L482) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [483](16_Historial_Cambios_Precios.py#L483) | Ejecuta `mostrarInventario()` con los valores disponibles en este punto. |
| [484](16_Historial_Cambios_Precios.py#L484) | Guarda `leerEntero("Numero del producto (0 para cancelar): ", 0, totalProductos)` en `indice`. |
| [485](16_Historial_Cambios_Precios.py#L485) | Toma esta rama si `indice == 0` se cumple. |
| [486](16_Historial_Cambios_Precios.py#L486) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [487](16_Historial_Cambios_Precios.py#L487) | Resta del valor anterior de `indice` la expresión `1`. |
| [488](16_Historial_Cambios_Precios.py#L488) | Toma esta rama si `opcion == 3` se cumple. |
| [490](16_Historial_Cambios_Precios.py#L490) | Guarda `preciosPerfumes[indice]` en `precioAnterior`. |
| [491](16_Historial_Cambios_Precios.py#L491) | Guarda `leerPrecio("Nuevo precio: RD$ ")` en `precioNuevo`. |
| [492](16_Historial_Cambios_Precios.py#L492) | Toma esta rama si `precioNuevo == precioAnterior` se cumple. |
| [493](16_Historial_Cambios_Precios.py#L493) | Imprime `"El precio no cambio."`. |
| [494](16_Historial_Cambios_Precios.py#L494) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [495](16_Historial_Cambios_Precios.py#L495) | Guarda `precioNuevo` en `preciosPerfumes[indice]`. |
| [496](16_Historial_Cambios_Precios.py#L496) | Toma esta rama si `guardarMenuArchivo()` se cumple. |
| [498](16_Historial_Cambios_Precios.py#L498) | Ejecuta `guardarCambioPrecio(nombresPerfumes[indice], precioAnterior, precioNuevo)` con los valores disponibles en este punto. |
| [499](16_Historial_Cambios_Precios.py#L499) | Imprime `"Precio actualizado."`. |
| [500](16_Historial_Cambios_Precios.py#L500) | Ejecuta `registrarAccion("Cambio precio " + nombresPerfumes[indice])` con los valores disponibles en este punto. |
| [501](16_Historial_Cambios_Precios.py#L501) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [503](16_Historial_Cambios_Precios.py#L503) | Guarda `precioAnterior` en `preciosPerfumes[indice]`. |
| [504](16_Historial_Cambios_Precios.py#L504) | Toma esta rama si `opcion == 4` se cumple. |
| [505](16_Historial_Cambios_Precios.py#L505) | Guarda `leerEntero("Unidades que entraron: ", 1, 1000000)` en `unidades`. |
| [506](16_Historial_Cambios_Precios.py#L506) | Toma esta rama si `existencias[indice] > 1000000 - unidades` se cumple. |
| [507](16_Historial_Cambios_Precios.py#L507) | Imprime `"Se excede el limite de existencias."`. |
| [508](16_Historial_Cambios_Precios.py#L508) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [509](16_Historial_Cambios_Precios.py#L509) | Añade al valor anterior de `existencias[indice]` la expresión `unidades`. |
| [510](16_Historial_Cambios_Precios.py#L510) | Toma esta rama si `guardarInventario()` se cumple. |
| [511](16_Historial_Cambios_Precios.py#L511) | Imprime `"Existencias actualizadas."`. |
| [512](16_Historial_Cambios_Precios.py#L512) | Ejecuta `registrarAccion("Recibio inventario " + nombresPerfumes[indice])` con los valores disponibles en este punto. |
| [513](16_Historial_Cambios_Precios.py#L513) | Toma esta rama si `opcion == 5` se cumple. |
| [514](16_Historial_Cambios_Precios.py#L514) | Guarda `leerEntero("Nueva cantidad disponible: ", 0, 1000000)` en `nuevo`. |
| [515](16_Historial_Cambios_Precios.py#L515) | Guarda `nuevo` en `existencias[indice]`. |
| [516](16_Historial_Cambios_Precios.py#L516) | Toma esta rama si `guardarInventario()` se cumple. |
| [517](16_Historial_Cambios_Precios.py#L517) | Imprime `"Existencias ajustadas."`. |
| [518](16_Historial_Cambios_Precios.py#L518) | Ejecuta `registrarAccion("Ajusto inventario " + nombresPerfumes[indice])` con los valores disponibles en este punto. |
| [519](16_Historial_Cambios_Precios.py#L519) | Toma esta rama si `opcion == 6` se cumple. |
| [520](16_Historial_Cambios_Precios.py#L520) | Guarda `leerTexto("Nuevo nombre: ", 40)` en `nuevo`. |
| [521](16_Historial_Cambios_Precios.py#L521) | Guarda `False` en `repetido`. |
| [522](16_Historial_Cambios_Precios.py#L522) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [523](16_Historial_Cambios_Precios.py#L523) | Toma esta rama si `i != indice) and (nombresPerfumes[i] == nuevo` se cumple. |
| [524](16_Historial_Cambios_Precios.py#L524) | Guarda `True` en `repetido`. |
| [525](16_Historial_Cambios_Precios.py#L525) | Toma esta rama si `repetido` se cumple. |
| [526](16_Historial_Cambios_Precios.py#L526) | Imprime `"Ya existe un producto con ese nombre."`. |
| [527](16_Historial_Cambios_Precios.py#L527) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [528](16_Historial_Cambios_Precios.py#L528) | Guarda `nombresPerfumes[indice]` en `anterior`. |
| [529](16_Historial_Cambios_Precios.py#L529) | Guarda `nuevo` en `nombresPerfumes[indice]`. |
| [530](16_Historial_Cambios_Precios.py#L530) | Toma esta rama si `guardarMenuArchivo()) and (guardarInventario()` se cumple. |
| [531](16_Historial_Cambios_Precios.py#L531) | Imprime `"Nombre actualizado."`. |
| [532](16_Historial_Cambios_Precios.py#L532) | Ejecuta `registrarAccion("Renombro " + anterior + " a " + nuevo)` con los valores disponibles en este punto. |
| [533](16_Historial_Cambios_Precios.py#L533) | Toma esta rama si `opcion == 7` se cumple. |
| [534](16_Historial_Cambios_Precios.py#L534) | Toma esta rama si `existencias[indice] > 0` se cumple. |
| [535](16_Historial_Cambios_Precios.py#L535) | Imprime `"No se puede eliminar: tiene existencias."`. |
| [536](16_Historial_Cambios_Precios.py#L536) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [537](16_Historial_Cambios_Precios.py#L537) | Toma esta rama si `totalProductos == 1` se cumple. |
| [538](16_Historial_Cambios_Precios.py#L538) | Imprime `"Debe existir al menos un producto."`. |
| [539](16_Historial_Cambios_Precios.py#L539) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [540](16_Historial_Cambios_Precios.py#L540) | Guarda `nombresPerfumes[indice]` en `nombre`. |
| [541](16_Historial_Cambios_Precios.py#L541) | Recorre `i in range(indice, totalProductos - 1)`; el límite final de `range` queda fuera del recorrido. |
| [542](16_Historial_Cambios_Precios.py#L542) | Guarda `nombresPerfumes[i + 1]` en `nombresPerfumes[i]`. |
| [543](16_Historial_Cambios_Precios.py#L543) | Guarda `preciosPerfumes[i + 1]` en `preciosPerfumes[i]`. |
| [544](16_Historial_Cambios_Precios.py#L544) | Guarda `existencias[i + 1]` en `existencias[i]`. |
| [545](16_Historial_Cambios_Precios.py#L545) | Resta del valor anterior de `totalProductos` la expresión `1`. |
| [546](16_Historial_Cambios_Precios.py#L546) | Toma esta rama si `guardarMenuArchivo()) and (guardarInventario()` se cumple. |
| [547](16_Historial_Cambios_Precios.py#L547) | Imprime `"Producto eliminado."`. |
| [548](16_Historial_Cambios_Precios.py#L548) | Ejecuta `registrarAccion("Elimino producto " + nombre)` con los valores disponibles en este punto. |
| [549](16_Historial_Cambios_Precios.py#L549) | Toma esta rama si `opcion == 0` se cumple. |
| [550](16_Historial_Cambios_Precios.py#L550) | Sale del ciclo o de la alternativa actual. |

<a id="16-historial-cambios-precios-l552"></a>

| Línea | Qué hace |
|---:|---|
| [552](16_Historial_Cambios_Precios.py#L552) | Define `listarUsuarios` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [553](16_Historial_Cambios_Precios.py#L553) | Imprime `"\n===== USUARIOS REGISTRADOS ====="`. |
| [554](16_Historial_Cambios_Precios.py#L554) | Recorre `i in range(0, totalUsuarios)`; el límite final de `range` queda fuera del recorrido. |
| [555](16_Historial_Cambios_Precios.py#L555) | Imprime `f"{i + 1}. {nombresUsuarios[i]} - {perfilesUsuarios[i]}"`. |

Líneas [557–636](16_Historial_Cambios_Precios.py#L557): `def administrarUsuarios():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 543](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L543); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l543).

Líneas [637–654](16_Historial_Cambios_Precios.py#L637): `def cambiarMiClave():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 623](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L623); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l623).

Líneas [655–674](16_Historial_Cambios_Precios.py#L655): `def consultarVentas():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 641](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L641); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l641).

Líneas [675–706](16_Historial_Cambios_Precios.py#L675): `def buscarVenta():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 661](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L661); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l661).

Líneas [707–740](16_Historial_Cambios_Precios.py#L707): `def reporteVentas():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 693](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L693); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l693).

Líneas [741–760](16_Historial_Cambios_Precios.py#L741): `def consultarClientes():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 727](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L727); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l727).

<a id="16-historial-cambios-precios-l761"></a>

| Línea | Qué hace |
|---:|---|
| [761](16_Historial_Cambios_Precios.py#L761) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [762](16_Historial_Cambios_Precios.py#L762) | Imprime `"==============================================================="`. |
| [763](16_Historial_Cambios_Precios.py#L763) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [764](16_Historial_Cambios_Precios.py#L764) | Imprime `"                     Tu perfumeria preferida"`. |
| [765](16_Historial_Cambios_Precios.py#L765) | Imprime `"==============================================================="`. |

Líneas [767–776](16_Historial_Cambios_Precios.py#L767): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../../../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l192).

<a id="16-historial-cambios-precios-l777"></a>

| Línea | Qué hace |
|---:|---|
| [777](16_Historial_Cambios_Precios.py#L777) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [778](16_Historial_Cambios_Precios.py#L778) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [779](16_Historial_Cambios_Precios.py#L779) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [780](16_Historial_Cambios_Precios.py#L780) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="16-historial-cambios-precios-l782"></a>

| Línea | Qué hace |
|---:|---|
| [782](16_Historial_Cambios_Precios.py#L782) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [783](16_Historial_Cambios_Precios.py#L783) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [784](16_Historial_Cambios_Precios.py#L784) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [785](16_Historial_Cambios_Precios.py#L785) | Termina aquí la función y devuelve `0`. |

<a id="16-historial-cambios-precios-l787"></a>

| Línea | Qué hace |
|---:|---|
| [787](16_Historial_Cambios_Precios.py#L787) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [788](16_Historial_Cambios_Precios.py#L788) | Guarda `0.0` en `itbis`. |
| [789](16_Historial_Cambios_Precios.py#L789) | Guarda `subtotal * 0.18` en `itbis`. |
| [790](16_Historial_Cambios_Precios.py#L790) | Termina aquí la función y devuelve `itbis`. |

<a id="16-historial-cambios-precios-l792"></a>

| Línea | Qué hace |
|---:|---|
| [792](16_Historial_Cambios_Precios.py#L792) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [793](16_Historial_Cambios_Precios.py#L793) | Guarda `0` en `subtotal`. |
| [794](16_Historial_Cambios_Precios.py#L794) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [795](16_Historial_Cambios_Precios.py#L795) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [796](16_Historial_Cambios_Precios.py#L796) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="16-historial-cambios-precios-l798"></a>

| Línea | Qué hace |
|---:|---|
| [798](16_Historial_Cambios_Precios.py#L798) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [799](16_Historial_Cambios_Precios.py#L799) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [801–825](16_Historial_Cambios_Precios.py#L801): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 787](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L787); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l787).

Líneas [826–859](16_Historial_Cambios_Precios.py#L826): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 812](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L812); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l812).

Líneas [860–901](16_Historial_Cambios_Precios.py#L860): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../../../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l285).

Líneas [902–954](16_Historial_Cambios_Precios.py#L902): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 327](../../../AccMashEtapa6.py#L327); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l327).

Líneas [955–970](16_Historial_Cambios_Precios.py#L955): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [clientes.py, desde la línea 4](../../../Posibilidades/03_Proyecto_Modular/clientes.py#L4); [leer la explicación línea por línea](../../../Posibilidades/03_Proyecto_Modular/EXPLICACIONES.md#clientes-l4).

<a id="16-historial-cambios-precios-l971"></a>

| Línea | Qué hace |
|---:|---|
| [971](16_Historial_Cambios_Precios.py#L971) | Define `guardarCambioPrecio` con los parámetros `producto, anterior, nuevo`. El cuerpo se ejecuta al invocarla. |
| [972](16_Historial_Cambios_Precios.py#L972) | Guarda `abrir_a("precios_historial.txt")` en `archivo`. |
| [973](16_Historial_Cambios_Precios.py#L973) | Toma esta rama si `archivo is None` se cumple. |
| [974](16_Historial_Cambios_Precios.py#L974) | Imprime `"Error: precio cambiado pero no se registro el historial."`. |
| [975](16_Historial_Cambios_Precios.py#L975) | Termina aquí la función. |
| [976](16_Historial_Cambios_Precios.py#L976) | Ejecuta `archivo.write(f"{obtenerFecha()} \| {usuarioActivo} \| {producto} \| Antes: {anterior:.2f} \| Ahora: {nuevo:.2f}\n")` con los valores disponibles en este punto. |
| [977](16_Historial_Cambios_Precios.py#L977) | Toma esta rama si `archivo is not None` se cumple. |
| [978](16_Historial_Cambios_Precios.py#L978) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="16-historial-cambios-precios-l980"></a>

| Línea | Qué hace |
|---:|---|
| [980](16_Historial_Cambios_Precios.py#L980) | Define `mostrarHistorialPrecios` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [981](16_Historial_Cambios_Precios.py#L981) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [982](16_Historial_Cambios_Precios.py#L982) | Imprime `"Acceso denegado."`. |
| [983](16_Historial_Cambios_Precios.py#L983) | Termina aquí la función. |
| [984](16_Historial_Cambios_Precios.py#L984) | Guarda `abrir_r("precios_historial.txt")` en `archivo`. |
| [985](16_Historial_Cambios_Precios.py#L985) | Toma esta rama si `archivo is None` se cumple. |
| [986](16_Historial_Cambios_Precios.py#L986) | Imprime `"Aun no se ha modificado ningun precio."`. |
| [987](16_Historial_Cambios_Precios.py#L987) | Termina aquí la función. |
| [988](16_Historial_Cambios_Precios.py#L988) | Imprime `"\n===== HISTORIAL DE PRECIOS ====="`. |
| [989](16_Historial_Cambios_Precios.py#L989) | Guarda `""` en `linea`. |
| [990](16_Historial_Cambios_Precios.py#L990) | Repite el bloque mientras `True` se cumple. |
| [991](16_Historial_Cambios_Precios.py#L991) | Lee una línea completa para `lineaLeida17`. |
| [992](16_Historial_Cambios_Precios.py#L992) | Toma esta rama si `lineaLeida17 is not None` se cumple. |
| [993](16_Historial_Cambios_Precios.py#L993) | Guarda `lineaLeida17` en `linea`. |
| [994](16_Historial_Cambios_Precios.py#L994) | Toma esta rama si `lineaLeida17 is None` se cumple. |
| [995](16_Historial_Cambios_Precios.py#L995) | Sale del ciclo o de la alternativa actual. |
| [996](16_Historial_Cambios_Precios.py#L996) | Imprime `f"{linea}"`. |
| [997](16_Historial_Cambios_Precios.py#L997) | Toma esta rama si `archivo is not None` se cumple. |
| [998](16_Historial_Cambios_Precios.py#L998) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [1001](16_Historial_Cambios_Precios.py#L1001) | Guarda `""` en `pendiente`. |

Líneas [1003–1009](16_Historial_Cambios_Precios.py#L1003): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [1010–1017](16_Historial_Cambios_Precios.py#L1010): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [1018–1027](16_Historial_Cambios_Precios.py#L1018): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="16-historial-cambios-precios-l1028"></a>

| Línea | Qué hace |
|---:|---|
| [1028](16_Historial_Cambios_Precios.py#L1028) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [1029](16_Historial_Cambios_Precios.py#L1029) | Guarda `leer_caracter()` en `inicial`. |
| [1030](16_Historial_Cambios_Precios.py#L1030) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [1031](16_Historial_Cambios_Precios.py#L1031) | Termina aquí la función y devuelve `""`. |
| [1032](16_Historial_Cambios_Precios.py#L1032) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="16-historial-cambios-precios-l1034"></a>

| Línea | Qué hace |
|---:|---|
| [1034](16_Historial_Cambios_Precios.py#L1034) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [1035](16_Historial_Cambios_Precios.py#L1035) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="16-historial-cambios-precios-l1037"></a>

| Línea | Qué hace |
|---:|---|
| [1037](16_Historial_Cambios_Precios.py#L1037) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [1038](16_Historial_Cambios_Precios.py#L1038) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [1039](16_Historial_Cambios_Precios.py#L1039) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [1041–1055](16_Historial_Cambios_Precios.py#L1041): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="16-historial-cambios-precios-l1056"></a>

| Línea | Qué hace |
|---:|---|
| [1056](16_Historial_Cambios_Precios.py#L1056) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [1057](16_Historial_Cambios_Precios.py#L1057) | Intenta la operación que puede fallar. |
| [1058](16_Historial_Cambios_Precios.py#L1058) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [1059](16_Historial_Cambios_Precios.py#L1059) | Define qué ocurre en la ruta `except OSError`. |
| [1060](16_Historial_Cambios_Precios.py#L1060) | Termina aquí la función y devuelve `None`. |

<a id="16-historial-cambios-precios-l1062"></a>

| Línea | Qué hace |
|---:|---|
| [1062](16_Historial_Cambios_Precios.py#L1062) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [1063](16_Historial_Cambios_Precios.py#L1063) | Intenta la operación que puede fallar. |
| [1064](16_Historial_Cambios_Precios.py#L1064) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [1065](16_Historial_Cambios_Precios.py#L1065) | Define qué ocurre en la ruta `except OSError`. |
| [1066](16_Historial_Cambios_Precios.py#L1066) | Termina aquí la función y devuelve `None`. |

<a id="16-historial-cambios-precios-l1068"></a>

| Línea | Qué hace |
|---:|---|
| [1068](16_Historial_Cambios_Precios.py#L1068) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [1069](16_Historial_Cambios_Precios.py#L1069) | Intenta la operación que puede fallar. |
| [1070](16_Historial_Cambios_Precios.py#L1070) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [1071](16_Historial_Cambios_Precios.py#L1071) | Define qué ocurre en la ruta `except OSError`. |
| [1072](16_Historial_Cambios_Precios.py#L1072) | Termina aquí la función y devuelve `None`. |

<a id="16-historial-cambios-precios-l1074"></a>

| Línea | Qué hace |
|---:|---|
| [1074](16_Historial_Cambios_Precios.py#L1074) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [1075](16_Historial_Cambios_Precios.py#L1075) | Ejecuta el programa principal y entrega su código de salida al sistema. |
