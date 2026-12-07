# Tipos de datos en C#

| Ejemplo | Tipo | Qué representa |
|---|---|---|
| `int edad = 18;` | `int` | Entero con signo de 32 bits. `long` tiene 64 bits. |
| `float altura = 1.75f;` | `float` | Coma flotante de 32 bits. La `f` indica el tipo del literal. |
| `double precio = 5.99;` | `double` | Coma flotante de 64 bits. No todas las fracciones tienen representación exacta. |
| `char letra = 'D';` | `char` | Una unidad UTF-16 de 16 bits. No todos los símbolos caben en un `char`. |
| `bool activo = true;` | `bool` | Valor lógico `true` o `false`. |
| `string nombre = "Ana Ruiz";` | `string` | Cadena; admite espacios. |

`Console.ReadLine()` devuelve texto. `int.Parse("18") + 1` da 19; `"18" + "1"` da `"181"`. `var edad = 18;` también declara un `int`: `var` permite que el compilador deduzca el tipo, no que este cambie después.

En C++ los tamaños de algunos enteros dependen de la plataforma. Para leer un registro binario importa el tamaño **en el archivo**, incluidos los bytes de relleno, no el tamaño de un objeto en memoria.

[Primeros programas](../01_Sintaxis_Basica/teoria.md) · [Tabla original en C++](../../Aprendiendo-Cplusplus/Fundamentos/Tipos_de_datos.md).
