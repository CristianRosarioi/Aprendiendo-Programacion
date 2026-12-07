# Sigue los datos desde el mensaje «Me pasaro».
import sys


def main():
    print(f"Me pasaron {len(sys.argv)} argumentos.")

    for i in range(1, len(sys.argv)):
        print(f"{sys.argv[i]}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
