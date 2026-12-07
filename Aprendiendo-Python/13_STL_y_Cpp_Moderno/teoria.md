# 13 · Colecciones, recorridos y funciones anónimas en Python

Usa una lista para conservar varias notas y un diccionario para buscar por materia. Si escribes dos veces la misma clave, el segundo valor sustituye al primero.

`std::map` recorre por clave. C# ofrece `SortedDictionary`; en Python `sorted(notas)` ordena las claves explícitamente. `Sort()` y `sort()` modifican la lista.

[Teoría de referencia en C++](../../Aprendiendo-Cplusplus/13_STL_y_Cpp_Moderno/teoria.md) · [Lectura línea por línea](EXPLICACIONES.md) · [Comparación](COMPARACION.md)

## Ejemplos y retos

- [ejemplos/auto_y_rangefor.py](ejemplos/auto_y_rangefor.py): Recorre los valores directamente sin usar índices.
- [ejemplos/lambda.py](ejemplos/lambda.py): Una función anónima calcula el cuadrado; la lista se ordena de menor a mayor.
- [ejemplos/vector_map.py](ejemplos/vector_map.py): Una materia es la clave; recorre el diccionario en orden de clave, como std::map.
- [retos/r01_promedio_moderno.py](retos/r01_promedio_moderno.py): Acumula las cuatro notas recorriendo los valores directamente.
- [retos/r02_materias_map.py](retos/r02_materias_map.py): Una segunda nota para la misma clave sustituye a la anterior.
- [retos/r03_ordenar_sort.py](retos/r03_ordenar_sort.py): Ordena cinco calificaciones y cuenta las aprobadas con un predicado.
