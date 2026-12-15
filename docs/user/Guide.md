# Guía del usuario

Para explorar una clave, pulsa Ctrl+L, escribe `HKCU\Software\Microsoft` y pulsa Intro. Selecciona un valor y pulsa Ctrl+I para inspeccionar sus datos. Las ediciones surten efecto de inmediato. [Copias de seguridad, importaciones y permisos](#data-and-permissions)

- [Abrir una ruta o un vínculo](#open-a-registry-path-or-link) · [Explorar y editar](#browse-and-edit) · [Buscar en el Registro](#search-the-registry)
- [Investigar una rama](#investigation-tools) · [Chat del agente](#agent-chat-preview) · [Comparar instantáneas](#snapshots-and-comparison) · [Organizar tu trabajo](#organize-your-work)
- [Administrar archivos y acceso](#data-and-permissions) · [Usar PowerShell en una clave](#use-powershell-at-a-key) · [Atajos de teclado](#keyboard)

<a name="open-a-registry-path-or-link"></a>

## Abrir una ruta o un vínculo del Registro

Pega una ruta en la barra de direcciones o pásala a `regedit2.exe` desde su directorio. Un argumento de ruta abre una ventana nueva. Iniciar sin argumentos restaura las pestañas guardadas del navegador en una sola ventana.

```powershell
.\regedit2.exe 'HKCU\Software\Microsoft'
.\regedit2.exe 'Computer\HKEY_LOCAL_MACHINE\SOFTWARE' --32
.\regedit2.exe '\\SERVER\HKLM\Software'
```

La vista predeterminada del Registro es de 64 bits. Coloca `--32` antes o después de una ruta para abrir la vista de 32 bits. Cita entre comillas las rutas que contengan espacios en la línea de comandos. La barra de direcciones, los argumentos de inicio y los favoritos aceptan estas formas.

| Forma | Ejemplo |
| --- | --- |
| Alias o nombre completo de un hive | `HKLM\Software`, `Computer\HKEY_LOCAL_MACHINE\SOFTWARE` |
| Ruta de unidad o proveedor de PowerShell | `HKLM:\Software`, `Registry::HKEY_LOCAL_MACHINE\Software` |
| Encabezado de archivo del Registro | `[HKEY_LOCAL_MACHINE\Software]` |
| Ruta remota (versión preliminar) | `\\SERVER\HKLM\Software` |

El prefijo completo `Microsoft.PowerShell.Core\Registry::` también funciona. Las rutas pegadas pueden tener comillas simples o dobles coincidentes. Los espacios al final de un nombre de clave, incluido un nombre formado completamente por espacios, son significativos. El relleno fuera de las comillas o de un encabezado `.reg` se ignora.

### Vínculos desde otras aplicaciones

Ejecuta una vez el archivo ejecutable desde la ubicación donde piensas conservarlo. Esto registra los vínculos `regedit2://` para tu cuenta de Windows. Después puedes abrir una clave **local** desde Ejecutar, un navegador o PowerShell.

```powershell
Start-Process 'regedit2://HKCU/Software/Microsoft'
Start-Process 'regedit2://HKEY_LOCAL_MACHINE/SOFTWARE?view=32'
.\regedit2.exe 'regedit2://HKCU/Software/My%20App'
```

Usa `regedit2://Computer` para ver la lista de hives. Separa los segmentos de la ruta con `/` o `\`. Codifica los caracteres literales dentro de un nombre de clave; por ejemplo, `%20` para un espacio, `%23` para `#`, `%3F` para `?`, `%25` para `%` y `%2F` para una barra. Un vínculo abre la clave sin escribir en ella. Su parámetro `?view=32` o `?view=64` prevalece sobre `--32`. Para otro equipo, usa una ruta remota. [Conectar a un Registro remoto](#connect-to-a-remote-registry)

### Jump List de la barra de tareas

Haz clic derecho en el icono de la barra de tareas para abrir una **ventana nueva**, pedir una **nueva ventana de administrador** o abrir un favorito en su vista del Registro guardada. Quitar un favorito de la Jump List oculta ese acceso directo. El marcador permanece en la aplicación. Elimina y vuelve a agregar el marcador para restaurar el acceso directo. Windows controla cuántas entradas muestra.

<a name="features"></a>
<a name="browse-and-edit"></a>

## Explorar y editar

### Navegar por pestañas, ventanas e historial

- Pulsa Ctrl+L para editar la dirección. Las sugerencias incluyen pestañas abiertas, favoritos y ubicaciones recientes. Escribe `?` para buscar, `>` para ejecutar un comando o `*` para encontrar favoritos. Los menús de migas de pan permiten filtrar claves secundarias, antecesores y hives por nombre. Para mantener visible la ruta completa, habilita **Configuración > Vista del Registro > Mostrar siempre la dirección como texto**.
- Cada pestaña tiene su propio historial. Haz clic derecho en **Atrás** o **Adelante** para volver a visitar una ubicación en su vista original del Registro. Alt+Izquierda/Derecha y los botones del mouse hacia atrás y hacia adelante recorren el historial. Retroceso vuelve atrás en la lista o selecciona el elemento principal en el árbol. **Ir a HKCU / Ir a HKLM** (Ctrl+Mayús+H) abre la misma ruta de subclave en el otro hive local, si existe.
- Haz clic central en una clave, un valor, un favorito, una nota o un resultado de búsqueda para abrir su ubicación en una pestaña en segundo plano. Haz clic central en una pestaña para cerrarla. Haz clic derecho en una pestaña (Mayús+F10) para duplicar una pestaña del Registro o cerrar un grupo de pestañas. Ctrl+Mayús+T vuelve a abrir la pestaña del Registro cerrada más recientemente. Cada ventana recuerda hasta 20 pestañas del Registro cerradas.
- Arrastra una pestaña del Registro a otra fila de pestañas para moverla o reordenarla, o al escritorio para darle su propia ventana. **Mover pestaña a** también funciona con páginas de herramientas compatibles. Esc cancela un arrastre. En **Configuración > Vista del Registro**, habilita **Preguntar antes de cerrar una ventana con varias pestañas** si quieres una confirmación. Las pestañas del panel inferior cuentan para el total.

Selecciona **Equipo** o un nombre de servidor sobre los hives para ver los hives disponibles. Las búsquedas, exportaciones e impresiones de todo el equipo recorren `HKLM` y `HKU` una vez en la vista elegida. Selecciona un alias como `HKCU` para trabajar directamente con él. Elige un hive o una clave antes de editar permisos, capturar una rama o iniciar una vigilancia.

### Filtrar y seleccionar filas

Escribe con la lista del Registro enfocada o pulsa Ctrl+Alt+F para filtrar la clave actual. Esc borra el filtro. Navegar a otra clave lo reinicia. Para una búsqueda que incluya subclaves, usa Ctrl+F. [Buscar en el Registro](#search-the-registry)

- La lista muestra valores por defecto. En **Ver**, activa **Mostrar claves en la lista** para incluir subclaves junto con los valores. **Mostrar clave principal ..** agrega una fila para subir un nivel. **Sincronizar árbol automáticamente** hace que el árbol siga la navegación. **Sincronizar árbol con la clave actual** revela la ubicación una vez. **Vista previa del valor** agrega un pie para el valor seleccionado.
- Haz clic derecho en un encabezado de columna (Mayús+F10) para elegir columnas o moverlas a la izquierda o la derecha. Arrastra encabezados para reordenarlos y divisores para redimensionarlos, o enfoca un divisor y pulsa Izquierda/Derecha. La selección y el orden de columnas se aplican a todas las pestañas del navegador. Cada pestaña conserva sus propios anchos y sentido de ordenación. La ordenación mantiene en grupos separados el elemento principal, las claves, el valor predeterminado y los valores con nombre.
- **Última modificación de la clave** es una marca de tiempo de la clave. Todos los valores de una clave la comparten. F5 la actualiza. **Elementos secundarios** cuenta las subclaves inmediatas y los valores almacenados, **Tamaño (bytes)** mide los datos de valores y **Destino del vínculo** muestra el destino de un vínculo local del Registro o el contenido de un valor `REG_LINK`.
- Usa casillas de verificación o arrastra un rectángulo de selección para seleccionar varias filas. La barra de estado muestra los recuentos de filas seleccionadas y filtradas. Haz clic derecho en una fila seleccionada para actuar sobre la selección. Las acciones del menú **Ver más** de la lista, como **Permisos…** y **Exportar…**, se dirigen a la clave actual.

### Crear, copiar o editar un elemento

1. Elige **Nuevo** (Ctrl+N en la lista) para crear una clave o un valor. Haz doble clic en un valor para editarlo, pulsa F2 para cambiarle el nombre o Suprimir para eliminar la selección. Sin ninguna fila de la lista seleccionada, F2 y Suprimir dejan la clave actual intacta.
2. Elige el editor para los datos. Para `REG_MULTI_SZ`, escribe una cadena por línea y omite las líneas vacías. Una cadena o una cadena expandible se abre en una sola línea si aún no contiene saltos de línea. Habilita **Permitir saltos de línea** para texto multilínea o pegado. Intro confirma un campo de una línea e inserta un salto de línea en un campo multilínea. Los editores DWORD y QWORD muestran interpretaciones decimales y hexadecimales. **Aplicar conversión** acepta un literal numérico reconocido o datos `.reg` coincidentes en el tipo y la base elegidos.
3. Guarda la edición. El editor compara un valor existente con la versión que abriste antes de escribirlo, renombrarlo o eliminarlo. Otro proceso todavía puede cambiarlo entre la comprobación y la escritura.

Ctrl+C copia la clave seleccionada en el árbol o un único elemento almacenado en la lista. Ctrl+V pega en la clave del árbol enfocada o en la clave actual de la lista y pide un nombre. El origen y el destino deben compartir equipo y vista del Registro. Pegar requiere un nombre nuevo y rechaza copiar una clave dentro de sí misma o de un descendiente. Una copia de clave fallida puede dejar un destino parcial.

**Duplicar valor…** crea una copia en la clave actual, incluido un valor predeterminado almacenado. Conserva el tipo y los bytes exactos y deja el portapapeles disponible. Ctrl+Mayús+C copia solo la ruta. **Copiar ruta como…** también ofrece una ruta de unidad de PowerShell para `HKLM` y `HKCU` locales, o una ruta del proveedor de PowerShell o un encabezado de archivo del Registro para cualquier hive local. Estas son rutas literales. Selecciona la vista del Registro correspondiente en la herramienta receptora y cita las rutas cuando sea necesario.

### Editar bytes sin procesar

Cualquier valor del Registro puede abrirse en el editor hexadecimal, incluidos tipos poco comunes y datos mal formados. Edita en el panel hexadecimal o ASCII y usa F6 para alternar entre ellos. Ctrl+G salta a un desplazamiento y Ctrl+Fin va al final para anexar.

Ctrl+V inserta en el cursor o reemplaza la selección. **Pegar sobrescribiendo** (Ctrl+Mayús+V) conserva la longitud. Puedes pegar pares de bytes hexadecimales completos separados por espacios o saltos de línea. Una lista de bytes separada por comas o un literal hexadecimal `.reg` coincidente ofrece **Aplicar conversión** antes de cambiar los bytes. Ctrl+Z y Ctrl+Y deshacen y rehacen las ediciones del borrador.

### Deshacer una edición del Registro

Con el árbol, la lista o la barra de comandos enfocada, Ctrl+Z y Ctrl+Y deshacen y rehacen las ediciones confirmadas hechas en esa pestaña. Los campos de texto tienen su propio historial de Deshacer. Eliminar varios elementos es un solo paso. Una nueva edición borra Rehacer. Las pestañas duplicadas, reabiertas y restauradas comienzan con historiales vacíos.

Deshacer comprueba toda la acción en busca de ediciones conflictivas. Si está bloqueado, elige **Mostrar en el diario** para inspeccionar el motivo. Las operaciones con claves piden confirmación y un fallo parcial detiene la cadena del historial. Recrear una clave restaura su propietario, grupo y reglas de acceso. Las entradas de auditoría y otros metadatos requieren una recuperación separada. El diario conserva las ediciones registradas después de cerrar una pestaña. [Revisar o revertir una edición](#review-or-revert-an-edit)

<a name="search-the-registry"></a>

## Buscar en el Registro

Pulsa Ctrl+F y escribe una consulta para buscar en la clave actual y sus subclaves. Usa Ctrl+Mayús+F para **Búsqueda avanzada**, donde puedes elegir el ámbito, los campos, los tipos de valor, la actividad y la fecha de última escritura de la clave. Si ocultas el cuadro de búsqueda independiente en Configuración, Ctrl+F abre la búsqueda en la barra de direcciones. Antepon `?` a una consulta allí, por ejemplo `?modified:24h`. En Búsqueda avanzada, escribe nombres de tipos de valor o códigos numéricos separados por comas para limitar el examen.

### Leer y guardar resultados

Cada búsqueda abre una pestaña de resultados en el panel inferior. Las coincidencias aparecen a medida que avanza el examen. El filtro de la pestaña de resultados busca en los nombres, rutas y datos mostrados ya encontrados. Su recuento muestra las coincidencias visibles y totales. **Ámbito de búsqueda** muestra lo que se examinó, y la búsqueda informa de las claves omitidas. Un examen se detiene en 100.000 coincidencias.

Pulsa Intro o haz doble clic para visitar una coincidencia. **Abrir en una pestaña nueva** la abre en primer plano, y el clic central la abre en segundo plano. F3 avanza por el conjunto de resultados activo en el orden del filtro mostrado. Las búsquedas conservan hasta 16 MiB de datos completos de valores junto a vistas previas compactas. **Inspeccionar valor actual** lee el valor más reciente del Registro.

**Cancelar búsqueda** conserva las coincidencias encontradas hasta ese momento. **Ejecutar búsqueda** inicia un examen nuevo. **Guardar búsqueda** conserva el ámbito, la vista del Registro, la consulta y los filtros. Vuelve a abrirla desde **Herramientas > Búsquedas guardadas**. Ocultar el panel permite que los exámenes continúen. Cerrar una pestaña de búsqueda cancela su examen.

### Filtrar por actividad o fecha

- En **Coincidir texto en**, selecciona nombres de claves, nombres de valores, datos o notas. Cuenta una coincidencia en cualquiera de los campos elegidos. Una coincidencia en una nota abre la clave o el valor correspondiente.
- **Mi actividad** encuentra valores que editaste, inspeccionaste explícitamente o ambas cosas. Habilita el registro de inspecciones en **Herramientas > Inspeccionados recientemente** antes de usar el filtro de inspeccionados. Deja **Buscar** vacío para buscar solo por actividad.
- **Última modificación de la clave** filtra por hora local. Elige la última hora, 24 horas, 7 días, 30 días o un intervalo personalizado. Una búsqueda solo por fecha muestra claves por defecto. Las coincidencias de valores usan la marca de tiempo de la clave que los contiene.

### Ejemplos de consultas tipadas

| Consulta | Encuentra |
| --- | --- |
| `proxy` | Nombres de claves, nombres de valores o datos de valores que contengan `proxy` |
| `proxy match:names` | Valores cuyos nombres contengan `proxy` |
| `proxy match:keys,names` | Nombres de claves y nombres de valores que contengan `proxy` |
| `driver timeout match:notes` | Claves y valores con notas guardadas que contengan `driver timeout` |
| `proxy match:keys,names,data,notes` | Coincidencias de `proxy` en nombres de claves, nombres de valores, datos de valores o notas guardadas |
| `activity:edited` | Valores que editaste en Regedit |
| `activity:inspected within:12h` | Valores que inspeccionaste explícitamente en las últimas 12 horas |
| `activity:either within:7d` | Valores que editaste o inspeccionaste en los últimos 7 días |
| `modified:24h` | Claves modificadas por última vez en las últimas 24 horas |
| `modified:2026-11-01..2026-11-22` | Claves modificadas por última vez del 1 al 22 de noviembre de 2026 |
| `modified:2026-11-01..` | Claves modificadas por última vez el 1 de noviembre de 2026 o después |
| `modified:..2026-11-22` | Claves modificadas por última vez el 22 de noviembre de 2026 o antes |
| `proxy activity:either within:7d modified:30d` | Valores que coinciden con `proxy` que editaste o inspeccionaste en los últimos 7 días, en claves modificadas por última vez en los últimos 30 días |
| `"activity:edited"` | El texto literal `activity:edited` en nombres o datos |

Usa `match:` con campos separados por comas y sin espacios. Los valores predeterminados son `keys,names,data`. Con `activity:`, usa `names`, `data` o ambos. Agrega `within:` en horas (`h`) o días (`d`) para limitar la ventana de actividad. Los presets relativos de `modified:` son `1h`, `24h`, `7d` y `30d`. Los intervalos de fechas personalizados incluyen ambos extremos en hora local.

### Buscar una clave en la web

Haz clic derecho en una clave o un valor individual y elige **Buscar en la web**. La consulta contiene la ruta de la clave y, para un valor, su nombre (`(Predeterminado)` para un valor sin nombre). La aplicación omite los datos del valor y el nombre del equipo remoto. Bajo `HKEY_USERS`, reemplaza los segmentos de SID de usuario que empiezan por `S-1-5-21-` por `<SID>`. Los hives bien conocidos como `.DEFAULT` conservan sus nombres.

**Configuración > Búsqueda web** ofrece Bing (el predeterminado), Google, DuckDuckGo y una URL HTTP o HTTPS personalizada que contenga `{query}`. La aplicación abre la URL en tu navegador predeterminado con los términos de búsqueda codificados.

<a name="investigation-tools"></a>

## Herramientas de investigación

### Encontrar entradas anómalas

Desde el navegador del Registro elige **Buscar anomalías…**, o escribe `>` en la barra de direcciones y encuentra el comando. Elige **Clave actual y subclaves** o todos los hives y después **Examinar**. El examen de solo lectura informa de datos de valores mal formados, nombres inusuales, vínculos rotos del Registro y copias de VirtualStore. Las comprobaciones de caracteres NUL insertados en nombres de claves están disponibles en ramas locales.

Los resultados se abren en una pestaña de búsqueda. Abre una coincidencia navegable para inspeccionarla en su vista original del Registro. Se pueden notificar entradas cuyos nombres contienen un NUL insertado incluso cuando sus rutas no puedan abrirse. Cancelar el examen conserva los hallazgos recopilados hasta ese momento.

### Encontrar qué subclaves almacenan más datos

Haz clic derecho en una clave y elige **Uso del Registro**. Clasifica las subclaves según los bytes almacenados en sus valores e informa de recuentos recursivos de claves y valores. Haz doble clic en una subclave para profundizar. Usa **Atrás**, **Adelante** o **Subir** para navegar los resultados, **Volver a examinar** para actualizarlos o **Abrir en el navegador** para visitar la rama mostrada. El mismo comando en el menú contextual de una subclave abre esa subclave. **Totales parciales** indica que no se pudieron contar algunas ramas.

### Inspeccionar un valor

Selecciona un valor en la lista del Registro y pulsa Ctrl+I o elige **Inspeccionar valor…**. Alt+P alterna el panel de detalles. Cuando está abierto, sigue tu selección. Con el panel cerrado, Inspeccionar abre un diálogo. Un valor predeterminado sin establecer se etiqueta como **(valor no establecido)**.

- Para texto, enfoca **Datos del valor (contenido completo)** y pulsa Ctrl+A, Ctrl+C para copiarlo. Los valores DWORD y QWORD muestran representaciones decimal, hexadecimal y de bits. Una vista previa corta de una lista permite copiar o exportar el valor completo.
- Elige **Interpretar** para leer un rango de bytes como texto, un número, un GUID de Windows o de orden de red, una marca de tiempo Unix o FILETIME. Establece el desplazamiento y el recuento, hasta 65.536 bytes por rango. **Sin procesar** abre todos los bytes leídos en solo lectura con ese rango resaltado.
- **Mostrar en el Explorador de archivos** abre un archivo o una carpeta local cuyo nombre contiene un valor `REG_SZ` o `REG_EXPAND_SZ`. El valor debe contener una ruta completa calificada por unidad. Se admiten comillas circundantes y variables de entorno locales en cadenas expandibles.
- El panel también muestra notas de valores y notas compartidas coincidentes. **Abrir nota de clave** abre una nota sobre la clave contenedora. [Agregar notas a claves y valores](#add-notes-to-keys-and-values)

<a name="snapshots-and-comparison"></a>

### Instantáneas y comparación

Para ver qué cambia una configuración, captura la rama antes de cambiarla y compárala con el Registro activo.

1. Selecciona la clave y elige **Instantáneas > Capturar instantánea de la rama…**. Guarda el archivo `.regsnap` antes de hacer el cambio.
2. Elige **Comparar la última captura con el Registro** o **Comparar instantánea guardada con el Registro…** después de reiniciar la aplicación. Regedit lee la rama original en la vista del Registro registrada.
3. Selecciona una diferencia para ver los tipos, datos y bytes sin procesar anteriores y posteriores. En **Destino seleccionado**, Ctrl+A, Ctrl+C copia la dirección completa y el nombre del valor. **Exportar selección** escribe un parche `.reg`. **Volver a abrir la última comparación** mantiene el resultado disponible hasta que se cierra la pestaña.

Una instantánea incluye claves vacías, valores predeterminados, tipos desconocidos y los bytes originales de los valores. Almacena el equipo de origen, la vista y la hora de captura. Los permisos y las marcas de tiempo de claves requieren una copia de seguridad distinta. Las capturas se leen a lo largo del tiempo, así que pausa las escrituras simultáneas si necesitas una línea base estable. Los archivos de instantánea contienen datos del Registro sin cifrar y tienen un límite de 256 MiB.

Las ramas ausentes aparecen como eliminaciones. Una rama ilegible detiene la comparación. Esc cancela la captura o la comparación. Las instantáneas locales pertenecen a su equipo de origen. Abrir una instantánea remota pide confirmación antes de conectarse con credenciales de Windows.

Para una clave eliminada, incluye todas las diferencias de sus descendientes en el parche. Importar esa eliminación quita el subárbol. Un archivo `.reg` no tiene selector de vista del Registro. Usa la instrucción `reg.exe import FILE /reg:32` o `/reg:64` incluida en el parche exportado.

### Vigilar una clave o un valor

1. En una clave local, elige **Vigilar esta rama**. En un valor, elige **Vigilar valor**. También puedes usar **Nueva vigilancia…** en Vigilancias. Comprueba el destino y la vista del Registro y luego inicia la vigilancia.
2. Selecciona una observación para comparar su marca de tiempo, tipo y bytes anteriores y posteriores. **Comparar bytes sin procesar** muestra el primer desplazamiento cambiado. Elige **Inspeccionar valor completo** para examinar cualquiera de los lados o **Copiar bytes exactos** para copiarlo como hexadecimal. La misma comparación está disponible en el diario.
3. **Pausar la vista** te permite leer observaciones anteriores mientras continúa la captura. **Seguir el más reciente** vuelve al cambio más nuevo. **Detener vigilancia** conserva las observaciones. **Reiniciar** toma una nueva línea base y **Eliminar** descarta una sesión detenida.

Las vigilancias pertenecen a la ventana y continúan cuando cierras su panel o pestaña. Los eventos dentro de un intervalo de muestreo de 125 ms pueden agruparse. Windows no identifica qué proceso hizo la escritura. Una vigilancia termina si se elimina el destino, se pierde el acceso o llega a 10.000 observaciones.

<a name="review-or-revert-an-edit"></a>

### Revisar o revertir una edición

Abre **Herramientas > Diario de cambios** para ver las ediciones hechas con Regedit. Una edición completada de una clave o un valor muestra su estado original y final. Selecciona una edición completada y elige **Revertir edición…**. Regedit comprueba los datos actuales y las ediciones posteriores antes de aplicar la reversión, y registra la reversión como una entrada nueva. Otro programa todavía puede escribir en el Registro durante una reversión.

- Sigue los vínculos de una entrada a su edición original, de reversión o bloqueante. **Archivar edición** oculta una entrada de la lista activa. **Archivar todas las ediciones** se aplica a todas las ubicaciones y filtros. En **Filtros del historial > Archivadas**, elige **Desarchivar edición** para recuperarla. Las entradas archivadas siguen participando en las comprobaciones de conflictos.
- Los cambios posteriores en los mismos datos, cambios de permisos, importaciones y operaciones con hives pueden bloquear una reversión. Las comprobaciones locales reconocen hives con alias y claves compartidas de 32 y 64 bits. Las comprobaciones remotas pueden bloquear cambios cuando Windows no puede establecer que las claves son independientes. Si un archivo del diario está dañado, las entradas legibles siguen disponibles, pero la reversión automática requiere el historial completo.
- Si el diario está ocupado durante tres segundos, la edición en espera se detiene antes de escribir. Vuelve a intentarlo cuando termine la otra operación. Cada edición tiene un límite de 64 MiB entre los estados anterior y posterior. Si el tamaño conocido supera ese límite, la edición se detiene antes de escribir. Un fallo al guardar el estado final después de una escritura deja una entrada incompleta con su estado original para inspección.
- Cada archivo del diario está limitado a 256 MiB. Las ventanas estándar y de administrador conservan historiales separados. [Almacenamiento y diagnóstico del diario](#journal-storage-and-diagnostics)

<a name="copy-changes-as-a-script"></a>

### Copiar cambios como un script

Selecciona diferencias de instantáneas, entradas del diario u observaciones de vigilancias y elige **Copiar PowerShell** o **Copiar reg.exe (.cmd)**. El script de PowerShell conserva bytes sin procesar, tipos poco comunes, destinos remotos y la vista del Registro. Guarda la versión de `reg.exe` como un archivo `.cmd` UTF-8. Regedit te dirige a PowerShell cuando `reg.exe` no puede representar los datos exactamente.

Copiar un script lo coloca en el portapapeles. Revísalo antes de ejecutarlo. Aplica el estado posterior seleccionado sin las comprobaciones de conflictos del diario.

<a name="agent-chat-preview"></a>

## Chat del agente (versión preliminar)

Abre una clave local en una ventana con acceso estándar. Pulsa Ctrl+Mayús+J para enfocar el cuadro del chat o escribe `@agent What does this key configure?` en la barra de direcciones y elige **Enviar al chat del agente**. El chat del agente no está disponible en ventanas de administrador.

### Conectar un agente

1. Instala e inicia sesión en GitHub Copilot CLI, Codex o Claude Code. Abre **Configuración > Agentes** para comprobar la detección o escribe una ruta de ejecutable. Codex y Claude Code usan un adaptador del Protocolo de Cliente Agente (ACP). Elige **Configurar adaptador** en el chat si se te pide. También puedes configurar un agente ACP personalizado.
2. Elige **Probar conexión** para comprobar el ejecutable, la autenticación y el modelo. Esto envía una breve solicitud de prueba y puede consumir la cuota de tu proveedor. Los agentes integrados también ofrecen opciones de **Traer tu propia clave (BYOK)** para endpoints compatibles.
3. Inicia un chat nuevo y selecciona un agente. Usa el botón de modelo bajo el mensaje para elegir un modelo y, cuando sea compatible, el nivel de razonamiento. Si el agente rechaza un modelo, elige otro y vuelve a enviar el borrador guardado.

Por defecto, Intro crea una línea nueva y Ctrl+Intro envía el mensaje. Cambia esto en **Configuración > Agentes**. También puedes guardar instrucciones para todos los agentes o para un agente individual.

### Elegir qué compartir

La etiqueta discontinua sobre el mensaje sigue la clave actual. Haz clic en ella para conservar una referencia cuando navegues a otra parte. Arrastra claves desde el árbol o la lista, o usa **+** para adjuntar una clave del Registro o un archivo de texto. Haz clic derecho en una etiqueta de clave para cambiar su ámbito, copiar la ruta o abrir la clave en otra pestaña.

**Configuración > Agentes > Acceso al Registro** usa por defecto **Preguntar antes de ampliar**. Si el agente necesita más acceso, revisa cada ruta y elige **Esta clave** o **Esta clave y sus subclaves**. Puedes permitir el acceso una vez, permitirlo para el chat o denegar la solicitud. **Mantenerse dentro del contexto** limita las lecturas al contexto proporcionado. Usa **+ > Leer todo el Registro local** para un solo chat o **Permitir todas las lecturas locales del Registro** para todos los agentes. Estos permisos cubren las claves locales accesibles en ambas vistas del Registro.

Usa un agente de confianza. El proveedor seleccionado puede recibir tus solicitudes, el contenido de archivos adjuntos y los datos del Registro devueltos por las herramientas. Con una clave seleccionada bajo `HKCU`, activa **+ > Usar notas del Registro** para permitir que el agente busque notas y redacte una para que la revises y guardes. La configuración de acceso del Editor del Registro gobierna sus propias herramientas. Un agente personalizado se ejecuta con los permisos de tu cuenta de Windows.

### Revisar una propuesta

Por ejemplo, selecciona una clave de prueba bajo `HKCU` con un DWORD llamado `RetryDelayMs` y pide al agente que lo cambie a `3000`. Elige **Revisar cambios** en la respuesta y compara los datos antiguos y nuevos. Cerrar la vista previa deja el Registro sin cambios. Elige **Aplicar propuesta…** y confirma para escribir los cambios.

Las herramientas del agente del Editor del Registro pueden proponer hasta 16 ediciones de valores de cadena, cadena expandible, DWORD o QWORD existentes en la rama y vista local `HKCU` seleccionadas. Una propuesta también puede cambiar el nombre de la clave seleccionada. Usa **Por clave** para inspeccionar una sola clave o **Todos los cambios** para ver las ediciones agrupadas por ruta. Las ediciones de valores se ejecutan primero, seguidas del cambio de nombre. Comprueba ambas rutas y cualquier valor que haga referencia a la ruta anterior. Cambiar el nombre de una clave no actualiza las referencias automáticamente.

Si la propuesta está desactualizada, pide una nueva. Si una operación falla después de que algunas ediciones se hayan aplicado correctamente, comprueba el diario de cambios antes de volver a intentarlo. Puedes guardar una propuesta solo de valores como un archivo `.reg`. El formato de archivo no puede expresar un cambio de nombre de clave.

### Volver a abrir o compartir un chat

Usa **Chats** para reanudar una conversación en cualquier ventana después de un reinicio. Los borradores y las propuestas permanecen con el chat. El acceso directo a la pestaña de origen funciona mientras la pestaña original esté abierta o restaurada. Haz clic en el título para cambiar el nombre de un chat. Usa **Copiar conversación** o **Guardar conversación como…** para exportar Markdown. Revisa la exportación para detectar rutas, valores y notas privados antes de compartirla.

<a name="organize-your-work"></a>

## Organizar tu trabajo

### Favoritos y carpetas

Pulsa Ctrl+D o haz clic en la estrella de la dirección para marcar una clave. Elige el nombre, la carpeta y la vista del Registro en **Agregar favorito…**. En el árbol o en una sola fila de clave seleccionada, Ctrl+D usa esa clave. De lo contrario, usa la ubicación actual. Usarlo de nuevo quita el marcador. Los favoritos conservan su equipo y vista del Registro.

- Abre **Herramientas > Favoritos** o pulsa Ctrl+Mayús+O. Haz clic en un favorito o pulsa Intro para visitarlo. Ancla la barra lateral para mantenerla abierta mientras navegas, o usa **Abrir en pestaña** para ver el organizador completo. Ctrl+Mayús+B alterna la barra de Favoritos opcional. Configuración también ofrece un menú desplegable de Favoritos en la barra de herramientas.
- En el organizador, **Nueva carpeta** y **Agregar favorito…** usan la carpeta seleccionada. Usa **Mover a carpeta…**, arrastrar y soltar o mover hermanos arriba y abajo para organizarlos. Al quitar una carpeta se muestra cuántos marcadores contiene y las claves del Registro quedan intactas.
- Ctrl+F en Favoritos busca en todas las carpetas y muestra la ruta de la carpeta de cada coincidencia. F2 cambia el nombre del marcador seleccionado. Abre **Detalles**, enfoca su nombre o ruta y pulsa Ctrl+A, Ctrl+C para copiarlo por completo.
- En las sugerencias de dirección, selecciona un favorito y usa **Más acciones** o Mayús+F10 para mostrarlo en el organizador o quitarlo. Mantener pulsada la fila también abre su menú.

<a name="add-notes-to-keys-and-values"></a>

### Agregar notas a claves y valores

Elige **Notas para esta clave** en una rama o haz clic derecho en un valor y elige **Agregar nota** o **Editar nota**. Seleccionar un marcador de nota abre su editor. Las notas pertenecen al equipo y a la vista del Registro. La barra lateral y el organizador de Notas comparten el borrador actual.

Las notas se guardan tras una pausa de un segundo, al cambiar de nota y antes de cerrar la ventana. Ctrl+S guarda de inmediato o reintenta un guardado fallido. **Eliminar nota** pide confirmación. Borrar el texto también quita una nota guardada, y Deshacer puede restaurarla mientras el borrador siga abierto.

Para reutilizar una nota de valor, elige **Mostrar en valores coincidentes**, selecciona una rama y elige **Guardar ámbito**. Se aplica a valores con el mismo nombre en esa rama y sus subclaves. También puedes exigir el mismo tipo del Registro o la misma longitud de bytes. **Organizador de Notas** busca por nombre, ruta o texto de nota. Desde un resultado, abre el destino, edita la nota o copia su ruta.

### Guardar y volver a abrir un área de trabajo

Un área de trabajo almacena hasta 64 pestañas, búsquedas y definiciones de vigilancias. Abre **Herramientas > Áreas de trabajo** para guardar una o volver a abrirla. Guardar con un nombre existente actualiza esa área de trabajo.

**Abrir área de trabajo** muestra primero sus destinos. **Agregar área de trabajo** conserva las pestañas que ya tienes. **Abrir en una ventana nueva** la restaura por separado. **Reemplazar pestañas del navegador y de búsqueda** conserva las pestañas de herramientas, los borradores de notas y las vigilancias existentes. Selecciona **Iniciar búsquedas y vigilancias guardadas** para ejecutarlas de inmediato. Se reutilizan las vigilancias existentes sobre el mismo destino. Las observaciones anteriores de vigilancias permanecen en su ventana original.

### Organizar herramientas y apariencia

Usa **Herramientas** desde la barra de herramientas o el menú de la aplicación. Favoritos y Notas se abren en la barra lateral derecha (F9). Búsquedas, Diario de cambios y Vigilancias usan el panel inferior (Ctrl+J). Cada búsqueda tiene su propia pestaña. Ocultar un panel conserva sus pestañas y su trabajo.

Redimensiona un panel arrastrando su borde interior, o enfoca el borde y usa las flechas. **Abrir en pestaña** o **Abrir en pestaña principal** expande la herramienta o el conjunto de resultados actual. **Mostrar en panel** lo devuelve con la misma selección. Esc descarta el panel activo y devuelve el foco. **Notificaciones recientes** en el menú de la aplicación vuelve a abrir mensajes de progreso y acciones de seguimiento.

Haz clic derecho en la barra de herramientas y elige **Personalizar** para agregar o quitar botones de herramientas de un clic, u ocultar un acceso directo individual desde su menú contextual. **Configuración > Apariencia** ofrece temas del sistema, claro y oscuro y fondos Mica o Acrílico. En Configuración puedes cambiar la fuente de datos, el espaciado de lista, la barra de estado, la visibilidad del botón Adelante y la barra de herramientas de la lista. El botón Adelante usa por defecto **Cuando esté disponible**. Ocultar la barra de herramientas de la lista mantiene disponibles el filtro por escritura y Ctrl+Alt+F.

<a name="data-and-permissions"></a>

## Datos y permisos

Las ediciones se escriben de inmediato con los permisos de tu cuenta de Windows. Elige una copia de seguridad según lo que necesites recuperar.

| Para conservar | Usa |
| --- | --- |
| Claves y datos de valores para importar después | Exportar una rama como archivo `.reg` |
| Una rama incluido su descriptor de seguridad | Guardar un archivo hive nativo |
| Una línea base para comparar cambios de claves y valores | [Capturar una instantánea `.regsnap`](#snapshots-and-comparison) |

### Exportar una rama o cargar un hive

- Para una sola rama, haz clic derecho en la clave y elige **Exportar…**. Una clave ilegible detiene la exportación de la rama. **Exportar todo el Registro…** omite las ramas inaccesibles, las anota en el archivo e informa del recuento. Las exportaciones de ramas y hives reemplazan el destino solo después de escribir correctamente el archivo nuevo. Usa un hive nativo para nombres de claves que contengan saltos de línea. Los comandos de impresión pueden generar un informe de una clave, una rama o todo el Registro.
- Para guardar un hive, selecciona la rama y elige **Hive > Guardar hive…**. Para montar un archivo guardado, selecciona la raíz de `HKLM` o `HKU`, elige **Cargar hive…** y dale un nombre sin usar.
- Para desmontarlo, selecciona directamente la clave montada bajo `HKLM` o `HKU` y elige **Descargar hive…**. Descargar requiere acceso de administrador y vuelca los cambios al archivo subyacente. La actividad de hives se registra en el diario y no tiene reversión automática.

### Previsualizar e importar un archivo del Registro

1. Elige **Importar archivo del Registro…** para abrir un archivo `.reg`. En una ventana estándar, también puedes soltar un archivo en la ventana principal. Una ventana de administrador usa el menú. La vista previa lee el archivo sin aplicarlo.
2. Revisa el código y sus claves y valores interpretados lado a lado. La vista previa muestra las instrucciones del archivo en orden, incluidas eliminaciones, reinicios y escrituras repetidas. Selecciona una entrada para saltar a su línea o elige **Abrir clave en el Registro** para visitar la clave activa. **Problemas** (Alt+D) enumera errores. Selecciona uno o haz clic en un marcador del margen para saltar a él. Resuelve todos los errores antes de importar.
3. Elige **32 bits** o **64 bits** en la barra de estado de la vista previa. Selecciona **Importar…** y confirma el destino. Windows aplica el código actual, incluidas las ediciones sin guardar. La importación deja el archivo en disco tal como estaba y registra la actividad en el diario. Un error puede dejar aplicadas instrucciones anteriores. El diario no puede revertir automáticamente una importación.

La importación se aplica al Registro local. Cuando abres Importar o **Exportar todo el Registro…** desde Configuración o una pestaña de herramienta, la pestaña del Registro activa más reciente proporciona el destino y la vista. Sin pestañas del Registro, el valor predeterminado es la vista local de 64 bits.

**Diseño de vista** alterna entre **Solo editor** (Alt+1), **Editor y vista previa** (Alt+2, el predeterminado), **Solo vista previa** (Alt+3) y **Todos los cambios** (Alt+4). Cambiar de vista conserva las ediciones y el historial de Deshacer. En el árbol de vista previa, selecciona una clave para ver sus propias entradas. **Todos los cambios** agrupa las entradas por clave en todo el archivo. Selecciona una fila y elige **Abrir clave en el Registro** para visitar esa clave. **Archivo > Configuración…** (Ctrl+,) establece el diseño predeterminado y la fuente del editor para archivos del Registro.

El menú **Archivo** tiene **Abrir** (Ctrl+O), **Volver a cargar**, **Guardar** (Ctrl+S), **Guardar como** (Ctrl+Mayús+S) y **Cerrar** (Ctrl+W). Pulsa Alt+F para ver las sugerencias de teclas del menú. Dentro de Archivo, O abre, R vuelve a cargar, S guarda, A abre Guardar como, T abre configuración y C cierra. Ctrl+Z deshace una edición del código y Ctrl+Y o Ctrl+Mayús+Z la rehace. Si un archivo cambió en disco, vuelve a cargarlo o guarda tus ediciones en otro archivo. Abrir un archivo distinto o cerrar la ventana pide confirmar los cambios sin guardar. El editor conserva la codificación y los saltos de línea. Acepta archivos de hasta 10 MiB en UTF-16 o UTF-8 con marca de orden de bytes, o Windows ANSI.

#### Notas de seguimiento proporcionadas por el archivo

Un archivo `.reg` puede describir su propósito y sugerir acciones de seguimiento en comentarios de encabezado antes de la primera clave. Aparecen en **Acerca de este archivo**.

```ini
;Title=Registry preview sample
;Description=Preview changes before importing.
;Author=Example
;Requires=ExplorerRestart
```

Los nombres de directivas no distinguen mayúsculas. La última directiva `Title`, `Description` o `Author` prevalece. Las entradas `Requires` repetidas se combinan. Las acciones reconocidas son `ExplorerRestart`, `Restart` y `Logoff`. Las entradas desconocidas se ignoran. Una importación correcta muestra las sugerencias del archivo. Tú decides si las llevas a cabo.

### Administrar permisos y elevación

Haz clic derecho en una clave y elige **Permisos…** para abrir el diálogo nativo de seguridad de Windows con sus reglas de acceso, propietario y auditoría. El comando equivalente en la barra de herramientas de la lista se dirige a la clave actual. Si se deniega una edición local, **Abrir como administrador** abre una ventana independiente en la misma clave y vista del Registro después del aviso de elevación de Windows. Tu ventana original conserva el borrador. Los permisos de la clave siguen gobernando el acceso.

<a name="connect-to-a-remote-registry"></a>

### Conectar a un Registro remoto

Las conexiones remotas al Registro son una versión preliminar. En el menú de la aplicación elige **Registro en red > Conectar al Registro en red…** o escribe una ruta como `\\SERVER\HKLM\Software`. El equipo remoto debe ser accesible mediante Registro remoto de Windows y tu cuenta necesita permiso para las claves que quieras abrir. Puedes examinar `HKLM` y `HKU` en la vista de 32 o 64 bits seleccionada.

La conexión usa primero tu identidad de Windows. Si el acceso o el inicio de sesión falla, Windows pide otra cuenta. La lista de hives del servidor permite abrir un hive accesible aunque el otro esté restringido. La cancelación surte efecto entre llamadas de Windows.

Usa **Desconectar del Registro en red** cuando termines. Las credenciales se conservan en memoria mientras una pestaña u operación usa ese equipo. Cerrar la última pestaña de ese equipo o navegar fuera de ella libera el inicio de sesión cuando terminan sus operaciones pendientes. Las contraseñas se excluyen de la configuración. Falta validar en un servidor real los fallos de acceso, las desconexiones y las reversiones del diario.

<a name="use-powershell-at-a-key"></a>

### Usar PowerShell en una clave

Haz clic derecho en una clave local del árbol y elige **Abrir PowerShell aquí** para abrir una terminal en el panel inferior. La terminal experimental está desactivada por defecto. Confirma **Habilitar terminal** la primera vez o habilítala en **Configuración > Terminal**. Usa PowerShell 7 o establece allí su ruta de ejecutable. Configuración también ofrece una alternativa opcional a Windows PowerShell 5.1.

En una pestaña de PowerShell 7, **Mostrar clave del navegador en PowerShell** envía la clave local actual al shell. **Mostrar clave en el navegador** abre la ubicación del Registro del shell en el navegador. Habilita **Seguir PowerShell** para que el navegador te siga mientras navegas. También puedes revisar un script generado antes de elegir **Ejecutar en PowerShell**. [Copiar cambios como un script](#copy-changes-as-a-script)

<a name="journal-storage-and-diagnostics"></a>

### Almacenamiento y diagnóstico del diario

La configuración, los favoritos, las notas, las búsquedas guardadas y las áreas de trabajo se almacenan en `%LOCALAPPDATA%\RegeditModern\settings.json`. Las ventanas de una misma instancia de la aplicación comparten las actualizaciones. Las ediciones independientes se combinan y se informa de las ediciones conflictivas del mismo elemento para que conserves tu borrador. Reinicia para recoger los cambios guardados desde otra instancia. Cierra las versiones anteriores de la aplicación antes de editar la configuración compartida desde varias ventanas. Regedit conserva una copia de seguridad de la configuración ilegible antes de reemplazarla.

| Datos | Ubicación y ámbito |
| --- | --- |
| Diario estándar | `%LOCALAPPDATA%\RegeditModern\Journal`, para ediciones hechas en ventanas estándar |
| Diario de administrador | `%PROGRAMDATA%\RegeditModern.AdministratorJournal\<Windows user SID>`, accesible para Administradores y SYSTEM |
| Registros de diagnóstico | `%LOCALAPPDATA%\RegeditModern\Logs`, compartidos por sesiones estándar y elevadas de la misma cuenta de Windows |

Cada modo lee y revierte su propio historial. Los datos del diario de administrador se almacenan sin cifrar y están protegidos por permisos de Windows. Otros administradores pueden acceder a ellos. Una propiedad, permisos o rutas redirigidas inseguros bloquean la edición antes de aplicarla. Los archivos de diario anteriores conservan su ubicación y protecciones originales.

Elige **Abrir carpeta de registros** en Configuración para encontrar los registros de diagnóstico. La aplicación conserva los siete archivos más recientes y crea uno nuevo cada día o al llegar a 5 MiB. Los registros permanecen en el equipo y contienen nombres de operaciones, tipos de excepción, códigos de error y pilas de llamadas. Omiten el contenido del Registro, los argumentos de inicio y el texto de notas. La aplicación no recopila telemetría.

<a name="keyboard"></a>

## Teclado

Pulsa Ctrl+/ o elige **Menú de la aplicación > Atajos de teclado** para ver la referencia dentro de la aplicación. También está disponible en **Configuración > Ayuda**. Los campos de texto conservan sus atajos de edición cuando están enfocados.

### Menús y paneles

| Atajo | Acción |
| --- | --- |
| Alt+F | Abrir el menú de la aplicación |
| F10 | Enfocar el botón del menú de la aplicación |
| Ctrl+, | Abrir Configuración |
| Ctrl+/ | Abrir Atajos de teclado |
| F1 | Abrir Ayuda y acerca de |
| Alt+N / Alt+I / Alt+V / Alt+M | Nuevo / Filtrar / Ver / desbordamiento de la barra de herramientas |
| Alt+P | Mostrar o cerrar el panel de detalles |
| Alt+E / Alt+K / Alt+S / Alt+A / Alt+T | Editar dirección / alternar favorito / iniciar búsqueda / búsqueda avanzada / herramientas |
| F9 | Abrir o cerrar la barra lateral derecha |
| Ctrl+J | Abrir o cerrar el panel inferior |
| Ctrl+Mayús+J | Abrir el chat del agente y enfocar el cuadro de mensaje en una ventana de acceso estándar |
| Esc en el panel de herramientas | Cerrar el panel y devolver el foco |
| F5 / F6 | Actualizar / alternar el foco por el árbol, la lista, el panel de detalles abierto, la barra lateral derecha y el panel inferior |

### Pestañas y navegación

| Atajo | Acción |
| --- | --- |
| Alt+B / Alt+O / Alt+U / Alt+R | Atrás / Adelante / principal / actualizar |
| Ctrl+T / Ctrl+W | Nueva pestaña / cerrar pestaña |
| Ctrl+Mayús+T | Volver a abrir la última pestaña del Registro cerrada |
| Ctrl+Tab / Ctrl+Mayús+Tab | Pestaña siguiente / anterior |
| Ctrl+L / Alt+D | Editar y seleccionar la dirección |
| Esc mientras se edita la dirección | Descartar el borrador y mostrar la dirección actual |
| Alt+Izquierda / Alt+Derecha / Alt+Arriba | Atrás / Adelante / principal |
| Retroceso | Volver atrás en la lista, abrir el principal en el árbol o editar texto en un campo |
| Ctrl+Mayús+H | Abrir la ruta de la clave actual en el otro hive local, HKLM o HKCU |
| Alt+Mayús+L | Sincronizar el árbol de navegación con la clave actual, revelándola si está oculta |
| Ctrl+Mayús+P | Abrir la paleta de comandos desde una pestaña del Registro |

### Búsqueda y edición

| Atajo | Acción |
| --- | --- |
| Ctrl+F / Ctrl+Mayús+F / F3 | Enfocar búsqueda / búsqueda avanzada / buscar siguiente |
| Ctrl+Alt+F | Filtrar la lista de la clave actual |
| Ctrl+C / Ctrl+V en el árbol o la lista | Copiar el elemento del Registro seleccionado / pegar en la clave del árbol enfocada o en la clave actual de la lista |
| Ctrl+Z / Ctrl+Y en el árbol, la lista o la barra de comandos del Registro | Deshacer / rehacer la última edición confirmada hecha a través de esta pestaña |
| Ctrl+Mayús+C | Copiar la ruta de la clave enfocada o la dirección actual |
| Ctrl+I en la lista | Inspeccionar el valor seleccionado en el panel de detalles abierto o en un diálogo si el panel está cerrado |
| Ctrl+N en la lista | Abrir el menú Nueva clave/valor |
| Intro / F2 / Suprimir | Abrir o editar / cambiar nombre / eliminar |
| Esc en una pestaña del Registro | Primero borra el filtro de lista abierto. De lo contrario, cancela la navegación de resultados, la exportación, el trabajo con instantáneas o la preparación de impresión. |

### Favoritos, notas y PowerShell

| Atajo | Acción |
| --- | --- |
| Ctrl+Mayús+B | Mostrar u ocultar la barra de Favoritos |
| Ctrl+Mayús+O | Abrir Favoritos en la barra lateral derecha |
| Ctrl+S en Notas | Guardar la nota actual de inmediato o reintentar un guardado fallido |
| Ctrl+D | Agregar o quitar el favorito de la clave del árbol enfocada, de una sola fila de clave seleccionada o de la ubicación actual |
| `Ctrl+;` | Abrir la terminal experimental de PowerShell |

Consulta la [guía de desarrollo](../dev/readme.md) para las compilaciones desde el código fuente y los requisitos previos, o vuelve al [README del proyecto](../../README.md).
