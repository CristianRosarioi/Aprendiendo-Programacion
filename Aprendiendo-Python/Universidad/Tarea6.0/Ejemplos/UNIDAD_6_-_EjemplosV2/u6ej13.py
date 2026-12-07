# Sigue los datos desde el mensaje «El valor de a es» hasta «La direccion de a es».
def main():
    a = [45]

    print(f"El valor de a es: {a[0]}")
    print(f"La direccion de a es: a[{0}]")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
