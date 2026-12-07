# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [ConsultarUsuario.py](ConsultarUsuario.py)

Sigue consultarUsuario en el programa y observa la salida «Introduzca su Usuario».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/EjercSabado21/ConsultarUsuario.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba`.

<a id="consultarusuario-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](ConsultarUsuario.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](ConsultarUsuario.py#L3) | Guarda `""` en `Usuario`. |
| [4](ConsultarUsuario.py#L4) | Guarda `""` en `Clave`. |
| [5](ConsultarUsuario.py#L5) | Muestra sin cambiar de línea `"\nIntroduzca su Usuario: "`. |
| [6](ConsultarUsuario.py#L6) | Lee una línea completa para `Usuario`. |
| [7](ConsultarUsuario.py#L7) | Muestra sin cambiar de línea `"Introduzca su Clave: "`. |
| [8](ConsultarUsuario.py#L8) | Lee una línea completa para `Clave`. |
| [10](ConsultarUsuario.py#L10) | Ejecuta `consultarUsuario(Usuario, Clave)` con los valores disponibles en este punto. |
| [11](ConsultarUsuario.py#L11) | Termina aquí la función y devuelve `0`. |

<a id="consultarusuario-l13"></a>

| Línea | Qué hace |
|---:|---|
| [13](ConsultarUsuario.py#L13) | Define `consultarUsuario` con los parámetros `Usuario, Clave`. El cuerpo se ejecuta al invocarla. |
| [15](ConsultarUsuario.py#L15) | Guarda `abrir_r("USUARIO.txt")` en `archivo`. |
| [16](ConsultarUsuario.py#L16) | Toma esta rama si `archivo is None` se cumple. |
| [17](ConsultarUsuario.py#L17) | Imprime `"Error al abrir el archivo USUARIO.txt"`. |
| [18](ConsultarUsuario.py#L18) | Termina aquí la función. |
| [19](ConsultarUsuario.py#L19) | Guarda `""` en `usuarioGuardado`. |
| [20](ConsultarUsuario.py#L20) | Guarda `""` en `claveGuardada`. |
| [21](ConsultarUsuario.py#L21) | Guarda `False` en `encontrado`. |
| [23](ConsultarUsuario.py#L23) | Repite el bloque mientras `True` se cumple. |
| [24](ConsultarUsuario.py#L24) | Lee una línea completa para `lineaLeida1`. |
| [25](ConsultarUsuario.py#L25) | Toma esta rama si `lineaLeida1 is not None` se cumple. |
| [26](ConsultarUsuario.py#L26) | Guarda `lineaLeida1` en `usuarioGuardado`. |
| [27](ConsultarUsuario.py#L27) | Toma esta rama si `lineaLeida1 is None` se cumple. |
| [28](ConsultarUsuario.py#L28) | Sale del ciclo o de la alternativa actual. |
| [30](ConsultarUsuario.py#L30) | Toma esta rama si `usuarioGuardado != ""` se cumple. |
| [32](ConsultarUsuario.py#L32) | Lee una línea completa para `lineaLeida2`. |
| [33](ConsultarUsuario.py#L33) | Toma esta rama si `lineaLeida2 is not None` se cumple. |
| [34](ConsultarUsuario.py#L34) | Guarda `lineaLeida2` en `claveGuardada`. |
| [35](ConsultarUsuario.py#L35) | Toma esta rama si `lineaLeida2 is None` se cumple. |
| [36](ConsultarUsuario.py#L36) | Sale del ciclo o de la alternativa actual. |
| [38](ConsultarUsuario.py#L38) | Toma esta rama si `Usuario == usuarioGuardado) and (Clave == claveGuardada` se cumple. |
| [39](ConsultarUsuario.py#L39) | Guarda `True` en `encontrado`. |
| [40](ConsultarUsuario.py#L40) | Sale del ciclo o de la alternativa actual. |
| [42](ConsultarUsuario.py#L42) | Toma esta rama si `encontrado` se cumple. |
| [43](ConsultarUsuario.py#L43) | Imprime `"\nSu acceso ha sido exitoso."`. |
| [44](ConsultarUsuario.py#L44) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [45](ConsultarUsuario.py#L45) | Imprime `"\nUsuario o clave incorrectos. Acceso denegado."`. |
| [47](ConsultarUsuario.py#L47) | Toma esta rama si `archivo is not None` se cumple. |
| [48](ConsultarUsuario.py#L48) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="consultarusuario-l50"></a>

| Línea | Qué hace |
|---:|---|
| [50](ConsultarUsuario.py#L50) | Define `leer_linea` con los parámetros `archivo`. El cuerpo se ejecuta al invocarla. |
| [51](ConsultarUsuario.py#L51) | Guarda `archivo.readline() if archivo is not None else ""` en `linea`. |
| [52](ConsultarUsuario.py#L52) | Termina aquí la función y devuelve `linea.rstrip("\n") if linea else None`. |

<a id="consultarusuario-l54"></a>

| Línea | Qué hace |
|---:|---|
| [54](ConsultarUsuario.py#L54) | Define `abrir_r` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [55](ConsultarUsuario.py#L55) | Intenta la operación que puede fallar. |
| [56](ConsultarUsuario.py#L56) | Termina aquí la función y devuelve `open(nombre, "r", encoding="utf-8")`. |
| [57](ConsultarUsuario.py#L57) | Define qué ocurre en la ruta `except OSError`. |
| [58](ConsultarUsuario.py#L58) | Termina aquí la función y devuelve `None`. |

<a id="consultarusuario-l60"></a>

| Línea | Qué hace |
|---:|---|
| [60](ConsultarUsuario.py#L60) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [61](ConsultarUsuario.py#L61) | Ejecuta el programa principal y entrega su código de salida al sistema. |

## [GuardarUsuario.py](GuardarUsuario.py)

Sigue guardarUsuario en el programa y observa la salida «Introduzca su Usuario».
[Fuente de referencia](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/EjercSabado21/GuardarUsuario.cpp).

**Prueba:** comparación con C++. Entrada: `demo ↵ prueba`.

<a id="guardarusuario-l2"></a>

| Línea | Qué hace |
|---:|---|
| [2](GuardarUsuario.py#L2) | Define `main` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [3](GuardarUsuario.py#L3) | Guarda `""` en `Usuario`. |
| [4](GuardarUsuario.py#L4) | Guarda `""` en `Clave`. |
| [5](GuardarUsuario.py#L5) | Muestra sin cambiar de línea `"\nIntroduzca su Usuario: "`. |
| [6](GuardarUsuario.py#L6) | Lee una línea completa para `Usuario`. |
| [7](GuardarUsuario.py#L7) | Muestra sin cambiar de línea `"Introduzca su Clave: "`. |
| [8](GuardarUsuario.py#L8) | Lee una línea completa para `Clave`. |
| [9](GuardarUsuario.py#L9) | Ejecuta `guardarUsuario(Usuario, Clave)` con los valores disponibles en este punto. |
| [10](GuardarUsuario.py#L10) | Termina aquí la función y devuelve `0`. |

<a id="guardarusuario-l12"></a>

| Línea | Qué hace |
|---:|---|
| [12](GuardarUsuario.py#L12) | Define `guardarUsuario` con los parámetros `Usuario, Clave`. El cuerpo se ejecuta al invocarla. |
| [13](GuardarUsuario.py#L13) | Guarda `abrir_a("USUARIO.txt")` en `archivo`. |
| [14](GuardarUsuario.py#L14) | Ejecuta `archivo.write(f"{Usuario}\n")` con los valores disponibles en este punto. |
| [15](GuardarUsuario.py#L15) | Ejecuta `archivo.write(f"{Clave}\n\n")` con los valores disponibles en este punto. |
| [16](GuardarUsuario.py#L16) | Toma esta rama si `archivo is not None` se cumple. |
| [17](GuardarUsuario.py#L17) | Ejecuta `archivo.close()` con los valores disponibles en este punto. |

<a id="guardarusuario-l19"></a>

| Línea | Qué hace |
|---:|---|
| [19](GuardarUsuario.py#L19) | Define `abrir_a` con los parámetros `nombre`. El cuerpo se ejecuta al invocarla. |
| [20](GuardarUsuario.py#L20) | Intenta la operación que puede fallar. |
| [21](GuardarUsuario.py#L21) | Termina aquí la función y devuelve `open(nombre, "a", encoding="utf-8")`. |
| [22](GuardarUsuario.py#L22) | Define qué ocurre en la ruta `except OSError`. |
| [23](GuardarUsuario.py#L23) | Termina aquí la función y devuelve `None`. |

<a id="guardarusuario-l25"></a>

| Línea | Qué hace |
|---:|---|
| [25](GuardarUsuario.py#L25) | Inicia la práctica al ejecutar este archivo directamente; permite importarlo sin iniciar el menú. |
| [26](GuardarUsuario.py#L26) | Ejecuta el programa principal y entrega su código de salida al sistema. |
