# Sigue leeNumero, duplicaValor en el programa y observa la salida «Ese valor duplicado es».
import sys


def main():
    numero = [0]

    # Llama a leeNumero y pasa la direccion de memoria de numero
    leeNumero(numero)

    # Llama a duplicaValor y pasa la direccion de memoria de numero
    duplicaValor(numero)

    # Despliega el valor en numero
    print(f"Ese valor duplicado es {numero[0]}")

    return 0


def leeNumero(pedir):
    print("Entre un numero entero: ", end="", flush=True)
    pedir[0] = int(leer_palabra())


def duplicaValor(val):
    val[0] *= 2


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
