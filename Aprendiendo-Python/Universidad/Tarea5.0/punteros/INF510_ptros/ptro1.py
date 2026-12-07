# Sigue los datos desde el mensaje «La direccion almacenada en el puntero es py» hasta «z(*py + w) Esta inicializada co».
# Hay dos niveles: ppy señala la celda que contiene la referencia a x.
x = [34.56]
py = x
ppy = [py]

print("\nLa direccion almacenada en el puntero es py = x[0]")
print(f"\nEl valor almacenado en la direccion en el py es *py = {py[0]:.6g}")
print("\nEl puntero tiene su propia direccion, que es &py = py[0]")
print("\nEl ppy contiene la direccion &py = py[0]")
print("\n*ppy accesa a la direccion almacenada por py, *ppy = x[0]")
print(
    f" **ppy accesa al contenido almacenado en la direccion por py, **ppy= {ppy[0][0]:.6g}")

w = 123.45
z = py[0] + w

print(f"\n z(*py + w) Esta inicializada con: {z:.6g}")
