# Registro de cambios

## 0.3.0 - 2026-12-12

### Agregado

- *Chat del agente (versión preliminar)* puede explicar una clave, comparar vistas del Registro o ejecutar el analizador de anomalías. Pulsa Ctrl+Mayús+J o escribe `@agent` seguido de una pregunta en la barra de direcciones. Conecta GitHub Copilot, Codex, Claude Code o un agente personalizado del Protocolo de Cliente Agente (ACP) en Configuración.
- *Contexto del chat* sigue la clave actual. Fíjala, arrastra otra clave, adjunta un archivo de texto o activa la opción de compartir notas del Registro. Por defecto, el agente debe preguntar antes de leer fuera del ámbito actual.
- *Propuestas de cambio* permiten revisar juntas las ediciones de valores existentes y el cambio de nombre de una clave. Comprueba los valores originales y propuestos, confirma la ruta de destino y elige si aplicar los cambios. Puedes guardar las propuestas solo de valores como archivos `.reg`.
- *Chats guardados* conservan borradores y propuestas entre ventanas y reinicios. Vuelve a la pestaña de origen, cambia el nombre de un chat o copia o guarda la conversación como Markdown.
- *Todos los cambios* agrupa las entradas por clave en la vista previa del archivo del Registro. Pulsa Alt+4 para ver los cambios de todo el archivo. Vuelve al árbol de vista previa para inspeccionar una clave cada vez.

### Corregido

- *Diario de cambios* mantiene Deshacer en la clave que comprobó, aunque otra clave ocupe la misma ruta.
- *Propuestas de cambio de nombre de clave* detectan cambios en los valores de la clave de origen o en los nombres de sus subclaves inmediatas aunque la marca de tiempo de última escritura sea la misma.
- *Agrupación en la barra de tareas* mantiene los diálogos modales con la ventana principal. Las vistas previas de archivos del Registro siguen siendo accesibles por separado y se agrupan con el Editor del Registro.
- *Compilaciones de depuración* se compilan con diagnósticos de enlace XAML habilitados para el árbol y la lista del Registro.

## 0.2.0 - 2026-12-02

### Agregado

- *Vista previa de archivos del Registro* muestra las instrucciones de un archivo `.reg` junto a su código resaltado. Abre o arrastra un archivo, edítalo y salta de un problema a su línea. Guarda el archivo o impórtalo en la vista de 32 o 64 bits seleccionada. La vista previa también muestra los recordatorios de seguimiento proporcionados por el archivo.
- *Extraer pestaña* permite arrastrar pestañas del Registro a ventanas nuevas o existentes. El menú Mover pestaña a funciona con pestañas del Registro y páginas de herramientas compatibles. Abre un área de trabajo guardada en su propia ventana y accede a los mismos Favoritos desde distintas ventanas.
- *Atajos del omnibox* permiten cambiar de pestaña, encontrar favoritos y ubicaciones recientes, buscar en el Registro o ejecutar comandos. Escribe `?` para buscar o `>` para ejecutar comandos. Los menús de migas de pan también pueden filtrar hives, antecesores y claves secundarias por nombre.
- *Búsqueda avanzada* puede filtrar por fecha de última escritura de la clave, valores que editaste o valores que inspeccionaste explícitamente. El historial de inspecciones es opcional. Combina nombres de claves, nombres de valores, datos y notas en una consulta, copia la consulta desde los resultados o guárdala para reutilizarla.
- *Buscar anomalías* examina una rama o todos los hives en busca de datos de valores mal formados, nombres inusuales de claves y valores, vínculos rotos del Registro y copias de VirtualStore. Inicia un examen de solo lectura desde el navegador del Registro o el omnibox.
- *Uso del Registro* clasifica las subclaves según los bytes de valor almacenados y muestra recuentos recursivos de claves y valores. Profundiza en una subclave y usa Atrás, Adelante o Subir para explorar los resultados.
- *Notas de valores* pueden aplicarse a un valor individual o a valores con el mismo nombre en una rama. Las notas compartidas también pueden coincidir por tipo y longitud de bytes. El inspector muestra las notas coincidentes y el organizador de Notas busca nombres, rutas y texto de notas.
- *Edición binaria* usa paneles hexadecimales y ASCII sincronizados con Deshacer y Rehacer a nivel de byte, inserción y sobrescritura al pegar, e Ir al desplazamiento. El visor de bytes sin procesar y el intérprete de bytes usan el mismo control.
- *Integración con PowerShell* es experimental y está desactivada por defecto. Regedit pide confirmación la primera vez que habilitas la terminal. Con PowerShell 7, abre un shell en una clave local del Registro, envía la clave actual en cualquier dirección o haz que el navegador siga al shell. Revisa los scripts generados antes de ejecutarlos. Windows PowerShell 5.1 está disponible como alternativa opcional.
- *Atajos de Favoritos* permiten abrir marcadores y examinar carpetas desde una barra opcional o un menú desplegable de la barra de herramientas. Cambia entre menús de carpetas abiertos al pasar el cursor, organiza favoritos arrastrando y sueltalos, y ancla o desancla accesos directos de la barra de herramientas directamente desde Herramientas.
- *Selección rectangular* permite seleccionar filas del Registro arrastrando sobre ellas. También puedes usar casillas de verificación o Seleccionar todo. Arrastra los nombres de las entradas seleccionadas para copiar sus rutas como texto. La barra de estado muestra cuántas filas coinciden con un filtro, y la barra de estado, la vista previa en línea y el panel de detalles muestran los recuentos de selección.
- *Confirmación de cierre* es opcional. Cuando está habilitada, pregunta antes de cerrar una ventana con varias pestañas, incluidas las pestañas del panel inferior.

