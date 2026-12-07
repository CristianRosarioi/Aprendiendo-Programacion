# Simulacro 10 — Panel de administración integral de Accesorios Mashiaj · C#

Con el perfil `Dueno`, revisa usuarios, catálogo y existencias; con `Vendedor` solo están disponibles las operaciones que corresponden a ese perfil. Las funciones administrativas comprueban de nuevo el permiso.

`menu.txt` relaciona nombre y precio; `inventario.txt` usa el mismo nombre para guardar las unidades. Para un producto con 10 unidades, vender 2 deja 8 tras cerrar y volver a abrir el programa.

`ventas.txt` conserva una fila por recibo y `cliente.txt` la ficha de compra. `recibo.txt` conserva el detalle más reciente. El panel añade `auditoria.txt` para las acciones que registra.

Las cuentas ficticias del sistema de ventas son `DuenoDemo` y `VendedorDemo`; para ambas la clave de práctica es `solo-practica`. En la etapa 5 no se guarda el perfil.

## Ejecutar y leer

Desde esta carpeta: `dotnet run --file 10_Panel_Administrador_Completo.cs`. Abre [10_Panel_Administrador_Completo.cs](10_Panel_Administrador_Completo.cs) y su [lectura línea por línea de 10_Panel_Administrador_Completo.cs](EXPLICACIONES.md); busca el apartado `10_Panel_Administrador_Completo.cs`.

Archivos que usa el código: `auditoria.txt`, `cliente.txt`, `inventario.txt`, `menu.txt`, `recibo.txt`, `usuarios.txt`, `ventas.txt`.

En la prueba se introdujo `DuenoDemo ↵ solo-practica ↵ incorrecto ↵ 3 ↵ 1 ↵ 0 ↵ 1 ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000 ↵ 0` (`↵` indica Enter).

[Material de referencia en C++](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/LEEME_10_PANEL_ADMIN.md).
