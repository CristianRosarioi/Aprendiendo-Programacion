# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [16_Historial_Cambios_Precios.cs](16_Historial_Cambios_Precios.cs)

VERSION 10 - PANEL DE ADMINISTRACION COMPLETO. A diferencia de la etapa 6, el Dueno puede agregar, cambiar y eliminar productos, manejar existencias y precios, crear/editar usuarios, ver reportes, consultar ventas y clientes. El Vendedor solo vende y consulta el inventario. Ambos pueden cambiar su propia clave. Los datos siguen en archivos .txt.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/16_Historial_Cambios_Precios/16_Historial_Cambios_Precios.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 3 ↵ 3 ↵ 1 ↵ 90 ↵ 10 ↵ 0 ↵ 0`.

Líneas [1–20](16_Historial_Cambios_Precios.cs#L1): `// VERSION 10 - PANEL DE ADMINISTRACION COMPLETO. A diferencia de la etapa 6, el Dueno puede agregar, cambiar y eliminar productos, manejar existencias y precios, crear/editar usuarios, ver reportes, consultar ventas y clientes. El Vendedor solo vende y consulta el inventario. Ambos pueden cambiar su propia clave. Los datos siguen en archivos .txt.`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 1](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L1); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l1).

Líneas [21–47](16_Historial_Cambios_Precios.cs#L21): `static int Main()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 21](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L21); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l21).

Líneas [48–80](16_Historial_Cambios_Precios.cs#L48): `static int leerEntero(string mensaje, int minimo, int maximo)`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 48](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L48); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l48).

Líneas [81–113](16_Historial_Cambios_Precios.cs#L81): `static double leerPrecio(string mensaje)`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 81](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L81); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l81).

Líneas [114–129](16_Historial_Cambios_Precios.cs#L114): `static string leerTexto(string mensaje, int maximo)`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 114](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L114); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l114).

Líneas [130–201](16_Historial_Cambios_Precios.cs#L130): `static bool cargarUsuarios()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 130](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L130); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l130).

Líneas [202–220](16_Historial_Cambios_Precios.cs#L202): `static bool guardarUsuarios()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 202](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L202); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l202).

Líneas [221–232](16_Historial_Cambios_Precios.cs#L221): `static int buscarUsuario(string nombre)`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 221](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L221); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l221).

Líneas [233–245](16_Historial_Cambios_Precios.cs#L233): `static int contarDuenos()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 233](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L233); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l233).

Líneas [246–270](16_Historial_Cambios_Precios.cs#L246): `static bool validarUsuario()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 246](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L246); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l246).

Líneas [271–350](16_Historial_Cambios_Precios.cs#L271): `static bool cargarMenu()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 271](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L271); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l271).

Líneas [351–408](16_Historial_Cambios_Precios.cs#L351): `static bool cargarInventario()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 351](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L351); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l351).

Líneas [409–426](16_Historial_Cambios_Precios.cs#L409): `static bool guardarInventario()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 409](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L409); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l409).

Líneas [427–444](16_Historial_Cambios_Precios.cs#L427): `static bool guardarMenuArchivo()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 427](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L427); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l427).

Líneas [445–454](16_Historial_Cambios_Precios.cs#L445): `static void registrarAccion(string accion)`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 445](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L445); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l445).

Líneas [455–524](16_Historial_Cambios_Precios.cs#L455): `static void menuPrincipal()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 455](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L455); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l455).

Líneas [525–603](16_Historial_Cambios_Precios.cs#L525): `static void realizarVenta()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 525](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L525); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l525).

Líneas [604–614](16_Historial_Cambios_Precios.cs#L604): `static void mostrarInventario()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 604](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L604); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l604).

Líneas [615–632](16_Historial_Cambios_Precios.cs#L615): `static void mostrarExistenciasBajas()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 615](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L615); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l615).

Líneas [633–645](16_Historial_Cambios_Precios.cs#L633): `static void mostrarValorInventario()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 633](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L633); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l633).

<a id="16-historial-cambios-precios-l646"></a>

| Línea | Qué hace |
|---:|---|
| [646](16_Historial_Cambios_Precios.cs#L646) | Define `administrarProductos` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [648](16_Historial_Cambios_Precios.cs#L648) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [650](16_Historial_Cambios_Precios.cs#L650) | Imprime `"Acceso denegado."`. |
| [651](16_Historial_Cambios_Precios.cs#L651) | Termina aquí la función. |
| [653](16_Historial_Cambios_Precios.cs#L653) | Guarda `0` en `opcion`. |
| [654](16_Historial_Cambios_Precios.cs#L654) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [656](16_Historial_Cambios_Precios.cs#L656) | Imprime `"\n========= ADMINISTRAR PRODUCTOS ========="`. |
| [657](16_Historial_Cambios_Precios.cs#L657) | Imprime `"1. Ver inventario"`. |
| [658](16_Historial_Cambios_Precios.cs#L658) | Imprime `"2. Agregar producto"`. |
| [659](16_Historial_Cambios_Precios.cs#L659) | Imprime `"3. Cambiar precio"`. |
| [660](16_Historial_Cambios_Precios.cs#L660) | Imprime `"4. Recibir mercancia (sumar existencias)"`. |
| [661](16_Historial_Cambios_Precios.cs#L661) | Imprime `"5. Ajustar existencias"`. |
| [662](16_Historial_Cambios_Precios.cs#L662) | Imprime `"6. Cambiar nombre de producto"`. |
| [663](16_Historial_Cambios_Precios.cs#L663) | Imprime `"7. Eliminar producto sin existencias"`. |
| [664](16_Historial_Cambios_Precios.cs#L664) | Imprime `"8. Consultar existencias bajas"`. |
| [665](16_Historial_Cambios_Precios.cs#L665) | Imprime `"9. Valor del inventario"`. |
| [666](16_Historial_Cambios_Precios.cs#L666) | Imprime `"10. Ver historial de precios"`. |
| [667](16_Historial_Cambios_Precios.cs#L667) | Imprime `"0. Volver"`. |
| [668](16_Historial_Cambios_Precios.cs#L668) | Guarda `leerEntero("Opcion: ", 0, 10)` en `opcion`. |
| [669](16_Historial_Cambios_Precios.cs#L669) | Toma esta rama si `opcion == 0` se cumple. |
| [671](16_Historial_Cambios_Precios.cs#L671) | Sale del ciclo o de la alternativa actual. |
| [673](16_Historial_Cambios_Precios.cs#L673) | Toma esta rama si `opcion == 1` se cumple. |
| [675](16_Historial_Cambios_Precios.cs#L675) | Ejecuta `mostrarInventario()` con los valores disponibles en este punto. |
| [676](16_Historial_Cambios_Precios.cs#L676) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [678](16_Historial_Cambios_Precios.cs#L678) | Toma esta rama si `opcion == 8` se cumple. |
| [680](16_Historial_Cambios_Precios.cs#L680) | Ejecuta `mostrarExistenciasBajas()` con los valores disponibles en este punto. |
| [681](16_Historial_Cambios_Precios.cs#L681) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [683](16_Historial_Cambios_Precios.cs#L683) | Toma esta rama si `opcion == 9` se cumple. |
| [685](16_Historial_Cambios_Precios.cs#L685) | Ejecuta `mostrarValorInventario()` con los valores disponibles en este punto. |
| [686](16_Historial_Cambios_Precios.cs#L686) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [688](16_Historial_Cambios_Precios.cs#L688) | Toma esta rama si `opcion == 10` se cumple. |
| [690](16_Historial_Cambios_Precios.cs#L690) | Ejecuta `mostrarHistorialPrecios()` con los valores disponibles en este punto. |
| [691](16_Historial_Cambios_Precios.cs#L691) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [693](16_Historial_Cambios_Precios.cs#L693) | Toma esta rama si `opcion == 2` se cumple. |
| [695](16_Historial_Cambios_Precios.cs#L695) | Toma esta rama si `totalProductos >= MAX_PRODUCTOS` se cumple. |
| [697](16_Historial_Cambios_Precios.cs#L697) | Imprime `"Limite de productos alcanzado."`. |
| [698](16_Historial_Cambios_Precios.cs#L698) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [700](16_Historial_Cambios_Precios.cs#L700) | Guarda `leerTexto("Nombre del perfume: ", 40)` en `nombre`. |
| [701](16_Historial_Cambios_Precios.cs#L701) | Guarda `false` en `repetido`. |
| [702](16_Historial_Cambios_Precios.cs#L702) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [704](16_Historial_Cambios_Precios.cs#L704) | Toma esta rama si `nombresPerfumes[i] == nombre` se cumple. |
| [706](16_Historial_Cambios_Precios.cs#L706) | Guarda `true` en `repetido`. |
| [709](16_Historial_Cambios_Precios.cs#L709) | Toma esta rama si `repetido` se cumple. |
| [711](16_Historial_Cambios_Precios.cs#L711) | Imprime `"Ese perfume ya existe."`. |
| [712](16_Historial_Cambios_Precios.cs#L712) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [714](16_Historial_Cambios_Precios.cs#L714) | Guarda `leerPrecio("Precio: RD$ ")` en `precio`. |
| [715](16_Historial_Cambios_Precios.cs#L715) | Guarda `leerEntero("Existencias iniciales: ", 0, 1000000)` en `stock`. |
| [716](16_Historial_Cambios_Precios.cs#L716) | Guarda `nombre` en `nombresPerfumes[totalProductos]`. |
| [717](16_Historial_Cambios_Precios.cs#L717) | Guarda `precio` en `preciosPerfumes[totalProductos]`. |
| [718](16_Historial_Cambios_Precios.cs#L718) | Guarda `stock` en `existencias[totalProductos]`. |
| [719](16_Historial_Cambios_Precios.cs#L719) | Incrementa `totalProductos` en una unidad. |
| [720](16_Historial_Cambios_Precios.cs#L720) | Toma esta rama si `(guardarMenuArchivo()) && (guardarInventario())` se cumple. |
| [722](16_Historial_Cambios_Precios.cs#L722) | Imprime `"Producto agregado y guardado."`. |
| [723](16_Historial_Cambios_Precios.cs#L723) | Ejecuta `registrarAccion("Creo producto " + nombre)` con los valores disponibles en este punto. |
| [725](16_Historial_Cambios_Precios.cs#L725) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [727](16_Historial_Cambios_Precios.cs#L727) | Imprime `"Revise menu.txt e inventario.txt."`. |
| [729](16_Historial_Cambios_Precios.cs#L729) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [731](16_Historial_Cambios_Precios.cs#L731) | Ejecuta `mostrarInventario()` con los valores disponibles en este punto. |
| [732](16_Historial_Cambios_Precios.cs#L732) | Guarda `leerEntero("Numero del producto (0 para cancelar): ", 0, totalProductos)` en `indice`. |
| [733](16_Historial_Cambios_Precios.cs#L733) | Toma esta rama si `indice == 0` se cumple. |
| [735](16_Historial_Cambios_Precios.cs#L735) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [737](16_Historial_Cambios_Precios.cs#L737) | Decrementa `indice` en una unidad. |
| [738](16_Historial_Cambios_Precios.cs#L738) | Toma esta rama si `opcion == 3` se cumple. |
| [741](16_Historial_Cambios_Precios.cs#L741) | Guarda `preciosPerfumes[indice]` en `precioAnterior`. |
| [742](16_Historial_Cambios_Precios.cs#L742) | Guarda `leerPrecio("Nuevo precio: RD$ ")` en `precioNuevo`. |
| [743](16_Historial_Cambios_Precios.cs#L743) | Toma esta rama si `precioNuevo == precioAnterior` se cumple. |
| [745](16_Historial_Cambios_Precios.cs#L745) | Imprime `"El precio no cambio."`. |
| [746](16_Historial_Cambios_Precios.cs#L746) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [748](16_Historial_Cambios_Precios.cs#L748) | Guarda `precioNuevo` en `preciosPerfumes[indice]`. |
| [749](16_Historial_Cambios_Precios.cs#L749) | Toma esta rama si `guardarMenuArchivo()` se cumple. |
| [752](16_Historial_Cambios_Precios.cs#L752) | Ejecuta `guardarCambioPrecio(nombresPerfumes[indice], precioAnterior, precioNuevo)` con los valores disponibles en este punto. |
| [753](16_Historial_Cambios_Precios.cs#L753) | Imprime `"Precio actualizado."`. |
| [754](16_Historial_Cambios_Precios.cs#L754) | Ejecuta `registrarAccion("Cambio precio " + nombresPerfumes[indice])` con los valores disponibles en este punto. |
| [756](16_Historial_Cambios_Precios.cs#L756) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [759](16_Historial_Cambios_Precios.cs#L759) | Guarda `precioAnterior` en `preciosPerfumes[indice]`. |
| [762](16_Historial_Cambios_Precios.cs#L762) | Toma esta rama si `opcion == 4` se cumple. |
| [764](16_Historial_Cambios_Precios.cs#L764) | Guarda `leerEntero("Unidades que entraron: ", 1, 1000000)` en `unidades`. |
| [765](16_Historial_Cambios_Precios.cs#L765) | Toma esta rama si `existencias[indice] > 1000000 - unidades` se cumple. |
| [767](16_Historial_Cambios_Precios.cs#L767) | Imprime `"Se excede el limite de existencias."`. |
| [768](16_Historial_Cambios_Precios.cs#L768) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [770](16_Historial_Cambios_Precios.cs#L770) | Añade al valor anterior de `existencias[indice]` la expresión `unidades`. |
| [771](16_Historial_Cambios_Precios.cs#L771) | Toma esta rama si `guardarInventario()` se cumple. |
| [773](16_Historial_Cambios_Precios.cs#L773) | Imprime `"Existencias actualizadas."`. |
| [774](16_Historial_Cambios_Precios.cs#L774) | Ejecuta `registrarAccion("Recibio inventario " + nombresPerfumes[indice])` con los valores disponibles en este punto. |
| [777](16_Historial_Cambios_Precios.cs#L777) | Toma esta rama si `opcion == 5` se cumple. |
| [779](16_Historial_Cambios_Precios.cs#L779) | Guarda `leerEntero("Nueva cantidad disponible: ", 0, 1000000)` en `nuevo`. |
| [780](16_Historial_Cambios_Precios.cs#L780) | Guarda `nuevo` en `existencias[indice]`. |
| [781](16_Historial_Cambios_Precios.cs#L781) | Toma esta rama si `guardarInventario()` se cumple. |
| [783](16_Historial_Cambios_Precios.cs#L783) | Imprime `"Existencias ajustadas."`. |
| [784](16_Historial_Cambios_Precios.cs#L784) | Ejecuta `registrarAccion("Ajusto inventario " + nombresPerfumes[indice])` con los valores disponibles en este punto. |
| [787](16_Historial_Cambios_Precios.cs#L787) | Toma esta rama si `opcion == 6` se cumple. |
| [789](16_Historial_Cambios_Precios.cs#L789) | Guarda `leerTexto("Nuevo nombre: ", 40)` en `nuevo`. |
| [790](16_Historial_Cambios_Precios.cs#L790) | Guarda `false` en `repetido`. |
| [791](16_Historial_Cambios_Precios.cs#L791) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < totalProductos; i++`. |
| [793](16_Historial_Cambios_Precios.cs#L793) | Toma esta rama si `(i != indice) && (nombresPerfumes[i] == nuevo)` se cumple. |
| [795](16_Historial_Cambios_Precios.cs#L795) | Guarda `true` en `repetido`. |
| [798](16_Historial_Cambios_Precios.cs#L798) | Toma esta rama si `repetido` se cumple. |
| [800](16_Historial_Cambios_Precios.cs#L800) | Imprime `"Ya existe un producto con ese nombre."`. |
| [801](16_Historial_Cambios_Precios.cs#L801) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [803](16_Historial_Cambios_Precios.cs#L803) | Guarda `nombresPerfumes[indice]` en `anterior`. |
| [804](16_Historial_Cambios_Precios.cs#L804) | Guarda `nuevo` en `nombresPerfumes[indice]`. |
| [805](16_Historial_Cambios_Precios.cs#L805) | Toma esta rama si `(guardarMenuArchivo()) && (guardarInventario())` se cumple. |
| [807](16_Historial_Cambios_Precios.cs#L807) | Imprime `"Nombre actualizado."`. |
| [808](16_Historial_Cambios_Precios.cs#L808) | Ejecuta `registrarAccion("Renombro " + anterior + " a " + nuevo)` con los valores disponibles en este punto. |
| [811](16_Historial_Cambios_Precios.cs#L811) | Toma esta rama si `opcion == 7` se cumple. |
| [813](16_Historial_Cambios_Precios.cs#L813) | Toma esta rama si `existencias[indice] > 0` se cumple. |
| [815](16_Historial_Cambios_Precios.cs#L815) | Imprime `"No se puede eliminar: tiene existencias."`. |
| [816](16_Historial_Cambios_Precios.cs#L816) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [818](16_Historial_Cambios_Precios.cs#L818) | Toma esta rama si `totalProductos == 1` se cumple. |
| [820](16_Historial_Cambios_Precios.cs#L820) | Imprime `"Debe existir al menos un producto."`. |
| [821](16_Historial_Cambios_Precios.cs#L821) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [823](16_Historial_Cambios_Precios.cs#L823) | Guarda `nombresPerfumes[indice]` en `nombre`. |
| [824](16_Historial_Cambios_Precios.cs#L824) | Controla el índice con inicialización, condición de continuación y actualización: `int i = indice; i < totalProductos - 1; i++`. |
| [826](16_Historial_Cambios_Precios.cs#L826) | Guarda `nombresPerfumes[i + 1]` en `nombresPerfumes[i]`. |
| [827](16_Historial_Cambios_Precios.cs#L827) | Guarda `preciosPerfumes[i + 1]` en `preciosPerfumes[i]`. |
| [828](16_Historial_Cambios_Precios.cs#L828) | Guarda `existencias[i + 1]` en `existencias[i]`. |
| [830](16_Historial_Cambios_Precios.cs#L830) | Decrementa `totalProductos` en una unidad. |
| [831](16_Historial_Cambios_Precios.cs#L831) | Toma esta rama si `(guardarMenuArchivo()) && (guardarInventario())` se cumple. |
| [833](16_Historial_Cambios_Precios.cs#L833) | Imprime `"Producto eliminado."`. |
| [834](16_Historial_Cambios_Precios.cs#L834) | Ejecuta `registrarAccion("Elimino producto " + nombre)` con los valores disponibles en este punto. |
| [838](16_Historial_Cambios_Precios.cs#L838) | Repite el bloque mientras `opcion != 0` se cumple. |

Líneas [841–849](16_Historial_Cambios_Precios.cs#L841): `static void listarUsuarios()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 821](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L821); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l821).

Líneas [850–969](16_Historial_Cambios_Precios.cs#L850): `static void administrarUsuarios()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 830](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L830); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l830).

Líneas [970–997](16_Historial_Cambios_Precios.cs#L970): `static void cambiarMiClave()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 950](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L950); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l950).

Líneas [998–1028](16_Historial_Cambios_Precios.cs#L998): `static void consultarVentas()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 978](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L978); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l978).

Líneas [1029–1077](16_Historial_Cambios_Precios.cs#L1029): `static void buscarVenta()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 1009](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L1009); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l1009).

Líneas [1078–1124](16_Historial_Cambios_Precios.cs#L1078): `static void reporteVentas()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 1058](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L1058); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l1058).

Líneas [1125–1155](16_Historial_Cambios_Precios.cs#L1125): `static void consultarClientes()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 1105](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L1105); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l1105).

Líneas [1156–1163](16_Historial_Cambios_Precios.cs#L1156): `static void mostrarNegocio()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 258](../../../AccMashEtapa6.cs#L258); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l258).

Líneas [1164–1177](16_Historial_Cambios_Precios.cs#L1164): `static void mostrarMenu()`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 266](../../../AccMashEtapa6.cs#L266); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l266).

Líneas [1178–1186](16_Historial_Cambios_Precios.cs#L1178): `static string obtenerPerfume(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 280](../../../AccMashEtapa6.cs#L280); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l280).

Líneas [1187–1195](16_Historial_Cambios_Precios.cs#L1187): `static double obtenerPrecio(int opcion)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 289](../../../AccMashEtapa6.cs#L289); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l289).

Líneas [1196–1202](16_Historial_Cambios_Precios.cs#L1196): `static double calcularITBIS(double subtotal)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 298](../../../AccMashEtapa6.cs#L298); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l298).

Líneas [1203–1212](16_Historial_Cambios_Precios.cs#L1203): `static double calcularTotalVenta(int[] cantidades)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 305](../../../AccMashEtapa6.cs#L305); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l305).

<a id="16-historial-cambios-precios-l1213"></a>

| Línea | Qué hace |
|---:|---|
| [1213](16_Historial_Cambios_Precios.cs#L1213) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [1215](16_Historial_Cambios_Precios.cs#L1215) | Termina aquí la función y devuelve `DateTime.Today.ToString("dd/MM/yyyy")`. |

Líneas [1218–1255](16_Historial_Cambios_Precios.cs#L1218): `static int obtenerNumeroRecibo()`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 1198](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L1198); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l1198).

Líneas [1256–1301](16_Historial_Cambios_Precios.cs#L1256): `static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.cs, desde la línea 1236](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.cs#L1236); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l1236).

Líneas [1302–1349](16_Historial_Cambios_Precios.cs#L1302): `static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 404](../../../AccMashEtapa6.cs#L404); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l404).

Líneas [1350–1409](16_Historial_Cambios_Precios.cs#L1350): `static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 452](../../../AccMashEtapa6.cs#L452); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l452).

Líneas [1410–1428](16_Historial_Cambios_Precios.cs#L1410): `static void guardarCliente(string nombreCliente, string telefonoCliente)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 512](../../../AccMashEtapa6.cs#L512); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l512).

<a id="16-historial-cambios-precios-l1429"></a>

| Línea | Qué hace |
|---:|---|
| [1429](16_Historial_Cambios_Precios.cs#L1429) | Define `guardarCambioPrecio` con los parámetros `string producto, double anterior, double nuevo`. El cuerpo se ejecuta al invocarla. |
| [1431](16_Historial_Cambios_Precios.cs#L1431) | Guarda `Abrir_a("precios_historial.txt")` en `archivo`. |
| [1432](16_Historial_Cambios_Precios.cs#L1432) | Toma esta rama si `archivo == null` se cumple. |
| [1434](16_Historial_Cambios_Precios.cs#L1434) | Imprime `"Error: precio cambiado pero no se registro el historial."`. |
| [1435](16_Historial_Cambios_Precios.cs#L1435) | Termina aquí la función. |
| [1437](16_Historial_Cambios_Precios.cs#L1437) | Ejecuta `archivo!.Write($"{obtenerFecha()} \| {usuarioActivo} \| {producto} \| Antes: {anterior:F2} \| Ahora: {nuevo:F2}\n")` con los valores disponibles en este punto. |
| [1438](16_Historial_Cambios_Precios.cs#L1438) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="16-historial-cambios-precios-l1441"></a>

| Línea | Qué hace |
|---:|---|
| [1441](16_Historial_Cambios_Precios.cs#L1441) | Define `mostrarHistorialPrecios` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [1443](16_Historial_Cambios_Precios.cs#L1443) | Toma esta rama si `perfilActivo != "Dueno"` se cumple. |
| [1445](16_Historial_Cambios_Precios.cs#L1445) | Imprime `"Acceso denegado."`. |
| [1446](16_Historial_Cambios_Precios.cs#L1446) | Termina aquí la función. |
| [1448](16_Historial_Cambios_Precios.cs#L1448) | Guarda `Abrir_r("precios_historial.txt")` en `archivo`. |
| [1449](16_Historial_Cambios_Precios.cs#L1449) | Toma esta rama si `archivo == null` se cumple. |
| [1451](16_Historial_Cambios_Precios.cs#L1451) | Imprime `"Aun no se ha modificado ningun precio."`. |
| [1452](16_Historial_Cambios_Precios.cs#L1452) | Termina aquí la función. |
| [1454](16_Historial_Cambios_Precios.cs#L1454) | Imprime `"\n===== HISTORIAL DE PRECIOS ====="`. |
| [1455](16_Historial_Cambios_Precios.cs#L1455) | Guarda `""` en `linea`. |
| [1456](16_Historial_Cambios_Precios.cs#L1456) | Repite el bloque mientras `true` se cumple. |
| [1458](16_Historial_Cambios_Precios.cs#L1458) | Guarda `archivo?.ReadLine()` en `lineaLeida17`. |
| [1459](16_Historial_Cambios_Precios.cs#L1459) | Toma esta rama si `lineaLeida17 != null` se cumple. |
| [1461](16_Historial_Cambios_Precios.cs#L1461) | Guarda `lineaLeida17` en `linea`. |
| [1463](16_Historial_Cambios_Precios.cs#L1463) | Toma esta rama si `lineaLeida17 == null` se cumple. |
| [1465](16_Historial_Cambios_Precios.cs#L1465) | Sale del ciclo o de la alternativa actual. |
| [1467](16_Historial_Cambios_Precios.cs#L1467) | Imprime `$"{linea}"`. |
| [1469](16_Historial_Cambios_Precios.cs#L1469) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

Líneas [1472–1481](16_Historial_Cambios_Precios.cs#L1472): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="16-historial-cambios-precios-l1482"></a>

| Línea | Qué hace |
|---:|---|
| [1482](16_Historial_Cambios_Precios.cs#L1482) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [1483–1492](16_Historial_Cambios_Precios.cs#L1483): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="16-historial-cambios-precios-l1493"></a>

| Línea | Qué hace |
|---:|---|
| [1493](16_Historial_Cambios_Precios.cs#L1493) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [1495](16_Historial_Cambios_Precios.cs#L1495) | Intenta la operación que puede fallar. |
| [1496](16_Historial_Cambios_Precios.cs#L1496) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="16-historial-cambios-precios-l1498"></a>

| Línea | Qué hace |
|---:|---|
| [1498](16_Historial_Cambios_Precios.cs#L1498) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [1500](16_Historial_Cambios_Precios.cs#L1500) | Intenta la operación que puede fallar. |
| [1501](16_Historial_Cambios_Precios.cs#L1501) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="16-historial-cambios-precios-l1503"></a>

| Línea | Qué hace |
|---:|---|
| [1503](16_Historial_Cambios_Precios.cs#L1503) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [1505](16_Historial_Cambios_Precios.cs#L1505) | Intenta la operación que puede fallar. |
| [1506](16_Historial_Cambios_Precios.cs#L1506) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
