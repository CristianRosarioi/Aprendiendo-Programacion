
/*
Universidad Autonoma de Santo Domingo UASD
Introduccion a la Programacion

ACCESORIOS MASHIAJ - CUADRE DE VENTAS

Este programa permite al dueno consultar las ventas
realizadas por cada usuario.

Lee los archivos usuarios.txt y ventas.txt.
Muestra recibos, clientes, fechas y totales.
No modifica los archivos originales.
*/

#include <iostream>
#include <fstream>
#include <iomanip>
#include <string>
#include <cstdlib>
using namespace std;

// Estructura para guardar cada venta
struct Venta {
    int recibo;
    string usuario;
    string cliente;
    string fecha;
    double total;
};

// Arreglo para almacenar las ventas
const int MAX_VENTAS = 1000;
Venta ventas[MAX_VENTAS];

int totalVentas = 0;

// Prototipos de las funciones
bool validarDueno();
string quitarEspacios(string texto);
bool cargarVentas();
void mostrarCuadre(string fechaFiltro);
void mostrarMenu();

int main() {

    int opcion;
    string fecha;

    // Verificar que sea el dueno
    if (!validarDueno()) {
        return 0;
    }

    // Leer las ventas guardadas
    if (!cargarVentas()) {
        return 0;
    }

    do {
        mostrarMenu();

        cout << "\nSeleccione una opcion: ";
        cin >> opcion;

        while (opcion < 0 || opcion > 2) {
            cout << "Opcion invalida. Seleccione del 0 al 2: ";
            cin >> opcion;
        }

        if (opcion == 1) {

            // Mostrar todas las ventas
            mostrarCuadre("");
        }
        else if (opcion == 2) {

            // Consultar ventas de una fecha
            cin.ignore(1000, '\n');

            cout << "\nIntroduzca la fecha (dd/mm/aaaa): ";
            getline(cin, fecha);

            mostrarCuadre(fecha);
        }

    } while (opcion != 0);

    cout << "\nPrograma finalizado." << endl;

    return 0;
}

// Funcion que permite el acceso solamente al dueno
bool validarDueno() {

    string usuario;
    string clave;

    string usuarioGuardado;
    string claveGuardada;
    string perfilGuardado;

    cout << "\n======= ACCESO DEL DUENO =======" << endl;

    cout << "Usuario: ";
    getline(cin, usuario);

    cout << "Clave: ";
    getline(cin, clave);

    fstream archivo("usuarios.txt", ios::in);

    if (!archivo.is_open()) {
        cout << "Error al abrir usuarios.txt" << endl;
        return false;
    }

    // Recorrer los usuarios registrados
    while (getline(archivo, usuarioGuardado)) {

        if (usuarioGuardado != "") {

            if (!getline(archivo, claveGuardada)) {
                break;
            }

            // Leer el perfil del usuario
            if (!getline(archivo, perfilGuardado)) {
                perfilGuardado = "";
            }

            // Usuarios antiguos sin perfil
            if (perfilGuardado == "") {
                perfilGuardado = "Vendedor";
            }

            // Comprobar usuario y contrasena
            if (usuario == usuarioGuardado &&
                clave == claveGuardada) {

                archivo.close();

                // Comprobar que sea el dueno
                if (perfilGuardado == "Dueno") {

                    cout << "\nAcceso autorizado." << endl;
                    return true;
                }
                else {

                    cout << "\nAcceso denegado." << endl;
                    cout << "Solo el dueno puede consultar el cuadre."
                         << endl;

                    return false;
                }
            }
        }
    }

    archivo.close();

    cout << "\nUsuario o clave incorrectos." << endl;
    cout << "Acceso denegado." << endl;

    return false;
}

// Funcion para quitar espacios al inicio y final
string quitarEspacios(string texto) {

    while (texto.length() > 0 && texto[0] == ' ') {
        texto.erase(0, 1);
    }

    while (texto.length() > 0 &&
           texto[texto.length() - 1] == ' ') {

        texto.erase(texto.length() - 1, 1);
    }

    return texto;
}

