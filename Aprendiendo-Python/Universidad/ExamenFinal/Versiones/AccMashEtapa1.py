# Sigue mostrarNegocio, mostrarMenu, entregarPedido en el programa y observa la salida «Seleccione una opcion (1-5)».
import sys


def main():
    opcion = 0

    mostrarNegocio()
    mostrarMenu()
    print("\nSeleccione una opcion (1-5): ", end="", flush=True)
    opcion = int(leer_palabra())
    entregarPedido(opcion)

    return 0


def mostrarNegocio():
    print("===============================================================")
    print("                       ACCESORIOS MASHIAJ")
    print("                     Tu perfumeria preferida")
    print("===============================================================")


def mostrarMenu():
    print("\n                      MENU DE PERFUMES\n")
    print("+--------+------------------------------------------+------------+")
    print(f"| {"Opcion":<6} | {"Perfume":<40} | {"Precio RD$":>10} |")
    print("+--------+------------------------------------------+------------+")
    print(f"| {"1":<6} | {"One Million 3.4 oz":<40} | {5000.00:>10.2f} |")
    print(f"| {"2":<6} | {"Armani Acqua di Gio 3.4 oz":<40} | {7500.00:>10.2f} |")
    print(
        f"| {"3":<6} | {"Dolce Gabbana Light Blue 4.2 oz":<40} | {4200.00:>10.2f} |")
    print(f"| {"4":<6} | {"Nautica Voyage 3.4 oz":<40} | {2500.00:>10.2f} |")
    print(f"| {"5":<6} | {"Valentino Born in Roma 3.4 oz":<40} | {6500.00:>10.2f} |")
    print("+--------+------------------------------------------+------------+")


def entregarPedido(opcion):
    if opcion == 1:
        print("\nAqui esta su pedido: One Million 3.4 oz")
    elif opcion == 2:
        print("\nAqui esta su pedido: Armani Acqua di Gio 3.4 oz")
    elif opcion == 3:
        print("\nAqui esta su pedido: Dolce Gabbana Light Blue 4.2 oz")
    elif opcion == 4:
        print("\nAqui esta su pedido: Nautica Voyage 3.4 oz")
    elif opcion == 5:
        print("\nAqui esta su pedido: Valentino Born in Roma 3.4 oz")
    else:
        print("\nOpcion invalida. Seleccione del 1 al 5.")


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
