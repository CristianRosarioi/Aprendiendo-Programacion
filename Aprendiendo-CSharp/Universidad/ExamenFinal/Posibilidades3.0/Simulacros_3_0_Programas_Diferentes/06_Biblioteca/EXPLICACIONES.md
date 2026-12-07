# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [06_Biblioteca.cs](06_Biblioteca.cs)

SIMULACRO 06 - PRESTAMOS DE BIBLIOTECA Registrar libros, prestar ejemplares, devolverlos y buscar titulos. Practica: struct, arrays, funciones, switch, getline, fstream.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/06_Biblioteca/06_Biblioteca.cpp).

**Prueba:** comparación con C++. Entrada: `1 ↵ L1 ↵ Luna ↵ Sol Paz ↵ 2 3 ↵ L1 ↵ 0`.

<a id="06-biblioteca-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](06_Biblioteca.cs#L2) | Habilita los tipos de `System`. |
| [3](06_Biblioteca.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](06_Biblioteca.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](06_Biblioteca.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](06_Biblioteca.cs#L8) | Define `class Libro`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](06_Biblioteca.cs#L10) | Guarda `""` en `codigo`. |
| [11](06_Biblioteca.cs#L11) | Guarda `""` en `titulo`. |
| [12](06_Biblioteca.cs#L12) | Guarda `""` en `autor`. |
| [13](06_Biblioteca.cs#L13) | Guarda `0` en `disponibles`. |
| [14](06_Biblioteca.cs#L14) | Guarda `0` en `prestados`. |
| [17](06_Biblioteca.cs#L17) | Guarda `40` en `MAX`. |
| [18](06_Biblioteca.cs#L18) | Guarda `Enumerable.Range(0, MAX).Select(_ => new Libro()).ToArray()` en `libros`. |
| [19](06_Biblioteca.cs#L19) | Guarda `0` en `cantidad`. |

<a id="06-biblioteca-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](06_Biblioteca.cs#L21) | Define `buscarCodigo` con los parámetros `string codigo`. El cuerpo se ejecuta al invocarla. |
| [23](06_Biblioteca.cs#L23) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [25](06_Biblioteca.cs#L25) | Toma esta rama si `libros[i].codigo == codigo` se cumple. |
| [27](06_Biblioteca.cs#L27) | Termina aquí la función y devuelve `i`. |
| [30](06_Biblioteca.cs#L30) | Termina aquí la función y devuelve `-1`. |

<a id="06-biblioteca-l33"></a>

| Línea | Qué hace |
|---:|---|
| [33](06_Biblioteca.cs#L33) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [35](06_Biblioteca.cs#L35) | Guarda `Abrir_r("biblioteca.txt")` en `archivo`. |
| [36](06_Biblioteca.cs#L36) | Toma esta rama si `archivo == null` se cumple. |
| [38](06_Biblioteca.cs#L38) | Termina aquí la función. |
| [40](06_Biblioteca.cs#L40) | Repite el bloque mientras `true` se cumple. |
| [42](06_Biblioteca.cs#L42) | Guarda `cantidad < MAX` en `condicion2`. |
| [43](06_Biblioteca.cs#L43) | Toma esta rama si `condicion2` se cumple. |
| [45](06_Biblioteca.cs#L45) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [46](06_Biblioteca.cs#L46) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [48](06_Biblioteca.cs#L48) | Guarda `lineaLeida1` en `libros[cantidad].codigo`. |
| [50](06_Biblioteca.cs#L50) | Guarda `lineaLeida1 != null` en `condicion2`. |
| [52](06_Biblioteca.cs#L52) | Toma esta rama si `!(condicion2)` se cumple. |
| [54](06_Biblioteca.cs#L54) | Sale del ciclo o de la alternativa actual. |
| [56](06_Biblioteca.cs#L56) | Toma esta rama si `libros[cantidad].codigo == ""` se cumple. |
| [58](06_Biblioteca.cs#L58) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [60](06_Biblioteca.cs#L60) | Guarda `archivo?.ReadLine()` en `lineaLeida3`. |
| [61](06_Biblioteca.cs#L61) | Toma esta rama si `lineaLeida3 != null` se cumple. |
| [63](06_Biblioteca.cs#L63) | Guarda `lineaLeida3` en `libros[cantidad].titulo`. |
| [65](06_Biblioteca.cs#L65) | Toma esta rama si `lineaLeida3 == null` se cumple. |
| [67](06_Biblioteca.cs#L67) | Sale del ciclo o de la alternativa actual. |
| [69](06_Biblioteca.cs#L69) | Guarda `archivo?.ReadLine()` en `lineaLeida4`. |
| [70](06_Biblioteca.cs#L70) | Toma esta rama si `lineaLeida4 != null` se cumple. |
| [72](06_Biblioteca.cs#L72) | Guarda `lineaLeida4` en `libros[cantidad].autor`. |
| [74](06_Biblioteca.cs#L74) | Toma esta rama si `lineaLeida4 == null` se cumple. |
| [76](06_Biblioteca.cs#L76) | Sale del ciclo o de la alternativa actual. |
| [78](06_Biblioteca.cs#L78) | Guarda `true` en `datoValido5`. |
| [79](06_Biblioteca.cs#L79) | Intenta la operación que puede fallar. |
| [81](06_Biblioteca.cs#L81) | Guarda `int.Parse(PalabraArchivo(archivo))` en `libros[cantidad].disponibles`. |
| [82](06_Biblioteca.cs#L82) | Guarda `int.Parse(PalabraArchivo(archivo))` en `libros[cantidad].prestados`. |
| [84](06_Biblioteca.cs#L84) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [86](06_Biblioteca.cs#L86) | Guarda `false` en `datoValido5`. |
| [88](06_Biblioteca.cs#L88) | Toma esta rama si `!(datoValido5)` se cumple. |
| [90](06_Biblioteca.cs#L90) | Sale del ciclo o de la alternativa actual. |
| [92](06_Biblioteca.cs#L92) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [93](06_Biblioteca.cs#L93) | Incrementa `cantidad` en una unidad. |
| [95](06_Biblioteca.cs#L95) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="06-biblioteca-l98"></a>

| Línea | Qué hace |
|---:|---|
| [98](06_Biblioteca.cs#L98) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [100](06_Biblioteca.cs#L100) | Guarda `Abrir_w("biblioteca.txt")` en `archivo`. |
| [101](06_Biblioteca.cs#L101) | Toma esta rama si `archivo == null` se cumple. |
| [103](06_Biblioteca.cs#L103) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [104](06_Biblioteca.cs#L104) | Termina aquí la función. |
| [106](06_Biblioteca.cs#L106) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [108](06_Biblioteca.cs#L108) | Ejecuta `archivo!.Write($"{libros[i].codigo}\n{libros[i].titulo}\n{libros[i].autor}\n{libros[i].disponibles} {libros[i].prestados}\n")` con los valores disponibles en este punto. |
| [110](06_Biblioteca.cs#L110) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="06-biblioteca-l113"></a>

| Línea | Qué hace |
|---:|---|
| [113](06_Biblioteca.cs#L113) | Define `listar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [115](06_Biblioteca.cs#L115) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [117](06_Biblioteca.cs#L117) | Imprime `$"{libros[i].codigo} \| {libros[i].titulo} \| {libros[i].autor} \| Libres: {libros[i].disponibles} \| Prestad…`. |
| [119](06_Biblioteca.cs#L119) | Toma esta rama si `cantidad == 0` se cumple. |
| [121](06_Biblioteca.cs#L121) | Muestra sin cambiar de línea `"No hay libros.\n"`. |

<a id="06-biblioteca-l125"></a>

| Línea | Qué hace |
|---:|---|
| [125](06_Biblioteca.cs#L125) | Define `registrar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [127](06_Biblioteca.cs#L127) | Toma esta rama si `cantidad == MAX` se cumple. |
| [129](06_Biblioteca.cs#L129) | Muestra sin cambiar de línea `"Catalogo lleno.\n"`. |
| [130](06_Biblioteca.cs#L130) | Termina aquí la función. |
| [132](06_Biblioteca.cs#L132) | Guarda `new()` en `libro`. |
| [133](06_Biblioteca.cs#L133) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [134](06_Biblioteca.cs#L134) | Muestra sin cambiar de línea `"Codigo: "`. |
| [135](06_Biblioteca.cs#L135) | Lee una línea completa para `libro.codigo`. |
| [136](06_Biblioteca.cs#L136) | Toma esta rama si `(libro.codigo == "") \|\| (buscarCodigo(libro.codigo) != -1)` se cumple. |
| [138](06_Biblioteca.cs#L138) | Muestra sin cambiar de línea `"Codigo invalido o repetido.\n"`. |
| [139](06_Biblioteca.cs#L139) | Termina aquí la función. |
| [141](06_Biblioteca.cs#L141) | Muestra sin cambiar de línea `"Titulo: "`. |
| [142](06_Biblioteca.cs#L142) | Lee una línea completa para `libro.titulo`. |
| [143](06_Biblioteca.cs#L143) | Muestra sin cambiar de línea `"Autor: "`. |
| [144](06_Biblioteca.cs#L144) | Lee una línea completa para `libro.autor`. |
| [145](06_Biblioteca.cs#L145) | Muestra sin cambiar de línea `"Ejemplares: "`. |
| [146](06_Biblioteca.cs#L146) | Lee el siguiente dato y lo convierte a número para `libro.disponibles`. |
| [147](06_Biblioteca.cs#L147) | Toma esta rama si `(libro.titulo == "") \|\| (libro.disponibles < 0)` se cumple. |
| [149](06_Biblioteca.cs#L149) | Muestra sin cambiar de línea `"Datos invalidos.\n"`. |
| [150](06_Biblioteca.cs#L150) | Termina aquí la función. |
| [152](06_Biblioteca.cs#L152) | Guarda `0` en `libro.prestados`. |
| [153](06_Biblioteca.cs#L153) | Guarda `libro` en `libros[cantidad]`. |
| [154](06_Biblioteca.cs#L154) | Incrementa `cantidad` en una unidad. |
| [155](06_Biblioteca.cs#L155) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [156](06_Biblioteca.cs#L156) | Muestra sin cambiar de línea `"Libro registrado.\n"`. |

<a id="06-biblioteca-l159"></a>

| Línea | Qué hace |
|---:|---|
| [159](06_Biblioteca.cs#L159) | Define `movimiento` con los parámetros `bool prestar`. El cuerpo se ejecuta al invocarla. |
| [161](06_Biblioteca.cs#L161) | Guarda `""` en `codigo`. |
| [162](06_Biblioteca.cs#L162) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [163](06_Biblioteca.cs#L163) | Muestra sin cambiar de línea `"Codigo: "`. |
| [164](06_Biblioteca.cs#L164) | Lee una línea completa para `codigo`. |
| [165](06_Biblioteca.cs#L165) | Guarda `buscarCodigo(codigo)` en `i`. |
| [166](06_Biblioteca.cs#L166) | Toma esta rama si `i == -1` se cumple. |
| [168](06_Biblioteca.cs#L168) | Muestra sin cambiar de línea `"Libro no encontrado.\n"`. |
| [169](06_Biblioteca.cs#L169) | Termina aquí la función. |
| [171](06_Biblioteca.cs#L171) | Toma esta rama si `prestar` se cumple. |
| [173](06_Biblioteca.cs#L173) | Toma esta rama si `libros[i].disponibles == 0` se cumple. |
| [175](06_Biblioteca.cs#L175) | Muestra sin cambiar de línea `"Sin ejemplares disponibles.\n"`. |
| [176](06_Biblioteca.cs#L176) | Termina aquí la función. |
| [178](06_Biblioteca.cs#L178) | Decrementa `libros[i].disponibles` en una unidad. |
| [179](06_Biblioteca.cs#L179) | Incrementa `libros[i].prestados` en una unidad. |
| [180](06_Biblioteca.cs#L180) | Muestra sin cambiar de línea `"Prestamo registrado.\n"`. |
| [182](06_Biblioteca.cs#L182) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [184](06_Biblioteca.cs#L184) | Toma esta rama si `libros[i].prestados == 0` se cumple. |
| [186](06_Biblioteca.cs#L186) | Muestra sin cambiar de línea `"No hay prestamos pendientes.\n"`. |
| [187](06_Biblioteca.cs#L187) | Termina aquí la función. |
| [189](06_Biblioteca.cs#L189) | Decrementa `libros[i].prestados` en una unidad. |
| [190](06_Biblioteca.cs#L190) | Incrementa `libros[i].disponibles` en una unidad. |
| [191](06_Biblioteca.cs#L191) | Muestra sin cambiar de línea `"Devolucion registrada.\n"`. |
| [193](06_Biblioteca.cs#L193) | Ejecuta `guardar()` con los valores disponibles en este punto. |

<a id="06-biblioteca-l196"></a>

| Línea | Qué hace |
|---:|---|
| [196](06_Biblioteca.cs#L196) | Define `buscarTitulo` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [198](06_Biblioteca.cs#L198) | Guarda `""` en `texto`. |
| [199](06_Biblioteca.cs#L199) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [200](06_Biblioteca.cs#L200) | Muestra sin cambiar de línea `"Parte del titulo: "`. |
| [201](06_Biblioteca.cs#L201) | Lee una línea completa para `texto`. |
| [202](06_Biblioteca.cs#L202) | Guarda `false` en `hay`. |
| [203](06_Biblioteca.cs#L203) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [205](06_Biblioteca.cs#L205) | Toma esta rama si `libros[i].titulo.IndexOf(texto) != -1` se cumple. |
| [207](06_Biblioteca.cs#L207) | Muestra sin cambiar de línea `$"{libros[i].codigo} - {libros[i].titulo} ({libros[i].disponibles} libres)\n"`. |
| [208](06_Biblioteca.cs#L208) | Guarda `true` en `hay`. |
| [211](06_Biblioteca.cs#L211) | Toma esta rama si `!(hay)` se cumple. |
| [213](06_Biblioteca.cs#L213) | Muestra sin cambiar de línea `"Sin resultados.\n"`. |

<a id="06-biblioteca-l217"></a>

| Línea | Qué hace |
|---:|---|
| [217](06_Biblioteca.cs#L217) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [219](06_Biblioteca.cs#L219) | Fija el punto como separador decimal en la lectura y la impresión. |
| [220](06_Biblioteca.cs#L220) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [221](06_Biblioteca.cs#L221) | Guarda `0` en `opcion`. |
| [222](06_Biblioteca.cs#L222) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [224](06_Biblioteca.cs#L224) | Muestra sin cambiar de línea `"\n=== BIBLIOTECA ===\n1. Registrar libro\n2. Listar\n3. Prestar\n4. Devolver\n5. Buscar titulo\n0. Salir…`. |
| [225](06_Biblioteca.cs#L225) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [226](06_Biblioteca.cs#L226) | Toma esta rama si `opcion == 1` se cumple. |
| [228](06_Biblioteca.cs#L228) | Ejecuta `registrar()` con los valores disponibles en este punto. |
| [230](06_Biblioteca.cs#L230) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [232](06_Biblioteca.cs#L232) | Ejecuta `listar()` con los valores disponibles en este punto. |
| [234](06_Biblioteca.cs#L234) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [236](06_Biblioteca.cs#L236) | Ejecuta `movimiento(true)` con los valores disponibles en este punto. |
| [238](06_Biblioteca.cs#L238) | Toma esta rama si `if (opcion == 4)` se cumple. |
| [240](06_Biblioteca.cs#L240) | Ejecuta `movimiento(false)` con los valores disponibles en este punto. |
| [242](06_Biblioteca.cs#L242) | Toma esta rama si `if (opcion == 5)` se cumple. |
| [244](06_Biblioteca.cs#L244) | Ejecuta `buscarTitulo()` con los valores disponibles en este punto. |
| [246](06_Biblioteca.cs#L246) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [249](06_Biblioteca.cs#L249) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [251](06_Biblioteca.cs#L251) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [254](06_Biblioteca.cs#L254) | Repite el bloque mientras `opcion != 0` se cumple. |
| [255](06_Biblioteca.cs#L255) | Termina aquí la función y devuelve `0`. |

Líneas [258–267](06_Biblioteca.cs#L258): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="06-biblioteca-l268"></a>

| Línea | Qué hace |
|---:|---|
| [268](06_Biblioteca.cs#L268) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [269–278](06_Biblioteca.cs#L269): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="06-biblioteca-l279"></a>

| Línea | Qué hace |
|---:|---|
| [279](06_Biblioteca.cs#L279) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [281](06_Biblioteca.cs#L281) | Intenta la operación que puede fallar. |
| [282](06_Biblioteca.cs#L282) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="06-biblioteca-l284"></a>

| Línea | Qué hace |
|---:|---|
| [284](06_Biblioteca.cs#L284) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [286](06_Biblioteca.cs#L286) | Intenta la operación que puede fallar. |
| [287](06_Biblioteca.cs#L287) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
