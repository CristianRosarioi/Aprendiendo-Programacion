# Sigue los datos desde el mensaje «Elemento» hasta «Edad Promedio es».
def main():
    SIZE = 5

    # Declarando e inicializando el arreglo con valores
    edades = [23, 34, 55, 25, 58]
    sumatoria = 0

    for i in range(0, SIZE):
        print(f"Elemento {i}: {edades[i]}")

        sumatoria += edades[i]

    print(f"Edad Promedio es {sumatoria / SIZE:.6g}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
