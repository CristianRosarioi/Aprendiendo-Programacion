# VERSION 10 - PANEL DE ADMINISTRACION COMPLETO. A diferencia de la etapa 6, el Dueno puede agregar, cambiar y eliminar productos, manejar existencias y precios, crear/editar usuarios, ver reportes, consultar ventas y clientes. El Vendedor solo vende y consulta el inventario. Ambos pueden cambiar su propia clave. Los datos siguen en archivos .txt.
import sys
import datetime

MAX_PRODUCTOS = 20
nombresPerfumes = [""] * MAX_PRODUCTOS
preciosPerfumes = [0.0] * MAX_PRODUCTOS
existencias = [0] * MAX_PRODUCTOS
totalProductos = 0
MAX_USUARIOS = 30
nombresUsuarios = [""] * MAX_USUARIOS
clavesUsuarios = [""] * MAX_USUARIOS
perfilesUsuarios = [""] * MAX_USUARIOS
totalUsuarios = 0
usuarioActivo = ""
perfilActivo = ""


def main():
    # Cargar y validar usuarios antes de permitir acceso
    if not cargarUsuarios():
        return 0

    if not validarUsuario():
        return 0

    # La limpieza de pantalla no afecta a los datos.
    # Cargar productos de menu.txt y existencias de inventario.txt
    if not cargarMenu():
        return 0

    if not cargarInventario():
        return 0

    mostrarNegocio()
    menuPrincipal()

    return 0


def leerEntero(mensaje, minimo, maximo):
    lecturaCorrecta = True
    numero = 0

    while True:
        print(f"{mensaje}", end="", flush=True)

        lecturaCorrecta = True

        try:
            numero = int(leer_palabra())
        except (EOFError, StopIteration, ValueError):
            lecturaCorrecta = False

        if not lecturaCorrecta:
            descartar_linea()
            print("Debe introducir un numero.")
        else:
            descartar_linea()

            if (numero >= minimo) and (numero <= maximo):
                return numero

            print("Numero fuera del rango permitido.")


def leerPrecio(mensaje):
    lecturaCorrecta = True
    precio = 0.0

    while True:
        print(f"{mensaje}", end="", flush=True)

        lecturaCorrecta = True

        try:
            precio = float(leer_palabra())
        except (EOFError, StopIteration, ValueError):
            lecturaCorrecta = False

        if not lecturaCorrecta:
            descartar_linea()
            print("Debe introducir un numero.")
        else:
            descartar_linea()

            if (precio > 0) and (precio <= 100000000):
                return precio

            print("Introduzca un precio mayor que cero.")


def leerTexto(mensaje, maximo):
    texto = ""

    while True:
        print(f"{mensaje}", end="", flush=True)
        texto = leer_linea_consola()

        if (texto == "") or (int(len(texto)) > maximo):
            print(f"El texto debe tener de 1 a {maximo} caracteres.")

        if not ((texto == "") or (int(len(texto)) > maximo)):
            break

    return texto


def cargarUsuarios():
    global totalUsuarios
    archivo = abrir_r("usuarios.txt")

    if archivo is None:
        print("Error: no existe usuarios.txt. Cree primero un Dueno.")

        return False

    totalUsuarios = 0
    nombre = ""
    clave = ""
    perfil = ""

    while True:
        lineaLeida1 = leer_linea(archivo)

        if lineaLeida1 is not None:
            nombre = lineaLeida1

        if lineaLeida1 is None:
            break

        if nombre == "":
            continue

        condicion3 = totalUsuarios >= MAX_USUARIOS

        if not condicion3:
            lineaLeida2 = leer_linea(archivo)

            if lineaLeida2 is not None:
                clave = lineaLeida2

            condicion3 = not (lineaLeida2 is not None)

        if condicion3:
            print("Error de formato o exceso de usuarios en usuarios.txt")

            if archivo is not None:
                archivo.close()

            return False

        # En la version antigua la tercera linea era vacia
        lineaLeida4 = leer_linea(archivo)

        if lineaLeida4 is not None:
            perfil = lineaLeida4

        if (not (lineaLeida4 is not None)) or (perfil == ""):
            perfil = "Vendedor"

        if (perfil != "Dueno") and (perfil != "Vendedor"):
            perfil = "Vendedor"

            # Sin privilegios para perfiles desconocidos
        nombresUsuarios[totalUsuarios] = nombre
        clavesUsuarios[totalUsuarios] = clave
        perfilesUsuarios[totalUsuarios] = perfil
        totalUsuarios += 1

    if archivo is not None:
        archivo.close()

    if totalUsuarios == 0:
        print("No hay usuarios registrados.")

        return False

    return True


def guardarUsuarios():
    archivo = abrir_w("usuarios.txt")

    if archivo is None:
        print("Error al guardar usuarios.txt")

        return False

    for i in range(0, totalUsuarios):
        archivo.write(f"{nombresUsuarios[i]}\n")
        archivo.write(f"{clavesUsuarios[i]}\n")
        archivo.write(f"{perfilesUsuarios[i]}\n\n")

    correcto = archivo is not None

    if archivo is not None:
        archivo.close()

    return correcto


def buscarUsuario(nombre):
    for i in range(0, totalUsuarios):
        if nombresUsuarios[i] == nombre:
            return i

    return -1


def contarDuenos():
    cantidad = 0

    for i in range(0, totalUsuarios):
        if perfilesUsuarios[i] == "Dueno":
            cantidad += 1

    return cantidad


