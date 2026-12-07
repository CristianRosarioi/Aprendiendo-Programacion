# Simulacro 02 — Inventario de almacén · C#

> Desarrolle un programa en C# que permita lo siguiente: Registrar artículos con código, nombre, precio y existencias. Reponer unidades, despachar y cambiar precios.

**Funciones principales:** `posicion(), agregar(), movimiento(), listar(), cargar(), guardar()`.

**Para practicar:** Registrar P1 Cuaderno, RD$50, 5 unidades; reponer 4; despachar 2; verificar stock de 7 al reiniciar.

**Variación del enunciado:** Agregar alerta de stock bajo, aplicar descuentos, impedir códigos duplicados.

## Ejecutar y leer

Desde esta carpeta: `dotnet run --file 02_Inventario_Almacen.cs`. Abre [02_Inventario_Almacen.cs](02_Inventario_Almacen.cs) y su [lectura línea por línea de 02_Inventario_Almacen.cs](EXPLICACIONES.md); busca el apartado `02_Inventario_Almacen.cs`.

Archivos que usa el código: `almacen.txt`.

En la prueba se introdujo `2 ↵ P1 ↵ Taza ↵ 10 5 3 ↵ P1 ↵ 3 4 ↵ P1 ↵ 2 5 ↵ P1 ↵ 12.5 0` (`↵` indica Enter). Se cerró el programa y se volvió a ejecutar con el archivo recién escrito.

[Material de referencia en C++](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades3.0/Simulacros_3_0_Programas_Diferentes/02_Inventario_Almacen/LEEME.md).
