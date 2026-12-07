# Sigue los datos desde el mensaje «Nombre» hasta «Estado: Reprobado».
import sys
from dataclasses import dataclass


@dataclass
class Estudiante:
    nombre: str = ""
    edad: int = 0
    nota: float = 0.0


def main():
    alumno = [Estudiante()]

    # Puntero a la estructura
    ptr = alumno

    # Registrar los datos
    print("Nombre: ", end="", flush=True)
    ptr[0].nombre = leer_palabra()
    print("Edad: ", end="", flush=True)
    ptr[0].edad = int(leer_palabra())
    print("Nota: ", end="", flush=True)
    ptr[0].nota = float(leer_palabra())

    # Mostrar los datos
    print("\nDATOS DEL ESTUDIANTE")
    print(f"Nombre: {ptr[0].nombre}")
    print(f"Edad: {ptr[0].edad}")
    print(f"Nota: {ptr[0].nota:.6g}")

    # Verificar si aprobo
    if ptr[0].nota >= 70:
        print("Estado: Aprobado")
    else:
        print("Estado: Reprobado")

    return 0


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())

if __name__ == "__main__":
    raise SystemExit(main())
