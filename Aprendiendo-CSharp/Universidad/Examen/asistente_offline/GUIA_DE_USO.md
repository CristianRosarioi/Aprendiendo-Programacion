# Elegir, configurar y comprobar una plantilla · C#

En esta carpeta ejecuta `dotnet run --file asistente.cs`. El modo **1** busca palabras en un enunciado y propone familias de problemas; el **2** muestra las quince plantillas. El modo **0** termina.

1. Elige expresamente la plantilla. Si hay requisitos que no representa (por ejemplo ordenar un vector), revisa el aviso antes de aceptar.
2. Confirma la operación y sus parámetros: divisor, extremos, ciclo, vocal o categorías, según el caso. Un parámetro fijo se incorpora al código; un dato por teclado se solicita al usuario del programa generado.
3. Lee el resumen. Si contiene una decisión diferente del enunciado, debes aceptarla. Responder `n` en la confirmación final cancela sin guardar.
4. Tras aceptar, abre el archivo de `generados/` que imprime el asistente. Los nombres son consecutivos y no sobrescriben un ejemplo previo. Ejecuta ese archivo por separado.

**Prueba rápida:** modo 2 → plantilla 1 → `s` → `s`. Con los valores `10 3` en el programa nuevo se obtiene suma 13, división entera 3 y residuo 1. El asistente no ejecuta automáticamente el código.

[Enunciados para el modo 1](ejemplos_enunciados.txt) · [Lectura de los ejemplos generados](generados/EXPLICACIONES.md) · [Lectura del asistente](EXPLICACIONES.md).

[Material de referencia en C++](../../../../Aprendiendo-Cplusplus/Universidad/Brito_Profesor/Examen/asistente_offline/GUIA_DE_USO.md).
