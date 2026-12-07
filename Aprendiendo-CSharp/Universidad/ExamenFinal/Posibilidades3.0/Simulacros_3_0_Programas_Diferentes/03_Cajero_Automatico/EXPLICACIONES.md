# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [03_Cajero_Automatico.cs](03_Cajero_Automatico.cs)

SIMULACRO 03 - CAJERO AUTOMATICO Programa distinto: inicio de sesion, saldo, depositos, retiros y transferencias. Practica: funciones, struct, arreglos, while, switch, fstream. Solo simulacion escolar: no guardar contrasenas reales en texto plano.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/03_Cajero_Automatico/03_Cajero_Automatico.cpp).

**Prueba:** comparación con C++. Entrada: `demo prueba 1 2 100 3 25 4 sol 50 0`.

<a id="03-cajero-automatico-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](03_Cajero_Automatico.cs#L2) | Habilita los tipos de `System`. |
| [3](03_Cajero_Automatico.cs#L3) | Habilita los tipos de `System.IO`. |
| [4](03_Cajero_Automatico.cs#L4) | Habilita los tipos de `System.Linq`. |
| [6](03_Cajero_Automatico.cs#L6) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |
| [8](03_Cajero_Automatico.cs#L8) | Define `class Cuenta`: agrupa los datos o comportamientos que se usarán juntos. |
| [10](03_Cajero_Automatico.cs#L10) | Guarda `""` en `usuario`. |
| [11](03_Cajero_Automatico.cs#L11) | Guarda `""` en `clave`. |
| [12](03_Cajero_Automatico.cs#L12) | Guarda `0` en `saldo`. |
| [15](03_Cajero_Automatico.cs#L15) | Guarda `20` en `MAX`. |
| [16](03_Cajero_Automatico.cs#L16) | Guarda `Enumerable.Range(0, MAX).Select(_ => new Cuenta()).ToArray()` en `cuentas`. |
| [17](03_Cajero_Automatico.cs#L17) | Guarda `0` en `cantidad`. |

<a id="03-cajero-automatico-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](03_Cajero_Automatico.cs#L19) | Define `cargar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [21](03_Cajero_Automatico.cs#L21) | Guarda `Abrir_r("cuentas.txt")` en `archivo`. |
| [22](03_Cajero_Automatico.cs#L22) | Toma esta rama si `archivo == null` se cumple. |
| [25](03_Cajero_Automatico.cs#L25) | Guarda `"ana"` en `cuentas[0].usuario`. |
| [26](03_Cajero_Automatico.cs#L26) | Guarda `"1111"` en `cuentas[0].clave`. |
| [27](03_Cajero_Automatico.cs#L27) | Guarda `10000` en `cuentas[0].saldo`. |
| [28](03_Cajero_Automatico.cs#L28) | Guarda `"luis"` en `cuentas[1].usuario`. |
| [29](03_Cajero_Automatico.cs#L29) | Guarda `"2222"` en `cuentas[1].clave`. |
| [30](03_Cajero_Automatico.cs#L30) | Guarda `5000` en `cuentas[1].saldo`. |
| [31](03_Cajero_Automatico.cs#L31) | Guarda `2` en `cantidad`. |
| [32](03_Cajero_Automatico.cs#L32) | Termina aquí la función. |
| [34](03_Cajero_Automatico.cs#L34) | Repite el bloque mientras `true` se cumple. |
| [36](03_Cajero_Automatico.cs#L36) | Guarda `cantidad < MAX` en `condicion2`. |
| [37](03_Cajero_Automatico.cs#L37) | Toma esta rama si `condicion2` se cumple. |
| [39](03_Cajero_Automatico.cs#L39) | Guarda `archivo?.ReadLine()` en `lineaLeida1`. |
| [40](03_Cajero_Automatico.cs#L40) | Toma esta rama si `lineaLeida1 != null` se cumple. |
| [42](03_Cajero_Automatico.cs#L42) | Guarda `lineaLeida1` en `cuentas[cantidad].usuario`. |
| [44](03_Cajero_Automatico.cs#L44) | Guarda `lineaLeida1 != null` en `condicion2`. |
| [46](03_Cajero_Automatico.cs#L46) | Toma esta rama si `!(condicion2)` se cumple. |
| [48](03_Cajero_Automatico.cs#L48) | Sale del ciclo o de la alternativa actual. |
| [50](03_Cajero_Automatico.cs#L50) | Toma esta rama si `cuentas[cantidad].usuario == ""` se cumple. |
| [52](03_Cajero_Automatico.cs#L52) | Pasa a la siguiente vuelta sin ejecutar el resto del cuerpo. |
| [54](03_Cajero_Automatico.cs#L54) | Guarda `archivo?.ReadLine()` en `lineaLeida3`. |
| [55](03_Cajero_Automatico.cs#L55) | Toma esta rama si `lineaLeida3 != null` se cumple. |
| [57](03_Cajero_Automatico.cs#L57) | Guarda `lineaLeida3` en `cuentas[cantidad].clave`. |
| [59](03_Cajero_Automatico.cs#L59) | Toma esta rama si `lineaLeida3 == null` se cumple. |
| [61](03_Cajero_Automatico.cs#L61) | Sale del ciclo o de la alternativa actual. |
| [63](03_Cajero_Automatico.cs#L63) | Guarda `true` en `datoValido4`. |
| [64](03_Cajero_Automatico.cs#L64) | Intenta la operación que puede fallar. |
| [66](03_Cajero_Automatico.cs#L66) | Guarda `double.Parse(PalabraArchivo(archivo))` en `cuentas[cantidad].saldo`. |
| [68](03_Cajero_Automatico.cs#L68) | Define qué ocurre en la ruta `catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)`. |
| [70](03_Cajero_Automatico.cs#L70) | Guarda `false` en `datoValido4`. |
| [72](03_Cajero_Automatico.cs#L72) | Toma esta rama si `!(datoValido4)` se cumple. |
| [74](03_Cajero_Automatico.cs#L74) | Sale del ciclo o de la alternativa actual. |
| [76](03_Cajero_Automatico.cs#L76) | Ejecuta `archivo?.ReadLine()` con los valores disponibles en este punto. |
| [77](03_Cajero_Automatico.cs#L77) | Incrementa `cantidad` en una unidad. |
| [79](03_Cajero_Automatico.cs#L79) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="03-cajero-automatico-l82"></a>

| Línea | Qué hace |
|---:|---|
| [82](03_Cajero_Automatico.cs#L82) | Define `guardar` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [84](03_Cajero_Automatico.cs#L84) | Guarda `Abrir_w("cuentas.txt")` en `archivo`. |
| [85](03_Cajero_Automatico.cs#L85) | Toma esta rama si `archivo == null` se cumple. |
| [87](03_Cajero_Automatico.cs#L87) | Muestra sin cambiar de línea `"No se pudo guardar cuentas.txt\n"`. |
| [88](03_Cajero_Automatico.cs#L88) | Termina aquí la función. |
| [90](03_Cajero_Automatico.cs#L90) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [92](03_Cajero_Automatico.cs#L92) | Ejecuta `archivo!.Write($"{cuentas[i].usuario}\n{cuentas[i].clave}\n{cuentas[i].saldo:g6}\n")` con los valores disponibles en este punto. |
| [94](03_Cajero_Automatico.cs#L94) | Ejecuta `archivo?.Dispose()` con los valores disponibles en este punto. |

<a id="03-cajero-automatico-l97"></a>

| Línea | Qué hace |
|---:|---|
| [97](03_Cajero_Automatico.cs#L97) | Define `iniciarSesion` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [99](03_Cajero_Automatico.cs#L99) | Guarda `""` en `usuario`. |
| [100](03_Cajero_Automatico.cs#L100) | Guarda `""` en `clave`. |
| [101](03_Cajero_Automatico.cs#L101) | Controla el índice con inicialización, condición de continuación y actualización: `int intento = 1; intento <= 3; intento++`. |
| [103](03_Cajero_Automatico.cs#L103) | Muestra sin cambiar de línea `"Usuario: "`. |
| [104](03_Cajero_Automatico.cs#L104) | Lee el siguiente dato para `usuario`. |
| [105](03_Cajero_Automatico.cs#L105) | Muestra sin cambiar de línea `"Clave: "`. |
| [106](03_Cajero_Automatico.cs#L106) | Lee el siguiente dato para `clave`. |
| [107](03_Cajero_Automatico.cs#L107) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < cantidad; i++`. |
| [109](03_Cajero_Automatico.cs#L109) | Toma esta rama si `(cuentas[i].usuario == usuario) && (cuentas[i].clave == clave)` se cumple. |
| [111](03_Cajero_Automatico.cs#L111) | Termina aquí la función y devuelve `i`. |
| [114](03_Cajero_Automatico.cs#L114) | Muestra sin cambiar de línea `$"Datos incorrectos. Intento {intento} de 3.\n"`. |
| [116](03_Cajero_Automatico.cs#L116) | Termina aquí la función y devuelve `-1`. |

<a id="03-cajero-automatico-l119"></a>

| Línea | Qué hace |
|---:|---|
| [119](03_Cajero_Automatico.cs#L119) | Define `depositar` con los parámetros `int i`. El cuerpo se ejecuta al invocarla. |
| [121](03_Cajero_Automatico.cs#L121) | Guarda `0` en `monto`. |
| [122](03_Cajero_Automatico.cs#L122) | Muestra sin cambiar de línea `"Monto a depositar: "`. |
| [123](03_Cajero_Automatico.cs#L123) | Lee el siguiente dato y lo convierte a número para `monto`. |
| [124](03_Cajero_Automatico.cs#L124) | Toma esta rama si `monto <= 0` se cumple. |
| [126](03_Cajero_Automatico.cs#L126) | Muestra sin cambiar de línea `"Monto invalido.\n"`. |
| [127](03_Cajero_Automatico.cs#L127) | Termina aquí la función. |
| [129](03_Cajero_Automatico.cs#L129) | Añade al valor anterior de `cuentas[i].saldo` la expresión `monto`. |
| [130](03_Cajero_Automatico.cs#L130) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [131](03_Cajero_Automatico.cs#L131) | Muestra sin cambiar de línea `"Deposito realizado.\n"`. |

<a id="03-cajero-automatico-l134"></a>

| Línea | Qué hace |
|---:|---|
| [134](03_Cajero_Automatico.cs#L134) | Define `retirar` con los parámetros `int i`. El cuerpo se ejecuta al invocarla. |
| [136](03_Cajero_Automatico.cs#L136) | Guarda `0` en `monto`. |
| [137](03_Cajero_Automatico.cs#L137) | Muestra sin cambiar de línea `"Monto a retirar: "`. |
| [138](03_Cajero_Automatico.cs#L138) | Lee el siguiente dato y lo convierte a número para `monto`. |
| [139](03_Cajero_Automatico.cs#L139) | Toma esta rama si `(monto <= 0) \|\| (monto > cuentas[i].saldo)` se cumple. |
| [141](03_Cajero_Automatico.cs#L141) | Muestra sin cambiar de línea `"Monto invalido o saldo insuficiente.\n"`. |
| [142](03_Cajero_Automatico.cs#L142) | Termina aquí la función. |
| [144](03_Cajero_Automatico.cs#L144) | Resta del valor anterior de `cuentas[i].saldo` la expresión `monto`. |
| [145](03_Cajero_Automatico.cs#L145) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [146](03_Cajero_Automatico.cs#L146) | Muestra sin cambiar de línea `"Retiro realizado.\n"`. |

<a id="03-cajero-automatico-l149"></a>

| Línea | Qué hace |
|---:|---|
| [149](03_Cajero_Automatico.cs#L149) | Define `transferir` con los parámetros `int i`. El cuerpo se ejecuta al invocarla. |
| [151](03_Cajero_Automatico.cs#L151) | Guarda `""` en `destinatario`. |
| [152](03_Cajero_Automatico.cs#L152) | Guarda `0` en `monto`. |
| [153](03_Cajero_Automatico.cs#L153) | Guarda `-1` en `destino`. |
| [154](03_Cajero_Automatico.cs#L154) | Muestra sin cambiar de línea `"Usuario destinatario: "`. |
| [155](03_Cajero_Automatico.cs#L155) | Lee el siguiente dato para `destinatario`. |
| [156](03_Cajero_Automatico.cs#L156) | Controla el índice con inicialización, condición de continuación y actualización: `int j = 0; j < cantidad; j++`. |
| [158](03_Cajero_Automatico.cs#L158) | Toma esta rama si `cuentas[j].usuario == destinatario` se cumple. |
| [160](03_Cajero_Automatico.cs#L160) | Guarda `j` en `destino`. |
| [163](03_Cajero_Automatico.cs#L163) | Toma esta rama si `(destino == -1) \|\| (destino == i)` se cumple. |
| [165](03_Cajero_Automatico.cs#L165) | Muestra sin cambiar de línea `"Destinatario invalido.\n"`. |
| [166](03_Cajero_Automatico.cs#L166) | Termina aquí la función. |
| [168](03_Cajero_Automatico.cs#L168) | Muestra sin cambiar de línea `"Monto: "`. |
| [169](03_Cajero_Automatico.cs#L169) | Lee el siguiente dato y lo convierte a número para `monto`. |
| [170](03_Cajero_Automatico.cs#L170) | Toma esta rama si `(monto <= 0) \|\| (monto > cuentas[i].saldo)` se cumple. |
| [172](03_Cajero_Automatico.cs#L172) | Muestra sin cambiar de línea `"Saldo insuficiente o monto invalido.\n"`. |
| [173](03_Cajero_Automatico.cs#L173) | Termina aquí la función. |
| [175](03_Cajero_Automatico.cs#L175) | Resta del valor anterior de `cuentas[i].saldo` la expresión `monto`. |
| [176](03_Cajero_Automatico.cs#L176) | Añade al valor anterior de `cuentas[destino].saldo` la expresión `monto`. |
| [177](03_Cajero_Automatico.cs#L177) | Ejecuta `guardar()` con los valores disponibles en este punto. |
| [178](03_Cajero_Automatico.cs#L178) | Muestra sin cambiar de línea `"Transferencia realizada.\n"`. |

<a id="03-cajero-automatico-l181"></a>

| Línea | Qué hace |
|---:|---|
| [181](03_Cajero_Automatico.cs#L181) | Define `Main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [183](03_Cajero_Automatico.cs#L183) | Fija el punto como separador decimal en la lectura y la impresión. |
| [184](03_Cajero_Automatico.cs#L184) | Ejecuta `cargar()` con los valores disponibles en este punto. |
| [185](03_Cajero_Automatico.cs#L185) | Toma esta rama si `cantidad == 0` se cumple. |
| [187](03_Cajero_Automatico.cs#L187) | Muestra sin cambiar de línea `"No hay cuentas registradas.\n"`. |
| [188](03_Cajero_Automatico.cs#L188) | Termina aquí la función y devuelve `0`. |
| [190](03_Cajero_Automatico.cs#L190) | Guarda `iniciarSesion()` en `i`. |
| [191](03_Cajero_Automatico.cs#L191) | Toma esta rama si `i == -1` se cumple. |
| [193](03_Cajero_Automatico.cs#L193) | Muestra sin cambiar de línea `"Acceso bloqueado.\n"`. |
| [194](03_Cajero_Automatico.cs#L194) | Termina aquí la función y devuelve `0`. |
| [196](03_Cajero_Automatico.cs#L196) | Guarda `0` en `opcion`. |
| [197](03_Cajero_Automatico.cs#L197) | Entra al cuerpo una primera vez; comprueba la condición después de ejecutarlo. |
| [199](03_Cajero_Automatico.cs#L199) | Muestra sin cambiar de línea `$"\n=== CAJERO: {cuentas[i].usuario} ===\n1. Ver saldo\n2. Depositar\n3. Retirar\n4. Transferir\n0. Salir…`. |
| [200](03_Cajero_Automatico.cs#L200) | Lee el siguiente dato y lo convierte a número para `opcion`. |
| [201](03_Cajero_Automatico.cs#L201) | Toma esta rama si `opcion == 1` se cumple. |
| [203](03_Cajero_Automatico.cs#L203) | Imprime `$"Saldo: RD$ {cuentas[i].saldo:F2}"`. |
| [205](03_Cajero_Automatico.cs#L205) | Toma esta rama si `if (opcion == 2)` se cumple. |
| [207](03_Cajero_Automatico.cs#L207) | Ejecuta `depositar(i)` con los valores disponibles en este punto. |
| [209](03_Cajero_Automatico.cs#L209) | Toma esta rama si `if (opcion == 3)` se cumple. |
| [211](03_Cajero_Automatico.cs#L211) | Ejecuta `retirar(i)` con los valores disponibles en este punto. |
| [213](03_Cajero_Automatico.cs#L213) | Toma esta rama si `if (opcion == 4)` se cumple. |
| [215](03_Cajero_Automatico.cs#L215) | Ejecuta `transferir(i)` con los valores disponibles en este punto. |
| [217](03_Cajero_Automatico.cs#L217) | Toma esta rama si `if (opcion == 0)` se cumple. |
| [219](03_Cajero_Automatico.cs#L219) | Muestra sin cambiar de línea `"Sesion terminada.\n"`. |
| [221](03_Cajero_Automatico.cs#L221) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [223](03_Cajero_Automatico.cs#L223) | Muestra sin cambiar de línea `"Opcion incorrecta.\n"`. |
| [226](03_Cajero_Automatico.cs#L226) | Repite el bloque mientras `opcion != 0` se cumple. |
| [227](03_Cajero_Automatico.cs#L227) | Termina aquí la función y devuelve `0`. |

Líneas [230–239](03_Cajero_Automatico.cs#L230): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

Líneas [240–249](03_Cajero_Automatico.cs#L240): `static string PalabraArchivo(StreamReader? archivo)`. Las instrucciones se repiten en [AccMashEtapa6.cs, desde la línea 542](../../../AccMashEtapa6.cs#L542); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l542).

<a id="03-cajero-automatico-l250"></a>

| Línea | Qué hace |
|---:|---|
| [250](03_Cajero_Automatico.cs#L250) | Define `Abrir_r` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [252](03_Cajero_Automatico.cs#L252) | Intenta la operación que puede fallar. |
| [253](03_Cajero_Automatico.cs#L253) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |

<a id="03-cajero-automatico-l255"></a>

| Línea | Qué hace |
|---:|---|
| [255](03_Cajero_Automatico.cs#L255) | Define `Abrir_w` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [257](03_Cajero_Automatico.cs#L257) | Intenta la operación que puede fallar. |
| [258](03_Cajero_Automatico.cs#L258) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
