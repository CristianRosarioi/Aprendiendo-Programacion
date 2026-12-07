# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [02_Inventario_Almacen.cs](02_Inventario_Almacen.cs)

SIMULACRO 02 - INVENTARIO DE ALMACEN Sistema nuevo: registrar articulos, reponer, despachar, cambiar precio. Practica: struct, arreglos, funciones, switch, persistencia en .txt.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/02_Inventario_Almacen/02_Inventario_Almacen.cpp).

**Prueba:** comparación con C++. Entrada: `2 ↵ P1 ↵ Taza ↵ 10 5 3 ↵ P1 ↵ 3 4 ↵ P1 ↵ 2 5 ↵ P1 ↵ 12.5 0`.

<a id="02-inventario-almacen-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](02_Inventario_Almacen.cs#L2) | Habilita los tipos de `System`. |
| [3](02_Inventario_Almacen.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](02_Inventario_Almacen.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](02_Inventario_Almacen.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](02_Inventario_Almacen.cs#L8) | Define `class Producto`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](02_Inventario_Almacen.cs#L10) | Guarda `""` en `codigo`. |
| [11](02_Inventario_Almacen.cs#L11) | Guarda `""` en `nombre`. |
| [12](02_Inventario_Almacen.cs#L12) | Guarda `0` en `precio`. |
| [13](02_Inventario_Almacen.cs#L13) | Guarda `0` en `stock`. |
| [16](02_Inventario_Almacen.cs#L16) | Guarda `40` en `MAX`. |
| [17](02_Inventario_Almacen.cs#L17) | Guarda `Enumerable.Range(0, MAX).Select(_ => new Producto()).ToArray()` en `productos`. |
| [18](02_Inventario_Almacen.cs#L18) | Guarda `0` en `cantidad`. |

<a id="02-inventario-almacen-l20"></a>

| Línea | Qué hace |
|---:|---|
| [20](02_Inventario_Almacen.cs#L20) | Define `posicion` con los parámetros `string codigo`. El cuerpo se ejecuta al invocarla. |
| [22](02_Inventario_Almacen.cs#L22) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [24](02_Inventario_Almacen.cs#L24) | Toma esta rama si `productos[i].codigo == codigo` se cumple. |
| [26](02_Inventario_Almacen.cs#L26) | Termina aquí la función y devuelve `i`. |
| [29](02_Inventario_Almacen.cs#L29) | Termina aquí la función y devuelve `-1`. |

<a id="02-inventario-almacen-l32"></a>

| Línea | Qué hace |
|---:|---|
| [32](02_Inventario_Almacen.cs#L32) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [34](02_Inventario_Almacen.cs#L34) | Guarda `Abrir_r("almacen.txt")` en `archivo`. |
| [35](02_Inventario_Almacen.cs#L35) | Toma esta rama si `archivo == null` se cumple. |
| [37](02_Inventario_Almacen.cs#L37) | Termina aquí la función. |
| [39](02_Inventario_Almacen.cs#L39) | Repite el bloque mientras `true` se cumple. |
| [41](02_Inventario_Almacen.cs#L41) | Guarda `cantidad < MAX` en `condicion2`. |
| [42](02_Inventario_Almacen.cs#L42) | Toma esta rama si `condicion2` se cumple. |
| [44](02_Inventario_Almacen.cs#L44) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [45](02_Inventario_Almacen.cs#L45) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [47](02_Inventario_Almacen.cs#L47) | Guarda `lineaLeida1` en `productos[cantidad].codigo`. |
| [49](02_Inventario_Almacen.cs#L49) | Guarda `lineaLeida1 != null` en `condicion2`. |
| [51](02_Inventario_Almacen.cs#L51) | Toma esta rama si `!(condicion2)` se cumple. |
| [53](02_Inventario_Almacen.cs#L53) | Sale del ciclo o de la alternativa actual. |
| [55](02_Inventario_Almacen.cs#L55) | Toma esta rama si `productos[cantidad].codigo == ""` se cumple. |
| [57](02_Inventario_Almacen.cs#L57) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [59](02_Inventario_Almacen.cs#L59) | Guarda `archivo?.ReadLine()` en `lineaLeida3`. |
| [60](02_Inventario_Almacen.cs#L60) | Toma esta rama si `lineaLeida3 != null` se cumple. |
| [62](02_Inventario_Almacen.cs#L62) | Guarda `lineaLeida3` en `productos[cantidad].nombre`. |
| [64](02_Inventario_Almacen.cs#L64) | Toma esta rama si `lineaLeida3 == null` se cumple. |
| [66](02_Inventario_Almacen.cs#L66) | Sale del ciclo o de la alternativa actual. |
| [68](02_Inventario_Almacen.cs#L68) | Guarda `true` en `datoValido4`. |
| [69](02_Inventario_Almacen.cs#L69) | Intenta la operación que puede fallar. |
| [71](02_Inventario_Almacen.cs#L71) | Guarda `double.Parse(PalabraArchivo(archivo))` en `productos[cantidad].precio`. |
| [72](02_Inventario_Almacen.cs#L72) | Guarda `int.Parse(PalabraArchivo(archivo))` en `productos[cantidad].stock`. |
| [74](02_Inventario_Almacen.cs#L74) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [76](02_Inventario_Almacen.cs#L76) | Guarda `false` en `datoValido4`. |
| [78](02_Inventario_Almacen.cs#L78) | Toma esta rama si `!(datoValido4)` se cumple. |
| [80](02_Inventario_Almacen.cs#L80) | Sale del ciclo o de la alternativa actual. |
| [82](02_Inventario_Almacen.cs#L82) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [83](02_Inventario_Almacen.cs#L83) | Incrementa `cantidad` en una unidad. |
| [85](02_Inventario_Almacen.cs#L85) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="02-inventario-almacen-l88"></a>

| Línea | Qué hace |
|---:|---|
| [88](02_Inventario_Almacen.cs#L88) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [90](02_Inventario_Almacen.cs#L90) | Guarda `Abrir_w("almacen.txt")` en `archivo`. |
| [91](02_Inventario_Almacen.cs#L91) | Toma esta rama si `archivo == null` se cumple. |
| [93](02_Inventario_Almacen.cs#L93) | Muestra sin cambiar de línea `"No se pudo guardar el inventario.\n"`. |
| [94](02_Inventario_Almacen.cs#L94) | Termina aquí la función. |
| [96](02_Inventario_Almacen.cs#L96) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [98](02_Inventario_Almacen.cs#L98) | Ejecuta `archivo!.Write($"{productos[i].codigo}\n{productos[i].nombre}\n{productos[i].precio:g6} {productos[i].stock}\n")` con los valores disponibles en este punto. |
| [100](02_Inventario_Almacen.cs#L100) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="02-inventario-almacen-l103"></a>

| Línea | Qué hace |
|---:|---|
| [103](02_Inventario_Almacen.cs#L103) | Define `listar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [105](02_Inventario_Almacen.cs#L105) | Muestra sin cambiar de línea `$"{"Codigo",-9}{"Producto",-25}{"Precio",-12}Stock\n"`. |
| [106](02_Inventario_Almacen.cs#L106) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [108](02_Inventario_Almacen.cs#L108) | Imprime `$"{productos[i].codigo,-9}{productos[i].nombre,-25}{productos[i].precio,-12:F2}{productos[i].stock}"`. |

<a id="02-inventario-almacen-l112"></a>

| Línea | Qué hace |
|---:|---|
| [112](02_Inventario_Almacen.cs#L112) | Define `agregar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [114](02_Inventario_Almacen.cs#L114) | Toma esta rama si `cantidad >= MAX` se cumple. |
| [116](02_Inventario_Almacen.cs#L116) | Muestra sin cambiar de línea `"Inventario lleno.\n"`. |
| [117](02_Inventario_Almacen.cs#L117) | Termina aquí la función. |
| [119](02_Inventario_Almacen.cs#L119) | Guarda `new()` en `p`. |
| [120](02_Inventario_Almacen.cs#L120) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [121](02_Inventario_Almacen.cs#L121) | Muestra sin cambiar de línea `"Codigo: "`. |
| [122](02_Inventario_Almacen.cs#L122) | Lee una línea completa para `p.codigo`. |
| [123](02_Inventario_Almacen.cs#L123) | Toma esta rama si `(p.codigo == "") \|\| (posicion(p.codigo) != -1)` se cumple. |
| [125](02_Inventario_Almacen.cs#L125) | Muestra sin cambiar de línea `"Codigo vacio o repetido.\n"`. |
| [126](02_Inventario_Almacen.cs#L126) | Termina aquí la función. |
| [128](02_Inventario_Almacen.cs#L128) | Muestra sin cambiar de línea `"Nombre: "`. |
| [129](02_Inventario_Almacen.cs#L129) | Lee una línea completa para `p.nombre`. |
| [130](02_Inventario_Almacen.cs#L130) | Muestra sin cambiar de línea `"Precio: "`. |
| [131](02_Inventario_Almacen.cs#L131) | Lee el siguiente dato y lo convierte a número para `p.precio`. |
| [132](02_Inventario_Almacen.cs#L132) | Muestra sin cambiar de línea `"Existencia inicial: "`. |
| [133](02_Inventario_Almacen.cs#L133) | Lee el siguiente dato y lo convierte a número para `p.stock`. |
| [134](02_Inventario_Almacen.cs#L134) | Toma esta rama si `((p.precio <= 0) \|\| (p.stock < 0)) \|\| (p.nombre == "")` se cumple. |
| [136](02_Inventario_Almacen.cs#L136) | Muestra sin cambiar de línea `"Datos invalidos.\n"`. |
| [137](02_Inventario_Almacen.cs#L137) | Termina aquí la función. |
| [139](02_Inventario_Almacen.cs#L139) | Guarda `p` en `productos[cantidad]`. |
| [140](02_Inventario_Almacen.cs#L140) | Incrementa `cantidad` en una unidad. |
| [141](02_Inventario_Almacen.cs#L141) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [142](02_Inventario_Almacen.cs#L142) | Muestra sin cambiar de línea `"Producto agregado.\n"`. |

<a id="02-inventario-almacen-l145"></a>

| Línea | Qué hace |
|---:|---|
| [145](02_Inventario_Almacen.cs#L145) | Define `movimiento` con los parámetros `int tipo`. El cuerpo se ejecuta al invocarla. |
| [147](02_Inventario_Almacen.cs#L147) | Guarda `""` en `codigo`. |
| [148](02_Inventario_Almacen.cs#L148) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [149](02_Inventario_Almacen.cs#L149) | Muestra sin cambiar de línea `"Codigo del producto: "`. |
| [150](02_Inventario_Almacen.cs#L150) | Lee una línea completa para `codigo`. |
| [151](02_Inventario_Almacen.cs#L151) | Guarda `posicion(codigo)` en `i`. |
| [152](02_Inventario_Almacen.cs#L152) | Toma esta rama si `i == -1` se cumple. |
| [154](02_Inventario_Almacen.cs#L154) | Muestra sin cambiar de línea `"Producto inexistente.\n"`. |
| [155](02_Inventario_Almacen.cs#L155) | Termina aquí la función. |
| [157](02_Inventario_Almacen.cs#L157) | Toma esta rama si `tipo == 3` se cumple. |
| [159](02_Inventario_Almacen.cs#L159) | Guarda `0` en `nuevo`. |
| [160](02_Inventario_Almacen.cs#L160) | Muestra sin cambiar de línea `"Nuevo precio: "`. |
| [161](02_Inventario_Almacen.cs#L161) | Lee el siguiente dato y lo convierte a número para `nuevo`. |
| [162](02_Inventario_Almacen.cs#L162) | Toma esta rama si `nuevo <= 0` se cumple. |
| [164](02_Inventario_Almacen.cs#L164) | Muestra sin cambiar de línea `"Precio invalido.\n"`. |
| [165](02_Inventario_Almacen.cs#L165) | Termina aquí la función. |
| [167](02_Inventario_Almacen.cs#L167) | Guarda `nuevo` en `productos[i].precio`. |
| [169](02_Inventario_Almacen.cs#L169) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [171](02_Inventario_Almacen.cs#L171) | Guarda `0` en `unidades`. |
| [172](02_Inventario_Almacen.cs#L172) | Muestra sin cambiar de línea `"Cantidad de unidades: "`. |
| [173](02_Inventario_Almacen.cs#L173) | Lee el siguiente dato y lo convierte a número para `unidades`. |
| [174](02_Inventario_Almacen.cs#L174) | Toma esta rama si `unidades <= 0` se cumple. |
| [176](02_Inventario_Almacen.cs#L176) | Muestra sin cambiar de línea `"Cantidad invalida.\n"`. |
| [177](02_Inventario_Almacen.cs#L177) | Termina aquí la función. |
| [179](02_Inventario_Almacen.cs#L179) | Toma esta rama si `tipo == 1` se cumple. |
| [181](02_Inventario_Almacen.cs#L181) | Añade al valor anterior de `productos[i].stock` la expresión `unidades`. |
| [183](02_Inventario_Almacen.cs#L183) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [185](02_Inventario_Almacen.cs#L185) | Toma esta rama si `unidades > productos[i].stock` se cumple. |
| [187](02_Inventario_Almacen.cs#L187) | Muestra sin cambiar de línea `"No hay suficientes unidades.\n"`. |
| [188](02_Inventario_Almacen.cs#L188) | Termina aquí la función. |
| [190](02_Inventario_Almacen.cs#L190) | Resta del valor anterior de `productos[i].stock` la expresión `unidades`. |
| [193](02_Inventario_Almacen.cs#L193) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [194](02_Inventario_Almacen.cs#L194) | Muestra sin cambiar de línea `"Inventario actualizado.\n"`. |

<a id="02-inventario-almacen-l197"></a>

| Línea | Qué hace |
|---:|---|
| [197](02_Inventario_Almacen.cs#L197) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [199](02_Inventario_Almacen.cs#L199) | Fija el punto como separador decimal en la lectura y la impresión. |
| [200](02_Inventario_Almacen.cs#L200) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [201](02_Inventario_Almacen.cs#L201) | Guarda `0` en `opcion`. |
| [202](02_Inventario_Almacen.cs#L202) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [204](02_Inventario_Almacen.cs#L204) | Muestra sin cambiar de línea `"\n=== ALMACEN ===\n1. Ver articulos\n2. Nuevo articulo\n3. Reponer unidades\n4. Despachar unidades\n5. C…`. |
| [205](02_Inventario_Almacen.cs#L205) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [206](02_Inventario_Almacen.cs#L206) | Toma esta rama si `opcion == 1` se cumple. |
| [208](02_Inventario_Almacen.cs#L208) | Ejecuta `listar()` con los valores disponibles en este punto. |
| [210](02_Inventario_Almacen.cs#L210) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [212](02_Inventario_Almacen.cs#L212) | Ejecuta `agregar()` con los valores disponibles en este punto. |
| [214](02_Inventario_Almacen.cs#L214) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [216](02_Inventario_Almacen.cs#L216) | Ejecuta `movimiento(1)` con los valores disponibles en este punto. |
| [218](02_Inventario_Almacen.cs#L218) | Toma esta rama si `if (opcion == 4)` se cumple. |
| [220](02_Inventario_Almacen.cs#L220) | Ejecuta `movimiento(2)` con los valores disponibles en este punto. |
| [222](02_Inventario_Almacen.cs#L222) | Toma esta rama si `if (opcion == 5)` se cumple. |
| [224](02_Inventario_Almacen.cs#L224) | Ejecuta `movimiento(3)` con los valores disponibles en este punto. |
| [226](02_Inventario_Almacen.cs#L226) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [229](02_Inventario_Almacen.cs#L229) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [231](02_Inventario_Almacen.cs#L231) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [234](02_Inventario_Almacen.cs#L234) | Repite el bloque mientras `opcion != 0` se cumple. |
| [235](02_Inventario_Almacen.cs#L235) | Termina aquí la función y devuelve `0`. |

Líneas [238–247](02_Inventario_Almacen.cs#L238): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="02-inventario-almacen-l248"></a>

| Línea | Qué hace |
|---:|---|
| [248](02_Inventario_Almacen.cs#L248) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [249–258](02_Inventario_Almacen.cs#L249): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="02-inventario-almacen-l259"></a>

| Línea | Qué hace |
|---:|---|
| [259](02_Inventario_Almacen.cs#L259) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [261](02_Inventario_Almacen.cs#L261) | Intenta la operación que puede fallar. |
| [262](02_Inventario_Almacen.cs#L262) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="02-inventario-almacen-l264"></a>

| Línea | Qué hace |
|---:|---|
| [264](02_Inventario_Almacen.cs#L264) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [266](02_Inventario_Almacen.cs#L266) | Intenta la operación que puede fallar. |
| [267](02_Inventario_Almacen.cs#L267) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
