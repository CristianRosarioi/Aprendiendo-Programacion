# Calcula área y perímetro a partir de las dimensiones privadas del mismo objeto.
class Rectangulo:
    def __init__(self, ancho, alto):
        self._ancho = ancho
        self._alto = alto

    def area(self):
        return self._ancho * self._alto

    def perimetro(self):
        return 2 * (self._ancho + self._alto)


rectangulo = Rectangulo(3, 4)
print(f"Area: {rectangulo.area():.6g}")
print(f"Perimetro: {rectangulo.perimetro():.6g}")
