# Distingue la captura de una palabra de la lectura de una línea completa.
print("INTRODUZCA LOS SIGUIENTES DATOS\n")
nombre = input("Nombre  : ")

# El arreglo original reserva un lugar para el terminador.
nombre = nombre[:19]

print(f"\n\nSu nombre: {nombre}")