def validarUsuario():
    global perfilActivo, usuarioActivo

    for intento in range(1, 3 + 1):
        usuario = ""
        clave = ""

        print(f"\nIntento {intento} de 3")
        print("Introduzca su Usuario: ", end="", flush=True)
        usuario = leer_linea_consola()
        print("Introduzca su Clave: ", end="", flush=True)
        clave = leer_linea_consola()
        posicion = buscarUsuario(usuario)

        if (posicion != -1) and (clavesUsuarios[posicion] == clave):
            usuarioActivo = nombresUsuarios[posicion]
            perfilActivo = perfilesUsuarios[posicion]

            print(f"Acceso exitoso. Perfil: {perfilActivo}")

            return True

        print("Usuario o clave incorrectos.")

    print("Ha agotado los 3 intentos. Acceso denegado.")

    return False


def cargarMenu():
    global totalProductos
    archivo = abrir_r("menu.txt")

    if archivo is None:
        print("Error al abrir menu.txt")

        return False

    totalProductos = 0

    while True:
        condicion6 = totalProductos < MAX_PRODUCTOS

        if condicion6:
            lineaLeida5 = leer_linea(archivo)

            if lineaLeida5 is not None:
                nombresPerfumes[totalProductos] = lineaLeida5

            condicion6 = lineaLeida5 is not None

        if not condicion6:
            break

        # Lineas en blanco: ignorar, igual que en la etapa 5 corregida
        if nombresPerfumes[totalProductos] == "":
            continue

        datoValido7 = True

        try:
            preciosPerfumes[totalProductos] = float(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido7 = False

        if (not (datoValido7)) or (preciosPerfumes[totalProductos] <= 0):
            print("Error en los datos de menu.txt")

            if archivo is not None:
                archivo.close()

            return False

        archivo.readline()

        totalProductos += 1

    # No se permite superar MAX_PRODUCTOS
    if totalProductos == MAX_PRODUCTOS:
        texto = ""

        while True:
            lineaLeida8 = leer_linea(archivo)

            if lineaLeida8 is not None:
                texto = lineaLeida8

            if lineaLeida8 is None:
                break

            if texto != "":
                print("Demasiados productos en menu.txt")

                if archivo is not None:
                    archivo.close()

                return False

    if archivo is not None:
        archivo.close()

    if totalProductos == 0:
        print("No hay productos en menu.txt")

        return False

    return True


def cargarInventario():
    for i in range(0, totalProductos):
        existencias[i] = 0

    archivo = abrir_r("inventario.txt")

    if archivo is None:
        print("No existe inventario.txt: se creara con stock cero.")

        return guardarInventario()

    nombre = ""
    unidades = 0

    while True:
        lineaLeida9 = leer_linea(archivo)

        if lineaLeida9 is not None:
            nombre = lineaLeida9

        if lineaLeida9 is None:
            break

        if nombre == "":
            continue

        datoValido10 = True

        try:
            unidades = int(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido10 = False

        if (not (datoValido10)) or (unidades < 0):
            print("Error en los datos de inventario.txt")

            if archivo is not None:
                archivo.close()

            return False

        archivo.readline()

        for i in range(0, totalProductos):
            if nombresPerfumes[i] == nombre:
                existencias[i] = unidades

                break

    if archivo is not None:
        archivo.close()

    return True


def guardarInventario():
    archivo = abrir_w("inventario.txt")

    if archivo is None:
        print("Error al abrir inventario.txt")

        return False

    for i in range(0, totalProductos):
        archivo.write(f"{nombresPerfumes[i]}\n")
        archivo.write(f"{existencias[i]}\n\n")

    correcto = archivo is not None

    if archivo is not None:
        archivo.close()

    return correcto


def guardarMenuArchivo():
    archivo = abrir_w("menu.txt")

    if archivo is None:
        print("Error al abrir menu.txt para guardar")

        return False

    for i in range(0, totalProductos):
        archivo.write(f"{nombresPerfumes[i]}\n")
        archivo.write(f"{preciosPerfumes[i]:.2f}\n")

    correcto = archivo is not None

    if archivo is not None:
        archivo.close()

    return correcto


def registrarAccion(accion):
    archivo = abrir_a("auditoria.txt")

    if archivo is not None:
        archivo.write(f"{obtenerFecha()} | {usuarioActivo} | {accion}\n")

        if archivo is not None:
            archivo.close()


def menuPrincipal():
    opcion = 0

    while True:
        print("\n============= MENU PRINCIPAL =============")
        print(f"Usuario: {usuarioActivo} | Perfil: {perfilActivo}")
        print("1. Realizar una venta")
        print("2. Ver productos y existencias")

        if perfilActivo == "Dueno":
            print("3. Administrar productos e inventario")
            print("4. Administrar usuarios")
            print("5. Consultar historial de ventas")
            print("6. Reporte de ventas")
            print("7. Buscar venta por recibo")
            print("8. Consultar clientes")

        print("9. Cambiar mi propia clave")

        if perfilActivo == "Dueno":
            print("10. Registrar devolucion")

        print("0. Cerrar sesion")
        opcion = leerEntero("Seleccione una opcion: ", 0, 10)

        if (((opcion >= 3) and (opcion <= 8)) or (opcion == 10)) and (perfilActivo != "Dueno"):
            print("Acceso denegado. Solo el Dueno puede administrar.")
            continue

        if opcion == 1:
            realizarVenta()
        elif opcion == 2:
            mostrarInventario()
        elif opcion == 3:
            administrarProductos()
        elif opcion == 4:
            administrarUsuarios()
        elif opcion == 5:
            consultarVentas()
        elif opcion == 6:
            reporteVentas()
        elif opcion == 7:
            buscarVenta()
        elif opcion == 8:
            consultarClientes()
        elif opcion == 9:
            cambiarMiClave()
        elif opcion == 10:
            registrarDevolucion()
        elif opcion == 0:
            print("Sesion finalizada.")

        if opcion == 0:
            break


def realizarVenta():
    if totalProductos == 0:
        print("No hay productos disponibles.")

        return

    cantidades = [0] * MAX_PRODUCTOS
    opcion = 0
    cantidad = 0

    while True:
        mostrarMenu()
        opcion = leerEntero("\nSeleccione una opcion: ", 0, totalProductos)

        if opcion != 0:
            disponible = existencias[opcion - 1] - cantidades[opcion - 1]

            print(f"\nPerfume seleccionado: {obtenerPerfume(opcion)}")
            print(f"Precio: RD$ {obtenerPrecio(opcion):.2f}")
            print(f"Unidades disponibles: {disponible}")

            if disponible == 0:
                print("No hay suficientes unidades de este producto.")
                continue

            cantidad = leerEntero(
                "Cantidad que desea comprar: ", 1, disponible)

            cantidades[opcion - 1] += cantidad

            print("\nProducto agregado a su pedido.")
            print("Puede seguir comprando o elegir 0 para finalizar.")

        if opcion == 0:
            break

    totalUnidades = 0

    for i in range(0, totalProductos):
        totalUnidades += cantidades[i]

    if totalUnidades == 0:
        print("No se realizo ninguna compra.")

        return

    nombreCliente = leerTexto("\nIntroduzca el nombre del cliente: ", 29)
    telefonoCliente = leerTexto("Introduzca el numero de telefono: ", 30)
    numeroRecibo = obtenerNumeroRecibo()
    fecha = obtenerFecha()
    totalVenta = calcularTotalVenta(cantidades)

    # Comprobar y actualizar existencias ANTES de registrar la venta
    for i in range(0, totalProductos):
        existencias[i] -= cantidades[i]

    if not guardarInventario():
        print("No se pudo actualizar el inventario. Venta cancelada.")

        for i in range(0, totalProductos):
            existencias[i] += cantidades[i]

        return

    # Guardar el nuevo recibo con el numero consecutivo
    if not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta)):
        # Intentar restaurar existencias si falla registrar la venta
        for i in range(0, totalProductos):
            existencias[i] += cantidades[i]

        guardarInventario()
        print("La venta no fue registrada.")

        return

    # NUEVO: guardar detalles de productos por numero de recibo.
    # ventas.txt no incluye articulos; este archivo permite devolverlos despues.
    if not (guardarDetalleVenta(numeroRecibo, cantidades)):
        print("AVISO: sin detalle guardado; no se podra devolver esta venta.")

    mostrarFactura(cantidades, nombreCliente,
                   telefonoCliente, numeroRecibo, fecha)
    guardarCliente(nombreCliente, telefonoCliente)
    guardarRecibo(cantidades, nombreCliente,
                  telefonoCliente, numeroRecibo, fecha)
    registrarAccion("Realizo una venta")


