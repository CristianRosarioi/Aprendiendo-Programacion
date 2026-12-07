# Sigue los datos desde el mensaje «Cuantos dias de venta desea procesar?» hasta «Venta promedio: RD$».
import sys


def main():
    ventas = []
    indiceVentas = 0
    total = 0.0
    promedio = 0.0

    # Promedio de ventas
    numDias = 0
    contador = 0

    # Variable contador
    # Lee el numero de dias de ventas
    print("Cuantos dias de venta desea procesar? ", end="", flush=True)
    numDias = int(leer_palabra())

    # Asigna dinamicamente un arreglo lo suficientemente grande
    # para almacenar la cantidad de ventas
    ventas = [0.0] * (numDias)

    # Lee las ventas para cada dia
    contador = 0

    while contador < numDias:
        print(f"Dia {(contador + 1)}: ", end="", flush=True)
        ventas[indiceVentas + contador] = float(leer_palabra())

        contador += 1

    # Calcula la venta total
    contador = 0

    while contador < numDias:
        total += ventas[indiceVentas + contador]

        # total += *(ventas + contador);
        # total += *ventas++;
        contador += 1

    # Calcula el promedio
    promedio = total / numDias

    # Despliega el resultado
    print(f"\n\nVentas totales: RD${total:.2f}")
    print(f"Venta promedio: RD${promedio:.2f}")

    # Libera la memoria dinamicamente asignada
    # La memoria se libera cuando el arreglo deja de tener referencias.
    ventas = []

    # Hacemos que el puntero ventas apunte a NULL
    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
