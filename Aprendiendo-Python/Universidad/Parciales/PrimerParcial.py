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


notamayor = 0.0

estudiante1 = Estudiantes()
estudiante2 = Estudiantes()
estudiante3 = Estudiantes()
estudiante4 = Estudiantes()


def main():
    global notamayor
    estudiante1 = Estudiantes("121128", "Cristian", "Rosario", 29, 'M', 84)
    estudiante2 = Estudiantes("212321", "Manuel", "martinez", 36, 'M', 93)
    estudiante3 = Estudiantes("323651", "Madelin", "Baez", 19, 'F', 78)
    estudiante4 = Estudiantes("214659", "Esther", "Beltre", 18, 'F', 71)
    print("\nLista de los estudiantes:")
    print("Matricula | Nombre | Apellido | Edad | Sexo | Nota")
    print("------------------------------------------------")
    print(f"{estudiante1.matricula} | {estudiante1.primernombre} | {estudiante1.primerapellido} | {estudiante1.edad} | {estudiante1.sexo} | {estudiante1.notafinal:.6g}")
    print(f"{estudiante2.matricula} | {estudiante2.primernombre} | {estudiante2.primerapellido} | {estudiante2.edad} | {estudiante2.sexo} | {estudiante2.notafinal:.6g}")
    print(f"{estudiante3.matricula} | {estudiante3.primernombre} | {estudiante3.primerapellido} | {estudiante3.edad} | {estudiante3.sexo} | {estudiante3.notafinal:.6g}")
    print(f"{estudiante4.matricula} | {estudiante4.primernombre} | {estudiante4.primerapellido} | {estudiante4.edad} | {estudiante4.sexo} | {estudiante4.notafinal:.6g}")

    if ((estudiante1.notafinal >= estudiante2.notafinal) and (estudiante1.notafinal >= estudiante3.notafinal)) and (estudiante1.notafinal >= estudiante4.notafinal):
        notamayor = estudiante1.notafinal
    elif ((estudiante2.notafinal >= estudiante1.notafinal) and (estudiante2.notafinal >= estudiante3.notafinal)) and (estudiante2.notafinal >= estudiante4.notafinal):
        notamayor = estudiante2.notafinal
    elif ((estudiante3.notafinal >= estudiante1.notafinal) and (estudiante3.notafinal >= estudiante2.notafinal)) and (estudiante3.notafinal >= estudiante4.notafinal):
        notamayor = estudiante3.notafinal
    else:
        notamayor = estudiante4.notafinal

    print(f"\nLA NOTA MAYOR ES: {notamayor:.6g}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