def mostrarInventario():
    print("\n==================== INVENTARIO ====================")
    print(f"{"Opcion":<7}{"Producto":<40}{"Precio":>12}{"Unidades":>10}")
    print("---------------------------------------------------------------------")

    for i in range(0, totalProductos):
        print(
            f"{i + 1:<7}{nombresPerfumes[i]:<40}{preciosPerfumes[i]:>12.2f}{existencias[i]:>10}")


def mostrarExistenciasBajas():
    print("\n===== PRODUCTOS CON POCAS EXISTENCIAS (0 A 3) =====")

    hay = False

    for i in range(0, totalProductos):
        if existencias[i] <= 3:
            print(f"{nombresPerfumes[i]}: {existencias[i]} unidades")

            hay = True

    if not hay:
        print("No hay productos con existencias bajas.")


def mostrarValorInventario():
    valor = 0
    unidades = 0

    for i in range(0, totalProductos):
        valor += preciosPerfumes[i] * existencias[i]
        unidades += existencias[i]

    print(f"\nUnidades en inventario: {unidades}")
    print(f"Valor a precios de venta: RD$ {valor:.2f}")


def administrarProductos():
    global totalProductos

    if perfilActivo != "Dueno":
        print("Acceso denegado.")

        return

    opcion = 0

    while True:
        print("\n========= ADMINISTRAR PRODUCTOS =========")
        print("1. Ver inventario")
        print("2. Agregar producto")
        print("3. Cambiar precio")
        print("4. Recibir mercancia (sumar existencias)")
        print("5. Ajustar existencias")
        print("6. Cambiar nombre de producto")
        print("7. Eliminar producto sin existencias")
        print("8. Consultar existencias bajas")
        print("9. Valor del inventario")
        print("0. Volver")
        opcion = leerEntero("Opcion: ", 0, 9)

        if opcion == 0:
            break

        if opcion == 1:
            mostrarInventario()
            continue

        if opcion == 8:
            mostrarExistenciasBajas()
            continue

        if opcion == 9:
            mostrarValorInventario()
            continue

        if opcion == 2:
            if totalProductos >= MAX_PRODUCTOS:
                print("Limite de productos alcanzado.")
                continue

            nombre = leerTexto("Nombre del perfume: ", 40)

            repetido = False

            for i in range(0, totalProductos):
                if nombresPerfumes[i] == nombre:
                    repetido = True

            if repetido:
                print("Ese perfume ya existe.")
                continue

            precio = leerPrecio("Precio: RD$ ")
            stock = leerEntero("Existencias iniciales: ", 0, 1000000)

            nombresPerfumes[totalProductos] = nombre
            preciosPerfumes[totalProductos] = precio
            existencias[totalProductos] = stock
            totalProductos += 1

            if (guardarMenuArchivo()) and (guardarInventario()):
                print("Producto agregado y guardado.")
                registrarAccion("Creo producto " + nombre)
            else:
                print("Revise menu.txt e inventario.txt.")

            continue

        mostrarInventario()
        indice = leerEntero(
            "Numero del producto (0 para cancelar): ", 0, totalProductos)

        if indice == 0:
            continue

        indice -= 1

        if opcion == 3:
            precio = leerPrecio("Nuevo precio: RD$ ")

            preciosPerfumes[indice] = precio

            if guardarMenuArchivo():
                print("Precio actualizado.")
                registrarAccion("Cambio precio " + nombresPerfumes[indice])

        if opcion == 4:
            unidades = leerEntero("Unidades que entraron: ", 1, 1000000)

            if existencias[indice] > 1000000 - unidades:
                print("Se excede el limite de existencias.")
                continue

            existencias[indice] += unidades

            if guardarInventario():
                print("Existencias actualizadas.")
                registrarAccion("Recibio inventario " +
                                nombresPerfumes[indice])

        if opcion == 5:
            nuevo = leerEntero("Nueva cantidad disponible: ", 0, 1000000)

            existencias[indice] = nuevo

            if guardarInventario():
                print("Existencias ajustadas.")
                registrarAccion("Ajusto inventario " + nombresPerfumes[indice])

        if opcion == 6:
            nuevo = leerTexto("Nuevo nombre: ", 40)

            repetido = False

            for i in range(0, totalProductos):
                if (i != indice) and (nombresPerfumes[i] == nuevo):
                    repetido = True

            if repetido:
                print("Ya existe un producto con ese nombre.")
                continue

            anterior = nombresPerfumes[indice]
            nombresPerfumes[indice] = nuevo

            if (guardarMenuArchivo()) and (guardarInventario()):
                print("Nombre actualizado.")
                registrarAccion("Renombro " + anterior + " a " + nuevo)

        if opcion == 7:
            if existencias[indice] > 0:
                print("No se puede eliminar: tiene existencias.")
                continue

            if totalProductos == 1:
                print("Debe existir al menos un producto.")
                continue

            nombre = nombresPerfumes[indice]

            for i in range(indice, totalProductos - 1):
                nombresPerfumes[i] = nombresPerfumes[i + 1]
                preciosPerfumes[i] = preciosPerfumes[i + 1]
                existencias[i] = existencias[i + 1]

            totalProductos -= 1

            if (guardarMenuArchivo()) and (guardarInventario()):
                print("Producto eliminado.")
                registrarAccion("Elimino producto " + nombre)

        if opcion == 0:
            break


