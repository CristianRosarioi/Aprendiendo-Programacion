# Lectura de los programas · Python

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [GuardarUsuario.py](GuardarUsuario.py)

Sigue guardarUsuario en el programa y observa la salida «Introduzca su Usuario».
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/00_Programa_Crear_Usuarios_Independiente/GuardarUsuario.cpp).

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

Líneas [68–74](GuardarUsuario.py#L68): `def leer_linea_consola():`. Las instrucciones se repiten en [10_Panel_Administrador_Completo.py, desde la línea 985](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py#L985); [leer la explicación línea por línea](../../../Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md#10-panel-administrador-completo-l985).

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
