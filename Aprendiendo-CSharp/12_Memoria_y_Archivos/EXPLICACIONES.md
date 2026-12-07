# Memoria y archivos: lectura de los programas en C#

Los números enlazan con el código. Las líneas vacías, llaves y comentarios no son instrucciones ejecutables.

## [archivos_escribir_leer.cs](ejemplos/archivos_escribir_leer.cs)

Cierra la escritura antes de abrir el mismo archivo para leerlo.
[Original C++](../../Aprendiendo-Cplusplus/12_Memoria_y_Archivos/ejemplos/archivos_escribir_leer.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Ana 9.0`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/archivos_escribir_leer.cs#L2) | Habilita los tipos de `System`. |
| [3](ejemplos/archivos_escribir_leer.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](ejemplos/archivos_escribir_leer.cs#L5) | Intenta la operación que puede fallar. |
| [7](ejemplos/archivos_escribir_leer.cs#L7) | Ejecuta `File.WriteAllLines("notas.txt", new[] { "Cristian 8.5", "Ana 9.0" })` con los valores disponibles en este punto. |
| [9](ejemplos/archivos_escribir_leer.cs#L9) | Define qué ocurre en la ruta `catch (Exception error) when (error is IOException or UnauthorizedAccessException)`. |
| [11](ejemplos/archivos_escribir_leer.cs#L11) | Imprime `"No se pudo crear el archivo"`. |
| [12](ejemplos/archivos_escribir_leer.cs#L12) | Termina aquí la función y devuelve `1`. |
| [14](ejemplos/archivos_escribir_leer.cs#L14) | Intenta la operación que puede fallar. |
| [16](ejemplos/archivos_escribir_leer.cs#L16) | Abre el recurso con `using var entrada = new System.IO.StreamReader("notas.txt")` y asegura su cierre al salir del bloque. |
| [17](ejemplos/archivos_escribir_leer.cs#L17) | Imprime `"Contenido de notas.txt:"`. |
| [18](ejemplos/archivos_escribir_leer.cs#L18) | Declara `string? linea` para usar ese dato con el tipo indicado. |
| [19](ejemplos/archivos_escribir_leer.cs#L19) | Repite el bloque mientras `(linea = entrada.ReadLine()) != null) Console.WriteLine(linea` se cumple. |
| [21](ejemplos/archivos_escribir_leer.cs#L21) | Define qué ocurre en la ruta `catch (Exception error) when (error is IOException or UnauthorizedAccessException)`. |
| [23](ejemplos/archivos_escribir_leer.cs#L23) | Imprime `"No se pudo abrir el archivo"`. |
| [24](ejemplos/archivos_escribir_leer.cs#L24) | Termina aquí la función y devuelve `1`. |
| [26](ejemplos/archivos_escribir_leer.cs#L26) | Termina aquí la función y devuelve `0`. |

## [memoria_dinamica.cs](ejemplos/memoria_dinamica.cs)

El entorno libera la memoria cuando deja de haber referencias al arreglo.
[Original C++](../../Aprendiendo-Cplusplus/12_Memoria_y_Archivos/ejemplos/memoria_dinamica.cpp).

**Comprobación:** salida cotejada con C++. Sin entrada por teclado. Última línea observada: `Elementos del arreglo dinamico: 10 20 30`.

| Línea | Qué hace |
|---:|---|
| [2](ejemplos/memoria_dinamica.cs#L2) | Habilita los tipos de `System`. |
| [4](ejemplos/memoria_dinamica.cs#L4) | Guarda `42` en `numero`. |
| [5](ejemplos/memoria_dinamica.cs#L5) | Imprime `$"Valor dinamico: {numero}"`. |
| [6](ejemplos/memoria_dinamica.cs#L6) | Guarda `{ 10, 20, 30 }` en `arreglo`. |
| [7](ejemplos/memoria_dinamica.cs#L7) | Muestra sin cambiar de línea `"Elementos del arreglo dinamico: "`. |
| [8](ejemplos/memoria_dinamica.cs#L8) | Toma un elemento por vuelta según `foreach (int valor in arreglo)`. |
| [9](ejemplos/memoria_dinamica.cs#L9) | Muestra sin cambiar de línea `$"{valor} "`. |
| [10](ejemplos/memoria_dinamica.cs#L10) | Termina la línea de salida. |

## [r01_agenda_archivo.cs](retos/r01_agenda_archivo.cs)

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
| [2](retos/r01_agenda_archivo.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r01_agenda_archivo.cs#L3) | Habilita los tipos de `System.IO`. |
| [5](retos/r01_agenda_archivo.cs#L5) | Intenta la operación que puede fallar. |
| [7](retos/r01_agenda_archivo.cs#L7) | Abre el recurso con `using (var salida = new StreamWriter("contactos.txt"))` y asegura su cierre al salir del bloque. |
| [9](retos/r01_agenda_archivo.cs#L9) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < 3; i++`. |
| [11](retos/r01_agenda_archivo.cs#L11) | Muestra sin cambiar de línea `"Nombre: "`. |
| [12](retos/r01_agenda_archivo.cs#L12) | Lee una línea completa para `nombre`. |
| [13](retos/r01_agenda_archivo.cs#L13) | Muestra sin cambiar de línea `"Telefono: "`. |
| [14](retos/r01_agenda_archivo.cs#L14) | Lee una línea completa para `telefono`. |
| [15](retos/r01_agenda_archivo.cs#L15) | Ejecuta `salida.WriteLine($"{nombre} {telefono}")` con los valores disponibles en este punto. |
| [18](retos/r01_agenda_archivo.cs#L18) | Toma un elemento por vuelta según `foreach (string linea in File.ReadLines("contactos.txt")) Console.WriteLine(linea)`. |
| [20](retos/r01_agenda_archivo.cs#L20) | Define qué ocurre en la ruta `catch (Exception error) when (error is IOException or UnauthorizedAccessException)`. |
| [22](retos/r01_agenda_archivo.cs#L22) | Imprime `"No se pudo acceder al archivo"`. |
| [23](retos/r01_agenda_archivo.cs#L23) | Termina aquí la función y devuelve `1`. |
| [25](retos/r01_agenda_archivo.cs#L25) | Termina aquí la función y devuelve `0`. |

## [r02_promedio_archivo.cs](retos/r02_promedio_archivo.cs)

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
| [2](retos/r02_promedio_archivo.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r02_promedio_archivo.cs#L3) | Habilita los tipos de `System.Globalization`. |
| [4](retos/r02_promedio_archivo.cs#L4) | Habilita los tipos de `System.IO`. |
| [6](retos/r02_promedio_archivo.cs#L6) | Fija el punto como separador decimal en la lectura y la impresión. |
| [8](retos/r02_promedio_archivo.cs#L8) | Guarda `"notas.txt"` en `ruta`. |
| [9](retos/r02_promedio_archivo.cs#L9) | Intenta la operación que puede fallar. |
| [11](retos/r02_promedio_archivo.cs#L11) | Toma esta rama si `!File.Exists(ruta)` se cumple. |
| [12](retos/r02_promedio_archivo.cs#L12) | Ejecuta `File.WriteAllLines(ruta, new[] { "Cristian 8.5", "Ana 9.0", "Luis 7.5" })` con los valores disponibles en este punto. |
| [13](retos/r02_promedio_archivo.cs#L13) | Guarda `File.ReadAllText(ruta).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)` en `datos`. |
| [14](retos/r02_promedio_archivo.cs#L14) | Guarda `0` en `suma`. |
| [15](retos/r02_promedio_archivo.cs#L15) | Guarda `0` en `cantidad`. |
| [16](retos/r02_promedio_archivo.cs#L16) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 1; i < datos.Length; i += 2`. |
| [18](retos/r02_promedio_archivo.cs#L18) | Añade al valor anterior de `suma` la expresión `double.Parse(datos[i])`. |
| [19](retos/r02_promedio_archivo.cs#L19) | Incrementa `cantidad` en una unidad. |
| [21](retos/r02_promedio_archivo.cs#L21) | Toma esta rama si `cantidad > 0` se cumple. |
| [22](retos/r02_promedio_archivo.cs#L22) | Imprime `$"Promedio: {suma / cantidad:g6}"`. |
| [23](retos/r02_promedio_archivo.cs#L23) | Ejecuta esta alternativa cuando no se ha tomado ninguna rama anterior. |
| [24](retos/r02_promedio_archivo.cs#L24) | Imprime `"Sin notas"`. |
| [26](retos/r02_promedio_archivo.cs#L26) | Define qué ocurre en la ruta `catch (Exception error) when (error is IOException or UnauthorizedAccessException or FormatException)`. |
| [28](retos/r02_promedio_archivo.cs#L28) | Imprime `"No se pudieron leer las notas"`. |
| [29](retos/r02_promedio_archivo.cs#L29) | Termina aquí la función y devuelve `1`. |
| [31](retos/r02_promedio_archivo.cs#L31) | Termina aquí la función y devuelve `0`. |

## [r03_inventario_dinamico.cs](retos/r03_inventario_dinamico.cs)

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
| [2](retos/r03_inventario_dinamico.cs#L2) | Habilita los tipos de `System`. |
| [3](retos/r03_inventario_dinamico.cs#L3) | Habilita los tipos de `System.Collections.Generic`. |
| [6](retos/r03_inventario_dinamico.cs#L6) | Crea una cola: la próxima palabra que se lea será la primera que entró. |
| [7](retos/r03_inventario_dinamico.cs#L7) | Define `LeerPalabra` sin parámetros. El cuerpo se ejecuta al invocarla. |
| [9](retos/r03_inventario_dinamico.cs#L9) | Pide otra línea solo cuando se han consumido todas las palabras anteriores. |
| [11](retos/r03_inventario_dinamico.cs#L11) | Lee una línea completa para `linea`. |
| [12](retos/r03_inventario_dinamico.cs#L12) | Toma un elemento por vuelta según `foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))`. |
| [13](retos/r03_inventario_dinamico.cs#L13) | Guarda la palabra al final de la cola para una lectura posterior. |
| [15](retos/r03_inventario_dinamico.cs#L15) | Quita y devuelve la palabra más antigua; las restantes siguen disponibles. |
| [18](retos/r03_inventario_dinamico.cs#L18) | Muestra sin cambiar de línea `"Cantidad de productos: "`. |
| [19](retos/r03_inventario_dinamico.cs#L19) | Lee el siguiente dato y lo convierte a número para `cantidad`. |
| [20](retos/r03_inventario_dinamico.cs#L20) | Guarda `new string[Math.Max(0, cantidad)]` en `productos`. |
| [21](retos/r03_inventario_dinamico.cs#L21) | Controla el índice con inicialización, condición de continuación y actualización: `int i = 0; i < productos.Length; i++`. |
| [23](retos/r03_inventario_dinamico.cs#L23) | Muestra sin cambiar de línea `"Producto: "`. |
| [24](retos/r03_inventario_dinamico.cs#L24) | Lee el siguiente dato para `productos[i]`. |
| [26](retos/r03_inventario_dinamico.cs#L26) | Imprime `"Inventario:"`. |
| [27](retos/r03_inventario_dinamico.cs#L27) | Toma un elemento por vuelta según `foreach (string producto in productos) Console.WriteLine(producto)`. |