def listarUsuarios():
    print("\n===== USUARIOS REGISTRADOS =====")

    for i in range(0, totalUsuarios):
        print(f"{i + 1}. {nombresUsuarios[i]} - {perfilesUsuarios[i]}")


def administrarUsuarios():
    global totalUsuarios

    if perfilActivo != "Dueno":
        print("Acceso denegado.")

        return

    opcion = 0

    while True:
        print("\n========= ADMINISTRAR USUARIOS =========")
        print("1. Listar usuarios")
        print("2. Crear usuario")
        print("3. Cambiar clave de usuario")
        print("4. Cambiar perfil (Dueno / Vendedor)")
        print("5. Eliminar usuario")
        print("0. Volver")
        opcion = leerEntero("Opcion: ", 0, 5)

        if opcion == 0:
            break

        if opcion == 1:
            listarUsuarios()
            continue

        if opcion == 2:
            if totalUsuarios >= MAX_USUARIOS:
                print("Limite de usuarios alcanzado.")
                continue

            nombre = leerTexto("Nuevo usuario: ", 15)

            if buscarUsuario(nombre) != -1:
                print("Ese nombre de usuario ya existe.")
                continue

            clave = leerTexto("Clave del nuevo usuario: ", 50)
            tipo = leerEntero("Perfil (1 Dueno, 2 Vendedor): ", 1, 2)

            nombresUsuarios[totalUsuarios] = nombre
            clavesUsuarios[totalUsuarios] = clave
            perfilesUsuarios[totalUsuarios] = (
                ("Dueno" if tipo == 1 else "Vendedor"))
            totalUsuarios += 1

            if guardarUsuarios():
                print("Usuario creado.")
                registrarAccion("Creo usuario " + nombre)

            continue

        listarUsuarios()
        indice = leerEntero(
            "Numero de usuario (0 para cancelar): ", 0, totalUsuarios)

        if indice == 0:
            continue

        indice -= 1

        if opcion == 3:
            clave = leerTexto("Nueva clave: ", 50)

            clavesUsuarios[indice] = clave

            if guardarUsuarios():
                print("Clave actualizada.")
                registrarAccion("Restablecio clave de " +
                                nombresUsuarios[indice])

        if opcion == 4:
            if nombresUsuarios[indice] == usuarioActivo:
                print("No puede cambiar su propio perfil mientras esta conectado.")
                continue

            tipo = leerEntero("Nuevo perfil (1 Dueno, 2 Vendedor): ", 1, 2)

            if ((tipo == 2) and (perfilesUsuarios[indice] == "Dueno")) and (contarDuenos() == 1):
                print("Debe permanecer al menos un Dueno.")
                continue

            perfilesUsuarios[indice] = (("Dueno" if tipo == 1 else "Vendedor"))

            if guardarUsuarios():
                print("Perfil actualizado.")
                registrarAccion("Cambio perfil de " + nombresUsuarios[indice])

        if opcion == 5:
            if nombresUsuarios[indice] == usuarioActivo:
                print("No puede eliminar la cuenta conectada.")
                continue

            if (perfilesUsuarios[indice] == "Dueno") and (contarDuenos() == 1):
                print("No puede borrar el ultimo Dueno.")
                continue

            nombre = nombresUsuarios[indice]

            for i in range(indice, totalUsuarios - 1):
                nombresUsuarios[i] = nombresUsuarios[i + 1]
                clavesUsuarios[i] = clavesUsuarios[i + 1]
                perfilesUsuarios[i] = perfilesUsuarios[i + 1]

            totalUsuarios -= 1

            if guardarUsuarios():
                print("Usuario eliminado.")
                registrarAccion("Elimino usuario " + nombre)

        if opcion == 0:
            break


