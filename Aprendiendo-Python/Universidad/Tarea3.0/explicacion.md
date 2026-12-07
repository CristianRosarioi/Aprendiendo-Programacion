# Tarea3.0 · Resolución de los ejercicios · Python

## [1. Contar tipos de caracteres](tarea1.py)

Se lee una línea completa y se revisa carácter por carácter. Un mismo carácter puede contarse en más de una categoría: una `A` cuenta como mayúscula y como alfanumérica; un `7` cuenta como dígito y como alfanumérico. **Alfanumérico** significa letra o dígito, como en la clasificación alfanumérica del ejemplo `u3ej09.py` del profesor. Los espacios no se cuentan en ninguna de estas cinco categorías.

## [2. Nombre y apellido en vertical](tarea2.py)

El recorrido avanza por posiciones sucesivas del texto. El espacio entre el nombre y el apellido también ocupa una línea (se ve como una línea vacía).

## [3. Factura y descuento](tarea3.py)

Como en los ejemplos de estructuras `u3ej06.py` y `u3ej10.py`, se guardan varios datos en una sola variable de tipo `Factura`. Solo se leen los cuatro primeros miembros; los dos últimos se calculan. Las condiciones se revisan desde el monto mayor hasta el menor para aplicar un solo porcentaje.

| Monto bruto | Descuento |
| --- | --- |
| Menor que 20 000 | 0 % |
| Desde 20 000 hasta menos de 30 000 | 7 % |
| Desde 30 000 hasta menos de 50 000 | 10 % |
| Desde 50 000 en adelante | 14 % |

Con `Hola 2!` hay 1 mayúscula, 3 minúsculas, 1 dígito, 1 signo y 5 alfanuméricos. Las condiciones deben ser independientes: `H` aumenta dos contadores. Para comparar con el recorrido por bytes de C++, usa texto ASCII; el índice de un carácter Unicode puede no coincidir.

[Seguir cada instrucción](EXPLICACIONES.md)

[Material de referencia en C++](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Tarea3.0/explicacion.md).
