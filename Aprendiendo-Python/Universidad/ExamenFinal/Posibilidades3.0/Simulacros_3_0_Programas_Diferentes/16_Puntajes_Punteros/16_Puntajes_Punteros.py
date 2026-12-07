# SIMULACRO 16 - ANALISIS DE PUNTAJES CON MEMORIA DINAMICA Pedir N notas, mostrarlas, calcular promedio, mayor, menor y ordenar. Practica: int*, new[], delete[], aritmetica de punteros, funciones, switch.
import sys


def leerPuntajes(p, cantidad):
    for i in range(0, cantidad):
        valor = 0

        print(f"Puntaje {i + 1} (0-100): ", end="", flush=True)
        valor = int(leer_palabra())

        while (valor < 0) or (valor > 100):
            print("Introduzca un valor entre 0 y 100: ", end="", flush=True)
            valor = int(leer_palabra())

        p[i] = valor

        # Equivale a p[i]; usa indireccion del puntero


def mostrar(p, cantidad):
    for i in range(0, cantidad):
        print(f"{p[i]} ", end="", flush=True)

    print()


def promedio(p, cantidad):
    suma = 0

    for i in range(0, cantidad):
        suma += p[i]

    return float(suma) / cantidad


def extremos(p, cantidad):
    mayor = p[0]
    menor = p[0]

    for i in range(1, cantidad):
        if p[i] > mayor:
            mayor = p[i]

        if p[i] < menor:
            menor = p[i]

    print(f"Mayor: {mayor} | Menor: {menor}")


def ordenar(p, cantidad):
    # Ordenamiento burbuja en el mismo arreglo dinamico
    for i in range(0, cantidad - 1):
        for j in range(0, cantidad - 1 - i):
            if p[j] > p[j + 1]:
                temporal = p[j]
                p[j] = p[j + 1]
                p[j + 1] = temporal

    print("Arreglo ordenado.\n", end="", flush=True)


def guardar(p, cantidad):
    archivo = abrir_w("puntajes.txt")

    if archivo is None:
        print("Error al guardar.\n", end="", flush=True)

        return

    archivo.write(f"Cantidad: {cantidad}\n")

    for i in range(0, cantidad):
        archivo.write(f"{p[i]}\n")

    archivo.write(f"Promedio: {promedio(p, cantidad):.2f}\n")

    if archivo is not None:
        archivo.close()

    print("Resultados guardados.\n", end="", flush=True)


def main():
    cantidad = 0

    print("¿Cuantos puntajes (1-100)? ", end="", flush=True)
    cantidad = int(leer_palabra())

    while (cantidad < 1) or (cantidad > 100):
        print("Introduzca una cantidad entre 1 y 100: ", end="", flush=True)
        cantidad = int(leer_palabra())

    puntajes = [0] * (cantidad)

    # Memoria reservada durante la ejecucion
    leerPuntajes(puntajes, cantidad)

    opcion = 0

    while True:
        print("\n=== PUNTAJES ===\n1. Mostrar\n2. Promedio\n3. Mayor y menor\n4. Ordenar\n5. Guardar en archivo\n0. Salir\nOpcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        if opcion == 1:
            mostrar(puntajes, cantidad)
        elif opcion == 2:
            print(f"Promedio: {promedio(puntajes, cantidad):.2f}")
        elif opcion == 3:
            extremos(puntajes, cantidad)
        elif opcion == 4:
            ordenar(puntajes, cantidad)
        elif opcion == 5:
            guardar(puntajes, cantidad)
        elif opcion == 0:
            pass
        else:
            print("Opcion invalida.\n", end="", flush=True)

        if opcion == 0:
            break

    # La memoria se libera cuando el arreglo deja de tener referencias.
    # Liberar la memoria dinamica
    puntajes = []

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())


def abrir_w(nombre):
    try:
        return open(nombre, "w", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