def cambiarMiClave():
    indice = buscarUsuario(usuarioActivo)

    if indice == -1:
        return

    anterior = leerTexto("Clave actual: ", 50)

    if anterior != clavesUsuarios[indice]:
        print("Clave actual incorrecta.")

        return

    nueva = leerTexto("Clave nueva: ", 50)
    confirmacion = leerTexto("Repetir clave nueva: ", 50)

    if nueva != confirmacion:
        print("Las claves nuevas no coinciden.")

        return

    clavesUsuarios[indice] = nueva

    if guardarUsuarios():
        print("Clave cambiada correctamente.")
        registrarAccion("Cambio su propia clave")


def consultarVentas():
    if perfilActivo != "Dueno":
        print("Acceso denegado.")

        return

    archivo = abrir_r("ventas.txt")

    if archivo is None:
        print("Todavia no hay ventas.")

        return

    linea = ""

    print("\n================ HISTORIAL DE VENTAS ================")

    while True:
        lineaLeida11 = leer_linea(archivo)

        if lineaLeida11 is not None:
            linea = lineaLeida11

        if lineaLeida11 is None:
            break

        print(f"{linea}")

    if archivo is not None:
        archivo.close()


def buscarVenta():
    if perfilActivo != "Dueno":
        print("Acceso denegado.")

        return

    buscado = leerEntero("Numero de recibo a buscar: ", 1, 100000000)
    archivo = abrir_r("ventas.txt")

    if archivo is None:
        print("Todavia no hay ventas.")

        return

    linea = ""

    linea = (leer_linea(archivo) or "")
    linea = (leer_linea(archivo) or "")

    numero = 0
    encontrado = False

    while True:
        datoValido12 = True

        try:
            numero = int(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido12 = False

        if not datoValido12:
            break

        linea = (leer_linea(archivo) or "")

        if numero == buscado:
            print(f"Recibo: {numero} {linea}")

            encontrado = True

            break

    if not encontrado:
        print("No existe ese numero de recibo.")

    if archivo is not None:
        archivo.close()


def reporteVentas():
    if perfilActivo != "Dueno":
        print("Acceso denegado.")

        return

    archivo = abrir_r("ventas.txt")

    if archivo is None:
        print("Todavia no hay ventas.")

        return

    linea = ""

    linea = (leer_linea(archivo) or "")
    linea = (leer_linea(archivo) or "")

    numero = 0
    cantidad = 0
    suma = 0

    while True:
        datoValido13 = True

        try:
            numero = int(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido13 = False

        if not datoValido13:
            break

        linea = (leer_linea(archivo) or "")

        # El total monetario se encuentra al final de cada fila
        posicion = linea.rfind(' ')

        ultimoDato = linea[posicion + 1:]

        suma += float(ultimoDato)

        cantidad += 1

    if archivo is not None:
        archivo.close()

    print("\n===== REPORTE DE VENTAS =====")
    print(f"Numero de ventas: {cantidad}")
    print(f"Total recaudado con ITBIS: RD$ {suma:.2f}")


def consultarClientes():
    if perfilActivo != "Dueno":
        print("Acceso denegado.")

        return

    archivo = abrir_r("cliente.txt")

    if archivo is None:
        print("Todavia no hay clientes.")

        return

    linea = ""

    print("\n===== CLIENTES REGISTRADOS =====")

    while True:
        lineaLeida14 = leer_linea(archivo)

        if lineaLeida14 is not None:
            linea = lineaLeida14

        if lineaLeida14 is None:
            break

        print(f"{linea}")

    if archivo is not None:
        archivo.close()


def mostrarNegocio():
    print("===============================================================")
    print("                       ACCESORIOS MASHIAJ")
    print("                     Tu perfumeria preferida")
    print("===============================================================")


def mostrarMenu():
    print("\n                      MENU DE PERFUMES\n")
    print("+--------+------------------------------------------+------------+")
    print(f"| {"Opcion":<6} | {"Perfume":<40} | {"Precio RD$":>10} |")
    print("+--------+------------------------------------------+------------+")

    for i in range(1, totalProductos + 1):
        print(f"| {i:<6} | {obtenerPerfume(i):<40} | {obtenerPrecio(i):>10.2f} |")

    print("+--------+------------------------------------------+------------+")
    print("0. Finalizar compra")


def obtenerPerfume(opcion):
    if (opcion >= 1) and (opcion <= totalProductos):
        return nombresPerfumes[opcion - 1]

    return "Perfume no encontrado"


def obtenerPrecio(opcion):
    if (opcion >= 1) and (opcion <= totalProductos):
        return preciosPerfumes[opcion - 1]

    return 0


def calcularITBIS(subtotal):
    itbis = 0.0
    itbis = subtotal * 0.18

    return itbis


def calcularTotalVenta(cantidades):
    subtotal = 0

    for i in range(0, totalProductos):
        subtotal += cantidades[i] * obtenerPrecio(i + 1)

    return subtotal + calcularITBIS(subtotal)


def obtenerFecha():
    return datetime.date.today().strftime("%d/%m/%Y")


def obtenerNumeroRecibo():
    archivo = abrir_r("ventas.txt")

    ultimoRecibo = 0
    numero = 0
    linea = ""

    if archivo is not None:
        # Saltar la primera linea de titulos y la linea separadora
        linea = (leer_linea(archivo) or "")
        linea = (leer_linea(archivo) or "")

        # Leer el primer numero de cada fila
        while True:
            datoValido15 = True

            try:
                numero = int(palabra_archivo(archivo))
            except (ValueError, EOFError, StopIteration):
                datoValido15 = False

            if not datoValido15:
                break

            linea = (leer_linea(archivo) or "")

            if numero > ultimoRecibo:
                ultimoRecibo = numero

        if archivo is not None:
            archivo.close()

    return ultimoRecibo + 1


def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):
    archivoVacio = True
    primeraLinea = ""

    # Verificar si ya existen registros para no repetir los titulos
    lectura = abrir_r("ventas.txt")

    if lectura is not None:
        lineaLeida16 = leer_linea(lectura)

        if lineaLeida16 is not None:
            primeraLinea = lineaLeida16

        if lineaLeida16 is not None:
            archivoVacio = False

        if lectura is not None:
            lectura.close()

    # Abrir en modo agregar para conservar las ventas anteriores
    archivo = abrir_a("ventas.txt")

    if archivo is None:
        print("Error al abrir el archivo ventas.txt")

        return False

    # Escribir titulos solamente cuando el archivo esta vacio
    if archivoVacio:
        archivo.write(
            f"{"Recibo":<12}{"Usuario (perfil)":<27}{"Nombre del cliente":<30}{"Fecha":<14}Total con ITBIS\n")
        archivo.write(
            "------------------------------------------------------------------------------------------\n")

    # Usuario y perfil ocupan una misma columna
    usuarioPerfil = usuarioActivo + " (" + perfilActivo + ")"

    archivo.write(
        f"{numeroRecibo:<12}{usuarioPerfil:<27}{nombreCliente:<30}{fecha:<14}{totalVenta:.2f}\n")

    guardado = archivo is not None

    if archivo is not None:
        archivo.close()

    if not guardado:
        print("Error al guardar la venta en ventas.txt")

        return False

    print(f"\nVenta No. {numeroRecibo} registrada en ventas.txt")

    return True


def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):
    subtotal = 0
    itbis = 0.0
    totalGeneral = 0.0
    importe = 0.0
    totalUnidades = 0

    print("\n\n========================================================================")
    print("                       ACCESORIOS MASHIAJ")
    print("                         FACTURA DE COMPRA")
    print("========================================================================")

    # Mostrar el numero de recibo, fecha, usuario y perfil
    print(f"Numero de recibo: {numeroRecibo}")
    print(f"Fecha: {fecha}")
    print(f"Usuario: {usuarioActivo}")
    print(f"Perfil: {perfilActivo}")

    # Mostrar los datos del cliente en la factura de pantalla
    print(f"Nombre del cliente: {nombreCliente}")
    print(f"Numero de telefono: {telefonoCliente}")
    print()
    print(f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}")
    print("------------------------------------------------------------------------")

    # Recorrer los productos del menu
    for i in range(0, totalProductos):
        # Mostrar solamente los perfumes comprados
        if cantidades[i] > 0:
            importe = cantidades[i] * obtenerPrecio(i + 1)
            print(
                f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}")

            subtotal += importe
            totalUnidades += cantidades[i]

    # Llamar la funcion que calcula el ITBIS
    itbis = calcularITBIS(subtotal)

    # Calcular el total general
    totalGeneral = subtotal + itbis

    print("------------------------------------------------------------------------")
    print(f"Total de unidades: {totalUnidades}")
    print(f"Subtotal: RD$ {subtotal:.2f}")
    print(f"ITBIS (18%): RD$ {itbis:.2f}")
    print("------------------------------------------------------------------------")
    print(f"TOTAL GENERAL: RD$ {totalGeneral:.2f}")
    print("========================================================================")
    print("Gracias por comprar en Accesorios Mashiaj.")


