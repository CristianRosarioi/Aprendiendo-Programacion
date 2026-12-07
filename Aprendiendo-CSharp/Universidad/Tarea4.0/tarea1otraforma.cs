// Sigue los datos desde el mensaje «MAQUINA DE BEBIDAS» hasta «Ganancias totales: $».
using System;
using System.Collections.Generic;

class Programa
{
    class Bebida
    {
        public string nombreBebida = "";
        public double precioBebida = 0;
        public int cantidadEnMaquina = 0;
        public Bebida Copiar() => (Bebida)MemberwiseClone();
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<Bebida> bebidas = new();
        Bebida bebida = new();

        bebida.nombreBebida = "Botella de Agua";
        bebida.precioBebida = 20.00;
        bebida.cantidadEnMaquina = 20;

        bebidas.Add(bebida.Copiar());

        bebida.nombreBebida = "Coca Cola";
        bebida.precioBebida = 25.00;
        bebida.cantidadEnMaquina = 20;

        bebidas.Add(bebida.Copiar());

        bebida.nombreBebida = "Seven Up";
        bebida.precioBebida = 25.00;
        bebida.cantidadEnMaquina = 20;

        bebidas.Add(bebida.Copiar());

        bebida.nombreBebida = "Mountain Dew";
        bebida.precioBebida = 30.00;
        bebida.cantidadEnMaquina = 20;

        bebidas.Add(bebida.Copiar());

        bebida.nombreBebida = "Jugo V8";
        bebida.precioBebida = 50.00;
        bebida.cantidadEnMaquina = 20;

        bebidas.Add(bebida.Copiar());

        int opcion = 0;
        double dinero = 0;
        double cambio = 0;
        double ganancias = 0.00;

        do
        {
            Console.WriteLine("\nMAQUINA DE BEBIDAS");

            for (int i = 0; i < bebidas.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {bebidas[i].nombreBebida} Precio: ${bebidas[i].precioBebida:g6} Existencia: {bebidas[i].cantidadEnMaquina}");
            }

            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una bebida: ");
            opcion = int.Parse(LeerPalabra());

            if ((opcion >= 1) && (opcion <= bebidas.Count))
            {
                int indice = opcion - 1;

                if (bebidas[indice].cantidadEnMaquina > 0)
                {
                    do
                    {
                        Console.Write("Introduzca el dinero (minimo $20.00): ");
                        dinero = double.Parse(LeerPalabra());

                        if (dinero < 20.00)
                        {
                            Console.WriteLine("El dinero no puede ser menor de $20.00.");
                        }
                        else if (dinero < bebidas[indice].precioBebida)
                        {
                            Console.WriteLine("El dinero no es suficiente para la bebida.");
                        }
                    }
                    while ((dinero < 20.00) || (dinero < bebidas[indice].precioBebida));

                    cambio = dinero - bebidas[indice].precioBebida;

                    Console.WriteLine($"Bebida seleccionada: {bebidas[indice].nombreBebida}");
                    Console.WriteLine($"Cambio: ${cambio:g6}");

                    bebidas[indice].cantidadEnMaquina--;
                    ganancias = ganancias + bebidas[indice].precioBebida;
                }
                else
                {
                    Console.WriteLine("Esta bebida esta agotada.");
                }
            }
            else if (opcion != 0)
            {
                Console.WriteLine("Opcion no valida.");
            }
        }
        while (opcion != 0);

        Console.WriteLine($"Ganancias totales: ${ganancias:g6}");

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
