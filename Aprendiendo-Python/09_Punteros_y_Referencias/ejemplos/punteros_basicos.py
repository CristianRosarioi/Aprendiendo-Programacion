# Dos nombres permiten modificar la misma posición; la etiqueta identifica esa posición.
celda = [20]
referencia = celda

print(f"Valor de edad:        {celda[0]}")
print("Direccion (&edad):    celda[0]")
print("Valor de ptr:         celda[0]")
print(f"Desreferencia (*ptr): {referencia[0]}")

referencia[0] = 99

print(f"edad ahora es:        {celda[0]}")
