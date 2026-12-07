# 12 · Memoria y archivos en Python

Distingue reemplazar, agregar y leer. Guarda y cierra el archivo antes de leerlo de nuevo. La ruta relativa se resuelve desde la carpeta donde se inicia la ejecución.

C++ separa `new[]` de `delete[]`; los otros lenguajes administran la memoria. Los archivos sí deben cerrarse: `with` en Python y `using` en C# acotan su vida.

[Teoría de referencia en C++](../../Aprendiendo-Cplusplus/12_Memoria_y_Archivos/teoria.md) · [Lectura línea por línea](EXPLICACIONES.md) · [Comparación](COMPARACION.md)

## Ejemplos y retos

- [ejemplos/archivos_escribir_leer.py](ejemplos/archivos_escribir_leer.py): Cierra la escritura antes de abrir el mismo archivo para leerlo.
- [ejemplos/memoria_dinamica.py](ejemplos/memoria_dinamica.py): El entorno libera la memoria cuando deja de haber referencias al arreglo.
- [retos/r01_agenda_archivo.py](retos/r01_agenda_archivo.py): Guarda el teléfono como texto para conservar ceros iniciales.
- [retos/r02_promedio_archivo.py](retos/r02_promedio_archivo.py): Si no existe el archivo, crea el ejemplo del enunciado; respeta las notas ya guardadas.
- [retos/r03_inventario_dinamico.py](retos/r03_inventario_dinamico.py): El tamaño se decide al ejecutar el programa.
