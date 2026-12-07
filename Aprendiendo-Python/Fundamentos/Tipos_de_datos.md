# Tipos de datos en Python

| Ejemplo | Tipo | Qué representa |
|---|---|---|
| `edad = 18` | `int` | Entero. Puede crecer según la memoria disponible. |
| `precio = 5.99` | `float` | Decimal en coma flotante; no representa exactamente todas las fracciones. |
| `letra = "D"` | `str` | Una cadena de longitud uno; no existe un tipo `char` separado. |
| `activo = True` | `bool` | Admite `True` o `False`. |
| `nombre = "Ana Ruiz"` | `str` | Texto; los espacios también son caracteres. |

`input()` devuelve texto aunque se escriba un número. Con `edad = int(input())` puedes sumar uno a 18 y obtener 19; con `"18" + "1"` se obtiene `"181"`. `type(edad)` permite inspeccionar el tipo. Una anotación `edad: int` describe la intención, pero no efectúa la conversión.

En C++ los tamaños de algunos enteros dependen de la plataforma. Para leer un registro binario importa el tamaño **en el archivo**, incluidos los bytes de relleno, no el tamaño de un objeto en memoria.

[Primeros programas](../01_Sintaxis_Basica/teoria.md) · [Tabla original en C++](../../Aprendiendo-Cplusplus/Fundamentos/Tipos_de_datos.md).
