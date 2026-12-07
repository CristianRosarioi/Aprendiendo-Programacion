# Etapa 6 del sistema de ventas · C#

Añade perfil, fecha y número de recibo. Registra el total con ITBIS en `ventas.txt` antes de escribir el cliente y el recibo detallado. Los registros antiguos sin perfil se interpretan como `Vendedor` en la validación de esta etapa.

Las cuentas ficticias del sistema de ventas son `DuenoDemo` y `VendedorDemo`; para ambas la clave de práctica es `solo-practica`. En la etapa 5 no se guarda el perfil.

## Ejecutar y leer

Desde esta carpeta: `dotnet run --file AccMashEtapa6.cs`. Abre [AccMashEtapa6.cs](AccMashEtapa6.cs) y su [lectura línea por línea de AccMashEtapa6.cs](EXPLICACIONES.md); busca el apartado `AccMashEtapa6.cs`.

Archivos que usa el código: `cliente.txt`, `menu.txt`, `recibo.txt`, `usuarios.txt`, `ventas.txt`.

En la prueba se introdujo `VendedorDemo ↵ solo-practica ↵ 3 1 0 2 0 ↵ Ana Ruiz ↵ 000` (`↵` indica Enter).

[Material de referencia en C++](../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/ExplicacionEtapa6.md).
