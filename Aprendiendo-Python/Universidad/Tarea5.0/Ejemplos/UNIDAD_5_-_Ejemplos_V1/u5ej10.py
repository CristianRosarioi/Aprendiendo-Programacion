# Sigue imprimePostre en el programa y observa la salida «Postre 1».
def main():
    imprimePostre("Chocolate")
    return 0

def imprimePostre(a = "Brownie", b = "Tres leche", c = "Frape de Macadamia"):
    print(f"Postre 1: {a}")
    print(f"Postre 2: {b}")
    print(f"Postre 3: {c}")

if __name__ == "__main__":
    raise SystemExit(main())