def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):
    # Abrir el archivo en modo salida
    archivo = abrir_w("recibo.txt")

    # Validar que el archivo se haya abierto
    if archivo is None:
        print("Error al abrir el archivo recibo.txt")

        return

    subtotal = 0
    itbis = 0.0
    totalGeneral = 0.0
    importe = 0.0
    totalUnidades = 0

    # Escribir el encabezado del recibo
    archivo.write(
        "\n\n===============================================================\n")
    archivo.write("                       ACCESORIOS MASHIAJ\n")
    archivo.write("                         FACTURA DE COMPRA\n")
    archivo.write(
        "===============================================================\n")

    # Escribir el numero de recibo, fecha, usuario y perfil
    archivo.write(f"Numero de recibo: {numeroRecibo}\n")
    archivo.write(f"Fecha: {fecha}\n")
    archivo.write(f"Usuario: {usuarioActivo}\n")
    archivo.write(f"Perfil: {perfilActivo}\n")

    # Escribir los datos del cliente en el recibo
    archivo.write(f"Nombre del cliente: {nombreCliente}\n")
    archivo.write(f"Numero de telefono: {telefonoCliente}\n")
    archivo.write("\n")
    archivo.write(
        f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}\n")
    archivo.write(
        "------------------------------------------------------------------------\n")

    # Recorrer los productos del menu
    for i in range(0, totalProductos):
        # Mostrar solamente los perfumes comprados
        if cantidades[i] > 0:
            importe = cantidades[i] * obtenerPrecio(i + 1)
            archivo.write(
                f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}\n")

            subtotal += importe
            totalUnidades += cantidades[i]

    # Llamar la funcion que calcula el ITBIS
    itbis = calcularITBIS(subtotal)

    # Calcular el total general
    totalGeneral = subtotal + itbis

    archivo.write(
        "------------------------------------------------------------------------\n")
    archivo.write(f"Total de unidades: {totalUnidades}\n")
    archivo.write(f"Subtotal: RD$ {subtotal:.2f}\n")
    archivo.write(f"ITBIS (18%): RD$ {itbis:.2f}\n")
    archivo.write(
        "------------------------------------------------------------------------\n")
    archivo.write(f"TOTAL GENERAL: RD$ {totalGeneral:.2f}\n")
    archivo.write(
        "===============================================================\n")
    archivo.write("Gracias por comprar en Accesorios Mashiaj.\n")

    # Cerrar el archivo
    if archivo is not None:
        archivo.close()

    print("\nFactura guardada en recibo.txt")


