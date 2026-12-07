# Cada tipo de empleado sabe calcular su propio salario.
class Empleado:
    def __init__(self, nombre):
        self.nombre = nombre

    def salario(self):
        raise NotImplementedError


class Asalariado(Empleado):
    def __init__(self, nombre, sueldo):
        super().__init__(nombre)

        self.sueldo = sueldo

    def salario(self):
        return self.sueldo


class PorHora(Empleado):
    def __init__(self, nombre, horas, tarifa):
        super().__init__(nombre)

        self.horas = horas
        self.tarifa = tarifa

    def salario(self):
        return self.horas * self.tarifa


for empleado in [Asalariado("Ana", 1000), PorHora("Luis", 10, 75)]:
    print(f"{empleado.nombre}: {empleado.salario():.6g}")
