# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [04_Agenda_Contactos.cs](04_Agenda_Contactos.cs)

SIMULACRO 04 - AGENDA DE CONTACTOS Permite registrar, buscar, eliminar y listar contactos desde contactos.txt. Practica: struct, arreglos, getline, for, switch y fstream.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/04_Agenda_Contactos/04_Agenda_Contactos.cpp).

**Prueba:** comparación con C++. Entrada: `1 ↵ Ana Ruiz ↵ 000 ↵ ana@example.invalid ↵ 3 ↵ Ruiz ↵ 0`.

<a id="04-agenda-contactos-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](04_Agenda_Contactos.cs#L2) | Habilita los tipos de `System`. |
| [3](04_Agenda_Contactos.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](04_Agenda_Contactos.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](04_Agenda_Contactos.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](04_Agenda_Contactos.cs#L8) | Define `class Contacto`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](04_Agenda_Contactos.cs#L10) | Guarda `""` en `nombre`. |
| [11](04_Agenda_Contactos.cs#L11) | Guarda `""` en `telefono`. |
| [12](04_Agenda_Contactos.cs#L12) | Guarda `""` en `correo`. |
| [15](04_Agenda_Contactos.cs#L15) | Guarda `100` en `MAX`. |
| [16](04_Agenda_Contactos.cs#L16) | Guarda `Enumerable.Range(0, MAX).Select(_ => new Contacto()).ToArray()` en `contactos`. |
| [17](04_Agenda_Contactos.cs#L17) | Guarda `0` en `cantidad`. |

<a id="04-agenda-contactos-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](04_Agenda_Contactos.cs#L19) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [21](04_Agenda_Contactos.cs#L21) | Guarda `Abrir_r("contactos.txt")` en `archivo`. |
| [22](04_Agenda_Contactos.cs#L22) | Toma esta rama si `archivo == null` se cumple. |
| [24](04_Agenda_Contactos.cs#L24) | Termina aquí la función. |
| [26](04_Agenda_Contactos.cs#L26) | Repite el bloque mientras `true` se cumple. |
| [28](04_Agenda_Contactos.cs#L28) | Guarda `cantidad < MAX` en `condicion2`. |
| [29](04_Agenda_Contactos.cs#L29) | Toma esta rama si `condicion2` se cumple. |
| [31](04_Agenda_Contactos.cs#L31) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [32](04_Agenda_Contactos.cs#L32) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [34](04_Agenda_Contactos.cs#L34) | Guarda `lineaLeida1` en `contactos[cantidad].nombre`. |
| [36](04_Agenda_Contactos.cs#L36) | Guarda `lineaLeida1 != null` en `condicion2`. |
| [38](04_Agenda_Contactos.cs#L38) | Toma esta rama si `!(condicion2)` se cumple. |
| [40](04_Agenda_Contactos.cs#L40) | Sale del ciclo o de la alternativa actual. |
| [42](04_Agenda_Contactos.cs#L42) | Toma esta rama si `contactos[cantidad].nombre == ""` se cumple. |
| [44](04_Agenda_Contactos.cs#L44) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [46](04_Agenda_Contactos.cs#L46) | Guarda `archivo?.ReadLine()` en `lineaLeida3`. |
| [47](04_Agenda_Contactos.cs#L47) | Toma esta rama si `lineaLeida3 != null` se cumple. |
| [49](04_Agenda_Contactos.cs#L49) | Guarda `lineaLeida3` en `contactos[cantidad].telefono`. |
| [51](04_Agenda_Contactos.cs#L51) | Toma esta rama si `lineaLeida3 == null` se cumple. |
| [53](04_Agenda_Contactos.cs#L53) | Sale del ciclo o de la alternativa actual. |
| [55](04_Agenda_Contactos.cs#L55) | Guarda `archivo?.ReadLine()` en `lineaLeida4`. |
| [56](04_Agenda_Contactos.cs#L56) | Toma esta rama si `lineaLeida4 != null` se cumple. |
| [58](04_Agenda_Contactos.cs#L58) | Guarda `lineaLeida4` en `contactos[cantidad].correo`. |
| [60](04_Agenda_Contactos.cs#L60) | Toma esta rama si `lineaLeida4 == null` se cumple. |
| [62](04_Agenda_Contactos.cs#L62) | Sale del ciclo o de la alternativa actual. |
| [64](04_Agenda_Contactos.cs#L64) | Incrementa `cantidad` en una unidad. |
| [66](04_Agenda_Contactos.cs#L66) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="04-agenda-contactos-l69"></a>

| Línea | Qué hace |
|---:|---|
| [69](04_Agenda_Contactos.cs#L69) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [71](04_Agenda_Contactos.cs#L71) | Guarda `Abrir_w("contactos.txt")` en `archivo`. |
| [72](04_Agenda_Contactos.cs#L72) | Toma esta rama si `archivo == null` se cumple. |
| [74](04_Agenda_Contactos.cs#L74) | Muestra sin cambiar de línea `"Error de escritura.\n"`. |
| [75](04_Agenda_Contactos.cs#L75) | Termina aquí la función. |
| [77](04_Agenda_Contactos.cs#L77) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [79](04_Agenda_Contactos.cs#L79) | Ejecuta `archivo!.Write($"{contactos[i].nombre}\n{contactos[i].telefono}\n{contactos[i].correo}\n")` con los valores disponibles en este punto. |
| [81](04_Agenda_Contactos.cs#L81) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="04-agenda-contactos-l84"></a>

| Línea | Qué hace |
|---:|---|
| [84](04_Agenda_Contactos.cs#L84) | Define `registrar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [86](04_Agenda_Contactos.cs#L86) | Toma esta rama si `cantidad == MAX` se cumple. |
| [88](04_Agenda_Contactos.cs#L88) | Muestra sin cambiar de línea `"Agenda llena.\n"`. |
| [89](04_Agenda_Contactos.cs#L89) | Termina aquí la función. |
| [91](04_Agenda_Contactos.cs#L91) | Guarda `new()` en `c`. |
| [92](04_Agenda_Contactos.cs#L92) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [93](04_Agenda_Contactos.cs#L93) | Muestra sin cambiar de línea `"Nombre: "`. |
| [94](04_Agenda_Contactos.cs#L94) | Lee una línea completa para `c.nombre`. |
| [95](04_Agenda_Contactos.cs#L95) | Muestra sin cambiar de línea `"Telefono: "`. |
| [96](04_Agenda_Contactos.cs#L96) | Lee una línea completa para `c.telefono`. |
| [97](04_Agenda_Contactos.cs#L97) | Muestra sin cambiar de línea `"Correo: "`. |
| [98](04_Agenda_Contactos.cs#L98) | Lee una línea completa para `c.correo`. |
| [99](04_Agenda_Contactos.cs#L99) | Toma esta rama si `(c.nombre == "") \|\| (c.telefono == "")` se cumple. |
| [101](04_Agenda_Contactos.cs#L101) | Muestra sin cambiar de línea `"Faltan datos obligatorios.\n"`. |
| [102](04_Agenda_Contactos.cs#L102) | Termina aquí la función. |
| [104](04_Agenda_Contactos.cs#L104) | Guarda `c` en `contactos[cantidad]`. |
| [105](04_Agenda_Contactos.cs#L105) | Incrementa `cantidad` en una unidad. |
| [106](04_Agenda_Contactos.cs#L106) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [107](04_Agenda_Contactos.cs#L107) | Muestra sin cambiar de línea `"Contacto guardado.\n"`. |

<a id="04-agenda-contactos-l110"></a>

| Línea | Qué hace |
|---:|---|
| [110](04_Agenda_Contactos.cs#L110) | Define `listar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [112](04_Agenda_Contactos.cs#L112) | Toma esta rama si `cantidad == 0` se cumple. |
| [114](04_Agenda_Contactos.cs#L114) | Muestra sin cambiar de línea `"Agenda vacia.\n"`. |
| [116](04_Agenda_Contactos.cs#L116) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [118](04_Agenda_Contactos.cs#L118) | Imprime `$"{i + 1}. {contactos[i].nombre} \| {contactos[i].telefono} \| {contactos[i].correo}"`. |

<a id="04-agenda-contactos-l122"></a>

| Línea | Qué hace |
|---:|---|
| [122](04_Agenda_Contactos.cs#L122) | Define `buscar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [124](04_Agenda_Contactos.cs#L124) | Guarda `""` en `texto`. |
| [125](04_Agenda_Contactos.cs#L125) | Ejecuta `DescartarLinea()` con los valores disponibles en este punto. |
| [126](04_Agenda_Contactos.cs#L126) | Muestra sin cambiar de línea `"Nombre o parte del nombre: "`. |
| [127](04_Agenda_Contactos.cs#L127) | Lee una línea completa para `texto`. |
| [128](04_Agenda_Contactos.cs#L128) | Guarda `false` en `encontrado`. |
| [129](04_Agenda_Contactos.cs#L129) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [131](04_Agenda_Contactos.cs#L131) | Toma esta rama si `contactos[i].nombre.IndexOf(texto) != -1` se cumple. |
| [133](04_Agenda_Contactos.cs#L133) | Imprime `$"{contactos[i].nombre} \| {contactos[i].telefono} \| {contactos[i].correo}"`. |
| [134](04_Agenda_Contactos.cs#L134) | Guarda `true` en `encontrado`. |
| [137](04_Agenda_Contactos.cs#L137) | Toma esta rama si `!(encontrado)` se cumple. |
| [139](04_Agenda_Contactos.cs#L139) | Muestra sin cambiar de línea `"No hay coincidencias.\n"`. |

<a id="04-agenda-contactos-l143"></a>

| Línea | Qué hace |
|---:|---|
| [143](04_Agenda_Contactos.cs#L143) | Define `eliminar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [145](04_Agenda_Contactos.cs#L145) | Guarda `0` en `numero`. |
| [146](04_Agenda_Contactos.cs#L146) | Ejecuta `listar()` con los valores disponibles en este punto. |
| [147](04_Agenda_Contactos.cs#L147) | Muestra sin cambiar de línea `"Numero de contacto a eliminar: "`. |
| [148](04_Agenda_Contactos.cs#L148) | Lee el siguiente dato y lo convierte a número para `numero`. |
| [149](04_Agenda_Contactos.cs#L149) | Toma esta rama si `(numero < 1) \|\| (numero > cantidad)` se cumple. |
| [151](04_Agenda_Contactos.cs#L151) | Muestra sin cambiar de línea `"Numero invalido.\n"`. |
| [152](04_Agenda_Contactos.cs#L152) | Termina aquí la función. |
| [154](04_Agenda_Contactos.cs#L154) | Controla el índice con inicialización, condición de continuación y actualización: `int i = numero - 1; i < cantidad - 1; i++`. |
| [156](04_Agenda_Contactos.cs#L156) | Guarda `contactos[i + 1]` en `contactos[i]`. |
| [158](04_Agenda_Contactos.cs#L158) | Decrementa `cantidad` en una unidad. |
| [159](04_Agenda_Contactos.cs#L159) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [160](04_Agenda_Contactos.cs#L160) | Muestra sin cambiar de línea `"Contacto eliminado.\n"`. |

<a id="04-agenda-contactos-l163"></a>

| Línea | Qué hace |
|---:|---|
| [163](04_Agenda_Contactos.cs#L163) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [165](04_Agenda_Contactos.cs#L165) | Fija el punto como separador decimal en la lectura y la impresión. |
| [166](04_Agenda_Contactos.cs#L166) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [167](04_Agenda_Contactos.cs#L167) | Guarda `0` en `opcion`. |
| [168](04_Agenda_Contactos.cs#L168) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [170](04_Agenda_Contactos.cs#L170) | Muestra sin cambiar de línea `"\n=== AGENDA ===\n1. Registrar\n2. Listar\n3. Buscar\n4. Eliminar\n0. Salir\nOpcion: "`. |
| [171](04_Agenda_Contactos.cs#L171) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [172](04_Agenda_Contactos.cs#L172) | Toma esta rama si `opcion == 1` se cumple. |
| [174](04_Agenda_Contactos.cs#L174) | Ejecuta `registrar()` con los valores disponibles en este punto. |
| [176](04_Agenda_Contactos.cs#L176) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [178](04_Agenda_Contactos.cs#L178) | Ejecuta `listar()` con los valores disponibles en este punto. |
| [180](04_Agenda_Contactos.cs#L180) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [182](04_Agenda_Contactos.cs#L182) | Ejecuta `buscar()` con los valores disponibles en este punto. |
| [184](04_Agenda_Contactos.cs#L184) | Toma esta rama si `if (opcion == 4)` se cumple. |
| [186](04_Agenda_Contactos.cs#L186) | Ejecuta `eliminar()` con los valores disponibles en este punto. |
| [188](04_Agenda_Contactos.cs#L188) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [191](04_Agenda_Contactos.cs#L191) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [193](04_Agenda_Contactos.cs#L193) | Muestra sin cambiar de línea `"Opcion invalida.\n"`. |
| [196](04_Agenda_Contactos.cs#L196) | Repite el bloque mientras `opcion != 0` se cumple. |
| [197](04_Agenda_Contactos.cs#L197) | Termina aquí la función y devuelve `0`. |

Líneas [200–209](04_Agenda_Contactos.cs#L200): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="04-agenda-contactos-l210"></a>

| Línea | Qué hace |
|---:|---|
| [210](04_Agenda_Contactos.cs#L210) | Al llamar a `DescartarLinea`, evalúa `Console.ReadLine()`. |

<a id="04-agenda-contactos-l211"></a>

| Línea | Qué hace |
|---:|---|
| [211](04_Agenda_Contactos.cs#L211) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [213](04_Agenda_Contactos.cs#L213) | Intenta la operación que puede fallar. |
| [214](04_Agenda_Contactos.cs#L214) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="04-agenda-contactos-l216"></a>

| Línea | Qué hace |
|---:|---|
| [216](04_Agenda_Contactos.cs#L216) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [218](04_Agenda_Contactos.cs#L218) | Intenta la operación que puede fallar. |
| [219](04_Agenda_Contactos.cs#L219) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