def guardarCliente(nombreCliente, telefonoCliente):
    # Abrir el archivo cliente.txt en modo agregar
    archivo = abrir_a("cliente.txt")

    # Validar que el archivo se haya abierto
    if archivo is None:
        print("Error al abrir el archivo cliente.txt")

        return

    # Escribir los datos del cliente
    archivo.write("DATOS DEL CLIENTE\n")
    archivo.write(f"Nombre: {nombreCliente}\n")
    archivo.write(f"Telefono: {telefonoCliente}\n\n")

    # Cerrar el archivo
    if archivo is not None:
        archivo.close()

    print("\nDatos del cliente guardados en cliente.txt")


def guardarDetalleVenta(numeroRecibo, cantidades):
    archivo = abrir_a("detalle_ventas.txt")

    if archivo is None:
        print("No se pudo abrir detalle_ventas.txt")

        return False

    for i in range(0, totalProductos):
        if cantidades[i] > 0:
            archivo.write(f"{numeroRecibo}\n")
            archivo.write(f"{nombresPerfumes[i]}\n")
            archivo.write(f"{cantidades[i]}\n")
            archivo.write(f"{preciosPerfumes[i]:.2f}\n")
            archivo.write("\n")

    correcto = archivo is not None

    if archivo is not None:
        archivo.close()

    return correcto


