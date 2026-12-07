print("INTRODUZCA LOS SIGUIENTES DATOS\n")

# split()[0] toma solo la primera palabra, como cin >>.
nombre = input("Nombre  : ").split()[0]
apellido = input("Apellido: ").split()[0]

print("\n\nSu nombre completo es:", nombre, apellido)
