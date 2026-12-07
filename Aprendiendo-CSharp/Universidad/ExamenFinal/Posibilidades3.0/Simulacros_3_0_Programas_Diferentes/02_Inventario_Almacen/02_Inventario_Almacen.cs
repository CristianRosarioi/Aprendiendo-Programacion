// SIMULACRO 02 - INVENTARIO DE ALMACEN Sistema nuevo: registrar articulos, reponer, despachar, cambiar precio. Practica: struct, arreglos, funciones, switch, persistencia en .txt.
using System;
using System.IO;
using System.Linq;

class Programa
{
    class Producto
    {
        public string codigo = "";
        public string nombre = "";
        public double precio = 0;
        public int stock = 0;
    }

    const int MAX = 40;
    static Producto[] productos = Enumerable.Range(0, MAX).Select(_ => new Producto()).ToArray();
    static int cantidad = 0;

    static int posicion(string codigo)
    {
        for (int i = 0; i < cantidad; i++)
        {
            if (productos[i].codigo == codigo)
            {
                return i;
            }
        }

        return -1;
    }

    static void cargar()
    {
        StreamReader? archivo = Abrir_r("almacen.txt");

        if (archivo == null)
        {
            return;
        }

        while (true)
        {
            bool condicion2 = cantidad < MAX;

            if (condicion2)
            {
                string? lineaLeida1 = archivo?.ReadLine();

                if (lineaLeida1 != null)
                {
                    productos[cantidad].codigo = lineaLeida1;
                }

                condicion2 = lineaLeida1 != null;
            }

            if (!(condicion2))
            {
                break;
            }

            if (productos[cantidad].codigo == "")
            {
                continue;
            }

            string? lineaLeida3 = archivo?.ReadLine();

            if (lineaLeida3 != null)
            {
                productos[cantidad].nombre = lineaLeida3;
            }

            if (lineaLeida3 == null)
            {
                break;
            }

            bool datoValido4 = true;

            try
            {
                productos[cantidad].precio = double.Parse(PalabraArchivo(archivo));
                productos[cantidad].stock = int.Parse(PalabraArchivo(archivo));
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido4 = false;
            }

            if (!(datoValido4))
            {
                break;
            }

            archivo?.ReadLine();

            cantidad++;
        }

        archivo?.Dispose();
    }

    static void guardar()
    {
        StreamWriter? archivo = Abrir_w("almacen.txt");

        if (archivo == null)
        {
            Console.Write("No se pudo guardar el inventario.\n");

            return;
        }

        for (int i = 0; i < cantidad; i++)
        {
            archivo!.Write($"{productos[i].codigo}\n{productos[i].nombre}\n{productos[i].precio:g6} {productos[i].stock}\n");
        }

        archivo?.Dispose();
    }

    static void listar()
    {
        Console.Write($"{"Codigo",-9}{"Producto",-25}{"Precio",-12}Stock\n");

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"{productos[i].codigo,-9}{productos[i].nombre,-25}{productos[i].precio,-12:F2}{productos[i].stock}");
        }
    }

    static void agregar()
    {
        if (cantidad >= MAX)
        {
            Console.Write("Inventario lleno.\n");

            return;
        }

        Producto p = new();

        DescartarLinea();
        Console.Write("Codigo: ");
        p.codigo = (Console.ReadLine() ?? "");

        if ((p.codigo == "") || (posicion(p.codigo) != -1))
        {
            Console.Write("Codigo vacio o repetido.\n");

            return;
        }

        Console.Write("Nombre: ");
        p.nombre = (Console.ReadLine() ?? "");
        Console.Write("Precio: ");
        p.precio = double.Parse(LeerPalabra());
        Console.Write("Existencia inicial: ");
        p.stock = int.Parse(LeerPalabra());

        if (((p.precio <= 0) || (p.stock < 0)) || (p.nombre == ""))
        {
            Console.Write("Datos invalidos.\n");

            return;
        }

        productos[cantidad] = p;
        cantidad++;

        guardar();
        Console.Write("Producto agregado.\n");
    }

    static void movimiento(int tipo)
    {
        string codigo = "";

        DescartarLinea();
        Console.Write("Codigo del producto: ");
        codigo = (Console.ReadLine() ?? "");

        int i = posicion(codigo);

        if (i == -1)
        {
            Console.Write("Producto inexistente.\n");

            return;
        }

        if (tipo == 3)
        {
            double nuevo = 0;

            Console.Write("Nuevo precio: ");
            nuevo = double.Parse(LeerPalabra());

            if (nuevo <= 0)
            {
                Console.Write("Precio invalido.\n");

                return;
            }

            productos[i].precio = nuevo;
        }
        else
        {
            int unidades = 0;

            Console.Write("Cantidad de unidades: ");
            unidades = int.Parse(LeerPalabra());

            if (unidades <= 0)
            {
                Console.Write("Cantidad invalida.\n");

                return;
            }

            if (tipo == 1)
            {
                productos[i].stock += unidades;
            }
            else
            {
                if (unidades > productos[i].stock)
                {
                    Console.Write("No hay suficientes unidades.\n");

                    return;
                }

                productos[i].stock -= unidades;
            }
        }

        guardar();
        Console.Write("Inventario actualizado.\n");
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        cargar();

        int opcion = 0;

        do
        {
            Console.Write("\n=== ALMACEN ===\n1. Ver articulos\n2. Nuevo articulo\n3. Reponer unidades\n4. Despachar unidades\n5. Cambiar precio\n0. Salir\nOpcion: ");
            opcion = int.Parse(LeerPalabra());

            if (opcion == 1)
            {
                listar();
            }
            else if (opcion == 2)
            {
                agregar();
            }
            else if (opcion == 3)
            {
                movimiento(1);
            }
            else if (opcion == 4)
            {
                movimiento(2);
            }
            else if (opcion == 5)
            {
                movimiento(3);
            }
            else if (opcion == 0)
            {
            }
            else
            {
                Console.Write("Opcion invalida.\n");
            }
        }
        while (opcion != 0);

        return 0;
    }

    static string LeerPalabra()
    {
        while (Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek()))
            Console.Read();

        if (Console.In.Peek() < 0)
            throw new System.IO.EndOfStreamException();

        string palabra = "";

        while (Console.In.Peek() >= 0 && !char.IsWhiteSpace((char)Console.In.Peek()))
            palabra += (char)Console.Read();

        return palabra;
    }

    static void DescartarLinea() => Console.ReadLine();
    static string PalabraArchivo(StreamReader? archivo)
    {
        if (archivo == null)
            throw new System.IO.EndOfStreamException();

        while (archivo.Peek() >= 0 && char.IsWhiteSpace((char)archivo.Peek()))
            archivo.Read();

        if (archivo.Peek() < 0)
            throw new System.IO.EndOfStreamException();

        string palabra = "";

        while (archivo.Peek() >= 0 && !char.IsWhiteSpace((char)archivo.Peek()))
            palabra += (char)archivo.Read();

        return palabra;
    }
    static StreamReader? Abrir_r(string nombre)
    {
        try
        {
            return new StreamReader(nombre);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
    static StreamWriter? Abrir_w(string nombre)
    {
        try
        {
            return new StreamWriter(nombre);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
