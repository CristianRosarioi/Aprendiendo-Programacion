# Sigue los datos desde el mensaje «Lista de los estudiantes» hasta «LA NOTA MAYOR ES».
from dataclasses import dataclass


@dataclass
class Estudiantes:
    matricula: str = ""
    primernombre: str = ""
    primerapellido: str = ""
    edad: int = 0
    sexo: str = ""
    notafinal: float = 0.0


def main():
    estudiantes = [Estudiantes() for _ in range(4)]

    # Estudiante 0
    estudiantes[0].matricula = "121128"
    estudiantes[0].primernombre = "Cristian"
    estudiantes[0].primerapellido = "Rosario"
    estudiantes[0].edad = 29
    estudiantes[0].sexo = 'M'
    estudiantes[0].notafinal = 84

    # Estudiante 1
    estudiantes[1].matricula = "212321"
    estudiantes[1].primernombre = "Manuel"
    estudiantes[1].primerapellido = "martinez"
    estudiantes[1].edad = 36
    estudiantes[1].sexo = 'M'
    estudiantes[1].notafinal = 93

    # Estudiante 2
    estudiantes[2].matricula = "323651"
    estudiantes[2].primernombre = "Madelin"
    estudiantes[2].primerapellido = "Baez"
    estudiantes[2].edad = 19
    estudiantes[2].sexo = 'F'
    estudiantes[2].notafinal = 78

    # Estudiante 3
    estudiantes[3].matricula = "214659"
    estudiantes[3].primernombre = "Esther"
    estudiantes[3].primerapellido = "Beltre"
    estudiantes[3].edad = 18
    estudiantes[3].sexo = 'F'
    estudiantes[3].notafinal = 71

    print("\nLista de los estudiantes:")
    print("Matricula | Nombre | Apellido | Edad | Sexo | Nota")
    print("------------------------------------------------")

    for i in range(0, 4):
        print(f"{estudiantes[i].matricula} | {estudiantes[i].primernombre} | {estudiantes[i].primerapellido} | {estudiantes[i].edad} | {estudiantes[i].sexo} | {estudiantes[i].notafinal:.6g}")

    notamayor = estudiantes[0].notafinal

    for i in range(1, 4):
        if estudiantes[i].notafinal > notamayor:
            notamayor = estudiantes[i].notafinal

    print(f"\nLA NOTA MAYOR ES: {notamayor:.6g}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
