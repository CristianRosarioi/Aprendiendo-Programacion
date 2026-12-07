# Distingue la captura de una palabra de la lectura de una línea completa.
print("INTRODUZCA LOS SIGUIENTES DATOS\n")
nombre = input("Nombre  : ")
nombre = nombre[:19]  # El arreglo original reserva un lugar para el terminador.
print(f"\n\nSu nombre: {nombre}")