### Cambiado

- *Notificaciones dentro de la aplicación* muestran el progreso de las operaciones, la cancelación y las acciones de seguimiento sobre el área de trabajo. Vuelve a abrir mensajes anteriores desde Notificaciones recientes.
- *Exportaciones del Registro* y parches de instantáneas usan cadenas entre comillas, valores `dword:` y líneas hexadecimales ajustadas como el Editor del Registro de Windows. Los valores que no pueden representarse sin pérdida como texto conservan sus bytes exactos en hexadecimal.
- *Visibilidad del botón Adelante* ahora usa por defecto Cuando esté disponible, que muestra el botón cuando la pestaña tiene historial hacia adelante. Elige Siempre o Nunca en Configuración. Se conservan las preferencias existentes de visibilidad.
- *Sugerencias del omnibox* priorizan las coincidencias exactas y por prefijo, y muestran favoritos, ubicaciones recientes y hives cuando el campo está vacío. El cuadro de búsqueda independiente es opcional y Ctrl+F abre la búsqueda del omnibox cuando está oculto.
- *Resultados de búsqueda* conservan hasta 16 MiB de datos completos de valores por búsqueda junto a vistas previas compactas. Elige Inspeccionar valor actual para leer el valor más reciente del Registro.
- *Listas grandes del Registro* hacen menos trabajo al desplazarse, seleccionar filas y navegar. Al avanzar se cancelan las lecturas pendientes, y al cerrar pestañas del navegador se liberan sus datos de lista y árbol.
- *Diálogos del Registro* tienen diseños más claros.
- *El icono de la aplicación* es más fácil de distinguir en tamaños de título y barra de tareas.
- *Actualizaciones del entorno de ejecución* llevan la aplicación autónoma a .NET 11 y Windows App SDK 2.6.5.

### Corregido

- *Comparación de instantáneas* devuelve el control a la ventana cuando termina.
- *Menús de la barra de herramientas* muestran de nuevo flechas de submenú en el desbordamiento, y el menú Herramientas se abre sin fallar en compilaciones Native AOT.
- *Foco del teclado* permanece en la lista del Registro después de navegar desde la barra de direcciones y de Deshacer o Rehacer. Volver por el historial restaura la fila seleccionada.
- *Selección de carpetas en Favoritos* ahora sigue la carpeta que haces clic en el organizador y en la barra lateral.
- *Botones de la barra de estado* responden de nuevo a los clics.
- *Desplazamiento de la lista del Registro* mantiene la barra vertical en el borde de las listas anchas. El desplazamiento rápido en temas claro y oscuro ya no hace parpadear el fondo de la lista.
- *La tira de pestañas* mantiene las pestañas desbordadas lejos de los botones de título de la ventana.

## 0.1.0 - 2026-11-16

Versión inicial del Editor del Registro Moderno.

### Agregado

