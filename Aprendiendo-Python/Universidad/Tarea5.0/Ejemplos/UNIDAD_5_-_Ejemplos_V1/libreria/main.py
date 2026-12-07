# Sigue los datos desde el mensaje «El mayor es» hasta «El menor es».
from mayor import mayor
from menor import menor


def main():
    SIZE = 5
    arr = [25, 36, 8, 99, 45]

    print(f"El mayor es: {mayor(arr, SIZE)}")
    print(f"El menor es: {menor(arr, SIZE)}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
