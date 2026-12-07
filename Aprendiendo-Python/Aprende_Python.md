# Guía básica de Python

## Tu primer programa

Python ejecuta las instrucciones del archivo en orden; la sangría agrupa las que pertenecen a la misma decisión o función.

Desde esta carpeta: `python3 01_Sintaxis_Basica/ejemplos/Hola_mundo.py`.

## Datos, entrada y decisiones

```python
nombre = input("Nombre: ")
edad = int(input("Edad: "))
if edad >= 18:
    print(f"{nombre} es mayor de edad")
else:
    print(f"{nombre} es menor de edad")
```

Con `Ana Ruiz` y `18`, se toma la primera rama. Con `17`, se toma la segunda. El operador `>=` incluye la igualdad. [Distinguir números, caracteres y texto](Fundamentos/Tipos_de_datos.md).

## Operadores

`+`, `-` y `*` suman, restan y multiplican. Con enteros, `%` calcula el residuo; `n % 2 == 0` identifica los pares. `7 / 2` da `3.5`; `7 // 2` da `3`. La división `//` redondea hacia abajo, también con negativos. Comprueba que el divisor sea distinto de cero.

## Funciones, ciclos y colecciones

```python
def promedio(notas):
    suma = 0
    for nota in notas:
        suma += nota
    return suma / len(notas)

print(promedio([60, 90]))
```

La llamada aporta dos notas. El acumulador pasa de 0 a 60 y después a 150. Se divide entre dos y se devuelve 75. La función presupone al menos una nota. Si se admite la colección vacía, hay que decidir qué mostrar antes de dividir. Un índice comienza en cero; el último es la longitud menos uno.

## Texto, referencias y archivos

`len(nombre)` cuenta los puntos de código. `nombre[:2]` toma hasta dos. Las cadenas no se modifican en su lugar. En cambio, si `b = a` y `a` es una lista, `b[0] = 9` actualiza la misma lista. Usa `a.copy()` si quieres una lista independiente de números.

`with open("notas.txt", "a", encoding="utf-8") as archivo:` abre para añadir. Dentro del bloque, `archivo.write("75\\n")` añade una línea. El archivo se cierra incluso si hay un error. El modo `"w"` reemplaza el contenido.

## Orden de estudio

1. Unidades 01–05: lectura, operaciones, condiciones, ciclos y funciones.
2. Unidades 06–09: índices, cadenas, registros y referencias.
3. Unidades 10–13: clases, polimorfismo, archivos y colecciones.
4. [Universidad](Universidad/README.md): aplica las mismas ideas a tareas, parciales y proyectos que guardan datos.

En cada ejercicio, predice primero una salida y busca un dato de frontera: cero, el primer índice o una cantidad exactamente igual al límite. [Índice de unidades](README.md) · [Guía original en C++](../Aprendiendo-Cplusplus/Aprende_C%2B%2B.md) · [Referencia del lenguaje](https://docs.python.org/es/3/tutorial/).
