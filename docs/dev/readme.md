# Desarrollo

Requiere Windows 10 versión 2004 o posterior, el SDK de .NET 11 y Windows SDK 10.0.26100. Se recomienda Visual Studio 2026 (18.12 o posterior) con la carga de trabajo de WinUI para editar XAML. .NET 11 requiere instrucciones x86-64-v2 en x64 y LSE en ARM64.

Desde la raíz del repositorio:

```powershell
.\eng\Run.ps1
.\eng\Run.ps1 -RegistryPath 'HKCU\Software'
dotnet run --project tests/Regedit.Tests
```

Abre `JPSoftworks.Regedit.slnx` en Visual Studio para trabajar con la solución completa.

El editor hexadecimal independiente acepta secuencias buscables y admite invalidaciones del tema del host. Consulta la [guía de alojamiento, teclado y accesibilidad](../../src/Regedit/Controls/HexEditor/README.md).

Aplica formato a C# y XAML con Roslyn, la limpieza de ReSharper (incluida Aplicar diseño de archivo) y XAML Styler:

```powershell
.\eng\Format.ps1
.\eng\Format-Modified.ps1
```

`Format-Modified.ps1` selecciona archivos nuevos sin seguimiento, cambios en el árbol de trabajo con seguimiento y archivos agregados, copiados, modificados o renombrados en el índice. Los archivos nuevos respetan las reglas de ignorado de Git; se excluyen los archivos eliminados y los archivos bajo bin, obj, artifacts o TestResults. Da formato a las copias de trabajo sin actualizar el índice; después, prepara el formato resultante. ReSharper sigue analizando la solución, pero solo se reescriben los archivos seleccionados.

Ejecuta las pruebas de regresión de selección del formateador sin instalar los formateadores:

```powershell
.\eng\tests\Format.Tests.ps1
```

GitHub Actions compila la solución en Release para x64 y ejecuta la suite de pruebas unitarias predeterminada en pull requests y envíos a `master`. La suite usa un ejecutor de consola (`dotnet run --project tests/Regedit.Tests`), no `dotnet test`. Las pruebas de interfaz y las pruebas opcionales de integración con el Registro y código nativo se excluyen de CI.

Compila versiones autónomas Native AOT para x64 y ARM64 con las herramientas de desarrollo de escritorio de MSVC con C++ instaladas:

```powershell
.\Build-Release.ps1
```

El script borra `artifacts/release` y crea allí los archivos ZIP de aplicación y de símbolos para cada arquitectura. Distribuye `Regedit-win-<architecture>.zip`; conserva `Regedit-win-<architecture>-symbols.zip` para depuración. Los recursos satélite publicados se limitan a `en-US`.

Para los instaladores de Inno Setup y la firma de producción, consulta [Instaladores de Windows](../../installer/readme.md).

Las pruebas predeterminadas de Registro en red simulan la autenticación y el acceso al Registro. No muestran diálogos de credenciales, no contactan con un servidor y no requieren una cuenta de administrador. Las comprobaciones reales de tokens de inicio de sesión de Windows son opcionales porque las directivas de seguridad local pueden restringir la creación de tokens:

```powershell
dotnet run --project tests/Regedit.Tests -- --suite network-registry-native
```

Esa suite nativa usa credenciales sintéticas sin conectarse a un servidor ni requerir una cuenta de prueba configurada.
