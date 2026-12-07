# 11 · Herencia y polimorfismo en Python

Al recorrer un círculo y un rectángulo, la llamada a área es la misma. Cada objeto usa su fórmula: con radio 2 resulta 12.5664 y con lados 3 y 4 resulta 12.

C++ y C# marcan los métodos virtuales; C# exige `override` al sobrescribir. En Python se busca el método en la clase del objeto y luego en sus bases.

[Teoría de referencia en C++](../../Aprendiendo-Cplusplus/11_Herencia_Polimorfismo/teoria.md) · [Lectura línea por línea](EXPLICACIONES.md) · [Comparación](COMPARACION.md)

## Ejemplos y retos

- [ejemplos/herencia_estudiante.py](ejemplos/herencia_estudiante.py): El estudiante reutiliza el nombre y el saludo de Persona.
- [ejemplos/polimorfismo_animal.py](ejemplos/polimorfismo_animal.py): La misma llamada usa el método de la clase concreta de cada objeto.
- [retos/r01_vehiculo.py](retos/r01_vehiculo.py): La misma llamada usa el método de la clase concreta de cada objeto.
- [retos/r02_figuras.py](retos/r02_figuras.py): Dos figuras implementan la operación área con fórmulas distintas.
- [retos/r03_empleados.py](retos/r03_empleados.py): Cada tipo de empleado sabe calcular su propio salario.
