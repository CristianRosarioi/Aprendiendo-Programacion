# 12 · Memoria y archivos en C#

Distingue reemplazar, agregar y leer. Guarda y cierra el archivo antes de leerlo de nuevo. La ruta relativa se resuelve desde la carpeta donde se inicia la ejecución.

C++ separa `new[]` de `delete[]`; los otros lenguajes administran la memoria. Los archivos sí deben cerrarse: `with` en Python y `using` en C# acotan su vida.

[Teoría de referencia en C++](../../Aprendiendo-Cplusplus/12_Memoria_y_Archivos/teoria.md) · [Lectura línea por línea](EXPLICACIONES.md) · [Comparación](COMPARACION.md)

## Ejemplos y retos

- [ejemplos/archivos_escribir_leer.cs](ejemplos/archivos_escribir_leer.cs): Cierra la escritura antes de abrir el mismo archivo para leerlo.
- [ejemplos/memoria_dinamica.cs](ejemplos/memoria_dinamica.cs): El entorno libera la memoria cuando deja de haber referencias al arreglo.
- [retos/r01_agenda_archivo.cs](retos/r01_agenda_archivo.cs): Guarda el teléfono como texto para conservar ceros iniciales.
- [retos/r02_promedio_archivo.cs](retos/r02_promedio_archivo.cs): Si no existe el archivo, crea el ejemplo del enunciado; respeta las notas ya guardadas.
- [retos/r03_inventario_dinamico.cs](retos/r03_inventario_dinamico.cs): El tamaño se decide al ejecutar el programa.
