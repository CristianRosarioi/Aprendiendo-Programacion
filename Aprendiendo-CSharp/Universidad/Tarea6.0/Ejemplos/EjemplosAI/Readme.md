# Referencias, recorridos y arreglos dinámicos · Guía de estudio · C#

En C++, `*(p+i)` accede al elemento de la posición `i` a partir de `p`. Con una colección y un índice se obtiene el mismo valor, sin inventar direcciones de memoria. Avanzar el índice deja los elementos intactos; incrementar el elemento cambia lo que verán sus otros alias.

Para intercambiar dos valores, conserva el primero antes de sobrescribirlo. Para redimensionar, copia solo `min(tamaño_anterior, tamaño_nuevo)` posiciones. Si se usa una lista como celda compartida, modificar su posición cero se ve desde ambos nombres; reasignar el nombre no tiene ese efecto.

- [Ej1.cs](Ej1.cs)
- [Ej10.cs](Ej10.cs)
- [Ej2.cs](Ej2.cs)
- [Ej3.cs](Ej3.cs)
- [Ej4.cs](Ej4.cs)
- [Ej5.cs](Ej5.cs)
- [Ej6.cs](Ej6.cs)
- [Ej7.cs](Ej7.cs)
- [Ej8.cs](Ej8.cs)
- [Ej9.cs](Ej9.cs)

[Explicaciones de los ejemplos](EXPLICACIONES.md)

[Material de referencia en C++](../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea6.0/Ejemplos/EjemplosAI/Readme.md).
