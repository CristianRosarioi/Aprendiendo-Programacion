// Sigue los datos desde el mensaje «MAQUINA DE BEBIDAS» hasta «Total de dinero recaudado».
using System;
using System.Collections.Generic;
using System.Linq;

class Programa
{
    class Bebida
    {
        public string nombreBebida = "";
        public double precioBebida = 0;
        public int cantidadEnMaquina = 0;
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<Bebida> bebidas = Enumerable.Range(0, 5).Select(_ => new Bebida()).ToList();
        int opcion = 0;
        int posicion = 0;
        int i = 0;
        double dinero = 0;
        double cambio = 0;
        double totalVentas = 0;

        // Datos iniciales de las cinco bebidas.
        bebidas[0].nombreBebida = "Botella de Agua";
        bebidas[0].precioBebida = 20.00;
        bebidas[0].cantidadEnMaquina = 20;
        bebidas[1].nombreBebida = "Coca Cola";
        bebidas[1].precioBebida = 25.00;
        bebidas[1].cantidadEnMaquina = 20;
        bebidas[2].nombreBebida = "Seven Up";
        bebidas[2].precioBebida = 25.00;
        bebidas[2].cantidadEnMaquina = 20;
        bebidas[3].nombreBebida = "Montain Dew";
        bebidas[3].precioBebida = 30.00;
        bebidas[3].cantidadEnMaquina = 20;
        bebidas[4].nombreBebida = "Jugo V8";
        bebidas[4].precioBebida = 50.00;
        bebidas[4].cantidadEnMaquina = 20;

        do
        {
            Console.WriteLine("\nMAQUINA DE BEBIDAS");
            Console.WriteLine("+--------+----------------------+----------+------------+");
            Console.WriteLine($"| {"Opcion",-6} | {"Bebida",-20} | {"Precio",-8} | {"Existencia",-10} |");
            Console.WriteLine("+--------+----------------------+----------+------------+");

            i = 0;

            while (i < bebidas.Count)
            {
                Console.WriteLine($"| {i + 1,-6} | {bebidas[i].nombreBebida,-20} | {bebidas[i].precioBebida,-8:F2} | {bebidas[i].cantidadEnMaquina,-10} |");

                i++;
            }

            Console.WriteLine("+--------+----------------------+----------+------------+");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opcion: ");
            opcion = int.Parse(LeerPalabra());

            while ((opcion < 0) || (opcion > 5))
            {
                Console.Write("Opcion invalida. Escriba de 0 a 5: ");
                opcion = int.Parse(LeerPalabra());
            }

            if (opcion != 0)
            {
                posicion = opcion - 1;

                if (bebidas[posicion].cantidadEnMaquina == 0)
                {
                    Console.WriteLine("Esta bebida esta agotada.");
                }
                else
                {
                    Console.WriteLine($"Bebida seleccionada: {bebidas[posicion].nombreBebida}");
                    Console.Write("Introduzca el monto de dinero: ");
                    dinero = double.Parse(LeerPalabra());

                    while ((dinero < 20.00) || (dinero < bebidas[posicion].precioBebida))
                    {
                        if (dinero < 20.00)
                        {
                            Console.WriteLine("El monto debe ser de al menos 20.00.");
                        }
                        else
                        {
                            Console.WriteLine("El monto no alcanza para esta bebida.");
                        }

                        Console.Write("Introduzca nuevamente el monto: ");
                        dinero = double.Parse(LeerPalabra());
                    }

                    cambio = dinero - bebidas[posicion].precioBebida;
                    bebidas[posicion].cantidadEnMaquina--;
                    totalVentas += bebidas[posicion].precioBebida;

                    Console.WriteLine($"Retire su bebida: {bebidas[posicion].nombreBebida}");
                    Console.WriteLine($"Su cambio es: {cambio:F2}");
                }
            }
        }
        while (opcion != 0);

        Console.WriteLine($"\nTotal de dinero recaudado: {totalVentas:F2}");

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

}
