# Sigue getRandomNumber, writeNumber, openFile, closeFile en el programa y observa la salida «Escribiendo numeros».
import random

TOTAL_NUMBER = 10
LIMIT_NUMBER = 100


def main():
    oddFile = None
    evenFile = None

    oddFile = abrirNumeros("impares.txt")
    evenFile = abrirNumeros("pares.txt")

    number = 0

    # El generador de números aleatorios ya se inicializa al arrancar.
    print("Escribiendo numeros:\n\n", end="", flush=True)

    for i in range(0, TOTAL_NUMBER):
        number = getRandomNumber()
        print(f"{number}  ", end="", flush=True)

        if number % 2 == 0:
            writeNumber(evenFile, number)
        else:
            writeNumber(oddFile, number)

    closeFile(oddFile)
    closeFile(evenFile)
    print("\n\nTerminado!")

    return 0


def getRandomNumber():
    return residuo(random.randrange(2147483648), LIMIT_NUMBER) + 1


def writeNumber(file, number):
    file.write(f"{number}\n")


def abrirNumeros(fileName):
    file = None

    file = abrir_w(fileName)

    return file


def closeFile(file):
    if file is not None:
        file.close()


def residuo(a, b):
    # En C++ el signo del residuo es el del dividendo.
    resto = abs(a) % abs(b)

    return -resto if a < 0 else resto


def abrir_w(nombre):
    try:
        return open(nombre, "w", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