- Editor nativo del Registro de Windows con vistas de 32 y 64 bits, árbol de carga diferida, migas de pan, sugerencias de dirección e historial de navegación independiente para cada pestaña.
- Reordenación y duplicación de pestañas, menús contextuales de pestañas, reapertura de pestañas cerradas del Registro, navegación con clic central y restauración de sesión.
- Entrada flexible de rutas del Registro y **Copiar ruta como…** para rutas de unidades de PowerShell, rutas del proveedor y encabezados `.reg`. Cambia entre rutas locales coincidentes de HKCU y HKLM o sigue vínculos del Registro compatibles.
- Listas ordenables y filtrables con columnas redimensionables, reordenables y seleccionables, incluidas horas de última modificación de claves, recuentos de elementos secundarios, notas y destinos de vínculos. Diseños recordados, filas principales opcionales y sincronización automática o manual del árbol.
- Crear, copiar, eliminar y renombrar claves y valores, incluido el cambio de nombre en línea y la duplicación de valores que conserva el tipo y los bytes exactos.
- Editores de cadena, cadena múltiple, DWORD, QWORD y bytes sin procesar, incluidos tipos de Registro poco comunes. Vistas hexadecimal y ASCII, lecturas numéricas decimales y hexadecimales, conversiones de entrada opcionales y edición explícita de cadenas multilínea.
- Deshacer y Rehacer por pestaña con Ctrl+Z y Ctrl+Y, comprobaciones de conflictos y vínculos a ediciones bloqueadas en el diario. Los campos de texto conservan sus propios atajos de edición.
- Búsquedas progresivas en el Registro con filtros por tipo de valor, cancelación que conserva coincidencias, búsquedas guardadas con nombre, filtrado de resultados y navegación con F3 por el conjunto de resultados activo.
- Inspector de valores redimensionable junto a o debajo de la lista del Registro, con texto completo, datos hexadecimales y ASCII, interpretaciones numéricas, GUID y marcas de tiempo. Muestra rutas de archivos locales compatibles en el Explorador de archivos.
- Instantáneas de ramas, comparación de instantáneas guardadas con el Registro activo y exportación de diferencias seleccionadas como parches `.reg`.
- Diario de cambios persistente con datos anteriores y posteriores, reversión con comprobación de conflictos, filtros de archivo y comparación de bytes sin procesar.
- Vigilancias activas de claves locales y valores individuales, con datos anteriores y posteriores con marca de tiempo, pausa de la vista, seguimiento del más reciente, detención y reinicio.
- Copiar diferencias de instantáneas, entradas del diario u observaciones de vigilancias como scripts de PowerShell o `reg.exe`.
- Favoritos organizados en carpetas, notas de claves buscables con guardado automático y reintento, y áreas de trabajo con nombre que contienen pestañas del Registro, búsquedas y definiciones de vigilancias.
- Favoritos y Notas en una barra lateral derecha redimensionable, además de un panel inferior compartido para Búsqueda, Diario y Vigilancias. Mueve herramientas entre paneles y pestañas principales sin perder su contexto.
- Importar y exportar archivos `.reg`, exportar todo el Registro, guardar, cargar y descargar hives nativos e imprimir una clave, una rama o todo el Registro.
- Diálogos nativos de permisos de Windows, inicio como administrador, vínculos `regedit2://` y accesos directos de Jump List en la barra de tareas para ventanas nuevas y favoritos.
- Compatibilidad preliminar con conexiones remotas al Registro, incluidas credenciales alternativas de Windows conservadas en memoria mientras dura la conexión.
- Búsqueda web configurable para rutas de claves y nombres de valores con Bing, Google, DuckDuckGo o una URL personalizada. Las consultas excluyen datos de valores y nombres de equipos remotos y anonimizan los SID de usuario bajo HKEY_USERS.
- Apariencia del sistema, clara y oscura con fondos Mica o Acrílico, botones de barra de herramientas personalizables, fuentes de datos, espaciado de lista, visualización de direcciones y visibilidad de la barra de estado.
- Navegación por teclado, referencia de atajos dentro de la aplicación, Ayuda y acerca de, iconos Fluent y arte de aplicación de cubo-pirámide verde azulado.
- Registros de diagnóstico locales, copias de seguridad de recuperación para configuración ilegible y documentación separada para usuarios y desarrolladores.

### Empaquetado

- Perfiles de compilación de versión autónoma Native AOT para x64 y ARM64, con archivos ZIP portátiles y símbolos de depuración separados.
- Herramientas de instalador Inno Setup para instalación por usuario o por equipo, registro de protocolo, actualizaciones y desinstalación que conserva la configuración del usuario, con compatibilidad con firma de producción.
