# Estudiar desde Mac y Windows con Git

Los tres lenguajes están en el mismo repositorio. Desde la raíz, `git status --short` muestra qué prácticas cambiaste y `git diff` permite revisar los cambios en archivos ya seguidos. Para sincronizar cambios ya publicados, usa `git pull --ff-only` con el trabajo local guardado. Si las ramas divergieron, examina el historial antes de integrarlas.

Prepara únicamente las rutas que hayas revisado con `git add ruta` y comprueba la selección con `git diff --cached`. Un `git commit` es local. El paso que publica esos cambios es `git push`: en este proyecto se revisa el conjunto antes de publicarlo. Las cuentas del curso son ficticias.
