# 03 · Condicionales en C#

Comprueba primero si la nota pertenece a 0–100. Ordena los umbrales de mayor a menor: una nota de 95 también cumple `>= 70`, pero merece la primera categoría.

`if` y `else` expresan las mismas decisiones; Python escribe `elif` y usa sangría. `switch` en C++ y C# y `match` en Python escogen una opción discreta.

[Teoría de referencia en C++](../../Aprendiendo-Cplusplus/03_Condicionales/teoria.md) · [Lectura línea por línea](EXPLICACIONES.md) · [Comparación](COMPARACION.md)

## Ejemplos y retos

- [ejemplos/ejemplo_if_else.cs](ejemplos/ejemplo_if_else.cs): Evalúa primero el intervalo válido y después los umbrales de la nota.
- [ejemplos/ejemplo_switch_menu.cs](ejemplos/ejemplo_switch_menu.cs): Ejecuta una sola opción del menú, incluido el caso inválido.
- [ejemplos/ejemplo_ternario.cs](ejemplos/ejemplo_ternario.cs): Elige entre dos textos con una expresión condicional.
- [retos/r01_mayor_edad_nota_resuelto.cs](retos/r01_mayor_edad_nota_resuelto.cs): Evalúa la edad y la calificación antes de imprimir la ficha.
- [retos/r02_rangos_notas_resuelto.cs](retos/r02_rangos_notas_resuelto.cs): Evalúa la edad y la calificación antes de imprimir la ficha.
- [retos/r03_dia_semana.cs](retos/r03_dia_semana.cs): Asocia los números del 1 al 7 con los días de la semana.
