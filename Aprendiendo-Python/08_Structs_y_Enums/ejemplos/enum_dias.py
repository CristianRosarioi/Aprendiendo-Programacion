# Una enumeración relaciona cada nombre de día con un entero que empieza en cero.
from enum import IntEnum


class Dia(IntEnum):
    LUNES = 0
    MARTES = 1
    MIERCOLES = 2
    JUEVES = 3
    VIERNES = 4
    SABADO = 5
    DOMINGO = 6


hoy = Dia.MIERCOLES

print(f"Valor interno de MIERCOLES: {hoy.value}")

if hoy == Dia.LUNES:
    print("Uf, lunes")
elif hoy >= Dia.SABADO:
    print("Es fin de semana")
else:
    print("Entre semana")
