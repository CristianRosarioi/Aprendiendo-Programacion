# Práctica u6ej11: sigue los argumentos, los valores iniciales y el resultado del código.
import random


def main():
    numeros = []

    # Obtiene un arreglo de 5 numeros aleatorios
    numeros = getRandomNums(5, 10)

    # Despliega los numeros
    for contador in range(0, 5):
        print(f"{numeros[contador]}")

    # Libera la memoria
    # La memoria se libera cuando el arreglo deja de tener referencias.
    numeros = []

    return 0


def getRandomNums(num, divisor):
    arr = []

    # Arreglo para almacenar los numeros
    # Retorna NULL si num es cero o negativo
    if num <= 0:
        return None

    # Asigna dinamicamente el arreglo
    arr = [0] * (num)

    # Coloca la semilla para la generacion aleatoria de los numeros
    # El generador de números aleatorios ya se inicializa al arrancar.
    # Poblar el arreglo con numeros aleatorios
    for contador in range(0, num):
        arr[contador] = residuo(random.randrange(2147483648), divisor) + 1

    # Retorna el puntero
    return arr


def residuo(a, b):
    # En C++ el signo del residuo es el del dividendo.
    resto = abs(a) % abs(b)

    return -resto if a < 0 else resto


if __name__ == "__main__":
    raise SystemExit(main())
