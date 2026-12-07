# La misma llamada usa el método de la clase concreta de cada objeto.
class Animal:
    def sonar(self):
        print("... silencio")


class Perro(Animal):
    def sonar(self):
        print("Guau guau")


class Gato(Animal):
    def sonar(self):
        print("Miau")


def presentar(elemento):
    elemento.sonar()


presentar(Perro())
presentar(Gato())
