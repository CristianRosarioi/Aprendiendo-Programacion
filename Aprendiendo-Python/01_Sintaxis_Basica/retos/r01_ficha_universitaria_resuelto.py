# Ficha Universitaria Interactiva: nombre (una palabra), edad y promedio.
nombre = input("Ingrese su nombre: ").split()[0]
edad = int(input("Ingrese su edad: "))
promedio = float(input("Ingrese su promedio acumulado: "))

print("\n Ficha Universitaria Interactiva")
print("Nombre:", nombre)
print("Edad:", edad)

# .6g se aproxima a los seis dígitos significativos de cout por defecto.
print("Promedio acumulado:", format(promedio, ".6g"))
print("Edad en 5 años:", edad + 5)
