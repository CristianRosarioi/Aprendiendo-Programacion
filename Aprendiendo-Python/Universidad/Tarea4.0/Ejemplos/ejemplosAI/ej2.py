# Sigue los datos desde el mensaje «Cantidad de numeros» hasta «El numero mayor es».
import sys


def main():
    numeros = []
    cantidad = 0
    numero = 0
    mayor = 0
    contador = 0
    i = 0

    print("Cantidad de numeros: ", end="", flush=True)
    cantidad = int(leer_palabra())

    while cantidad < 0:
        print("La cantidad no puede ser negativa: ", end="", flush=True)
        cantidad = int(leer_palabra())

    contador = 0

    while contador < cantidad:
        print(f"Numero {contador + 1}: ", end="", flush=True)
        numero = int(leer_palabra())
        numeros.append(numero)

        contador += 1

    if len(numeros) == 0:
        print("No se ingresaron numeros.")
    else:
        mayor = numeros[0]
        i = 1

        while i < len(numeros):
            if numeros[i] > mayor:
                mayor = numeros[i]

            i += 1

        print(f"El numero mayor es: {mayor}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
