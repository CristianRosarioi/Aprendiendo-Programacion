# El tamaño aleatorio está entre 10 y 30. Aquí las posiciones comienzan en cero; leerlas sin inicializar en C++ no produce un valor previsto.
import random


def main():
    # El generador de números aleatorios ya se inicializa al arrancar.
    tamano = random.randrange(2147483648) % 21 + 10

    # de 0 a 20
    print(f"Tamano del arreglo: {tamano}\n")

    arreglo = [0] * (tamano)

    print("Imprimiendo el arreglo\n", end="", flush=True)

    for i in range(0, tamano):
        print(f"{i}: {arreglo[i]}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
