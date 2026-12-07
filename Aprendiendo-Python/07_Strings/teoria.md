# 07 · Cadenas de caracteres en Python

Introduce `20` seguido de Enter y luego `Ana Maria`: después de leer el entero hay un salto pendiente. Los ejemplos de `ignore` permiten comprobar cuándo una captura de nombre queda vacía.

`getline` y `Console.ReadLine()` leen una línea; `input()` quita el salto final. C++ puede limitar una captura por bytes, C# indexa unidades UTF-16 y Python puntos de código; no todas las longitudes Unicode coinciden.

[Teoría de referencia en C++](../../Aprendiendo-Cplusplus/07_Strings/teoria.md) · [Lectura línea por línea](EXPLICACIONES.md) · [Comparación](COMPARACION.md)

## Ejemplos y retos

- [ejemplos/caracteres_getline.py](ejemplos/caracteres_getline.py): Distingue la captura de una palabra de la lectura de una línea completa.
- [ejemplos/caracteres_nombre.py](ejemplos/caracteres_nombre.py): Distingue la captura de una palabra de la lectura de una línea completa.
- [ejemplos/caracteres_nombre_apellido.py](ejemplos/caracteres_nombre_apellido.py): Distingue la captura de una palabra de la lectura de una línea completa.
- [ejemplos/caracteres_pausa.py](ejemplos/caracteres_pausa.py): Distingue la captura de una palabra de la lectura de una línea completa.
- [ejemplos/edad_getline_ignore.py](ejemplos/edad_getline_ignore.py): Observa qué queda en la entrada después de extraer un entero.
- [ejemplos/edad_getline_sin_ignore.py](ejemplos/edad_getline_sin_ignore.py): Observa qué queda en la entrada después de extraer un entero.
- [retos/r01_nombre_no_vacio.py](retos/r01_nombre_no_vacio.py): Comprueba que haya texto antes de acceder a la posición cero.
- [retos/r02_contador_vocales.py](retos/r02_contador_vocales.py): Convierte cada letra a minúscula antes de buscarla entre las cinco vocales.
- [retos/r03_separar_nombre.py](retos/r03_separar_nombre.py): El primer espacio separa el nombre del resto de los apellidos.
