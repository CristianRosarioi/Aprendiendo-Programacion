# 10 · Programación orientada a objetos en C#

Una cuenta comienza con saldo válido. Un retiro solo cambia el estado si el monto es positivo y no supera el saldo; así dos llamadas sucesivas ven el estado actualizado.

C++ y C# tienen acceso `private`. En Python `_saldo` indica por convención que el atributo es interno; una propiedad permite consultarlo sin ofrecer un setter.

[Teoría de referencia en C++](../../Aprendiendo-Cplusplus/10_POO/teoria.md) · [Lectura línea por línea](EXPLICACIONES.md) · [Comparación](COMPARACION.md)

## Ejemplos y retos

- [ejemplos/clase_cuenta.cs](ejemplos/clase_cuenta.cs): Solo la cuenta puede cambiar su saldo; un retiro inválido no lo altera.
- [ejemplos/clase_estudiante.cs](ejemplos/clase_estudiante.cs): El constructor inicializa el objeto y luego se actualiza su nombre.
- [retos/r01_clase_rectangulo.cs](retos/r01_clase_rectangulo.cs): Calcula área y perímetro a partir de las dimensiones privadas del mismo objeto.
- [retos/r02_cuenta_bancaria.cs](retos/r02_cuenta_bancaria.cs): Reutiliza el saldo de la misma cuenta durante todo el menú.
- [retos/r03_estudiante_validacion.cs](retos/r03_estudiante_validacion.cs): El método que asigna la nota protege el intervalo 0–100.
