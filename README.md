<div align="center">

<img src="./art/logo.svg" alt="" width="96" height="96">
<h1>Editor del Registro Moderno</h1>

Explora el Registro de Windows en pestañas, deshace cambios y observa cómo cambian las claves en tiempo real.

[Descargar para Windows](https://github.com/jiripolasek/RegistryEditor/releases/latest) · [Guía del usuario](docs/user/Guide.md) · [Sitio web del proyecto](https://registryeditor.jiripolasek.com/)

</div>

![Editor del Registro Moderno mostrando el valor DWORD BatchSize seleccionado y su valor en el panel de vista previa](./art/screenshot_03.png)

## Características

### Explorar y editar

- *Explora en pestañas* y arrástralas entre ventanas. Guarda pestañas, búsquedas y vigilancias como un área de trabajo.
- *Busca* nombres, datos de valores y notas. Filtra por tipo de valor o por la fecha en que se modificó una clave por última vez.
- *Edita valores* como texto, números o bytes sin procesar. Previsualiza archivos `.reg` antes de importarlos.

### Investigar

- *[Chat del agente (versión preliminar)](docs/user/Guide.md#agent-chat-preview)* te permite preguntar por la clave actual con GitHub Copilot, Codex, Claude Code o un agente ACP personalizado. Revisa los cambios propuestos antes de aplicarlos.
- *Buscar anomalías* examina una rama en busca de vínculos rotos del Registro y valores mal formados.
- *Uso del Registro* clasifica las subclaves según la cantidad de datos de valores que almacenan.
- *Rastrea cambios* con vigilancias activas sobre claves locales. Compara una rama con una instantánea guardada o revierte una edición desde el diario.

### Administrar y automatizar

- *Administra permisos de claves* en el diálogo de seguridad de Windows, incluidos propiedad y auditoría. Vuelve a abrir una clave local como administrador cuando sea necesario.
- *Registro remoto (versión preliminar).* Explora `HKLM` o `HKU` en otro equipo en la vista de 32 o 64 bits.
- *Copia una rama* como un archivo hive que conserva los permisos. Cárgalo bajo una clave temporal para inspeccionarlo y descárgalo después.
- *Crea scripts de cambios* copiando las diferencias seleccionadas de una instantánea como comandos de PowerShell o `reg.exe`. Abre la terminal experimental de PowerShell 7 en una clave local.

[Guía del usuario](docs/user/Guide.md) · [Novedades de 0.3.0](CHANGELOG.md#030---2026-12-12) · [Atajos de teclado](docs/user/Guide.md#keyboard)

## Instalación

Descarga la última [versión](https://github.com/jiripolasek/RegistryEditor/releases/latest). Hay instaladores y archivos ZIP portátiles para x64 y ARM64.

Para la versión portátil, extrae el ZIP y ejecuta `regedit2.exe`. Los instaladores actuales no están firmados.

Consulta [Desarrollo](docs/dev/readme.md) para compilar y ejecutar desde el código fuente.

## Uso

Abre una ubicación del Registro con la barra de direcciones o pasa una ruta al ejecutable:

```powershell
.\regedit2.exe 'HKCU\Software\Microsoft'
.\regedit2.exe 'HKLM\SOFTWARE' --32
```

Tras el primer inicio, los vínculos `regedit2://` pueden abrir ubicaciones locales del Registro. Consulta [rutas y vínculos](docs/user/Guide.md#open-a-registry-path-or-link) para conocer la sintaxis y las conexiones remotas.

Las ediciones directas del Registro se aplican de inmediato. Las propuestas del agente requieren tu revisión y confirmación. Consulta [datos y permisos](docs/user/Guide.md#data-and-permissions) para entender la copia de seguridad, la importación y la recuperación.

## Desarrollo

[Guía de desarrollo](docs/dev/readme.md)

## Licencia

[Licencia Apache 2.0](LICENSE.txt)

## Autor

[Jiří Polášek](https://jiripolasek.com)
