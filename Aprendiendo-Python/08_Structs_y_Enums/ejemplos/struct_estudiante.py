# Agrupa nombre, edad y promedio en un registro para cada estudiante.
from dataclasses import dataclass


@dataclass
class Estudiante:
    nombre: str
    edad: int
    promedio: float


e1 = Estudiante("Cristian", 20, 8.5)
e2 = Estudiante("Ana", 19, 9.2)

for indice, estudiante in enumerate([e1, e2], start=1):
    print(
        f"Estudiante {indice}: {estudiante.nombre} ({estudiante.edad} anos, promedio {estudiante.promedio:.6g})")
