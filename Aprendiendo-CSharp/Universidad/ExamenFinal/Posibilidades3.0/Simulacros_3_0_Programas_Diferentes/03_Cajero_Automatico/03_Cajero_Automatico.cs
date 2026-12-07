// SIMULACRO 03 - CAJERO AUTOMATICO Programa distinto: inicio de sesion, saldo, depositos, retiros y transferencias. Practica: funciones, struct, arreglos, while, switch, fstream. Solo simulacion escolar: no guardar contrasenas reales en texto plano.
using System;
using System.IO;
using System.Linq;

class Programa
{
    class Cuenta
    {
        public string usuario = "";
        public string clave = "";
        public double saldo = 0;
    }

    const int MAX = 20;
    static Cuenta[] cuentas = Enumerable.Range(0, MAX).Select(_ => new Cuenta()).ToArray();
    static int cantidad = 0;

    static void cargar()
    {
        StreamReader? archivo = Abrir_r("cuentas.txt");

        if (archivo == null)
        {
            // Cuentas ficticias para empezar el ejercicio
            cuentas[0].usuario = "ana";
            cuentas[0].clave = "1111";
            cuentas[0].saldo = 10000;
            cuentas[1].usuario = "luis";
            cuentas[1].clave = "2222";
            cuentas[1].saldo = 5000;
            cantidad = 2;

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
                    cuentas[cantidad].usuario = lineaLeida1;
                }

                condicion2 = lineaLeida1 != null;
            }

            if (!(condicion2))
            {
                break;
            }

            if (cuentas[cantidad].usuario == "")
            {
                continue;
            }

            string? lineaLeida3 = archivo?.ReadLine();

            if (lineaLeida3 != null)
            {
                cuentas[cantidad].clave = lineaLeida3;
            }

            if (lineaLeida3 == null)
            {
                break;
            }

            bool datoValido4 = true;

            try
            {
                cuentas[cantidad].saldo = double.Parse(PalabraArchivo(archivo));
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
        StreamWriter? archivo = Abrir_w("cuentas.txt");

        if (archivo == null)
        {
            Console.Write("No se pudo guardar cuentas.txt\n");

            return;
        }

        for (int i = 0; i < cantidad; i++)
        {
            archivo!.Write($"{cuentas[i].usuario}\n{cuentas[i].clave}\n{cuentas[i].saldo:g6}\n");
        }

        archivo?.Dispose();
    }

    static int iniciarSesion()
    {
        string usuario = "";
        string clave = "";

        for (int intento = 1; intento <= 3; intento++)
        {
            Console.Write("Usuario: ");
            usuario = LeerPalabra();
            Console.Write("Clave: ");
            clave = LeerPalabra();

            for (int i = 0; i < cantidad; i++)
            {
                if ((cuentas[i].usuario == usuario) && (cuentas[i].clave == clave))
                {
                    return i;
                }
            }

            Console.Write($"Datos incorrectos. Intento {intento} de 3.\n");
        }

        return -1;
    }

    static void depositar(int i)
    {
        double monto = 0;

        Console.Write("Monto a depositar: ");
        monto = double.Parse(LeerPalabra());

        if (monto <= 0)
        {
            Console.Write("Monto invalido.\n");

            return;
        }

        cuentas[i].saldo += monto;

        guardar();
        Console.Write("Deposito realizado.\n");
    }

    static void retirar(int i)
    {
        double monto = 0;

        Console.Write("Monto a retirar: ");
        monto = double.Parse(LeerPalabra());

        if ((monto <= 0) || (monto > cuentas[i].saldo))
        {
            Console.Write("Monto invalido o saldo insuficiente.\n");

            return;
        }

        cuentas[i].saldo -= monto;

        guardar();
        Console.Write("Retiro realizado.\n");
    }

    static void transferir(int i)
    {
        string destinatario = "";
        double monto = 0;
        int destino = -1;

        Console.Write("Usuario destinatario: ");
        destinatario = LeerPalabra();

        for (int j = 0; j < cantidad; j++)
        {
            if (cuentas[j].usuario == destinatario)
            {
                destino = j;
            }
        }

        if ((destino == -1) || (destino == i))
        {
            Console.Write("Destinatario invalido.\n");

            return;
        }

        Console.Write("Monto: ");
        monto = double.Parse(LeerPalabra());

        if ((monto <= 0) || (monto > cuentas[i].saldo))
        {
            Console.Write("Saldo insuficiente o monto invalido.\n");

            return;
        }

        cuentas[i].saldo -= monto;
        cuentas[destino].saldo += monto;

        guardar();
        Console.Write("Transferencia realizada.\n");
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        cargar();

        if (cantidad == 0)
        {
            Console.Write("No hay cuentas registradas.\n");

            return 0;
        }

        int i = iniciarSesion();

        if (i == -1)
        {
            Console.Write("Acceso bloqueado.\n");

            return 0;
        }

        int opcion = 0;

        do
        {
            Console.Write($"\n=== CAJERO: {cuentas[i].usuario} ===\n1. Ver saldo\n2. Depositar\n3. Retirar\n4. Transferir\n0. Salir\nOpcion: ");
            opcion = int.Parse(LeerPalabra());

            if (opcion == 1)
            {
                Console.WriteLine($"Saldo: RD$ {cuentas[i].saldo:F2}");
            }
            else if (opcion == 2)
            {
                depositar(i);
            }
            else if (opcion == 3)
            {
                retirar(i);
            }
            else if (opcion == 4)
            {
                transferir(i);
            }
            else if (opcion == 0)
            {
                Console.Write("Sesion terminada.\n");
            }
            else
            {
                Console.Write("Opcion incorrecta.\n");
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
