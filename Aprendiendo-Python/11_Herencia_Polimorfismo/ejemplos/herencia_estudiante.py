# El estudiante reutiliza el nombre y el saludo de Persona.
class Persona:
    def __init__(self, nombre):
        self.nombre = nombre

    def saludar(self):
        print(f"Hola, soy {self.nombre}")


class Estudiante(Persona):
    def __init__(self, nombre, matricula):
        super().__init__(nombre)

        self.matricula = matricula

    def mostrar_matricula(self):
        print(f"{self.nombre} tiene matricula {self.matricula}")


estudiante = Estudiante("Cristian", 100806653)
estudiante.saludar()
estudiante.mostrar_matricula()
