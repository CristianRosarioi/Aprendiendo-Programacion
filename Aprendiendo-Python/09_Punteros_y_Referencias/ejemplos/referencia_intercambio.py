# Intercambia los valores sin perder el primero.
def intercambiar(x, y):
    return y, x


a, b = 10, 20

print(f"Antes: a={a} b={b}")
a, b = intercambiar(a, b)
print(f"Despues: a={a} b={b}")
