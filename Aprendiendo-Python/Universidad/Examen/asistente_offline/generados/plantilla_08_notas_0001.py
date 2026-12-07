# Enunciado: Promediar solo notas aprobadas.
import sys


def main():
    cantidad = 0

    # Numero de notas que se leeran.
    suma = 0
    seleccionadas = 0

    # Acumulador y contador empiezan en 0.
    print("Cantidad positiva de notas: ", end="", flush=True)
    cantidad = int(leer_palabra())

    while cantidad <= 0:
        print("Debe ser positiva. Otra cantidad: ", end="", flush=True)
        cantidad = int(leer_palabra())

    for i in range(0, cantidad):
        nota = 0

        # Nota de esta iteracion (se supone entre 0 y 100).
        print("Nota: ", end="", flush=True)
        nota = int(leer_palabra())

        if nota >= 70:
            # Solo las aprobadas.
            suma += nota
            seleccionadas += 1

    if seleccionadas == 0:
        print("No hay notas seleccionadas; no existe promedio.")
    else:
        # Convertir antes de / evita perder decimales por division entera.
        promedio = float(suma) / seleccionadas
        print(f"Promedio: {promedio:.6g}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
