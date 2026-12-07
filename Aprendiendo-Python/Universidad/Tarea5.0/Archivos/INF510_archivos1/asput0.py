# Sigue los datos desde el mensaje «> Entre un caracter, para terminar CTRL+Z».
import sys

print("\n=> Entre un caracter, para terminar CTRL+Z:\n")

with open("ggg.dat", "w", encoding="utf-8") as archivo:
    for linea in sys.stdin:
        for caracter in linea:
            if not caracter.isspace():
                archivo.write(caracter)
