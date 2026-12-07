# 14 Devoluciones Con Inventario · C#

Esta version usa la base de la version 10 (inventario) para descontar stock en ventas y devolverlo con devoluciones. Crea detalle_ventas.txt (cada producto vendido) y devoluciones.txt. Los reportes de ventas.txt no restan devoluciones: se muestran por separado. Los productos borrados del catalogo no se pueden devolver automaticamente. No ejecutar simultaneamente dos copias.

Las cuentas ficticias del sistema de ventas son `DuenoDemo` y `VendedorDemo`; para ambas la clave de práctica es `solo-practica`. En la etapa 5 no se guarda el perfil.

## Ejecutar y leer

Desde esta carpeta: `dotnet run --file 14_Devoluciones_Con_Inventario.cs`. Abre [14_Devoluciones_Con_Inventario.cs](14_Devoluciones_Con_Inventario.cs) y su [lectura línea por línea de 14_Devoluciones_Con_Inventario.cs](EXPLICACIONES.md); busca el apartado `14_Devoluciones_Con_Inventario.cs`.

Archivos que usa el código: `auditoria.txt`, `cliente.txt`, `detalle_ventas.txt`, `devoluciones.txt`, `inventario.txt`, `menu.txt`, `recibo.txt`, `usuarios.txt`, `ventas.txt`.

En la prueba se introdujo `DuenoDemo ↵ solo-practica ↵ 1 ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000 ↵ 10 ↵ 1 ↵ 1 ↵ 1 ↵ 0` (`↵` indica Enter).

[Material de referencia en C++](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades2.0/Accesorios_Mashiaj_Simulacros_11_a_18/14_Devoluciones_Con_Inventario/LEEME.md).
