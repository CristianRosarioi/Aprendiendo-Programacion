# Sigue los datos desde el mensaje «Ingrese el numero desde» hasta «No hay multiplos de 7 en ese intervalo».
import sys


def main():
    numDesde = 0
    numHasta = 0

    print("Ingrese el numero desde: ", end="", flush=True)
    numDesde = int(leer_palabra())
    print("Ingrese el numero hasta: ", end="", flush=True)
    numHasta = int(leer_palabra())

    while numDesde >= numHasta:
        print("El primer numero debe ser menor que el segundo.")
        print("Ingrese el numero desde: ", end="", flush=True)
        numDesde = int(leer_palabra())
        print("Ingrese el numero hasta: ", end="", flush=True)
        numHasta = int(leer_palabra())

    suma = 0
    cantidad = 0
    numero = numDesde

    while numero <= numHasta:
        if numero % 7 == 0:
            suma += numero
            cantidad += 1

        numero += 1

    if cantidad > 0:
        print(f"Promedio: {suma / cantidad:.6g}")
    else:
        print("No hay multiplos de 7 en ese intervalo.")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
