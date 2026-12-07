# El primer espacio separa el nombre del resto de los apellidos.
completo = input("Nombre completo: ")
nombre, separador, apellido = completo.partition(" ")
print(f"Nombre: {nombre}")
print(f"Apellido: {apellido}")
