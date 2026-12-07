# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [08_Citas_Medicas.cs](08_Citas_Medicas.cs)

SIMULACRO 08 - AGENDA DE CITAS MEDICAS Agendar, buscar por paciente, listar y cancelar citas. Practica: struct, arrays, switch, funciones, getline y fstream. Ejercicio de almacenamiento; no incluye informacion clinica sensible.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/08_Citas_Medicas/08_Citas_Medicas.cpp).

**Prueba:** comparación con C++. Entrada: `1 ↵ Luz Paz ↵ Sol Ruiz ↵ 01/02/2026 ↵ 10:00 ↵ 0`.

<a id="08-citas-medicas-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](08_Citas_Medicas.cs#L2) | Habilita los tipos de `System`. |
| [3](08_Citas_Medicas.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](08_Citas_Medicas.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](08_Citas_Medicas.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](08_Citas_Medicas.cs#L8) | Define `class Cita`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](08_Citas_Medicas.cs#L10) | Guarda `0` en `numero`. |
| [11](08_Citas_Medicas.cs#L11) | Guarda `""` en `paciente`. |
| [12](08_Citas_Medicas.cs#L12) | Guarda `""` en `medico`. |
| [13](08_Citas_Medicas.cs#L13) | Guarda `""` en `fecha`. |
| [14](08_Citas_Medicas.cs#L14) | Guarda `""` en `hora`. |
| [17](08_Citas_Medicas.cs#L17) | Guarda `60` en `MAX`. |
| [18](08_Citas_Medicas.cs#L18) | Guarda `Enumerable.Range(0, MAX).Select(_ => new Cita()).ToArray()` en `citas`. |
| [19](08_Citas_Medicas.cs#L19) | Guarda `0` en `cantidad`. |

<a id="08-citas-medicas-l21"></a>

| Línea | Qué hace |
|---:|---|
| [21](08_Citas_Medicas.cs#L21) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [23](08_Citas_Medicas.cs#L23) | Guarda `Abrir_r("citas.txt")` en `archivo`. |
| [24](08_Citas_Medicas.cs#L24) | Toma esta rama si `archivo == null` se cumple. |
| [26](08_Citas_Medicas.cs#L26) | Termina aquí la función. |
| [28](08_Citas_Medicas.cs#L28) | Repite el bloque mientras `true` se cumple. |
| [30](08_Citas_Medicas.cs#L30) | Guarda `cantidad < MAX` en `condicion2`. |
| [31](08_Citas_Medicas.cs#L31) | Toma esta rama si `condicion2` se cumple. |
| [33](08_Citas_Medicas.cs#L33) | Guarda `true` en `datoValido1`. |
| [34](08_Citas_Medicas.cs#L34) | Intenta la operación que puede fallar. |
| [36](08_Citas_Medicas.cs#L36) | Guarda `int.Parse(PalabraArchivo(archivo))` en `citas[cantidad].numero`. |
| [38](08_Citas_Medicas.cs#L38) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [40](08_Citas_Medicas.cs#L40) | Guarda `false` en `datoValido1`. |
| [42](08_Citas_Medicas.cs#L42) | Guarda `datoValido1` en `condicion2`. |
| [44](08_Citas_Medicas.cs#L44) | Toma esta rama si `!(condicion2)` se cumple. |
| [46](08_Citas_Medicas.cs#L46) | Sale del ciclo o de la alternativa actual. |
| [48](08_Citas_Medicas.cs#L48) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [49](08_Citas_Medicas.cs#L49) | Guarda `archivo?.ReadLine()` en `lineaLeida3`. |
| [50](08_Citas_Medicas.cs#L50) | Toma esta rama si `lineaLeida3 != null` se cumple. |
| [52](08_Citas_Medicas.cs#L52) | Guarda `lineaLeida3` en `citas[cantidad].paciente`. |
| [54](08_Citas_Medicas.cs#L54) | Toma esta rama si `lineaLeida3 == null` se cumple. |
| [56](08_Citas_Medicas.cs#L56) | Sale del ciclo o de la alternativa actual. |
| [58](08_Citas_Medicas.cs#L58) | Guarda `archivo?.ReadLine()` en `lineaLeida4`. |
| [59](08_Citas_Medicas.cs#L59) | Toma esta rama si `lineaLeida4 != null` se cumple. |
| [61](08_Citas_Medicas.cs#L61) | Guarda `lineaLeida4` en `citas[cantidad].medico`. |
| [63](08_Citas_Medicas.cs#L63) | Toma esta rama si `lineaLeida4 == null` se cumple. |
| [65](08_Citas_Medicas.cs#L65) | Sale del ciclo o de la alternativa actual. |
| [67](08_Citas_Medicas.cs#L67) | Guarda `archivo?.ReadLine()` en `lineaLeida5`. |
| [68](08_Citas_Medicas.cs#L68) | Toma esta rama si `lineaLeida5 != null` se cumple. |
| [70](08_Citas_Medicas.cs#L70) | Guarda `lineaLeida5` en `citas[cantidad].fecha`. |
| [72](08_Citas_Medicas.cs#L72) | Toma esta rama si `lineaLeida5 == null` se cumple. |
| [74](08_Citas_Medicas.cs#L74) | Sale del ciclo o de la alternativa actual. |
| [76](08_Citas_Medicas.cs#L76) | Guarda `archivo?.ReadLine()` en `lineaLeida6`. |
| [77](08_Citas_Medicas.cs#L77) | Toma esta rama si `lineaLeida6 != null` se cumple. |
| [79](08_Citas_Medicas.cs#L79) | Guarda `lineaLeida6` en `citas[cantidad].hora`. |
| [81](08_Citas_Medicas.cs#L81) | Toma esta rama si `lineaLeida6 == null` se cumple. |
| [83](08_Citas_Medicas.cs#L83) | Sale del ciclo o de la alternativa actual. |
| [85](08_Citas_Medicas.cs#L85) | Incrementa `cantidad` en una unidad. |
| [87](08_Citas_Medicas.cs#L87) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="08-citas-medicas-l90"></a>

| Línea | Qué hace |
|---:|---|
| [90](08_Citas_Medicas.cs#L90) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [92](08_Citas_Medicas.cs#L92) | Guarda `Abrir_w("citas.txt")` en `archivo`. |
| [93](08_Citas_Medicas.cs#L93) | Toma esta rama si `archivo == null` se cumple. |
| [95](08_Citas_Medicas.cs#L95) | Muestra sin cambiar de línea `"Error al guardar.\n"`. |
| [96](08_Citas_Medicas.cs#L96) | Termina aquí la función. |
| [98](08_Citas_Medicas.cs#L98) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [100](08_Citas_Medicas.cs#L100) | Ejecuta `archivo!.Write($"{citas[i].numero}\n{citas[i].paciente}\n{citas[i].medico}\n{citas[i].fecha}\n{citas[i].hora}\n")` con los valores disponibles en este punto. |
| [102](08_Citas_Medicas.cs#L102) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="08-citas-medicas-l105"></a>

| Línea | Qué hace |
|---:|---|
| [105](08_Citas_Medicas.cs#L105) | Define `listar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [107](08_Citas_Medicas.cs#L107) | Toma esta rama si `cantidad == 0` se cumple. |
| [109](08_Citas_Medicas.cs#L109) | Muestra sin cambiar de línea `"No hay citas.\n"`. |
| [111](08_Citas_Medicas.cs#L111) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [113](08_Citas_Medicas.cs#L113) | Imprime `$"#{citas[i].numero} \| {citas[i].paciente} \| Dr(a). {citas[i].medico} \| {citas[i].fecha} {citas[i].hora}"`. |

<a id="08-citas-medicas-l117"></a>

| Línea | Qué hace |
|---:|---|
| [117](08_Citas_Medicas.cs#L117) | Define `agendar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [119](08_Citas_Medicas.cs#L119) | Toma esta rama si `cantidad == MAX` se cumple. |
| [121](08_Citas_Medicas.cs#L121) | Muestra sin cambiar de línea `"Agenda llena.\n"`. |
| [122](08_Citas_Medicas.cs#L122) | Termina aquí la función. |
| [124](08_Citas_Medicas.cs#L124) | Guarda `new()` en `c`. |
| [125](08_Citas_Medicas.cs#L125) | Guarda `0` en `mayor`. |
| [126](08_Citas_Medicas.cs#L126) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [128](08_Citas_Medicas.cs#L128) | Toma esta rama si `citas[i].numero > mayor` se cumple. |
| [130](08_Citas_Medicas.cs#L130) | Guarda `citas[i].numero` en `mayor`. |
| [133](08_Citas_Medicas.cs#L133) | Guarda `mayor + 1` en `c.numero`. |
| [134](08_Citas_Medicas.cs#L134) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [135](08_Citas_Medicas.cs#L135) | Muestra sin cambiar de línea `"Paciente: "`. |
| [136](08_Citas_Medicas.cs#L136) | Lee una línea completa para `c.paciente`. |
| [137](08_Citas_Medicas.cs#L137) | Muestra sin cambiar de línea `"Medico: "`. |
| [138](08_Citas_Medicas.cs#L138) | Lee una línea completa para `c.medico`. |
| [139](08_Citas_Medicas.cs#L139) | Muestra sin cambiar de línea `"Fecha (dd/mm/aaaa): "`. |
| [140](08_Citas_Medicas.cs#L140) | Lee una línea completa para `c.fecha`. |
| [141](08_Citas_Medicas.cs#L141) | Muestra sin cambiar de línea `"Hora (hh:mm): "`. |
| [142](08_Citas_Medicas.cs#L142) | Lee una línea completa para `c.hora`. |
| [143](08_Citas_Medicas.cs#L143) | Toma esta rama si `(((c.paciente == "") \|\| (c.medico == "")) \|\| (c.fecha == "")) \|\| (c.hora == "")` se cumple. |
| [145](08_Citas_Medicas.cs#L145) | Muestra sin cambiar de línea `"Datos incompletos.\n"`. |
| [146](08_Citas_Medicas.cs#L146) | Termina aquí la función. |
| [149](08_Citas_Medicas.cs#L149) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [151](08_Citas_Medicas.cs#L151) | Toma esta rama si `((citas[i].medico == c.medico) && (citas[i].fecha == c.fecha)) && (citas[i].hora == c.hora)` se cumple. |
| [153](08_Citas_Medicas.cs#L153) | Muestra sin cambiar de línea `"Ese horario esta ocupado.\n"`. |
| [154](08_Citas_Medicas.cs#L154) | Termina aquí la función. |
| [157](08_Citas_Medicas.cs#L157) | Guarda `c` en `citas[cantidad]`. |
| [158](08_Citas_Medicas.cs#L158) | Incrementa `cantidad` en una unidad. |
| [159](08_Citas_Medicas.cs#L159) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [160](08_Citas_Medicas.cs#L160) | Muestra sin cambiar de línea `$"Cita #{c.numero} agendada.\n"`. |

<a id="08-citas-medicas-l163"></a>

| Línea | Qué hace |
|---:|---|
| [163](08_Citas_Medicas.cs#L163) | Define `buscar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [165](08_Citas_Medicas.cs#L165) | Guarda `""` en `nombre`. |
| [166](08_Citas_Medicas.cs#L166) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [167](08_Citas_Medicas.cs#L167) | Muestra sin cambiar de línea `"Nombre o parte: "`. |
| [168](08_Citas_Medicas.cs#L168) | Lee una línea completa para `nombre`. |
| [169](08_Citas_Medicas.cs#L169) | Guarda `false` en `encontrada`. |
| [170](08_Citas_Medicas.cs#L170) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [172](08_Citas_Medicas.cs#L172) | Toma esta rama si `citas[i].paciente.IndexOf(nombre) != -1` se cumple. |
| [174](08_Citas_Medicas.cs#L174) | Imprime `$"Cita #{citas[i].numero} - {citas[i].paciente} - {citas[i].fecha} {citas[i].hora}"`. |
| [175](08_Citas_Medicas.cs#L175) | Guarda `true` en `encontrada`. |
| [178](08_Citas_Medicas.cs#L178) | Toma esta rama si `!(encontrada)` se cumple. |
| [180](08_Citas_Medicas.cs#L180) | Muestra sin cambiar de línea `"Sin coincidencias.\n"`. |

<a id="08-citas-medicas-l184"></a>

| Línea | Qué hace |
|---:|---|
| [184](08_Citas_Medicas.cs#L184) | Define `cancelar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [186](08_Citas_Medicas.cs#L186) | Guarda `0` en `numero`. |
| [187](08_Citas_Medicas.cs#L187) | Muestra sin cambiar de línea `"Numero de cita: "`. |
| [188](08_Citas_Medicas.cs#L188) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [189](08_Citas_Medicas.cs#L189) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [191](08_Citas_Medicas.cs#L191) | Toma esta rama si `citas[i].numero == numero` se cumple. |
| [193](08_Citas_Medicas.cs#L193) | Controla el índice con inicialización, condición de continuación y actualización: `int j = i; j < cantidad - 1; j++`. |
| [195](08_Citas_Medicas.cs#L195) | Guarda `citas[j + 1]` en `citas[j]`. |
| [197](08_Citas_Medicas.cs#L197) | Decrementa `cantidad` en una unidad. |
| [198](08_Citas_Medicas.cs#L198) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [199](08_Citas_Medicas.cs#L199) | Muestra sin cambiar de línea `"Cita cancelada.\n"`. |
| [200](08_Citas_Medicas.cs#L200) | Termina aquí la función. |
| [203](08_Citas_Medicas.cs#L203) | Muestra sin cambiar de línea `"Cita inexistente.\n"`. |

<a id="08-citas-medicas-l206"></a>

| Línea | Qué hace |
|---:|---|
| [206](08_Citas_Medicas.cs#L206) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [208](08_Citas_Medicas.cs#L208) | Fija el punto como separador decimal en la lectura y la impresión. |
| [209](08_Citas_Medicas.cs#L209) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [210](08_Citas_Medicas.cs#L210) | Guarda `0` en `opcion`. |
| [211](08_Citas_Medicas.cs#L211) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [213](08_Citas_Medicas.cs#L213) | Muestra sin cambiar de línea `"\n=== CITAS ===\n1. Agendar\n2. Listar\n3. Buscar paciente\n4. Cancelar\n0. Salir\nOpcion: "`. |
| [214](08_Citas_Medicas.cs#L214) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [215](08_Citas_Medicas.cs#L215) | Toma esta rama si `opcion == 1` se cumple. |
| [217](08_Citas_Medicas.cs#L217) | Ejecuta `agendar()` con los valores disponibles en este punto. |
| [219](08_Citas_Medicas.cs#L219) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [221](08_Citas_Medicas.cs#L221) | Ejecuta `listar()` con los valores disponibles en este punto. |
| [223](08_Citas_Medicas.cs#L223) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [225](08_Citas_Medicas.cs#L225) | Ejecuta `buscar()` con los valores disponibles en este punto. |
| [227](08_Citas_Medicas.cs#L227) | Toma esta rama si `if (opcion == 4)` se cumple. |
| [229](08_Citas_Medicas.cs#L229) | Ejecuta `cancelar()` con los valores disponibles en este punto. |
| [231](08_Citas_Medicas.cs#L231) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [234](08_Citas_Medicas.cs#L234) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [236](08_Citas_Medicas.cs#L236) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [239](08_Citas_Medicas.cs#L239) | Repite el bloque mientras `opcion != 0` se cumple. |
| [240](08_Citas_Medicas.cs#L240) | Termina aquí la función y devuelve `0`. |

Líneas [243–252](08_Citas_Medicas.cs#L243): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="08-citas-medicas-l253"></a>

| Línea | Qué hace |
|---:|---|
| [253](08_Citas_Medicas.cs#L253) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

Líneas [254–263](08_Citas_Medicas.cs#L254): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="08-citas-medicas-l264"></a>

| Línea | Qué hace |
|---:|---|
| [264](08_Citas_Medicas.cs#L264) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [266](08_Citas_Medicas.cs#L266) | Intenta la operación que puede fallar. |
| [267](08_Citas_Medicas.cs#L267) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="08-citas-medicas-l269"></a>

| Línea | Qué hace |
|---:|---|
| [269](08_Citas_Medicas.cs#L269) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [271](08_Citas_Medicas.cs#L271) | Intenta la operación que puede fallar. |
| [272](08_Citas_Medicas.cs#L272) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
