# Sigue los datos desde el mensaje «DATOS DEL MONO» hasta «Mayor cantidad ingerida por un mono en un dia».
import sys


def main():
    MONOS = 3
    DIAS = 7

    comida = [[0.0] * DIAS for _ in range(MONOS)]

    totalComida = 0
    promedioDiario = 0.0
    menor = 0.0
    mayor = 0.0
    mono = 0
    dia = 0

    # Capturar los datos de los tres monos.
    mono = 0

    while mono < MONOS:
        print(f"\nDATOS DEL MONO {mono + 1}")

        dia = 0

        while dia < DIAS:
            print(f"Libras de comida del dia {dia + 1}: ", end="", flush=True)
            comida[mono][dia] = float(leer_palabra())

            while comida[mono][dia] < 0:
                print("La cantidad no puede ser negativa.")
                print("Ingrese nuevamente las libras: ", end="", flush=True)
                comida[mono][dia] = float(leer_palabra())

            dia += 1

        mono += 1

    # Tomar el primer dato como referencia.
    menor = comida[0][0]
    mayor = comida[0][0]

    # Procesar las 21 cantidades almacenadas.
    mono = 0

    while mono < MONOS:
        dia = 0

        while dia < DIAS:
            totalComida += comida[mono][dia]

            if comida[mono][dia] < menor:
                menor = comida[mono][dia]

            if comida[mono][dia] > mayor:
                mayor = comida[mono][dia]

            dia += 1

        mono += 1

    # Promedio por dia de los tres monos juntos.
    promedioDiario = totalComida / DIAS

    print("\nREPORTE DE ALIMENTACION")
    print(
        f"Promedio diario de los tres monos juntos: {promedioDiario:.2f} libras")
    print(f"Menor cantidad ingerida por un mono en un dia: {menor:.2f} libras")
    print(f"Mayor cantidad ingerida por un mono en un dia: {mayor:.2f} libras")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
