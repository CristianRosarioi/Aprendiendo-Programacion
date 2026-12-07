# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [AccMashEtapa6.py](AccMashEtapa6.py)

Sigue validarUsuario, cargarMenu, mostrarNegocio, mostrarMenu, obtenerPerfume en el programa y observa la salida «Usuario».
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/00_Base_Etapa6_Original/AccMashEtapa6.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba ↵ 3 1 0 2 0 ↵ Ana Ruiz ↵ 000`.

Líneas [1–11](AccMashEtapa6.py#L1): `# Sigue validarUsuario, cargarMenu, mostrarNegocio, mostrarMenu, obtenerPerfume en el programa y observa la salida «Usuario».`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 1](../../../AccMashEtapa6.py#L1); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l1).

Líneas [12–81](AccMashEtapa6.py#L12): `def main():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 12](../../../AccMashEtapa6.py#L12); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l12).

Líneas [82–132](AccMashEtapa6.py#L82): `def validarUsuario():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 82](../../../AccMashEtapa6.py#L82); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l82).

Líneas [133–185](AccMashEtapa6.py#L133): `def cargarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 133](../../../AccMashEtapa6.py#L133); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l133).

<a id="accmashetapa6-l186"></a>

| Línea | Qué hace |
|---:|---|
| [186](AccMashEtapa6.py#L186) | Define `mostrarNegocio` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [187](AccMashEtapa6.py#L187) | Imprime `"==============================================================="`. |
| [188](AccMashEtapa6.py#L188) | Imprime `"                       ACCESORIOS MASHIAJ"`. |
| [189](AccMashEtapa6.py#L189) | Imprime `"                     Tu perfumeria preferida"`. |
| [190](AccMashEtapa6.py#L190) | Imprime `"==============================================================="`. |

Líneas [192–201](AccMashEtapa6.py#L192): `def mostrarMenu():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 192](../../../AccMashEtapa6.py#L192); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l192).

<a id="accmashetapa6-l202"></a>

| Línea | Qué hace |
|---:|---|
| [202](AccMashEtapa6.py#L202) | Define `obtenerPerfume` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [203](AccMashEtapa6.py#L203) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [204](AccMashEtapa6.py#L204) | Termina aquí la función y devuelve `nombresPerfumes[opcion - 1]`. |
| [205](AccMashEtapa6.py#L205) | Termina aquí la función y devuelve `"Perfume no encontrado"`. |

<a id="accmashetapa6-l207"></a>

| Línea | Qué hace |
|---:|---|
| [207](AccMashEtapa6.py#L207) | Define `obtenerPrecio` con los parámetros `opcion`. El cuerpo se ejecuta al invocarla. |
| [208](AccMashEtapa6.py#L208) | Toma esta rama si `opcion >= 1) and (opcion <= totalProductos` se cumple. |
| [209](AccMashEtapa6.py#L209) | Termina aquí la función y devuelve `preciosPerfumes[opcion - 1]`. |
| [210](AccMashEtapa6.py#L210) | Termina aquí la función y devuelve `0`. |

<a id="accmashetapa6-l212"></a>

| Línea | Qué hace |
|---:|---|
| [212](AccMashEtapa6.py#L212) | Define `calcularITBIS` con los parámetros `subtotal`. El cuerpo se ejecuta al invocarla. |
| [213](AccMashEtapa6.py#L213) | Guarda `0.0` en `itbis`. |
| [214](AccMashEtapa6.py#L214) | Guarda `subtotal * 0.18` en `itbis`. |
| [215](AccMashEtapa6.py#L215) | Termina aquí la función y devuelve `itbis`. |

<a id="accmashetapa6-l217"></a>

| Línea | Qué hace |
|---:|---|
| [217](AccMashEtapa6.py#L217) | Define `calcularTotalVenta` con los parámetros `cantidades`. El cuerpo se ejecuta al invocarla. |
| [218](AccMashEtapa6.py#L218) | Guarda `0` en `subtotal`. |
| [219](AccMashEtapa6.py#L219) | Recorre `i in range(0, totalProductos)`; el límite final de `range` queda fuera del recorrido. |
| [220](AccMashEtapa6.py#L220) | Añade al valor anterior de `subtotal` la expresión `cantidades[i] * obtenerPrecio(i + 1)`. |
| [221](AccMashEtapa6.py#L221) | Termina aquí la función y devuelve `subtotal + calcularITBIS(subtotal)`. |

<a id="accmashetapa6-l223"></a>

| Línea | Qué hace |
|---:|---|
| [223](AccMashEtapa6.py#L223) | Define `obtenerFecha` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [224](AccMashEtapa6.py#L224) | Termina aquí la función y devuelve `datetime.date.today().strftime("%d/%m/%Y")`. |

Líneas [226–250](AccMashEtapa6.py#L226): `def obtenerNumeroRecibo():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 226](../../../AccMashEtapa6.py#L226); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l226).

Líneas [251–284](AccMashEtapa6.py#L251): `def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 251](../../../AccMashEtapa6.py#L251); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l251).

Líneas [285–326](AccMashEtapa6.py#L285): `def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 285](../../../AccMashEtapa6.py#L285); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l285).

Líneas [327–379](AccMashEtapa6.py#L327): `def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 327](../../../AccMashEtapa6.py#L327); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l327).

Líneas [380–398](AccMashEtapa6.py#L380): `def guardarCliente(nombreCliente, telefonoCliente):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 380](../../../AccMashEtapa6.py#L380); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l380).

Líneas [399–405](AccMashEtapa6.py#L399): `def leer_caracter():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 399](../../../AccMashEtapa6.py#L399); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l399).

Líneas [406–413](AccMashEtapa6.py#L406): `def leer_letra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 406](../../../AccMashEtapa6.py#L406); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l406).

Líneas [414–423](AccMashEtapa6.py#L414): `def leer_palabra():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 414](../../../AccMashEtapa6.py#L414); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l414).

<a id="accmashetapa6-l424"></a>

| Línea | Qué hace |
|---:|---|
| [424](AccMashEtapa6.py#L424) | Define `leer_linea_consola` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [425](AccMashEtapa6.py#L425) | Guarda `leer_caracter()` en `inicial`. |
| [426](AccMashEtapa6.py#L426) | Toma esta rama si `inicial in ("", "\n")` se cumple. |
| [427](AccMashEtapa6.py#L427) | Termina aquí la función y devuelve `""`. |
| [428](AccMashEtapa6.py#L428) | Termina aquí la función y devuelve `inicial + sys.stdin.readline().rstrip("\n")`. |

<a id="accmashetapa6-l430"></a>

| Línea | Qué hace |
|---:|---|
| [430](AccMashEtapa6.py#L430) | Define `descartar_linea` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [431](AccMashEtapa6.py#L431) | Ejecuta `leer_linea_consola()` con los valores disponibles en este punto. |

<a id="accmashetapa6-l433"></a>

| Línea | Qué hace |
|---:|---|
| [433](AccMashEtapa6.py#L433) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [434](AccMashEtapa6.py#L434) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [435](AccMashEtapa6.py#L435) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

Líneas [437–451](AccMashEtapa6.py#L437): `def palabra_archivo(archivo):`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 437](../../../AccMashEtapa6.py#L437); [leer la explicación línea por línea](../../../EXPLICACIONES.md#accmashetapa6-l437).

<a id="accmashetapa6-l452"></a>

| Línea | Qué hace |
|---:|---|
| [452](AccMashEtapa6.py#L452) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [453](AccMashEtapa6.py#L453) | Intenta la operación que puede fallar. |
| [454](AccMashEtapa6.py#L454) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [455](AccMashEtapa6.py#L455) | Define qué ocurre en la ruta `except OSError`. |
| [456](AccMashEtapa6.py#L456) | Termina aquí la función y devuelve `None`. |

<a id="accmashetapa6-l458"></a>

| Línea | Qué hace |
|---:|---|
| [458](AccMashEtapa6.py#L458) | Define `abrir_w` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [459](AccMashEtapa6.py#L459) | Intenta la operación que puede fallar. |
| [460](AccMashEtapa6.py#L460) | Termina aquí la función y devuelve `open(nombre, "w", encoding="utf-8")`. |
| [461](AccMashEtapa6.py#L461) | Define qué ocurre en la ruta `except OSError`. |
| [462](AccMashEtapa6.py#L462) | Termina aquí la función y devuelve `None`. |

<a id="accmashetapa6-l464"></a>

| Línea | Qué hace |
|---:|---|
| [464](AccMashEtapa6.py#L464) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [465](AccMashEtapa6.py#L465) | Intenta la operación que puede fallar. |
| [466](AccMashEtapa6.py#L466) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [467](AccMashEtapa6.py#L467) | Define qué ocurre en la ruta `except OSError`. |
| [468](AccMashEtapa6.py#L468) | Termina aquí la función y devuelve `None`. |

<a id="accmashetapa6-l470"></a>

| Línea | Qué hace |
|---:|---|
| [470](AccMashEtapa6.py#L470) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [471](AccMashEtapa6.py#L471) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [GuardarUsuario.py](GuardarUsuario.py)

Sigue guardarUsuario en el programa y observa la salida «Introduzca su Usuario».
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/00_Base_Etapa6_Original/GuardarUsuario.cpp).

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

Líneas [68–74](GuardarUsuario.py#L68): `def leer_linea_consola():`. Las instrucciones se repiten en [AccMashEtapa6.py, desde la línea 424](AccMashEtapa6.py#L424); [leer la explicación línea por línea](EXPLICACIONES.md#accmashetapa6-l424).

<a id="guardarusuario-l75"></a>

| Línea | Qué hace |
|---:|---|
| [75](GuardarUsuario.py#L75) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [76](GuardarUsuario.py#L76) | Intenta la operación que puede fallar. |
| [77](GuardarUsuario.py#L77) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [78](GuardarUsuario.py#L78) | Define qué ocurre en la ruta `except OSError`. |
| [79](GuardarUsuario.py#L79) | Termina aquí la función y devuelve `None`. |

<a id="guardarusuario-l81"></a>

| Línea | Qué hace |
|---:|---|
| [81](GuardarUsuario.py#L81) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [82](GuardarUsuario.py#L82) | Ejecuta el programa principal y entrega su código de salida al sistema. |
