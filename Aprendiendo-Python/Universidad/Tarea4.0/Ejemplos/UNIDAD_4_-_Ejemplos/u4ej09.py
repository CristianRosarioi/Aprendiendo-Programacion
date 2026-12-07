# Práctica u4ej09: sigue los argumentos, los valores iniciales y el resultado del código.
def main():
    CANT_VENDEDORES = 3
    CANT_TRIMESTRES = 4
    row = 0
    col = 0
    total_general = 0

    ventas = [[0.0] * CANT_TRIMESTRES for _ in range(CANT_VENDEDORES)]

    ventas_por_vendedor = [0.0] * CANT_VENDEDORES
    ventas_por_trimestre = [0.0] * CANT_TRIMESTRES
    trimestres = ["Ene-Mar", "Abr-Jun", "Jul-Sep", "Oct-Dic"]
    vendedores = ["Silvia", "Yeimy", "Maria"]
    ventas_por_vendedor[0] = 0
    ventas_por_vendedor[1] = 0
    ventas_por_vendedor[2] = 0
    ventas_por_trimestre[0] = 0
    ventas_por_trimestre[1] = 0
    ventas_por_trimestre[2] = 0
    ventas_por_trimestre[3] = 0

    # Inicializando el arreglo ventas
    ventas[row][col] = 50500
    col += 1
    ventas[row][col] = 48023
    col += 1
    ventas[row][col] = 35490
    col += 1
    ventas[row][col] = 49099
    col += 1
    col = 0
    row += 1
    ventas[row][col] = 56900
    col += 1
    ventas[row][col] = 34564
    col += 1
    ventas[row][col] = 68098
    col += 1
    ventas[row][col] = 55980
    col += 1
    col = 0
    row += 1
    ventas[row][col] = 89002
    col += 1
    ventas[row][col] = 54090
    col += 1
    ventas[row][col] = 43090
    col += 1
    ventas[row][col] = 34234
    col += 1

    # obtener totales por vendedor y totales por trimestre
    row = 0

    while row < CANT_VENDEDORES:
        col = 0

        while col < CANT_TRIMESTRES:
            ventas_por_vendedor[row] += ventas[row][col]
            ventas_por_trimestre[col] += ventas[row][col]
            total_general += ventas[row][col]
            col += 1

        row += 1

    print(f"{"Vendedor":<10}", end="", flush=True)

    col = 0

    while col < CANT_TRIMESTRES:
        print(f"{trimestres[col]:>12}", end="", flush=True)

        col += 1

    print(f"{"Total":>12}")

    for i in range(0, (5 * 12 + 10)):
        print("-", end="", flush=True)

    print()

    row = 0

    while row < CANT_VENDEDORES:
        print(f"{vendedores[row]:<10}", end="", flush=True)

        col = 0

        while col < CANT_TRIMESTRES:
            print(f"{ventas[row][col]:>12.2f}", end="", flush=True)

            col += 1

        print(f"{ventas_por_vendedor[row]:>12.2f}", end="", flush=True)
        print()

        row += 1

    print()
    print(f"{"Total":<10}", end="", flush=True)

    col = 0

    while col < CANT_TRIMESTRES:
        print(f"{ventas_por_trimestre[col]:>12.2f}", end="", flush=True)

        col += 1

    print(f"{total_general:>12.2f}\n")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
