# Simulacro 03 — Cajero automático · C#

> Desarrolle un programa en C# que permita lo siguiente: Autenticar una cuenta ficticia. Consultar saldo, depositar, retirar y transferir entre usuarios. Tres intentos de acceso.

**Funciones principales:** `iniciarSesion(), depositar(), retirar(), transferir(), cargar(), guardar()`.

**Para practicar:** Entrar con ana / 1111, consultar saldo, depositar RD$100 y transferir a luis / 2222. Volver a abrir el programa y consultar el saldo.

**Variación del enunciado:** Agregar historial de movimientos, cambio de clave, límite de retiro.

## Ejecutar y leer

Desde esta carpeta: `dotnet run --file 03_Cajero_Automatico.cs`. Abre [03_Cajero_Automatico.cs](03_Cajero_Automatico.cs) y su [lectura línea por línea de 03_Cajero_Automatico.cs](EXPLICACIONES.md); busca el apartado `03_Cajero_Automatico.cs`.

Archivos que usa el código: `cuentas.txt`.

Con las cuentas ficticias iniciales, entra como `ana` con `1111`, deposita 100, retira 25 y transfiere 50 a `luis`. Vuelve a entrar como `luis` con `2222` para ver el abono.

[Material de referencia en C++](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/03_Cajero_Automatico/LEEME.md).
