# Distingue la captura de una palabra de la lectura de una línea completa.
print("INICIO DE CAPTURA DE DATOS\n")
print("Pulse enter para comenzar", end="", flush=True)
import sys
sys.stdin.read(1)
nombre = input("\n\nNombre  : ")
nombre = nombre[:19]  # El arreglo original reserva un lugar para el terminador.
print(f"\n\nSu nombre: {nombre}")
