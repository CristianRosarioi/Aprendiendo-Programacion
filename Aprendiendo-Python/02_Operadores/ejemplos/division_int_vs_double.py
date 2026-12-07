# La división entera y la decimal producen resultados distintos.
a = 7
b = 2

print(f"7 / 2 (int)   = {a // b}")
print(f"7 % 2 (int)   = {a % b}")
print(f"7.0 / 2.0     = {7.0 / 2.0}")
resultado = a / float(b)
print(f"7 / (double)2 = {resultado}")
