# Dos figuras implementan la operación área con fórmulas distintas.
class Figura:
    def area(self):
        raise NotImplementedError


class Circulo(Figura):
    def __init__(self, radio):
        self.radio = radio

    def area(self):
        return 3.1416 * self.radio ** 2


class Rectangulo(Figura):
    def __init__(self, ancho, alto):
        self.ancho = ancho
        self.alto = alto

    def area(self):
        return self.ancho * self.alto


for figura in [Circulo(2), Rectangulo(3, 4)]:
    print(f"Area: {figura.area():.6g}")
