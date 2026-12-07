# Memoria y archivos: lectura de los programas en Python

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [archivos_escribir_leer.py](ejemplos/archivos_escribir_leer.py)

Cierra la escritura antes de abrir el mismo archivo para leerlo.
[Original C++](../../Aprendiendo-Cplusplus/12_Memoria_y_Archivos/ejemplos/archivos_escribir_leer.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Ana 9.0`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/archivos_escribir_leer.py#L2) | Intenta la operación que puede fallar. |
| [3](ejemplos/archivos_escribir_leer.py#L3) | Abre el recurso con `with open("notas.txt", "w", encoding="utf-8") as salida` y asegura su cierre al salir del bloque. |
| [4](ejemplos/archivos_escribir_leer.py#L4) | Ejecuta `salida.write("Cristian 8.5\nAna 9.0\n")` con los valores disponibles en este punto. |
| [5](ejemplos/archivos_escribir_leer.py#L5) | Define qué ocurre en la ruta `except OSError`. |
| [6](ejemplos/archivos_escribir_leer.py#L6) | Imprime `"No se pudo crear el archivo"`. |
| [7](ejemplos/archivos_escribir_leer.py#L7) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |
| [9](ejemplos/archivos_escribir_leer.py#L9) | Intenta la operación que puede fallar. |
| [10](ejemplos/archivos_escribir_leer.py#L10) | Abre el recurso con `with open("notas.txt", encoding="utf-8") as entrada` y asegura su cierre al salir del bloque. |
| [11](ejemplos/archivos_escribir_leer.py#L11) | Imprime `"Contenido de notas.txt:"`. |
| [12](ejemplos/archivos_escribir_leer.py#L12) | Toma un elemento por vuelta según `for linea in entrada`. |
| [13](ejemplos/archivos_escribir_leer.py#L13) | Imprime `linea.rstrip("\n")`. |
| [14](ejemplos/archivos_escribir_leer.py#L14) | Define qué ocurre en la ruta `except OSError`. |
| [15](ejemplos/archivos_escribir_leer.py#L15) | Imprime `"No se pudo abrir el archivo"`. |
| [16](ejemplos/archivos_escribir_leer.py#L16) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |

## [memoria_dinamica.py](ejemplos/memoria_dinamica.py)

El entorno libera la memoria cuando deja de haber referencias al arreglo.
[Original C++](../../Aprendiendo-Cplusplus/12_Memoria_y_Archivos/ejemplos/memoria_dinamica.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Elementos del arreglo dinamico: 10 20 30`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/memoria_dinamica.py#L2) | Guarda `42` en `numero`. |
| [3](ejemplos/memoria_dinamica.py#L3) | Imprime `f"Valor dinamico: {numero}"`. |
| [4](ejemplos/memoria_dinamica.py#L4) | Guarda `[10, 20, 30]` en `arreglo`. |
| [5](ejemplos/memoria_dinamica.py#L5) | Muestra sin cambiar de línea `"Elementos del arreglo dinamico: "`. |
| [6](ejemplos/memoria_dinamica.py#L6) | Toma un elemento por vuelta según `for valor in arreglo`. |
| [7](ejemplos/memoria_dinamica.py#L7) | Muestra sin cambiar de línea `f"{valor} "`. |
| [8](ejemplos/memoria_dinamica.py#L8) | Termina la línea de salida. |

## [r01_agenda_archivo.py](retos/r01_agenda_archivo.py)

Guarda el teléfono como texto para conservar ceros iniciales.
[Original C++](../../Aprendiendo-Cplusplus/12_Memoria_y_Archivos/retos/r01_agenda_archivo.cpp).

**Enunciado original (C++):**

> RETO r01 - "Agenda de contactos en archivo"
> Escribe un programa que:
> 1. Pida nombre y telefono (string) de 3 contactos.
> 2. Los guarde en un archivo "contactos.txt" con ofstream (uno por linea).
> 3. Cierre el archivo, lo abra con ifstream y muestre su contenido.
> Pistas:
> ofstream salida("contactos.txt");
> salida << nombre << " " << telefono << endl;
> Recuerda salida.close() y revisar if (!archivo) { ... }

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `Ana ↵ 001 ↵ Sol ↵ 002 ↵ Luis ↵ 003`. Última línea observada: `Luis 003`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r01_agenda_archivo.py#L2) | Intenta la operación que puede fallar. |
| [3](retos/r01_agenda_archivo.py#L3) | Abre el recurso con `with open("contactos.txt", "w", encoding="utf-8") as salida` y asegura su cierre al salir del bloque. |
| [4](retos/r01_agenda_archivo.py#L4) | Recorre `i in range(3)`; el límite final de `range` queda fuera del recorrido. |
| [5](retos/r01_agenda_archivo.py#L5) | Lee una línea completa para `nombre`. |
| [6](retos/r01_agenda_archivo.py#L6) | Lee una línea completa para `telefono`. |
| [7](retos/r01_agenda_archivo.py#L7) | Ejecuta `salida.write(f"{nombre} {telefono}\n")` con los valores disponibles en este punto. |
| [8](retos/r01_agenda_archivo.py#L8) | Abre el recurso con `with open("contactos.txt", encoding="utf-8") as entrada` y asegura su cierre al salir del bloque. |
| [9](retos/r01_agenda_archivo.py#L9) | Toma un elemento por vuelta según `for linea in entrada`. |
| [10](retos/r01_agenda_archivo.py#L10) | Imprime `linea.rstrip("\n")`. |
| [11](retos/r01_agenda_archivo.py#L11) | Define qué ocurre en la ruta `except OSError`. |
| [12](retos/r01_agenda_archivo.py#L12) | Imprime `"No se pudo acceder al archivo"`. |
| [13](retos/r01_agenda_archivo.py#L13) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |

## [r02_promedio_archivo.py](retos/r02_promedio_archivo.py)

Si no existe el archivo, crea el ejemplo del enunciado; respeta las notas ya guardadas.
[Original C++](../../Aprendiendo-Cplusplus/12_Memoria_y_Archivos/retos/r02_promedio_archivo.cpp).

**Enunciado original (C++):**

> RETO r02 - "Promedio desde archivo"
> 1. Crea un archivo "notas.txt" con este contenido (puedes hacerlo con un
> ofstream o con el editor):
> Cristian 8.5
> Ana 9.0
> Luis 7.5
> 2. Escribe un programa que abra "notas.txt" con ifstream.
> 3. Lea los nombres y notas (cin estilo: entrada >> nombre >> nota).
> 4. Calcule y muestre el promedio de las 3 notas.
> Pistas: lee con entrada >> nombre >> nota, no con getline.

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Sin entrada por teclado. Última línea observada: `Promedio: 8.33333`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r02_promedio_archivo.py#L2) | Carga `from pathlib import Path` para usar sus funciones o tipos en este archivo. |
| [4](retos/r02_promedio_archivo.py#L4) | Guarda `Path("notas.txt")` en `ruta`. |
| [5](retos/r02_promedio_archivo.py#L5) | Intenta la operación que puede fallar. |
| [6](retos/r02_promedio_archivo.py#L6) | Toma esta rama si `not ruta.exists()` se cumple. |
| [7](retos/r02_promedio_archivo.py#L7) | Guarda `"utf-8")` en `encoding`. |
| [8](retos/r02_promedio_archivo.py#L8) | Guarda `ruta.read_text(encoding="utf-8").split()` en `datos`. |
| [9](retos/r02_promedio_archivo.py#L9) | Guarda `0.0` en `suma`. |
| [10](retos/r02_promedio_archivo.py#L10) | Guarda `0` en `cantidad`. |
| [11](retos/r02_promedio_archivo.py#L11) | Recorre `posicion in range(1, len(datos), 2)`; el límite final de `range` queda fuera del recorrido. |
| [12](retos/r02_promedio_archivo.py#L12) | Añade al valor anterior de `suma` la expresión `float(datos[posicion])`. |
| [13](retos/r02_promedio_archivo.py#L13) | Añade al valor anterior de `cantidad` la expresión `1`. |
| [14](retos/r02_promedio_archivo.py#L14) | Toma esta rama si `cantidad` se cumple. |
| [15](retos/r02_promedio_archivo.py#L15) | Imprime `f"Promedio: {suma / cantidad:.6g}"`. |
| [16](retos/r02_promedio_archivo.py#L16) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [17](retos/r02_promedio_archivo.py#L17) | Imprime `"Sin notas"`. |
| [18](retos/r02_promedio_archivo.py#L18) | Define qué ocurre en la ruta `except (OSError, ValueError)`. |
| [19](retos/r02_promedio_archivo.py#L19) | Imprime `"No se pudieron leer las notas"`. |
| [20](retos/r02_promedio_archivo.py#L20) | Interrumpe esta ruta de ejecución con `SystemExit(1)`. |

## [r03_inventario_dinamico.py](retos/r03_inventario_dinamico.py)

El tamaño se decide al ejecutar el programa.
[Original C++](../../Aprendiendo-Cplusplus/12_Memoria_y_Archivos/retos/r03_inventario_dinamico.cpp).

**Enunciado original (C++):**

> RETO r03 - "Inventario con alta/baja (memoria dinamica)"
> Escribe un programa que:
> 1. Pida cuantos productos tiene (int n).
> 2. Cree un arreglo dinamico de n strings con new string[n].
> 3. Pida el nombre de cada producto y los muestre al final.
> 4. Libere la memoria con delete[].
> Pistas: string* inventario = new string[n]; ... delete[] inventario;

**Comprobación:** resultado cotejado con el enunciado o la adaptación indicada. Entrada: `2 pan arroz`. Última línea observada: `arroz`.

| Línea | Qué hace |
|---:|---|
| [2](retos/r03_inventario_dinamico.py#L2) | Carga `import sys` para usar sus funciones o tipos en este archivo. |
| [5](retos/r03_inventario_dinamico.py#L5) | Separa cada línea de la entrada en palabras y las entrega una a una, sin descartar las sobrantes. |
| [7](retos/r03_inventario_dinamico.py#L7) | Muestra sin cambiar de línea `"Cantidad de productos: "`. |
| [8](retos/r03_inventario_dinamico.py#L8) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [9](retos/r03_inventario_dinamico.py#L9) | Guarda `[]` en `productos`. |
| [10](retos/r03_inventario_dinamico.py#L10) | Recorre `i in range(cantidad)`; el límite final de `range` queda fuera del recorrido. |
| [11](retos/r03_inventario_dinamico.py#L11) | Muestra sin cambiar de línea `"Producto: "`. |
| [12](retos/r03_inventario_dinamico.py#L12) | Lee el siguiente dato para `producto`. |
| [13](retos/r03_inventario_dinamico.py#L13) | Ejecuta `productos.append(producto)` con los valores disponibles en este punto. |
| [14](retos/r03_inventario_dinamico.py#L14) | Imprime `"Inventario:"`. |
| [15](retos/r03_inventario_dinamico.py#L15) | Toma un elemento por vuelta según `for producto in productos`. |
| [16](retos/r03_inventario_dinamico.py#L16) | Imprime `producto`. |
