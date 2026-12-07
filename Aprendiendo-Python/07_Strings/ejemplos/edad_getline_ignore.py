# Observa qué queda en la entrada después de extraer un entero.
import re
import sys

print("INICIO DE CAPTURA DE DATOS\n")
print("Edad  : ", end="", flush=True)

# La extracción numérica deja el separador en la línea.
linea = sys.stdin.readline()

while not linea.strip():
    linea = input() + "\n"

lectura = re.match(r"\s*([+-]?\d+)(.*)", linea.rstrip("\n"))
edad = int(lectura.group(1))
resto = lectura.group(2)
print("Nombre: ", end="", flush=True)
nombre = resto[1:] if resto else input()

nombre = nombre[:19]

print(f"\n\nSu nombre : {nombre}\n\nSu edad es: {edad}")
