# La misma llamada usa el método de la clase concreta de cada objeto.
class Vehiculo:
    def mover(self):
        print("El vehiculo se mueve")


class Auto(Vehiculo):
    def mover(self):
        print("El auto avanza")


class Moto(Vehiculo):
    def mover(self):
        print("La moto acelera")


def presentar(elemento):
    elemento.mover()


presentar(Auto())
presentar(Moto())
