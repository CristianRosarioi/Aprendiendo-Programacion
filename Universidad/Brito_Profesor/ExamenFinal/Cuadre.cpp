/*
Universidad Autónoma de Santo Domingo UASD
Centro UASD San Pedro, Escuela de informatica 5100-29
Introduccion a la Programacion
Cristian Rosario
Matricula: 100806653
*/

/*ACCESORIOS MASHIAJ - CUADRE DE VENTAS

Este programa consulta las ventas realizadas por
un vendedor en una fecha determinada.
Lee los datos del archivo ventas.txt.
*/

#include <iostream>
#include <fstream>
#include <iomanip>
#include <string>
#include <cstdlib>
using namespace std;

int main() {

    string usuario;
    string fecha;
    string linea;
    string cliente;

    int recibo;
    int cantidadVentas = 0;

    double monto;
    double totalVendido = 0;

    // Solicitar el vendedor y la fecha
    cout << "======= CUADRE DE VENTAS =======" << endl;

    cout << "\nIntroduzca el usuario: ";
    getline(cin, usuario);

    cout << "Introduzca la fecha (dd/mm/aaaa): ";
    getline(cin, fecha);

    // Abrir el archivo para lectura
    fstream archivo("ventas.txt", ios::in);

    if (!archivo.is_open()) {
        cout << "Error al abrir ventas.txt" << endl;
        return 0;
    }

    // Saltar las dos lineas del encabezado
    getline(archivo, linea);
    getline(archivo, linea);

    cout << "\nVentas de: " << usuario << endl;
    cout << "Fecha: " << fecha << endl;

    cout << "\n--------------------------------------------" << endl;

    cout << fixed << setprecision(2);

    // Recorrer las ventas guardadas
    while (getline(archivo, linea)) {

        // Validar que la fila contenga los datos
        if (linea.length() >= 84) {

            // Comparar el usuario y la fecha
            if (linea.find(usuario + " (") == 12 &&
                linea.substr(69, 10) == fecha) {

                // Obtener los datos de la venta
                recibo = atoi(linea.substr(0, 12).c_str());
                cliente = linea.substr(39, 30);
                monto = atof(linea.substr(83).c_str());

                cout << "Recibo: " << recibo << endl;
                cout << "Cliente: " << cliente << endl;
                cout << "Total: RD$ " << monto << endl;
                cout << "--------------------------------------------" << endl;

                // Acumular las ventas
                totalVendido += monto;
                cantidadVentas++;
            }
        }
    }

    // Mostrar los resultados
    if (cantidadVentas > 0) {

        cout << "\nCantidad de ventas: "
             << cantidadVentas << endl;

        cout << "TOTAL VENDIDO: RD$ "
             << totalVendido << endl;

    } else {

        cout << "\nNo se encontraron ventas de este usuario"
             << " en esa fecha." << endl;
    }

    // Cerrar el archivo
    archivo.close();

    return 0;
}
