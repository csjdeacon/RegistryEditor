# Instaladores de Windows

Requiere los prerrequisitos de compilación de versión e Inno Setup 6.3 o posterior. El script publica cargas útiles autónomas para x64 y ARM64 y lee `Version` y `Company` del proyecto evaluado.

Prueba local, sin firmas de producción:

```powershell
.\installer\Build-Installer.ps1 -Unsigned
```

Los instaladores de prueba se denominan `*-unsigned.exe` en `artifacts/installers/unsigned`. Los instaladores de producción van a `artifacts/installers/signed`, un EXE por arquitectura. Cada ejecución reemplaza su carpeta de salida seleccionada. Usa `-IsccPath` o `-SignToolPath` si no se encuentra una herramienta.

La firma de producción usa un certificado OV/EV en el almacén de certificados de Windows o Azure Trusted Signing. Pasa las credenciales y las rutas de configuración al invocar el script; mantenlas fuera del repositorio:

```powershell
.\installer\Build-Installer.ps1 -CertificateThumbprint $thumbprint -TimestampUrl $timestampUrl
# Agrega -MachineCertificateStore para un certificado en LocalMachine\My.
.\installer\Build-Installer.ps1 -TrustedSigningDll $signingDll -TrustedSigningMetadata $metadataFile -TimestampUrl $timestampUrl
```

El script firma cada ejecutable, DLL, MUI y archivo WinMD sin firmar antes de empaquetarlos, y verifica los archivos que ya están firmados. Usa la integración de SignTool de Inno para firmar Setup, sus copias temporales y el desinstalador con SHA-256 y marcas de tiempo RFC 3161. Rechaza firmas de hoja inválidas o autofirmadas. Los certificados de producción deben encadenar hasta una CA del [Programa de Raíces de Confianza de Microsoft](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msi/app-package-requirements); la confianza local de Windows no basta para cumplir los requisitos de Store. La firma sigue pendiente de configurarse y validarse con un certificado de producción.

Para Partner Center, aloja cada instalador firmado en su propia URL HTTPS con control de versiones y especifica estos modificadores silenciosos:

```text
/VERYSILENT /SUPPRESSMSGBOXES /NORESTART
```

Las instalaciones nuevas usan por defecto la instalación por usuario en `%LOCALAPPDATA%\Programs\JPSoftworks\Modern Registry Editor`; `/CURRENTUSER` puede seleccionarla explícitamente. El instalador interactivo permite elegir una instalación por equipo en `%ProgramFiles%\JPSoftworks\Modern Registry Editor`, o usar `/ALLUSERS`. Las actualizaciones conservan el directorio y el modo de instalación anteriores. La instalación silenciosa nunca inicia la aplicación. La desinstalación elimina el acceso directo del menú Inicio y la clave de protocolo del hive del Registro correspondiente al modo de instalación; la configuración del usuario se conserva.

Los archivos de la aplicación por usuario pueden ser reemplazados por procesos sin elevación que se ejecuten como ese usuario. Dado que el editor puede ejecutarse como administrador, elige una instalación por equipo cuando su ejecutable y sus DLL deban estar protegidos por los permisos de Program Files.

Cierra todas las ventanas del editor antes de actualizar, especialmente las ventanas de administrador. Un instalador por usuario no puede cerrar una instancia elevada y es posible que no pueda reemplazar archivos mientras esa ventana siga abierta.
