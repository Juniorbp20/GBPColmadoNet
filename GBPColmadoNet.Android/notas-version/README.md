# Notas de cada versión de la app Android

El flujo **Android - Publicar Release** (`.github/workflows/android-release.yml`) usa el archivo
`<versión>.md` de esta carpeta como descripción del Release. Por ejemplo, la versión
1.2.0 (etiqueta `android-v1.2.0`, que el flujo crea solo al fusionar) usa `1.2.0.md`. Si el archivo no existe, GitHub arma las notas con los PR fusionados.
