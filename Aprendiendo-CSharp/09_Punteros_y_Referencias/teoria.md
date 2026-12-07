# 09 · Punteros y referencias en C#

Traza el valor antes y después de modificarlo mediante un alias. Una etiqueta como `celda[0]` nombra la posición compartida en el ejemplo; no es una dirección de memoria.

C++ usa `&` y `*`; C# dispone de `ref`. En Python dos nombres pueden referirse a la misma lista, pero reasignar un entero local no cambia el del llamador.

[Teoría de referencia en C++](../../Aprendiendo-Cplusplus/09_Punteros_y_Referencias/teoria.md) · [Lectura línea por línea](EXPLICACIONES.md) · [Comparación](COMPARACION.md)

## Ejemplos y retos

- [ejemplos/punteros_basicos.cs](ejemplos/punteros_basicos.cs): Dos nombres permiten modificar la misma posición; la etiqueta identifica esa posición.
- [ejemplos/referencia_intercambio.cs](ejemplos/referencia_intercambio.cs): Intercambia los valores sin perder el primero.
- [retos/r01_direcciones.cs](retos/r01_direcciones.cs): Usa una referencia por valor almacenado y nombra su ubicación sin inventar direcciones físicas.
- [retos/r02_doblar_referencia.cs](retos/r02_doblar_referencia.cs): Contrasta modificar una copia local con cambiar el valor que conserva el llamador.
- [retos/r03_arreglo_punteros.cs](retos/r03_arreglo_punteros.cs): Recorre el mismo arreglo a través de un segundo nombre y suma sus elementos.