// Funcion que lee las ventas del archivo ventas.txt
bool cargarVentas() {

    fstream archivo("ventas.txt", ios::in);

    if (!archivo.is_open()) {
        cout << "Error al abrir ventas.txt" << endl;
        return false;
    }

    string linea;

    // Saltar el encabezado y la linea separadora
    getline(archivo, linea);
    getline(archivo, linea);

    // Leer cada venta del archivo
    while (getline(archivo, linea)) {

        if (linea == "") {
            continue;
        }

        if (totalVentas >= MAX_VENTAS) {
            cout << "Se alcanzo el limite de ventas." << endl;
            break;
        }

        // Las columnas siguen el formato de la etapa 6
        if (linea.length() < 84) {
            continue;
        }

        int numero = atoi(linea.substr(0, 12).c_str());

        if (numero <= 0) {
            continue;
        }

        ventas[totalVentas].recibo = numero;

        ventas[totalVentas].usuario =
            quitarEspacios(linea.substr(12, 27));

        ventas[totalVentas].cliente =
            quitarEspacios(linea.substr(39, 30));

        ventas[totalVentas].fecha =
            quitarEspacios(linea.substr(69, 14));

        ventas[totalVentas].total =
            atof(linea.substr(83).c_str());

        totalVentas++;
    }

    archivo.close();

    return true;
}

// Funcion que muestra el menu del cuadre
void mostrarMenu() {

    cout << "\n====================================" << endl;
    cout << "       ACCESORIOS MASHIAJ" << endl;
    cout << "         CUADRE DE VENTAS" << endl;
    cout << "====================================" << endl;

    cout << "1. Cuadre general de ventas" << endl;
    cout << "2. Cuadre de ventas por fecha" << endl;
    cout << "0. Salir" << endl;
}

// Funcion que muestra el cuadre de cada usuario
void mostrarCuadre(string fechaFiltro) {

    double totalGeneral = 0;
    int cantidadGeneral = 0;

    cout << fixed << setprecision(2);

    cout << "\n====================================================="
         << endl;
    cout << "             REPORTE DE VENTAS" << endl;
    cout << "====================================================="
         << endl;

    if (fechaFiltro == "") {
        cout << "Periodo: Todas las fechas" << endl;
    }
    else {
        cout << "Fecha consultada: " << fechaFiltro << endl;
    }

    // Recorrer todos los usuarios registrados en las ventas
    for (int i = 0; i < totalVentas; i++) {

        // Filtrar por fecha si se selecciono una
        if (fechaFiltro != "" &&
            ventas[i].fecha != fechaFiltro) {
            continue;
        }

        // Evitar mostrar dos veces el mismo usuario
        bool repetido = false;

        for (int j = 0; j < i; j++) {

            if (ventas[j].usuario == ventas[i].usuario &&
                (fechaFiltro == "" ||
                 ventas[j].fecha == fechaFiltro)) {

                repetido = true;
                break;
            }
        }

        if (repetido) {
            continue;
        }

        double totalUsuario = 0;
        int cantidadUsuario = 0;

        cout << "\n-----------------------------------------------------"
             << endl;

        cout << "VENDEDOR: " << ventas[i].usuario << endl;

        cout << "-----------------------------------------------------"
             << endl;

        cout << left
             << setw(10) << "Recibo"
             << setw(25) << "Cliente"
             << setw(14) << "Fecha"
             << right << setw(12) << "Total"
             << endl;

        cout << "-----------------------------------------------------"
             << endl;

        // Buscar todas las ventas de este usuario
        for (int j = 0; j < totalVentas; j++) {

            if (ventas[j].usuario == ventas[i].usuario &&
                (fechaFiltro == "" ||
                 ventas[j].fecha == fechaFiltro)) {

                cout << left
                     << setw(10) << ventas[j].recibo
                     << setw(25) << ventas[j].cliente
                     << setw(14) << ventas[j].fecha
                     << right << setw(12) << ventas[j].total
                     << endl;

                totalUsuario += ventas[j].total;
                cantidadUsuario++;
            }
        }

        cout << "-----------------------------------------------------"
             << endl;

        cout << "Cantidad de ventas: "
             << cantidadUsuario << endl;

        cout << "TOTAL DEL VENDEDOR: RD$ "
             << totalUsuario << endl;

        // Acumular resultados generales
        totalGeneral += totalUsuario;
        cantidadGeneral += cantidadUsuario;
    }

    // Mostrar resultado final
    cout << "\n====================================================="
         << endl;

    cout << "            CUADRE GENERAL" << endl;

    cout << "====================================================="
         << endl;

    cout << "Total de ventas realizadas: "
         << cantidadGeneral << endl;

    cout << "TOTAL GENERAL RECAUDADO: RD$ "
         << totalGeneral << endl;

    cout << "====================================================="
         << endl;

    if (cantidadGeneral == 0) {
        cout << "No se encontraron ventas para esta consulta."
             << endl;
    }
}
