# Sigue mostrarMenu, estaAprobado, obtenerMayor en el programa y observa la salida «ESTUDIANTE».
import sys
from dataclasses import dataclass


@dataclass
class Estudiante:
    nombre: str = ""
    edad: int = 0
    nota: float = 0.0


def main():
    estudiantes = [Estudiante() for _ in range(5)]

    opcion = 0
    aprobados = 0
    suma = 0.0
    promedio = 0.0
    mayor = 0.0

    # Registrar los cinco estudiantes
    for i in range(0, 5):
        print(f"\nESTUDIANTE {i + 1}")
        print("Nombre: ", end="", flush=True)
        estudiantes[i].nombre = leer_palabra()
        print("Edad: ", end="", flush=True)
        estudiantes[i].edad = int(leer_palabra())

        while estudiantes[i].edad <= 0:
            print("Edad invalida. Introduzca otra: ", end="", flush=True)
            estudiantes[i].edad = int(leer_palabra())

        print("Nota final: ", end="", flush=True)
        estudiantes[i].nota = float(leer_palabra())

        while (estudiantes[i].nota < 0) or (estudiantes[i].nota > 100):
            print("Nota invalida. Introduzca otra: ", end="", flush=True)
            estudiantes[i].nota = float(leer_palabra())

    while True:
        mostrarMenu()
        print("Seleccione una opcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        if opcion == 1:
            print("\nLISTA DE ESTUDIANTES")

            for i in range(0, 5):
                print(f"\nNombre: {estudiantes[i].nombre}")
                print(f"Edad: {estudiantes[i].edad}")
                print(f"Nota: {estudiantes[i].nota:.2f}")

                if estaAprobado(estudiantes[i].nota):
                    print("Estado: Aprobado")
                else:
                    print("Estado: Reprobado")
        elif opcion == 2:
            suma = 0
            aprobados = 0
            mayor = estudiantes[0].nota

            for i in range(0, 5):
                suma += estudiantes[i].nota

                mayor = obtenerMayor(mayor, estudiantes[i].nota)

                if estaAprobado(estudiantes[i].nota):
                    aprobados += 1

            promedio = suma / 5

            print("\nESTADISTICAS")
            print(f"Promedio: {promedio:.2f}")
            print(f"Nota mayor: {mayor:.2f}")
            print(f"Aprobados: {aprobados}")
            print(f"Reprobados: {5 - aprobados}")
        elif opcion == 0:
            print("Programa finalizado.")
        else:
            print("Opcion invalida.")

        if opcion == 0:
            break

    return 0


def mostrarMenu():
    print("\n===== CONTROL DE CALIFICACIONES =====")
    print("1. Mostrar estudiantes")
    print("2. Calcular estadisticas")
    print("0. Salir")


def estaAprobado(nota):
    if nota >= 70:
        return True

    return False


def obtenerMayor(nota1, nota2):
    if nota1 > nota2:
        return nota1
    else:
        return nota2


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
