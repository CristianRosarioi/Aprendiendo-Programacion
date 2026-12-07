# El constructor inicializa el objeto y luego se actualiza su nombre.
class Estudiante:
    def __init__(self, nombre, edad):
        self.nombre = nombre
        self.edad = edad

    def mostrar(self):
        print(f"{self.nombre} ({self.edad} anos)")


estudiante = Estudiante("Cristian", 20)
estudiante.mostrar()

estudiante.nombre = "Chris"

print(f"Nuevo nombre: {estudiante.nombre}")
