# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [02_Tres_Intentos_Login.py](02_Tres_Intentos_Login.py)

POSIBILIDAD 02: Tres oportunidades de inicio de sesion Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Pide credenciales hasta 3 veces; si falla las tres, el programa finaliza.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/02_Tres_Intentos_Login/02_Tres_Intentos_Login.cpp).

**Prueba:** comparación con C++. Entrada: `otro ↵ clave ↵ demo ↵ prueba ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000`.

Líneas [1–11](02_Tres_Intentos_Login.py#L1): `# POSIBILIDAD 02: Tres oportunidades de inicio de sesion Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Pide credenciales hasta 3 veces; si falla las tres, el programa finaliza.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 1](../../../AccMashEtapa6.py#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

Líneas [12–81](02_Tres_Intentos_Login.py#L12): `def main():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 12](../../../AccMashEtapa6.py#L12); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l12).

<a id="02-tres-intentos-login-l82"></a>

| Línea | Qué hace |
|---:|---|
| [82](02_Tres_Intentos_Login.py#L82) | Define `validarUsuario` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [83](02_Tres_Intentos_Login.py#L83) | Las asignaciones actualizan `perfilActivo, usuarioActivo` del módulo y no crean otra variable local. |
| [84](02_Tres_Intentos_Login.py#L84) | Guarda `""` en `Usuario`. |
| [85](02_Tres_Intentos_Login.py#L85) | Guarda `""` en `Clave`. |
| [86](02_Tres_Intentos_Login.py#L86) | Guarda `""` en `usuarioGuardado`. |
| [87](02_Tres_Intentos_Login.py#L87) | Guarda `""` en `claveGuardada`. |
| [88](02_Tres_Intentos_Login.py#L88) | Guarda `""` en `perfilGuardado`. |
| [89](02_Tres_Intentos_Login.py#L89) | Recorre `intento in range(1, 3 + 1)`; el límite final de `range` queda fuera del recorrido. |
| [90](02_Tres_Intentos_Login.py#L90) | Imprime `f"\nIntento {intento} de 3"`. |
| [91](02_Tres_Intentos_Login.py#L91) | Muestra sin cambiar de línea `"Introduzca su Usuario: "`. |
| [92](02_Tres_Intentos_Login.py#L92) | Lee una línea completa para `Usuario`. |
| [93](02_Tres_Intentos_Login.py#L93) | Muestra sin cambiar de línea `"Introduzca su Clave: "`. |
| [94](02_Tres_Intentos_Login.py#L94) | Lee una línea completa para `Clave`. |
| [95](02_Tres_Intentos_Login.py#L95) | Guarda `abrir_r("usuarios.txt")` en `archivo`. |
| [96](02_Tres_Intentos_Login.py#L96) | Toma esta rama si `archivo is None` se cumple. |
| [97](02_Tres_Intentos_Login.py#L97) | Imprime `"Error al abrir usuarios.txt"`. |
| [98](02_Tres_Intentos_Login.py#L98) | Termina aquí la función y devuelve `False`. |
| [100](02_Tres_Intentos_Login.py#L100) | Repite el bloque mientras `True` se cumple. |
| [101](02_Tres_Intentos_Login.py#L101) | Lee una línea completa para `lineaLeida1`. |
| [102](02_Tres_Intentos_Login.py#L102) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [103](02_Tres_Intentos_Login.py#L103) | Guarda `lineaLeida1` en `usuarioGuardado`. |
| [104](02_Tres_Intentos_Login.py#L104) | Toma esta rama si `lineaLeida1 is None` se cumple. |
| [105](02_Tres_Intentos_Login.py#L105) | Sale del ciclo o de la alternativa actual. |
| [106](02_Tres_Intentos_Login.py#L106) | Toma esta rama si `usuarioGuardado != ""` se cumple. |
| [107](02_Tres_Intentos_Login.py#L107) | Lee una línea completa para `lineaLeida2`. |
| [108](02_Tres_Intentos_Login.py#L108) | Toma esta rama si `lineaLeida2 is not None` se cumple. |
| [109](02_Tres_Intentos_Login.py#L109) | Guarda `lineaLeida2` en `claveGuardada`. |
| [110](02_Tres_Intentos_Login.py#L110) | Toma esta rama si `lineaLeida2 is None` se cumple. |
| [111](02_Tres_Intentos_Login.py#L111) | Sale del ciclo o de la alternativa actual. |
| [112](02_Tres_Intentos_Login.py#L112) | Lee una línea completa para `lineaLeida3`. |
| [113](02_Tres_Intentos_Login.py#L113) | Toma esta rama si `lineaLeida3 is not None` se cumple. |
| [114](02_Tres_Intentos_Login.py#L114) | Guarda `lineaLeida3` en `perfilGuardado`. |
| [115](02_Tres_Intentos_Login.py#L115) | Toma esta rama si `lineaLeida3 is None` se cumple. |
| [116](02_Tres_Intentos_Login.py#L116) | Guarda `""` en `perfilGuardado`. |
| [117](02_Tres_Intentos_Login.py#L117) | Toma esta rama si `perfilGuardado == ""` se cumple. |
| [118](02_Tres_Intentos_Login.py#L118) | Guarda `"Vendedor"` en `perfilGuardado`. |
| [119](02_Tres_Intentos_Login.py#L119) | Toma esta rama si `Usuario == usuarioGuardado) and (Clave == claveGuardada` se cumple. |
| [120](02_Tres_Intentos_Login.py#L120) | Guarda `usuarioGuardado` en `usuarioActivo`. |
| [121](02_Tres_Intentos_Login.py#L121) | Guarda `perfilGuardado` en `perfilActivo`. |
| [122](02_Tres_Intentos_Login.py#L122) | Toma esta rama si `archivo is not None` se cumple. |
| [123](02_Tres_Intentos_Login.py#L123) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [124](02_Tres_Intentos_Login.py#L124) | Imprime `"\nAcceso exitoso."`. |
| [125](02_Tres_Intentos_Login.py#L125) | Termina aquí la función y devuelve `True`. |
| [126](02_Tres_Intentos_Login.py#L126) | Toma esta rama si `archivo is not None` se cumple. |
| [127](02_Tres_Intentos_Login.py#L127) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |
| [128](02_Tres_Intentos_Login.py#L128) | Imprime `"Usuario o clave incorrectos."`. |
| [129](02_Tres_Intentos_Login.py#L129) | Toma esta rama si `intento < 3` se cumple. |
| [130](02_Tres_Intentos_Login.py#L130) | Imprime `f"Intentos disponibles: {(3 - intento)}"`. |
| [131](02_Tres_Intentos_Login.py#L131) | Imprime `"\nHa agotado los 3 intentos. Acceso bloqueado."`. |
| [132](02_Tres_Intentos_Login.py#L132) | Imprime `"El programa finalizara."`. |
| [133](02_Tres_Intentos_Login.py#L133) | Termina aquí la función y devuelve `False`. |

Líneas [135–187](02_Tres_Intentos_Login.py#L135): `def cargarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 133](../../../AccMashEtapa6.py#L133); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l133).

<a id="02-tres-intentos-login-l188"></a>

| Línea | Qué hace |
|---:|---|
| [188](02_Tres_Intentos_Login.py#L188) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [189](02_Tres_Intentos_Login.py#L189) | Imprime `"==============================================================="`. |
| [190](02_Tres_Intentos_Login.py#L190) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [191](02_Tres_Intentos_Login.py#L191) | Imprime `"                     Tu perfumeria preferida"`. |
| [192](02_Tres_Intentos_Login.py#L192) | Imprime `"==============================================================="`. |

Líneas [194–203](02_Tres_Intentos_Login.py#L194): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../../../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l192).

<a id="02-tres-intentos-login-l204"></a>

| Línea | Qué hace |
|---:|---|
| [204](02_Tres_Intentos_Login.py#L204) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [205](02_Tres_Intentos_Login.py#L205) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [206](02_Tres_Intentos_Login.py#L206) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [207](02_Tres_Intentos_Login.py#L207) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="02-tres-intentos-login-l209"></a>

| Línea | Qué hace |
|---:|---|
| [209](02_Tres_Intentos_Login.py#L209) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [210](02_Tres_Intentos_Login.py#L210) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [211](02_Tres_Intentos_Login.py#L211) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [212](02_Tres_Intentos_Login.py#L212) | Termina aquí la función y devuelve `0`. |

<a id="02-tres-intentos-login-l214"></a>

| Línea | Qué hace |
|---:|---|
| [214](02_Tres_Intentos_Login.py#L214) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [215](02_Tres_Intentos_Login.py#L215) | Guarda `0.0` en `itbis`. |
| [216](02_Tres_Intentos_Login.py#L216) | Guarda `subtotal * 0.18` en `itbis`. |
| [217](02_Tres_Intentos_Login.py#L217) | Termina aquí la función y devuelve `itbis`. |

<a id="02-tres-intentos-login-l219"></a>

| Línea | Qué hace |
|---:|---|
| [219](02_Tres_Intentos_Login.py#L219) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [220](02_Tres_Intentos_Login.py#L220) | Guarda `0` en `subtotal`. |
| [221](02_Tres_Intentos_Login.py#L221) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [222](02_Tres_Intentos_Login.py#L222) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [223](02_Tres_Intentos_Login.py#L223) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="02-tres-intentos-login-l225"></a>

| Línea | Qué hace |
|---:|---|
| [225](02_Tres_Intentos_Login.py#L225) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [226](02_Tres_Intentos_Login.py#L226) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [228–252](02_Tres_Intentos_Login.py#L228): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../../../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l226).

Líneas [253–286](02_Tres_Intentos_Login.py#L253): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 251](../../../AccMashEtapa6.py#L251); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l251).

Líneas [287–328](02_Tres_Intentos_Login.py#L287): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../../../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l285).

Líneas [329–381](02_Tres_Intentos_Login.py#L329): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 327](../../../AccMashEtapa6.py#L327); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l327).

Líneas [382–400](02_Tres_Intentos_Login.py#L382): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 380](../../../AccMashEtapa6.py#L380); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l380).

Líneas [401–407](02_Tres_Intentos_Login.py#L401): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [408–415](02_Tres_Intentos_Login.py#L408): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [416–425](02_Tres_Intentos_Login.py#L416): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="02-tres-intentos-login-l426"></a>

| Línea | Qué hace |
|---:|---|
| [426](02_Tres_Intentos_Login.py#L426) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [427](02_Tres_Intentos_Login.py#L427) | Guarda `leer_caracter()` en `inicial`. |
| [428](02_Tres_Intentos_Login.py#L428) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [429](02_Tres_Intentos_Login.py#L429) | Termina aquí la función y devuelve `""`. |
| [430](02_Tres_Intentos_Login.py#L430) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="02-tres-intentos-login-l432"></a>

| Línea | Qué hace |
|---:|---|
| [432](02_Tres_Intentos_Login.py#L432) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [433](02_Tres_Intentos_Login.py#L433) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="02-tres-intentos-login-l435"></a>

| Línea | Qué hace |
|---:|---|
| [435](02_Tres_Intentos_Login.py#L435) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [436](02_Tres_Intentos_Login.py#L436) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [437](02_Tres_Intentos_Login.py#L437) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [439–453](02_Tres_Intentos_Login.py#L439): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="02-tres-intentos-login-l454"></a>

| Línea | Qué hace |
|---:|---|
| [454](02_Tres_Intentos_Login.py#L454) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [455](02_Tres_Intentos_Login.py#L455) | Intenta la operación que puede fallar. |
| [456](02_Tres_Intentos_Login.py#L456) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [457](02_Tres_Intentos_Login.py#L457) | Define qué ocurre en la ruta `except OSError`. |
| [458](02_Tres_Intentos_Login.py#L458) | Termina aquí la función y devuelve `None`. |

<a id="02-tres-intentos-login-l460"></a>

| Línea | Qué hace |
|---:|---|
| [460](02_Tres_Intentos_Login.py#L460) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [461](02_Tres_Intentos_Login.py#L461) | Intenta la operación que puede fallar. |
| [462](02_Tres_Intentos_Login.py#L462) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [463](02_Tres_Intentos_Login.py#L463) | Define qué ocurre en la ruta `except OSError`. |
| [464](02_Tres_Intentos_Login.py#L464) | Termina aquí la función y devuelve `None`. |

<a id="02-tres-intentos-login-l466"></a>

| Línea | Qué hace |
|---:|---|
| [466](02_Tres_Intentos_Login.py#L466) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [467](02_Tres_Intentos_Login.py#L467) | Intenta la operación que puede fallar. |
| [468](02_Tres_Intentos_Login.py#L468) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [469](02_Tres_Intentos_Login.py#L469) | Define qué ocurre en la ruta `except OSError`. |
| [470](02_Tres_Intentos_Login.py#L470) | Termina aquí la función y devuelve `None`. |

<a id="02-tres-intentos-login-l472"></a>

| Línea | Qué hace |
|---:|---|
| [472](02_Tres_Intentos_Login.py#L472) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [473](02_Tres_Intentos_Login.py#L473) | Ejecuta el programa principal y entrega su código de salida al sistema. |
