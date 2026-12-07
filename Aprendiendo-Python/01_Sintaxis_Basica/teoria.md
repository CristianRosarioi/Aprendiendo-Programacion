# 01 - Sintaxis básica en Python

Esta unidad conserva los cinco ejemplos y tres retos de [C++](../../Aprendiendo-Cplusplus/01_Sintaxis_Basica/teoria.md), sin copiar ejecutables ni materiales ajenos al código. Cada archivo `.py` es un programa independiente.

## Primer programa

```python
print("Hola Mundo")  # escribe y pasa a la siguiente línea
```

Python ejecuta las instrucciones del archivo de arriba abajo. No necesita `#include`, clase ni función `main` en estos programas sencillos. `#` inicia un comentario; las sangrías delimitan los bloques cuando aparezcan condiciones o ciclos.

## Datos y variables

| Tipo | Para qué sirve | Ejemplo |
|---|---|---|
| `bool` | verdadero o falso | `activo = True` |
| `str` | texto o un carácter | `nombre = "Ana"` |
| `int` | entero | `edad = 20` |
| `float` | decimal de doble precisión | `tasa = 58.5` |

Una variable se crea al asignar un valor; no lleva declaración de tipo previa. No existe un tipo `char` distinto de `str`: `chr(72)` devuelve `"H"`. Python no impone `const` para variables comunes: si un valor debe permanecer igual, la costumbre es escribir su nombre en mayúsculas (`IVA = 0.18`).

## Entrada y salida

- `print("Texto")` muestra un salto de línea; `print("Texto", end="")` no lo muestra.
- `input("Aviso: ")` escribe el aviso y lee una **línea de texto**. Para una sola palabra se usa `.split()[0]`; para un nombre completo se mantiene toda la línea. Escribe un dato en cada línea al probarlos.
- `int(input(...))` y `float(input(...))` convierten el texto a números. Usa punto decimal (`8.5`).
- Igual que los originales, los ejercicios no añaden validaciones de entradas inválidas; se prueban con datos del tipo pedido.

## Ejecución

Desde la raíz del repositorio:

```bash
python3 Aprendiendo-Python/01_Sintaxis_Basica/ejemplos/Hola_mundo.py
python3 Aprendiendo-Python/01_Sintaxis_Basica/retos/r01_ficha_universitaria_resuelto.py
```

Consulta las [explicaciones paso a paso](EXPLICACIONES.md) y la [comparación de los tres lenguajes](COMPARACION.md). En `r02_edad_futura` se sigue la resta correcta del enunciado, aunque el programa C++ original la tiene invertida.
