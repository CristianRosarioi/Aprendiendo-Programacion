# Sigue los datos desde el mensaje «Usted ha ganado un incentivo especial» hasta «Las ventas fuero».
def main():
    ventas = 325350.00
    incentivo = 0
    TASA_INCENTIVO = 4

    if ventas >= 500000.0:
        incentivo = ventas * (TASA_INCENTIVO / 100.0)

        print(
            f"Usted ha ganado un incentivo especial.\nEl monto de su incentivo es: {incentivo:.6g}")

    print(f"Las ventas fueron: {ventas:.6g}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
