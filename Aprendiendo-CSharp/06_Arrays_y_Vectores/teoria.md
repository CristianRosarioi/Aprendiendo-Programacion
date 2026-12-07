# 06 · Arreglos y vectores en C#

El primer índice es cero. Guarda las notas para poder recorrerlas nuevamente al final. Para buscar un máximo inicializa el candidato con el primer dato, incluso si todos son negativos.

`T[N]` y `std::vector<T>` se comparan con `T[]` y `List<T>` en C#. Python usa listas; `len` da la longitud y `append` añade un elemento.

[Teoría de referencia en C++](../../Aprendiendo-Cplusplus/06_Arrays_y_Vectores/teoria.md) · [Lectura línea por línea](EXPLICACIONES.md) · [Comparación](COMPARACION.md)

## Ejemplos y retos

- [ejemplos/arreglo_notas.cs](ejemplos/arreglo_notas.cs): La posición cero contiene la primera nota.
- [ejemplos/arreglo_y_for.cs](ejemplos/arreglo_y_for.cs): Guarda cuatro notas por índice y acumula su suma para obtener el promedio.
- [ejemplos/vector_intro.cs](ejemplos/vector_intro.cs): Una colección de tamaño variable crece al agregar cada nota.
- [retos/r01_calculadora_semestre.cs](retos/r01_calculadora_semestre.cs): Guarda cuatro notas por índice y acumula su suma para obtener el promedio.
- [retos/r02_mayor_menor.cs](retos/r02_mayor_menor.cs): Parte del primer dato: usar cero como extremo fallaría en una lista de negativos.
- [retos/r03_cursos_aprobados.cs](retos/r03_cursos_aprobados.cs): Cuenta las notas de al menos 70 y calcula la media de todas las materias.
