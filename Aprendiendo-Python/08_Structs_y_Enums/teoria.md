# 08 · Registros y enumeraciones en Python

Relaciona `nombre`, `edad` y `promedio` dentro de un registro. Una enumeración asigna nombres a valores: que el lunes empiece en 0 no obliga a que un menú empiece en 0.

C++ usa `struct` y `enum`; C# puede usar `record struct` y `enum`. En Python `@dataclass` define campos e `IntEnum` asocia nombres a enteros.

[Teoría de referencia en C++](../../Aprendiendo-Cplusplus/08_Structs_y_Enums/teoria.md) · [Lectura línea por línea](EXPLICACIONES.md) · [Comparación](COMPARACION.md)

## Ejemplos y retos

- [ejemplos/enum_dias.py](ejemplos/enum_dias.py): Una enumeración relaciona cada nombre de día con un entero que empieza en cero.
- [ejemplos/struct_estudiante.py](ejemplos/struct_estudiante.py): Agrupa nombre, edad y promedio en un registro para cada estudiante.
- [retos/r01_registro_curso.py](retos/r01_registro_curso.py): Un curso guarda sus tres datos y se aprueba a partir de 70.
- [retos/r02_grupo_estudiantes.py](retos/r02_grupo_estudiantes.py): Tras leer tres estudiantes, conserva el primero en caso de empate en la mayor nota.
- [retos/r03_menu_enum.py](retos/r03_menu_enum.py): Los valores de la enumeración corresponden a las cuatro opciones del menú.
