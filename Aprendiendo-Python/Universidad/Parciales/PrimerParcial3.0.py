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
    estudiante1 = Estudiantes("121128", "Cristian", "Rosario", 29, 'M', 84)
    estudiante2 = Estudiantes("212321", "Manuel", "Martinez", 36, 'M', 93)
    estudiante3 = Estudiantes("323651", "Madelin", "Baez", 19, 'F', 78)
    estudiante4 = Estudiantes("214659", "Esther", "Beltre", 18, 'F', 71)

    notamayor = 0.0

    print("\nLista de los estudiantes:\n")
    print("+------------+---------------+---------------+--------+--------+----------+")
    print(f"| {"Matricula":<10} | {"Nombre":<13} | {"Apellido":<13} | {"Edad":<6} | {"Sexo":<6} | {"Nota":<8} |")
    print("+------------+---------------+---------------+--------+--------+----------+")
    print(f"| {estudiante1.matricula:<10} | {estudiante1.primernombre:<13} | {estudiante1.primerapellido:<13} | {estudiante1.edad:<6} | {estudiante1.sexo:<6} | {estudiante1.notafinal:<8.2f} |")
    print(f"| {estudiante2.matricula:<10} | {estudiante2.primernombre:<13} | {estudiante2.primerapellido:<13} | {estudiante2.edad:<6} | {estudiante2.sexo:<6} | {estudiante2.notafinal:<8.2f} |")
    print(f"| {estudiante3.matricula:<10} | {estudiante3.primernombre:<13} | {estudiante3.primerapellido:<13} | {estudiante3.edad:<6} | {estudiante3.sexo:<6} | {estudiante3.notafinal:<8.2f} |")
    print(f"| {estudiante4.matricula:<10} | {estudiante4.primernombre:<13} | {estudiante4.primerapellido:<13} | {estudiante4.edad:<6} | {estudiante4.sexo:<6} | {estudiante4.notafinal:<8.2f} |")
    print("+------------+---------------+---------------+--------+--------+----------+")

    if ((estudiante1.notafinal >= estudiante2.notafinal) and (estudiante1.notafinal >= estudiante3.notafinal)) and (estudiante1.notafinal >= estudiante4.notafinal):
        notamayor = estudiante1.notafinal
    elif ((estudiante2.notafinal >= estudiante1.notafinal) and (estudiante2.notafinal >= estudiante3.notafinal)) and (estudiante2.notafinal >= estudiante4.notafinal):
        notamayor = estudiante2.notafinal
    elif ((estudiante3.notafinal >= estudiante1.notafinal) and (estudiante3.notafinal >= estudiante2.notafinal)) and (estudiante3.notafinal >= estudiante4.notafinal):
        notamayor = estudiante3.notafinal
    else:
        notamayor = estudiante4.notafinal

    print(f"\nLA NOTA MAYOR ES: {notamayor:.2f}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
