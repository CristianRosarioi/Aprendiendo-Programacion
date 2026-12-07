# Sigue los datos desde el mensaje «Cantidad de comida del dia» hasta «Mayor cantidad de comida».
import sys


def main():
    comida = [[0.0] * 7 for _ in range(3)]

    total = 0
    menor = 0.0
    mayor = 0.0

    for mono in range(0, 3):
        print(f"\nMONO {mono + 1}")

        for dia in range(0, 7):
            while True:
                print(
                    f"Cantidad de comida del dia {dia + 1}: ", end="", flush=True)
                comida[mono][dia] = float(leer_palabra())

                if comida[mono][dia] < 0:
                    print("La cantidad no puede ser negativa.")

                if not (comida[mono][dia] < 0):
                    break

            total = total + comida[mono][dia]

            if (mono == 0) and (dia == 0):
                menor = comida[mono][dia]
                mayor = comida[mono][dia]
            else:
                if comida[mono][dia] < menor:
                    menor = comida[mono][dia]

                if comida[mono][dia] > mayor:
                    mayor = comida[mono][dia]

    print("\nREPORTE SEMANAL")
    print(f"Promedio diario de los tres monos: {total / 7:.6g} libras")
    print(f"Menor cantidad de comida: {menor:.6g} libras")
    print(f"Mayor cantidad de comida: {mayor:.6g} libras")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
