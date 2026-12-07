# Una función puede mostrar un mensaje sin devolver un valor.
def saludar(nombre):
    print(f"Bienvenido, {nombre}!")


nombre = input("Tu nombre: ")
saludar(nombre)
