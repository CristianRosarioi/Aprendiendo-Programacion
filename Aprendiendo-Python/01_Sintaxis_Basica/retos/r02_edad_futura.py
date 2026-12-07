# Edad en un año futuro, sin considerar el mes de nacimiento.
anodenacimiento = int(input("caul es tu ano de nacimiento ?"))
anofuturo = int(input("dime un ano futuro"))

# El enunciado indica futuro - nacimiento; el C++ original invierte esta resta.
edad = anofuturo - anodenacimiento

print(" en el futuro tu edad sera: ", edad, "anos", sep="")
