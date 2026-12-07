# Sigue los datos desde el mensaje «Lista de los estudiantes» hasta «LA NOTA MAYOR ES».
import copy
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
    estudiantes = []

    estudiante = Estudiantes()

    i = 0

    # Primer estudiante.
    estudiante.matricula = "121128"
    estudiante.primernombre = "Cristian"
    estudiante.primerapellido = "Rosario"
    estudiante.edad = 29
    estudiante.sexo = 'M'
    estudiante.notafinal = 84

    estudiantes.append(copy.deepcopy(estudiante))

    # Segundo estudiante.
    estudiante.matricula = "212321"
    estudiante.primernombre = "Manuel"
    estudiante.primerapellido = "martinez"
    estudiante.edad = 36
    estudiante.sexo = 'M'
    estudiante.notafinal = 93

    estudiantes.append(copy.deepcopy(estudiante))

    # Tercer estudiante.
    estudiante.matricula = "323651"
    estudiante.primernombre = "Madelin"
    estudiante.primerapellido = "Baez"
    estudiante.edad = 19
    estudiante.sexo = 'F'
    estudiante.notafinal = 78

    estudiantes.append(copy.deepcopy(estudiante))

    # Cuarto estudiante.
    estudiante.matricula = "214659"
    estudiante.primernombre = "Esther"
    estudiante.primerapellido = "Beltre"
    estudiante.edad = 18
    estudiante.sexo = 'F'
    estudiante.notafinal = 71

    estudiantes.append(copy.deepcopy(estudiante))
    print("\nLista de los estudiantes:")
    print("Matricula | Nombre | Apellido | Edad | Sexo | Nota")
    print("------------------------------------------------")

    i = 0

    while i < len(estudiantes):
        print(f"{estudiantes[i].matricula} | {estudiantes[i].primernombre} | {estudiantes[i].primerapellido} | {estudiantes[i].edad} | {estudiantes[i].sexo} | {estudiantes[i].notafinal:.6g}")

        i += 1

    notamayor = estudiantes[0].notafinal
    i = 1

    while i < len(estudiantes):
        if estudiantes[i].notafinal > notamayor:
            notamayor = estudiantes[i].notafinal

        i += 1

    print(f"\nLA NOTA MAYOR ES: {notamayor:.6g}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
