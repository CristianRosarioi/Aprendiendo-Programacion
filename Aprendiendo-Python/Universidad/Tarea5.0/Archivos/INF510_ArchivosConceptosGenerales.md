# Procesamiento de archivos · Python

Leer el texto `100` consume tres caracteres, pero un entero binario de 32 bits consume cuatro bytes. Para acceder al registro de índice 1 se salta exactamente el tamaño del registro 0. Los ejercicios usan formatos de longitud fija y orden little-endian; el relleno de una estructura C++ puede variar entre compiladores.

El modo de lectura exige que exista el archivo. El modo de escritura puede crearlo o reemplazarlo; agregar al final sirve para un historial. Cierra el escritor antes de volver a abrir para leer.

[Material original del profesor](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea5.0/Archivos/INF510_ArchivosConceptosGenerales.doc) · [Ejercicios y comparación](../COMPARACION.md).