def registrarDevolucion():
    if perfilActivo != "Dueno":
        print("Acceso denegado. Solo el Dueno puede registrar devoluciones.")

        return

    numeroRecibo = leerEntero("Numero de recibo a devolver: ", 1, 1000000)

    vendidos = [0] * MAX_PRODUCTOS
    devueltos = [0] * MAX_PRODUCTOS
    precioVenta = [0.0] * MAX_PRODUCTOS

    # Buscar los productos que realmente contenia el recibo.
    detalle = abrir_r("detalle_ventas.txt")

    if detalle is None:
        print("No existe detalle_ventas.txt. Primero registra una venta.")

        return

    numero = 0
    cantidad = 0
    nombre = ""
    separador = ""
    precio = 0.0

    while True:
        datoValido17 = True

        try:
            numero = int(palabra_archivo(detalle))
        except (ValueError, EOFError, StopIteration):
            datoValido17 = False

        if not datoValido17:
            break

        detalle.readline()
        lineaLeida18 = leer_linea(detalle)

        if lineaLeida18 is not None:
            nombre = lineaLeida18

        if lineaLeida18 is None:
            break

        datoValido19 = True

        try:
            cantidad = int(palabra_archivo(detalle))
        except (ValueError, EOFError, StopIteration):
            datoValido19 = False

        if not datoValido19:
            break

        detalle.readline()

        datoValido20 = True

        try:
            precio = float(palabra_archivo(detalle))
        except (ValueError, EOFError, StopIteration):
            datoValido20 = False

        if not datoValido20:
            break

        detalle.readline()
        separador = (leer_linea(detalle) or "")

        if numero == numeroRecibo:
            for i in range(0, totalProductos):
                if nombresPerfumes[i] == nombre:
                    vendidos[i] += cantidad
                    precioVenta[i] = precio

    if detalle is not None:
        detalle.close()

    # Revisar devoluciones anteriores de este mismo recibo y producto.
    historial = abrir_r("devoluciones.txt")

    if historial is not None:
        importe = 0.0

        while True:
            datoValido21 = True

            try:
                numero = int(palabra_archivo(historial))
            except (ValueError, EOFError, StopIteration):
                datoValido21 = False

            if not datoValido21:
                break

            historial.readline()
            lineaLeida22 = leer_linea(historial)

            if lineaLeida22 is not None:
                nombre = lineaLeida22

            if lineaLeida22 is None:
                break

            datoValido23 = True

            try:
                cantidad = int(palabra_archivo(historial))
            except (ValueError, EOFError, StopIteration):
                datoValido23 = False

            if not datoValido23:
                break

            historial.readline()

            datoValido24 = True

            try:
                importe = float(palabra_archivo(historial))
            except (ValueError, EOFError, StopIteration):
                datoValido24 = False

            if not datoValido24:
                break

            historial.readline()
            separador = (leer_linea(historial) or "")

            if numero == numeroRecibo:
                for i in range(0, totalProductos):
                    if nombresPerfumes[i] == nombre:
                        devueltos[i] += cantidad

        if historial is not None:
            historial.close()

    hayPendientes = False

    print("\nARTICULOS QUE TODAVIA PUEDEN DEVOLVERSE:")

    for i in range(0, totalProductos):
        pendienteFila = vendidos[i] - devueltos[i]

        if pendienteFila > 0:
            print(
                f"{i + 1}. {nombresPerfumes[i]} | Pendiente: {pendienteFila}")

            hayPendientes = True

    if not hayPendientes:
        print("Recibo no encontrado, sin detalles, o ya devuelto completamente.")

        return

    producto = leerEntero(
        "Numero del producto a devolver (0 cancela): ", 0, totalProductos)

    if producto == 0:
        return

    indice = producto - 1
    pendiente = vendidos[indice] - devueltos[indice]

    if pendiente <= 0:
        print("Ese producto no tiene unidades pendientes en el recibo.")

        return

    devolver = leerEntero("Cantidad a devolver: ", 1, pendiente)

    reembolso = devolver * precioVenta[indice] * 1.18

    print(f"Reembolso con ITBIS: RD$ {reembolso:.2f}")

    # Primero guardar stock; si falla, restaurar la cantidad anterior.
    existencias[indice] += devolver

    if not guardarInventario():
        existencias[indice] -= devolver

        print("Error al actualizar el inventario.")

        return

    archivo = abrir_a("devoluciones.txt")

    if archivo is None:
        existencias[indice] -= devolver

        guardarInventario()
        print("Error al abrir devoluciones.txt; operacion cancelada.")

        return

    archivo.write(
        f"{numeroRecibo}\n{nombresPerfumes[indice]}\n{devolver}\n{reembolso:.2f}\n\n")

    correcto = archivo is not None

    if archivo is not None:
        archivo.close()

    if not correcto:
        print("AVISO: error de escritura. Revise devoluciones.txt e inventario.txt.")

        return

    print("Devolucion registrada. Existencias actualizadas.")
    print("La venta original permanece en ventas.txt.")


# Conserva el separador de la última palabra para los ejemplos que luego leen una línea.
pendiente = ""


def leer_caracter():
    global pendiente

    if pendiente:
        caracter, pendiente = pendiente, ""

        return caracter

    return sys.stdin.read(1)


def leer_letra():
    caracter = leer_caracter()

    while caracter and caracter.isspace():
        caracter = leer_caracter()

    if not caracter:
        raise EOFError("Se esperaba otro dato")

    return caracter


def leer_palabra():
    global pendiente
    palabra = leer_letra()
    caracter = leer_caracter()

    while caracter and not caracter.isspace():
        palabra += caracter

        caracter = leer_caracter()

    pendiente = caracter

    return palabra


def leer_linea_consola():
    inicial = leer_caracter()

    if inicial in ("", "\n"):
        return ""

    return inicial + sys.stdin.readline().rstrip("\n")


def descartar_linea():
    leer_linea_consola()


def leer_linea(archivo):
    linea = archivo.readline() if archivo is not None else ""

    return linea.rstrip("\n") if linea else None


def palabra_archivo(archivo):
    letra = archivo.read(1)

    while letra and letra.isspace():
        letra = archivo.read(1)

    if not letra:
        raise EOFError

    palabra = letra

    while True:
        posicion = archivo.tell()
        letra = archivo.read(1)

        if not letra or letra.isspace():
            archivo.seek(posicion)

            return palabra

        palabra += letra


def abrir_r(nombre):
    try:
        return open(nombre, "r", encoding="utf-8")
    except OSError:
        return None


def abrir_w(nombre):
    try:
        return open(nombre, "w", encoding="utf-8")
    except OSError:
        return None


def abrir_a(nombre):
    try:
        return open(nombre, "a", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
