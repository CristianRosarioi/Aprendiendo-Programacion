# Promedia tres notas enteras y calcula el residuo de las dos primeras.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())

print("Tres notas: ", end="", flush=True)
primera = int(next(palabras))
segunda = int(next(palabras))
tercera = int(next(palabras))

promedio = (primera + segunda + tercera) / 3

print(f"Promedio: {promedio:.6g}")

if segunda == 0:
    print("No hay residuo al dividir entre cero")
else:
    # Como en C++, el residuo conserva el signo del dividendo.
    residuo = abs(primera) % abs(segunda)

    if primera < 0:
        residuo = -residuo

    print(f"Residuo: {residuo}")
