# Sigue los datos desde el mensaje «MAQUINA DE BEBIDAS» hasta «Total de dinero recaudado».
import sys
from dataclasses import dataclass


@dataclass
class Bebida:
    nombreBebida: str = ""
    precioBebida: float = 0.0
    cantidadEnMaquina: int = 0


def main():
    bebidas = [Bebida() for _ in range(5)]

    opcion = 0
    posicion = 0
    i = 0
    dinero = 0.0
    cambio = 0.0
    totalVentas = 0

    # Datos iniciales de las cinco bebidas.
    bebidas[0].nombreBebida = "Botella de Agua"
    bebidas[0].precioBebida = 20.00
    bebidas[0].cantidadEnMaquina = 20
    bebidas[1].nombreBebida = "Coca Cola"
    bebidas[1].precioBebida = 25.00
    bebidas[1].cantidadEnMaquina = 20
    bebidas[2].nombreBebida = "Seven Up"
    bebidas[2].precioBebida = 25.00
    bebidas[2].cantidadEnMaquina = 20
    bebidas[3].nombreBebida = "Montain Dew"
    bebidas[3].precioBebida = 30.00
    bebidas[3].cantidadEnMaquina = 20
    bebidas[4].nombreBebida = "Jugo V8"
    bebidas[4].precioBebida = 50.00
    bebidas[4].cantidadEnMaquina = 20

    while True:
        print("\nMAQUINA DE BEBIDAS")
        print("+--------+----------------------+----------+------------+")
        print(
            f"| {"Opcion":<6} | {"Bebida":<20} | {"Precio":<8} | {"Existencia":<10} |")
        print("+--------+----------------------+----------+------------+")

        i = 0

        while i < len(bebidas):
            print(
                f"| {i + 1:<6} | {bebidas[i].nombreBebida:<20} | {bebidas[i].precioBebida:<8.2f} | {bebidas[i].cantidadEnMaquina:<10} |")

            i += 1

        print("+--------+----------------------+----------+------------+")
        print("0. Salir")
        print("Seleccione una opcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        while (opcion < 0) or (opcion > 5):
            print("Opcion invalida. Escriba de 0 a 5: ", end="", flush=True)
            opcion = int(leer_palabra())

        if opcion != 0:
            posicion = opcion - 1

            if bebidas[posicion].cantidadEnMaquina == 0:
                print("Esta bebida esta agotada.")
            else:
                print(f"Bebida seleccionada: {bebidas[posicion].nombreBebida}")
                print("Introduzca el monto de dinero: ", end="", flush=True)
                dinero = float(leer_palabra())

                while (dinero < 20.00) or (dinero < bebidas[posicion].precioBebida):
                    if dinero < 20.00:
                        print("El monto debe ser de al menos 20.00.")
                    else:
                        print("El monto no alcanza para esta bebida.")

                    print("Introduzca nuevamente el monto: ", end="", flush=True)
                    dinero = float(leer_palabra())

                cambio = dinero - bebidas[posicion].precioBebida
                bebidas[posicion].cantidadEnMaquina -= 1
                totalVentas += bebidas[posicion].precioBebida

                print(f"Retire su bebida: {bebidas[posicion].nombreBebida}")
                print(f"Su cambio es: {cambio:.2f}")

        if opcion == 0:
            break

    print(f"\nTotal de dinero recaudado: {totalVentas:.2f}")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
