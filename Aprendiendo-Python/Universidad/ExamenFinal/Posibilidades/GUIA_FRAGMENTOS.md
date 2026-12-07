# Guia corta: en que parte copiar cada mejora · Python

1. **Permisos:** copiar `consultarVentas()`, añadir el menu de permisos al inicio del `main()` despues de mostrar el perfil. La condicion es `perfilActivo == "Dueno"`.
2. **Tres intentos:** reemplazar `validarUsuario()` por la version con `for (int intento = 1; intento <= 3; intento++)`. No cambia ninguna otra funcion.
3. **Modular:** ejecuta el proyecto de su propia carpeta. Productos, usuarios, ventas, clientes y facturas se mantienen en archivos separados.
4. **Catalogo editable:** localizar `guardarMenuArchivo()` y `administrarProductos()`, añadir ambas funciones y el menu de dueño al comienzo de `main()`.
5. **Buscar recibo:** agregar la funcion `buscarVentaPorRecibo()` y la opcion de consulta en `main()`.
6. **Reporte de ventas:** agregar `reporteVentas()` y una opcion protegida con perfil Dueno.
7. **Varias ventas:** convertir el `main()` original en `realizarUnaVenta()` y crear un `main()` nuevo que valida una sola vez y repite ventas.
8. **Buscar clientes:** agregar `buscarCliente()` y una opcion para llamarla en el `main()`.
9. **Historial de facturas:** cambia el modo de escritura de reemplazar a agregar al final de `recibo.txt`.

- [00 Base Etapa6 Original](Simulacros_Accesorios_Mashiaj/00_Base_Etapa6_Original/AccMashEtapa6.py) · [explicación](Simulacros_Accesorios_Mashiaj/00_Base_Etapa6_Original/EXPLICACIONES.md)
- [01 Permisos Dueno Vendedor](Simulacros_Accesorios_Mashiaj/01_Permisos_Dueno_Vendedor/01_Permisos_Dueno_Vendedor.py) · [explicación](Simulacros_Accesorios_Mashiaj/01_Permisos_Dueno_Vendedor/EXPLICACIONES.md)
- [02 Tres Intentos Login](Simulacros_Accesorios_Mashiaj/02_Tres_Intentos_Login/02_Tres_Intentos_Login.py) · [explicación](Simulacros_Accesorios_Mashiaj/02_Tres_Intentos_Login/EXPLICACIONES.md)
- [03 Proyecto Modular](Simulacros_Accesorios_Mashiaj/03_Proyecto_Modular/main.py) · [explicación](Simulacros_Accesorios_Mashiaj/03_Proyecto_Modular/EXPLICACIONES.md)
- [04 Editar Productos Dueno](Simulacros_Accesorios_Mashiaj/04_Editar_Productos_Dueno/04_Editar_Productos_Dueno.py) · [explicación](Simulacros_Accesorios_Mashiaj/04_Editar_Productos_Dueno/EXPLICACIONES.md)
- [05 Buscar Venta Recibo](Simulacros_Accesorios_Mashiaj/05_Buscar_Venta_Recibo/05_Buscar_Venta_Recibo.py) · [explicación](Simulacros_Accesorios_Mashiaj/05_Buscar_Venta_Recibo/EXPLICACIONES.md)
- [06 Reporte Ventas Dueno](Simulacros_Accesorios_Mashiaj/06_Reporte_Ventas_Dueno/06_Reporte_Ventas_Dueno.py) · [explicación](Simulacros_Accesorios_Mashiaj/06_Reporte_Ventas_Dueno/EXPLICACIONES.md)
- [07 Varias Ventas Sesion](Simulacros_Accesorios_Mashiaj/07_Varias_Ventas_Sesion/07_Varias_Ventas_Sesion.py) · [explicación](Simulacros_Accesorios_Mashiaj/07_Varias_Ventas_Sesion/EXPLICACIONES.md)
- [08 Buscar Clientes](Simulacros_Accesorios_Mashiaj/08_Buscar_Clientes/08_Buscar_Clientes.py) · [explicación](Simulacros_Accesorios_Mashiaj/08_Buscar_Clientes/EXPLICACIONES.md)
- [09 Historial Facturas](Simulacros_Accesorios_Mashiaj/09_Historial_Facturas/09_Historial_Facturas.py) · [explicación](Simulacros_Accesorios_Mashiaj/09_Historial_Facturas/EXPLICACIONES.md)
- [10 Panel Administrador Completo](Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/10_Panel_Administrador_Completo.py) · [explicación](Simulacros_Accesorios_Mashiaj/10_Panel_Administrador_Completo/EXPLICACIONES.md)

[Material de referencia en C++](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/ExamenFinal/Posibilidades/GUIA_FRAGMENTOS.md).
