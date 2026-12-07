# Sigue los datos desde el mensaje «Entre los elementos de las filas» hasta «Cantidad de columnas en la fila».
import sys

palabras = (p for linea in sys.stdin for p in linea.split())

matriz = []

while True:
    print("\nEntre los elementos de las filas")

    fila = []

    for palabra in palabras:
        try:
            fila.append(int(palabra))
        except ValueError:
            # La letra que termina la fila también responde a la pregunta.
            respuesta = palabra

            break
    else:
        respuesta = "n"

    matriz.append(fila)
    print("\nOTRA FILA ? s/n: ", end="")

    if respuesta.lower() != "s":
        break

print(f"\n\nCantidad de filas = {len(matriz)}")

for f, fila in enumerate(matriz):
    print(
        f"\nCantidad de columnas en la fila {f} es {len(fila)}\nEstos elementos son: ")

    for numero in fila:
        print(numero, end=" ")

    print()
