# Archivos de texto y registros binarios · Guía de estudio · Python

Leer el texto `100` consume tres caracteres, pero un entero binario de 32 bits consume cuatro bytes. Para acceder al registro de índice 1 se salta exactamente el tamaño del registro 0. Los ejercicios usan formatos de longitud fija y orden little-endian; el relleno de una estructura C++ puede variar entre compiladores.

Lee hasta que la operación de lectura indique el final. En texto hay que decidir si interesa una palabra, una línea (con espacios) o un carácter. En binario se lee un bloque completo antes de interpretar los campos. Abrir para agregar conserva el historial; abrir para escritura desde cero borra lo anterior.

- [Tarea1.py](Tarea1.py)

[Explicaciones de los ejemplos](EXPLICACIONES.md)

[Material de referencia en C++](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea7.0/ResumenUnidad7.md).
