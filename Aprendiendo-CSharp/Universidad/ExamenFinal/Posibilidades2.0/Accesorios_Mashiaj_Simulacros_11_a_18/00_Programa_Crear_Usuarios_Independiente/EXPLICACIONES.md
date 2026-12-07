# Lectura de los programas · C#

Los números llevan a la línea correspondiente. Las llaves, los comentarios y las líneas vacías solo delimitan o explican el código.

## [GuardarUsuario.cs](GuardarUsuario.cs)

Sigue guardarUsuario en el programa y observa la salida «Introduzca su Usuario».
[Fuente de referencia](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/00_Programa_Crear_Usuarios_Independiente/GuardarUsuario.cpp).

**Prueba:** comparación con C++. Entrada: `practica ↵ solo-demostracion ↵ 2`.

<a id="guardarusuario-l1"></a>

| Línea | Qué hace |
|---:|---|
| [2](GuardarUsuario.cs#L2) | Habilita los tipos de `System`. |
| [3](GuardarUsuario.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](GuardarUsuario.cs#L5) | Define `class Programa`: agrupa los datos o comportamientos que se usarán juntos. |

Líneas [7–39](GuardarUsuario.cs#L7): `static int Main()`. Las instrucciones se repiten en [GuardarUsuario.cs, desde la línea 7](../../../GuardarUsuario.cs#L7); [leer la explicación línea por línea](../../../EXPLICACIONES.md#guardarusuario-l7).

Líneas [40–54](GuardarUsuario.cs#L40): `static void guardarUsuario(string Usuario, string Clave, string Perfil)`. Las instrucciones se repiten en [GuardarUsuario.cs, desde la línea 40](../../../GuardarUsuario.cs#L40); [leer la explicación línea por línea](../../../EXPLICACIONES.md#guardarusuario-l40).

Líneas [55–64](GuardarUsuario.cs#L55): `static string LeerPalabra()`. Las instrucciones se repiten en [ej2.cs, desde la línea 55](../../../../../z_Pruebas%20provisionales/ej2.cs#L55); [leer la explicación línea por línea](../../../../../z_Pruebas%20provisionales/EXPLICACIONES.md#ej2-l55).

<a id="guardarusuario-l65"></a>

| Línea | Qué hace |
|---:|---|
| [65](GuardarUsuario.cs#L65) | Define `Abrir_a` con los parámetros `string nombre`. El cuerpo se ejecuta al invocarla. |
| [67](GuardarUsuario.cs#L67) | Intenta la operación que puede fallar. |
| [68](GuardarUsuario.cs#L68) | Define qué ocurre en la ruta `catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }`. |
