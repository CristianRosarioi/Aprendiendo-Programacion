# El método que asigna la nota protege el intervalo 0–100.
import sys

# Una lectura por palabra admite tanto espacios como saltos de línea.
palabras = (palabra for linea in sys.stdin for palabra in linea.split())


class Estudiante:
    def __init__(self, nombre):
        self.nombre = nombre
        self._nota = 0.0

    def asignar_nota(self, nota):
        if 0 <= nota <= 100:
            self._nota = nota
        else:
            print("Nota invalida: se guarda 0")

            self._nota = 0.0

    @property
    def nota(self):
        return self._nota


nombre = input("Nombre: ")
estudiante = Estudiante(nombre)

for intento in range(2):
    print("Nota: ", end="", flush=True)
    nota = float(next(palabras))
    estudiante.asignar_nota(nota)
    print(f"{estudiante.nombre}: {estudiante.nota:.6g}")
