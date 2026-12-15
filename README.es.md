<div align="center">

# Editor del Registro Moderno — edición en español

<h1>Regedit2 · Edición en español</h1>

**Explora, edita e investiga el Registro de Windows en pestañas**, con una interfaz completamente traducida al castellano y una herramienta nueva para administrar los menús contextuales del Explorador.

[Descargar versión portable para Windows (x64)](https://github.com/csjdeacon/RegistryEditor/releases/download/v0.3.0-es/Regedit-win-x64.zip) · [Guía del usuario](docs/user/Guide.md) · [Proyecto original](https://github.com/jiripolasek/RegistryEditor)

</div>

![Ventana principal del Editor del Registro en español, con el árbol de claves, la lista de valores y el panel de vista previa](./docs/screenshots/01-main.png)

---

## ¿Qué es este programa?

Este proyecto es una **edición en español** de [RegistryEditor](https://github.com/jiripolasek/RegistryEditor), de Jiří Polášek, publicado bajo licencia Apache 2.0. Conserva todas las capacidades del original y añade traducción completa al castellano y una utilidad nueva integrada en el menú Herramientas.

El programa permite:

- **Navegar** por el Registro de Windows en pestañas, con vista de árbol, lista de valores y panel de detalles.
- **Buscar** cadenas, nombres de clave y valores, con filtros por tipo y fecha de modificación.
- **Editar** valores DWORD, QWORD, cadena, binario y otros formatos, con editor hexadecimal y vista previa.
- **Importar y exportar** archivos `.reg`, con previsualización antes de aplicar cambios.
- **Comparar ramas** con instantáneas, generar scripts de PowerShell o `reg.exe` y revertir ediciones desde el diario.
- **Vigilar claves** y detectar cambios en tiempo real.
- **Administrar permisos** de claves mediante el diálogo de seguridad de Windows.
- **Trabajar con agentes de IA** (GitHub Copilot, Codex, Claude Code o ACP) para proponer cambios revisables antes de aplicarlos.
- **Explorar equipos remotos** (versión preliminar) y abrir claves como administrador cuando es necesario.

La edición directa del Registro se aplica de inmediato; las propuestas del agente siempre requieren revisión y confirmación.

---

## Capturas

### Menú Herramientas traducido

El menú **Herramientas** aparece ahora íntegramente en castellano e incluye la nueva opción **Editor de menús contextuales…**.

![Menú Herramientas del Editor del Registro en español, con la opción Editor de menús contextuales resaltada](./docs/screenshots/02-tools-menu.png)

### Editor de menús contextuales

La herramienta nueva abre una pestaña dedicada donde se pueden consultar, crear, editar y eliminar entradas del menú contextual clásico del Explorador de Windows.

![Pestaña Editor de menús contextuales mostrando el listado de entradas, filtros de ubicación y ámbito, y botones de acción](./docs/screenshots/03-context-menu-editor.png)

### Formulario para crear una entrada

El formulario guiado solicita el nombre visible, el identificador de clave, el comando, el icono, la posición y si la entrada debe aparecer solo al mantener pulsada la tecla Mayús.

![Diálogo Nueva entrada del menú contextual con los campos nombre visible, clave, comando, icono, posición, ámbito y ubicación](./docs/screenshots/04-new-entry-dialog.png)

---

## Novedades de esta edición

### 1. Traducción al castellano

Se ha traducido la interfaz, los diálogos, los mensajes, las ayudas, los atajos y la documentación propia del proyecto:

- Menús, botones, encabezados, tooltips, cuadros de diálogo y mensajes de error.
- Páginas de ayuda, guía de usuario, documentación de desarrollo, changelog y plantillas de GitHub.
- Se conservan los comandos, rutas del Registro, enlaces y nombres técnicos originales para no alterar el funcionamiento.

### 2. Editor guiado de menús contextuales (nuevo)

Desde **Herramientas → Editor de menús contextuales…** se abre una pestaña específica para administrar las entradas del menú contextual del Explorador.

**Ubicaciones compatibles:**

- Archivos (todos los tipos) — `*\shell`
- Todos los objetos del sistema de archivos — `AllFilesystemObjects\shell`
- Carpetas — `Directory\shell`
- Fondo de carpeta / escritorio — `Directory\Background\shell`
- Fondo del escritorio — `DesktopBackground\Shell`
- Unidades de disco — `Drive\shell`
- Este equipo (Mi PC) — `CLSID\{20D04FE0-3AEA-1069-A2D8-08002B30309D}\shell`

**Acciones disponibles:**

- Listar entradas existentes, filtrando por ubicación y ámbito.
- Crear una entrada nueva con nombre visible, clave (`Verb`), comando, icono y posición.
- Marcar una entrada como **extendida** para que aparezca solo al pulsar **Mayús**.
- Editar o eliminar entradas existentes.
- Abrir la clave seleccionada directamente en el editor del Registro.
- Elegir el ámbito de escritura:
  - **HKCU** — solo para el usuario actual; no requiere elevación.
  - **HKLM** — para todos los usuarios; requiere ejecutar el programa como administrador y muestra un aviso antes de escribir.

> En Windows 11, las entradas clásicas del menú contextual aparecen dentro de **Mostrar más opciones**. Usa `%1` en el comando para recibir la ruta del archivo o carpeta seleccionada.

### 3. Ejecutable compilado

Se ha generado un ejecutable **Native AOT para Windows x64**, además de una versión portable comprimida, a partir de esta edición traducida y con la nueva herramienta incluida.

- Ejecutable: `artifacts/release/win-x64/publish-fixed/regedit2.exe`
- ZIP portable: `artifacts/release/Regedit-win-x64.zip`

---

## Instalación y uso

1. Descarga el ZIP portable o compila el proyecto desde el código fuente.
2. Extrae el ZIP y ejecuta `regedit2.exe`.
3. Para usar la herramienta de menús contextuales, abre **Herramientas → Editor de menús contextuales…**.
4. Selecciona la ubicación y el ámbito, y pulsa **Nueva entrada**, **Editar** o **Eliminar** según lo que quieras hacer.

También puedes abrir una ruta del Registro directamente desde la línea de comandos:

```powershell
.\regedit2.exe 'HKCU\Software\Microsoft'
.\regedit2.exe 'HKLM\SOFTWARE' --32
```

Si vas a modificar entradas en HKLM, inicia la aplicación con **Ejecutar como administrador**.

---

## Créditos y licencia

- Proyecto original: [RegistryEditor](https://github.com/jiripolasek/RegistryEditor) — Copyright (c) Jiří Polášek.
- Licencia: [Apache 2.0](LICENSE.txt).
- Los avisos legales y de terceros se conservan sin traducir en `NOTICE.md`, `NOTICE.Terminal.md` y `third_party/Microsoft.Terminal.WinUI3/README.md`.

Esta edición es un trabajo local derivado del proyecto original. No se ha publicado ni enviado a GitHub como parte de esta preparación.
