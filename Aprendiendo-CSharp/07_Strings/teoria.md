# 07 · Cadenas de caracteres en C#

Introduce `20` seguido de Enter y luego `Ana Maria`: después de leer el entero hay un salto pendiente. Los ejemplos de `ignore` permiten comprobar cuándo una captura de nombre queda vacía.

`getline` y `Console.ReadLine()` leen una línea; `input()` quita el salto final. C++ puede limitar una captura por bytes, C# indexa unidades UTF-16 y Python puntos de código; no todas las longitudes Unicode coinciden.

[Teoría de referencia en C++](../../Aprendiendo-Cplusplus/07_Strings/teoria.md) · [Lectura línea por línea](EXPLICACIONES.md) · [Comparación](COMPARACION.md)

## Ejemplos y retos

- [ejemplos/caracteres_getline.cs](ejemplos/caracteres_getline.cs): Distingue la captura de una palabra de la lectura de una línea completa.
- [ejemplos/caracteres_nombre.cs](ejemplos/caracteres_nombre.cs): Distingue la captura de una palabra de la lectura de una línea completa.
- [ejemplos/caracteres_nombre_apellido.cs](ejemplos/caracteres_nombre_apellido.cs): Distingue la captura de una palabra de la lectura de una línea completa.
- [ejemplos/caracteres_pausa.cs](ejemplos/caracteres_pausa.cs): Distingue la captura de una palabra de la lectura de una línea completa.
- [ejemplos/edad_getline_ignore.cs](ejemplos/edad_getline_ignore.cs): Observa qué queda en la entrada después de extraer un entero.
- [ejemplos/edad_getline_sin_ignore.cs](ejemplos/edad_getline_sin_ignore.cs): Observa qué queda en la entrada después de extraer un entero.
- [retos/r01_nombre_no_vacio.cs](retos/r01_nombre_no_vacio.cs): Comprueba que haya texto antes de acceder a la posición cero.
- [retos/r02_contador_vocales.cs](retos/r02_contador_vocales.cs): Convierte cada letra a minúscula antes de buscarla entre las cinco vocales.
- [retos/r03_separar_nombre.cs](retos/r03_separar_nombre.cs): El primer espacio separa el nombre del resto de los apellidos.
