# Guía de estudio de la versión 10 — funciones y archivos · C#

Con el perfil `Dueno`, revisa usuarios, catálogo y existencias; con `Vendedor` solo están disponibles las operaciones que corresponden a ese perfil. Las funciones administrativas comprueban de nuevo el permiso.

`menu.txt` relaciona nombre y precio; `inventario.txt` usa el mismo nombre para guardar las unidades. Para un producto con 10 unidades, vender 2 deja 8 tras cerrar y volver a abrir el programa.

`ventas.txt` conserva una fila por recibo y `cliente.txt` la ficha de compra. `recibo.txt` conserva el detalle más reciente. El panel añade `auditoria.txt` para las acciones que registra.

| Función | Para qué sirve |
|---|---|
| `leerEntero()` | Validar entradas numéricas |
| `leerPrecio()` | Validar un precio positivo |
| `leerTexto()` | Leer textos con espacios |
| `cargarUsuarios()` | Leer `usuarios.txt` |
| `guardarUsuarios()` | Reescribir usuarios cuando el dueño administra |
| `buscarUsuario()` | Buscar usuario por nombre |
| `contarDuenos()` | Impedir eliminar o degradar al último dueño |
| `administrarUsuarios()` | Crear, borrar, cambiar perfil o clave |
| `cambiarMiClave()` | Cambio de contraseña para usuario conectado |
| `cargarInventario()` | Leer `inventario.txt` |
| `guardarInventario()` | Guardar existencias actualizadas |
| `guardarMenuArchivo()` | Guardar nombres y precios actualizados |
| `mostrarInventario()` | Tabla de productos, precio y stock |
| `administrarProductos()` | Altas, bajas y modificaciones de perfumes |
| `mostrarExistenciasBajas()` | Mostrar stock de 0 a 3 unidades |
| `mostrarValorInventario()` | Sumar existencias por precio de venta |
| `consultarVentas()` | Mostrar todas las filas de `ventas.txt` |
| `buscarVenta()` | Buscar un número de recibo |
| `reporteVentas()` | Sumar registros y totales con ITBIS |
| `consultarClientes()` | Mostrar `cliente.txt` |
| `registrarAccion()` | Escribir acciones en `auditoria.txt` usando `ios::app` |

## Ejecutar y leer

Desde esta carpeta: `dotnet run --file 10_Panel_Administrador_Completo.cs`. Abre [10_Panel_Administrador_Completo.cs](10_Panel_Administrador_Completo.cs) y su [lectura línea por línea de 10_Panel_Administrador_Completo.cs](EXPLICACIONES.md); busca el apartado `10_Panel_Administrador_Completo.cs`.

Archivos que usa el código: `auditoria.txt`, `cliente.txt`, `inventario.txt`, `menu.txt`, `recibo.txt`, `usuarios.txt`, `ventas.txt`.

En la prueba se introdujo `DuenoDemo ↵ solo-practica ↵ incorrecto ↵ 3 ↵ 1 ↵ 0 ↵ 1 ↵ 1 ↵ 2 ↵ 0 ↵ Ana Ruiz ↵ 000 ↵ 0` (`↵` indica Enter).

[Material de referencia en C++](../../../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/GUIA_CAMBIOS_10.md).
