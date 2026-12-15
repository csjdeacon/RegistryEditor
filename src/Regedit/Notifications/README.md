# Notificaciones dentro de la aplicación

Ejecuta una compilación Debug o con `RegeditUiTests=true` y el modificador `--notification-prototype`. Esto abre solo la ventana de ejemplo, antes de la activación del Registro y del registro del protocolo. No se necesitan proyectos ni dependencias nuevos.

La ventana principal y cada ventana de archivo del Registro poseen sesiones independientes. La información de las operaciones habituales se superpone al contenido en la esquina inferior derecha, con Fluent 2, material sólido y acciones de vínculo. El historial de la ventana principal es un comando opcional en el menú de la aplicación. Los mensajes de éxito e información permanecen seis segundos presentados o el valor que prefiera el usuario para la duración de los mensajes de Windows, el que sea mayor. Las advertencias, los errores, las acciones de recuperación y las operaciones activas permanecen hasta que se descartan o se reemplazan. Las exportaciones completadas ofrecen **Abrir carpeta**, que abre el Explorador con el archivo exportado seleccionado. La acción captura esa ruta de salida y sigue disponible hasta que se descarta.

Las exportaciones y las instantáneas publican progreso cuando el trabajo comienza después de seleccionar un archivo. El progreso usa una clave distinta para la exportación y la instantánea de cada página, con su propio título y comando Cancelar. Los resultados de la terminal reemplazan solo el progreso de su operación. Completar sin resultado descarta el progreso inacabado; cambiar únicamente una marca de ocupación nunca modifica un mensaje anterior. Los estados de investigación y de vista previa de archivos reemplazan los avisos anteriores de la misma vista. La actualización y la navegación del navegador conservan las notificaciones de operaciones activas y de acciones de recuperación. Cerrar una pestaña de investigación descarta su estado activo; cambiar de pestaña o acoplar no lo hace. Los errores de las acciones de vigilancia reemplazan el error anterior de la misma vista y se borran cuando se aclara su estado de error.

La validación de campos, los errores al guardar ajustes o notas, las advertencias de integridad del diario y los resultados locales de diálogos permanecen junto al contenido que describen. Esas InfoBars contextuales son independientes de la información efímera de las operaciones.

## Límites

- `src/Regedit.Core/Notifications`: contratos y estado de sesión portátiles, en el espacio de nombres `JPSoftworks.Notifications`. Solo dependencias de la BCL. No deben residir aquí dependencias del Registro, de ajustes, del singleton de la aplicación, de interfaz, de contenedores de DI ni de registro de eventos.
- `WinUI`: el renderizador, en `JPSoftworks.Notifications.WinUI`. Puede hacer referencia a los contratos portátiles y a las API de WinUI/Windows, pero no a servicios ni modelos de Regedit.
- `Prototype`: cableado aislado de pruebas y comandos de ejemplo. El cableado de la aplicación de producción permanece fuera del renderizador y del núcleo portátiles.
- `tests/Regedit.Tests/Notifications`: regresiones deterministas del núcleo, usando el ejecutable y la referencia de proyecto existentes.

Las carpetas portátiles no tienen dependencias específicas de Regedit. El cableado de la aplicación vive en las clases de ventana y página; `Services/StatusNotifications.cs` asigna los tipos de aviso existentes y aplica la directiva de ciclo de vida de la aplicación. El modificador de inicio y el entorno de pruebas siguen disponibles para desarrollar el control en compilaciones Debug y de pruebas de interfaz. Las compilaciones Release normales excluyen toda la carpeta `Prototype/`, incluido su código, XAML y punto de entrada de inicio. Las carpetas portátiles pueden trasladarse después a una biblioteca sin cambiar sus espacios de nombres ni sus dependencias.

## Contrato

Cada ventana posee explícitamente una `NotificationSession` y adjunta un `NotificationHost`. La sesión implementa `INotificationService`; quienes la llaman reciben un `NotificationHandle`. `Update` reemplaza todo el contenido, las acciones y la duración. Una clave activa coincidente también reemplaza el contenido. Los identificadores descartados no pueden resucitar mensajes.

El progreso está ausente, es indeterminado o es una fracción finita entre cero y uno. El progreso nunca caduca hasta que se reemplaza por contenido terminal. Una duración nula exige descartar el mensaje. Las duraciones positivas miden solo el tiempo presentado, con una duración mínima legible opcional proporcionada por la plataforma. El ejemplo respeta la preferencia de duración de mensajes de Windows. Al pasar el cursor, al enfocar con el teclado y en ventanas inactivas se pausa la caducidad.

El host muestra hasta dos tarjetas y luego agrupa tres o más mensajes en una pila superpuesta con una tarjeta frontal y un conmutador compacto de recuento/flecha. Los mensajes importantes tienen prioridad sobre los habituales; la interacción mantiene las tarjetas actuales en su sitio. El desbordamiento también está disponible mediante `NotificationHost.ShowHistory(anchor)`, incluidas las acciones y los controles para descartar. La aplicación consumidora posee ese comando opcional; no se agrega un botón persistente de historial al área de notificaciones. El entorno de pruebas lo expone en su barra de herramientas. Abrir el historial actualiza el contenido, la disponibilidad de acciones y el estado activo/cerrado en el lugar. Las filas existentes conservan su posición durante la lectura; los mensajes nuevos se agregan hasta que se vuelve a abrir el historial. Tanto el almacenamiento activo como el cerrado están limitados a 50 elementos. Bajo presión, se archiva primero el mensaje temporizado más antiguo y después el mensaje activo más antiguo. Las entradas cerradas más antiguas se eliminan y se cuentan de forma visible. El historial cerrado elimina las devoluciones de llamada de acciones y solo permanece en memoria.

`Notification.Actions` proporciona una o más devoluciones de llamada etiquetadas. La sesión toma una instantánea de solo lectura de la colección. Como máximo una acción puede tener `IsDefault = true`. Esa acción se destaca con un vínculo seminegrita o un botón de acento. Intro la invoca solo cuando la propia notificación tiene el foco; Intro sobre una acción invoca esa acción, y escribir en el área de trabajo nunca activa una notificación. Ser la predeterminada no hace que el fondo de la notificación sea interactivo. El ejemplo de acción predeterminada tiene Abrir y Deshacer, y Deshacer está marcado como predeterminado aunque sea el segundo.

Las acciones se ejecutan de una en una por notificación, reciben el token de cancelación de la sesión y descartan su revisión original cuando tienen éxito. Un reemplazo concurrente sobrevive a la finalización de la acción anterior. Los errores conservan un mensaje de error para reintentar y llegan al evento `ActionFailed` del host. Cerrar una tarjeta no cancela su operación. Cerrar la sesión cancela sus acciones.

## Comprobaciones

```powershell
dotnet run --project tests/Regedit.Tests -- --suite notifications
./eng/Test-Sandbox.ps1 -Suite Notifications
./eng/Test-Sandbox.ps1 -Suite NativeNotifications
```

El ejemplo cubre severidad, reemplazo por clave, acciones, error de acción, progreso y cancelación, una ráfaga limitada de mensajes, una segunda ventana independiente, escritura, selección y desplazamiento. No hay animaciones predefinidas, sonidos, notificaciones de escritorio ni historial en disco. La suite de interfaz enfocada cubre diseño, teclado e iconos. Las comprobaciones manuales con Narrador y Alto contraste siguen formando parte de la validación de versión.

## Entorno de pruebas de apariencia

El ejemplo ofrece Fluent 2, riel de acento, Compacto, Mínimo y la presentación original de InfoBar nativa. El estilo, el material, las acciones de vínculo/botón, el descarte mediante icono/vínculo y el tema claro/oscuro pueden compararse de forma independiente. La vista previa muestra el mismo contenido de ejemplo tras un cambio de estilo. Estas selecciones viven enteramente en la carpeta Prototype.

Neutral es una severidad, no un estilo visual. Deliberadamente no tiene icono de severidad ni riel de acento. Información usa un icono gris neutro; éxito, advertencia y error usan pinceles semánticos del tema. Los iconos informativos y los indicadores indeterminados nunca usan el color de acento del usuario, que podría sugerir éxito, precaución o error.

Mínimo conserva el icono o el indicador de ocupación, el título truncado, las acciones y el descarte en una sola fila. Omite las filas de mensaje, detalle y progreso; el contenido completo sigue disponible en Mensajes recientes y en el anuncio de accesibilidad. Funciona con vínculos o botones y resulta útil en posiciones centradas. Los demás estilos conservan su diseño completo de mensaje.

## Región y posición del host

`NotificationHost` es un control de superposición. Colócalo al final de una celda de cuadrícula limitada sobre el contenido donde deban aparecer las notificaciones, y adjunta la sesión de la ventana. Su propiedad de dependencia `Position` admite BottomRight (el valor predeterminado), BottomCenter, BottomLeft, TopRight, TopCenter y TopLeft. Las coordenadas son relativas a los propios límites del host. El ancho, la altura, el margen y la ubicación en filas/columnas de Grid normales limitan el área; el host no informa de tamaño deseado, de modo que las notificaciones no redimensionan la página subyacente.

Las tarjetas, los fondos y las pilas expandidas se recortan a esa región. El desbordamiento se desplaza dentro de la altura disponible, incluso para una notificación individual larga. Las tarjetas totalmente ocultas no consumen su tiempo de visibilidad. Las pilas superiores se expanden hacia abajo y las inferiores hacia arriba; su mensaje frontal y el conmutador de pila permanecen en el ancla. La dirección del abanico de fondos sigue el borde. Los menús emergentes de Mensajes recientes nativos son ventanas emergentes estándar y pueden extenderse fuera de la región del host.

El selector de posición del entorno de pruebas ejerce los seis anclajes. El área puede restringir el mismo host al panel derecho del área de trabajo sin crear otro proyecto ni sesión.

`Notification.IconKey` selecciona opcionalmente un icono personalizado por instancia, independientemente de la severidad. El `IconFactory` del host de WinUI asigna claves definidas por la aplicación a objetos `IconSource` nuevos, como `SymbolIconSource` o `FontIconSource`. Se ejecuta en el subproceso de interfaz, también cuando cambia el tema; las fuentes devueltas pertenecen al renderizador. Las claves nulas o no resueltas restauran el valor predeterminado de la severidad, incluida la ausencia de icono en las notificaciones neutras. El contrato portátil y el historial conservan solo la clave, nunca objetos de interfaz ni fábricas de iconos.

Las fuentes sin primer plano explícito reciben el pincel de texto gris neutro del tema. Este tinte sigue los temas claro, oscuro y de alto contraste, tanto en presentaciones personalizadas como en InfoBar nativa. La severidad, la prioridad, la duración y los rieles coloreados según severidad siguen siendo independientes del icono personalizado. El progreso indeterminado conserva su indicador de ocupación existente en los estilos de tarjeta personalizados.

El botón Guardar del entorno de pruebas muestra una notificación neutra con `Symbol.Save`. Su acción cambia a un glifo de fuente, oculta el icono y restaura el símbolo de guardar en la misma notificación. Esto también ejerce el cambio y la eliminación de una fuente de icono activa.

`Notification.DismissLabel` proporciona un texto de descarte por instancia, como «Ahora no» o «Entendido», que invalida la presentación predeterminada del host. Solo descarta esa notificación y no invoca su acción principal ni ejecuta una devolución de llamada. Otras notificaciones conservan sus propias etiquetas y los valores predeterminados del host.

Hacer clic con el botón central en cualquier parte de una tarjeta de notificación descarta esa tarjeta, incluso sobre sus acciones o controles de descarte. Esto se aplica a todas las plantillas, no invoca una acción y no cancela una operación en curso.

Acrílico usa `AcrylicInAppFillColorDefaultBrush` de la plataforma, incluida la reserva sólida de Windows cuando la transparencia está desactivada o en alto contraste. Esto desenfoca el contenido de la aplicación detrás de la tarjeta. No cambia el fondo de escritorio de la ventana.

Referencias: [toast de Fluent 2](https://fluent2.microsoft.design/components/web/react/core/toast/usage) y [acrílico dentro de la aplicación en WinUI](https://learn.microsoft.com/en-us/windows/apps/develop/ui/in-app-acrylic).

## Pilas contraídas

Tres o más notificaciones activas se contraen automáticamente. Dos fondos decorativos indican la cola; solo se presenta la notificación frontal y consume el tiempo de visibilidad. Un conmutador compacto de recuento/flecha expande las tarjetas activas en un área de desplazamiento limitada, sin mover el área de trabajo. Volver a accionarlo regresa a la tarjeta frontal. Los usuarios de teclado y de puntero usan el mismo conmutador. Hacer clic en un fondo también expande de inmediato. Pasar el cursor por los fondos durante un segundo expande sin mover el foco de teclado; salir antes cancela la espera. Salir con el puntero nunca contrae una pila expandida.

Al pasar el cursor, los dos fondos se abren hacia afuera con una transición breve y suavizada. La tarjeta frontal y sus controles permanecen fijos durante toda la vista previa. Al salir de la pila, la vista previa se pliega. Pasar el cursor por la pila pausa la caducidad y mantiene el mensaje frontal en su lugar. La vista previa sigue visible cuando las animaciones de Windows están desactivadas, cambiando de pose de inmediato. Los cambios en la configuración de Windows se aplican con la ventana abierta. El clic en el fondo y la expansión por espera siguen disponibles con las animaciones desactivadas. La tarjeta frontal solo previsualiza la apertura cuando se pasa el cursor por ella; nunca inicia la expansión por espera.

La caducidad se pausa mientras se revisa la pila expandida. El área de revisión conserva su altura para que los mensajes nuevos se agreguen sin mover las tarjetas existentes ni reiniciar la posición de desplazamiento del lector. Descartar hasta dos mensajes vuelve automáticamente al diseño ordinario. Las tarjetas expandidas conservan sus acciones y sus etiquetas de descarte por instancia. Las presentaciones nativas y personalizadas comparten anuncios controlados por el host, de modo que la expansión no anuncie toda la cola.

El prototipo limitado actual realiza como máximo 50 tarjetas expandidas. La virtualización resulta apropiada si crece la capacidad de la sesión. El estilo de la pila sigue el tema, el material y los bordes de tarjeta seleccionados; los fondos no llevan color de estado ni contenido interactivo.

## Plantillas y temas de la aplicación

Los controles portátiles y el tema predeterminado son independientes:

- `WinUI/NotificationCard.cs` expone los datos, las acciones y el descarte de la notificación.
- `WinUI/NotificationHost.cs` posee la presentación, la ubicación y el ciclo de vida de la pila.
- `WinUI/Themes/` contiene todas las plantillas, pinceles, glifos y estilos predefinidos incluidos, así como el adaptador para la presentación opcional de InfoBar nativa.
- El `Themes/Generic.xaml` de la aplicación combina `NotificationControls.xaml` como tema predeterminado. Los controles nunca cargan un diccionario ni buscan un nombre de plantilla predefinida.
- `Prototype/` selecciona los estilos incluidos para el entorno de pruebas. Su enumeración y su registro de apariencia son configuración de la aplicación, fuera de los controles portátiles.

Ambos controles derivan de `Control` y admiten estilos implícitos normales, estilos explícitos y definiciones de `ControlTemplate` de reemplazo. `NotificationHost.CardStyle` es opcional. Cuando es nulo, las tarjetas generadas usan el estilo implícito de la aplicación; el host no asigna un estilo local predeterminado. Borrar un `CardStyle` explícito vuelve a la búsqueda normal de estilos.

El prefijo `PART_` identifica los elementos que el control localiza por nombre. Conserva los nombres y los tipos documentados a continuación para los comportamientos que admita tu plantilla de reemplazo. Los nombres de elementos decorativos y de estados visuales no necesitan este prefijo.

Por ejemplo, una aplicación puede declarar este estilo implícito de tarjeta en los recursos de su página o de su aplicación, sin cambiar el host ni las solicitudes de notificación:

```xml
<Style TargetType="notifications:NotificationCard">
    <Setter Property="Padding" Value="16,8" />
    <Setter Property="Template">
        <Setter.Value>
            <ControlTemplate TargetType="notifications:NotificationCard">
                <Border Padding="{TemplateBinding Padding}"
                        Background="{TemplateBinding Background}">
                    <StackPanel Spacing="8">
                        <TextBlock Text="{TemplateBinding Title}" />
                        <ContentPresenter x:Name="PART_ActionsPresenter" />
                        <HyperlinkButton x:Name="PART_DismissAction"
                                         Content="{TemplateBinding DismissLabel}" />
                    </StackPanel>
                </Border>
            </ControlTemplate>
        </Setter.Value>
    </Setter>
</Style>
```

La plantilla puede enlazarse a datos proyectados como `Title`, `Message`, `Severity`, `IconSource`, `DismissLabel`, `ProgressLabel`, `ProgressValue` y propiedades de visibilidad del contenido. Las partes opcionales reciben botones de acción estables (`PART_ActionsPresenter`), un icono personalizado (`PART_CustomIcon`), descarte (`PART_CloseButton` y `PART_DismissAction`), una sombra (`PART_Surface`) o el cierre de InfoBar nativa (`PART_NativeNotice`). Los controles de texto y progreso son enlaces normales; el componente no depende de sus nombres ni de su disposición. Los grupos de estados visuales `Materials` y `Severities` son contratos de tema opcionales. Los estilos del panel de acciones, del vínculo, del botón y de la acción destacada son propiedades de la tarjeta. La gestión de teclado de la acción predeterminada y los anuncios permanecen en el control.

Combina explícitamente `Notifications/WinUI/Themes/NotificationControls.xaml` cuando uses estilos con nombre. `DefaultNotificationCardStyle` proporciona la presentación predeterminada; `NotificationCardFluent2Style`, `NotificationCardAccentRailStyle`, `NotificationCardCompactStyle`, `NotificationCardMinimalStyle` y `NotificationCardNativeStyle` proporcionan las opciones incluidas. Los recursos `NotificationHost*Style` correspondientes seleccionan estilos de tarjeta, espaciado y bordes congruentes. Una aplicación puede basar sus estilos en cualquiera de ellos o proporcionar un reemplazo completo.

`Material`, `ActionPresentation` y `DismissPresentation` son propiedades de estilo de la tarjeta. La propiedad `Material` independiente del host controla sus fondos. Ninguno de los dos componentes aplica una directiva de selección de plantillas predefinidas. El entorno de pruebas aplica estas propiedades mediante estilos para conservar sus controles y ejemplos existentes.

`NotificationResources.xaml` define pinceles semánticos, glifos, rellenos, radios de borde, espaciado, ancho de tarjeta y estilos de acción. Los valores predeterminados de pinceles redirigen a recursos de la plataforma en diccionarios explícitos Light, Dark y HighContrast. Las invalidaciones en la aplicación, la página o el host actualizan los controles existentes. Los iconos neutros y personalizados usan gris en lugar del color de acento del usuario; los temas de contraste usan pares de primer plano/fondo del sistema y una reserva acrílica sólida. Los glifos predeterminados son recursos de tema, así que también pueden reemplazarse.

El host predeterminado desvanece solo los bordes de desplazamiento con contenido oculto, revelando la página detrás de la pila. El degradado de máscara pertenece a la plantilla; las partes emparejadas opcionales `PART_ScrollSurface` (`Grid`) y `PART_ScrollFadeMask` (`FrameworkElement`) permiten la composición de la máscara de `PART_CardsViewport`. Coloca el área de visualización y la máscara como elementos hijos de esa superficie, con límites coincidentes. Omitir estas partes deja el desplazamiento normal. Los estados `ScrollTopClear`/`ScrollTopOverflow` y `ScrollBottomClear`/`ScrollBottomOverflow` seleccionan los bordes de la máscara. `NotificationOverflowFadeColor` es transparente en Light/Dark y opaco en HighContrast. El reemplazo y la eliminación de la plantilla restauran los objetos visuales de origen y liberan la máscara.

Las plantillas del host requieren `PART_HostStack`, `PART_StackDeck` y `PART_Footer` (`Grid`), `PART_CardsPanel` (`StackPanel`), `PART_CardsViewport` (`ScrollViewer`) y `PART_StackToggle` (`ToggleButton`). `ActiveCount`, `CountText` e `IsExpanded` exponen el estado para un marco personalizado. `PART_HostClip` (`RectangleGeometry`) recorta opcionalmente la región. `PART_BackplateDirection` (`ScaleTransform`), `PART_PeekNear` y `PART_PeekFar` (`Border`) y `PART_PeekExpand` (`Button`) proporcionan fondos opcionales y expansión al pasar el cursor. Conserva sus partes con nombre y sus grupos de estados del tema predeterminado si mantienes esas interacciones. La ausencia de las partes requeridas suspende la presentación y la caducidad por tiempo de visibilidad hasta que se aplique una plantilla usable. Las sesiones, la identidad de las tarjetas y el estado de expansión sobreviven al reemplazo de la plantilla.

El historial también pertenece al tema. `HistoryTemplate` proporciona una raíz con `PART_HistoryList` (`ListView`), además de las partes opcionales `PART_HistoryDismissAll` (`ButtonBase`) y `PART_HistoryOmitted` (`TextBlock`). `HistoryItemTemplate` proporciona `PART_HistoryTitle` y `PART_HistoryMessage` (`TextBlock`), `PART_HistoryDismiss` (`ButtonBase`) y `PART_HistoryActions` (`Panel`). Una aplicación puede reemplazar ambas plantillas, incluidos sus diseños y sus estilos implícitos de botón. Las filas y los botones de acción existentes permanecen estables durante las actualizaciones en vivo. Las plantillas incluidas son `DefaultNotificationHistoryTemplate` y `DefaultNotificationHistoryItemTemplate`. `ShadowDepth` es asimismo una propiedad de estilo de tarjeta, no un valor visual fijo en el componente.

## Localización y subprocesos de eventos

`NotificationHost.Strings` acepta un `ResourceDictionary` que contiene los textos de interfaz y las etiquetas de automatización propios de las notificaciones. Se reenvía a las tarjetas generadas. Los estilos de tarjeta independientes pueden establecer `NotificationCard.Strings`; un diccionario explícito del host tiene prioridad. Los valores ausentes o que no sean cadenas usan los valores predeterminados en inglés. Las notificaciones neutras no tienen prefijo de severidad por defecto. El texto de visualización de la severidad es distinto de los nombres de la enumeración.

Por ejemplo, declara este diccionario en los recursos de la página o de la aplicación y asígnalo mediante un estilo del host, o directamente con `Strings="{StaticResource NotificationTranslations}"`:

```xml
<ResourceDictionary x:Key="NotificationTranslations">
    <x:String x:Key="Dismiss">Cerrar</x:String>
    <x:String x:Key="SeverityWarning">Advertencia</x:String>
    <x:String x:Key="ExpandStackFormat">Mostrar las {0} notificaciones</x:String>
</ResourceDictionary>
```

Una aplicación puede rellenar el diccionario desde sus propios archivos `.resw` o desde su servicio de localización. Asigna un diccionario nuevo en el subproceso de interfaz para cambiar de idioma y actualizar las tarjetas existentes y el historial abierto. Mutar un diccionario ya asignado no provoca por sí solo una actualización. Las etiquetas de descarte por instancia y los textos de notificación/acción aportados por la aplicación conservan sus propias traducciones. Los controles nativos de WinUI conservan la localización de la plataforma. Las plantillas del historial reciben el host como contexto de datos; `DismissText` y `DismissAllText` exponen etiquetas localizadas a los enlaces compilados. El diccionario predeterminado del historial tiene una pequeña clase de código subyacente propiedad del tema para admitir estos enlaces.

Las claves admitidas y sus valores predeterminados en inglés son:

| Clave | Valor predeterminado |
| --- | --- |
| `Dismiss` | `Dismiss` |
| `DismissNotification` | `Dismiss notification` |
| `DefaultAction` | `Default action` |
| `Progress` | `Operation progress` |
| `Busy` | `Operation in progress` |
| `ExpandStack` | `Expand notification stack` |
| `ExpandStackFormat` | `Show all {0} notifications` |
| `CollapseStackFormat` | `Collapse {0} notifications` |
| `ExpandedStackHelp` | `Notifications won't close automatically while you review them.` |
| `CollapsedStackHelp` | `Expand the stack to review all active notifications.` |
| `DismissAll` | `Dismiss all active notifications` |
| `HistoryTitleFormat` | `Notification history ({0})` |
| `HistoryOmittedFormat` | `Older notifications removed: {0}.` |
| `HistoryActive` | `Active` |
| `HistoryClosed` | `Closed` |
| `HistoryItemFormat` | `{0} · {1}` |
| `NotificationNameFormat` | `{0}: {1}` |
| `ProgressFormat` | `{0:P0} complete` |
| `ProgressWithMessageFormat` | `{0} · {1:P0} complete` |
| `SeverityNeutral` | Vacío (sin prefijo de severidad) |
| `SeverityInformation` | `Information` |
| `SeveritySuccess` | `Success` |
| `SeverityWarning` | `Warning` |
| `SeverityError` | `Error` |

`NotificationNameFormat` recibe el texto de severidad y el título. `HistoryItemFormat` recibe el texto activo/cerrado y el nombre de la notificación formateado. Los formatos de recuento reciben el recuento. `ProgressFormat` recibe la fracción; `ProgressWithMessageFormat` recibe el mensaje y la fracción. Los formatos usan `CultureInfo.CurrentCulture`, de modo que las traducciones pueden reordenar los argumentos. Los formatos traducidos mal formados vuelven al formato inglés integrado de esa clave.

`NotificationSession.Changed` es sincrónico en el subproceso que realiza cada cambio, fuera del bloqueo de la sesión. La finalización de una acción puede elevarlo en un subproceso en segundo plano, y varios publicadores pueden elevarlo simultáneamente. El host de WinUI canaliza estas notificaciones a través de su distribuidor; los demás suscriptores deben hacer lo propio antes de tocar la interfaz. Las devoluciones de llamada de acciones comienzan en su subproceso de invocación y controlan su propio trabajo asíncrono. Los eventos de entrada de la tarjeta de WinUI se originan en el subproceso de interfaz; `ActionFailed` sigue el contexto de continuación de quien espera. Cerrar una notificación, reemplazarla y expulsarla no cancelan una acción en curso. Solo eliminar la sesión cancela el token de sesión proporcionado.

## Comprobaciones de interfaz en Sandbox

Las pruebas de interfaz de notificaciones se ejecutan mediante el entorno Sandbox existente, con una cuenta estándar y un perfil de aplicación desechables:

```powershell
./eng/Test-Sandbox.ps1 -Suite Notifications
./eng/Test-Sandbox.ps1 -Suite NativeNotifications
./eng/Test-Sandbox.ps1 -Suite Notifications -TestFilter Templates
```

Las suites comprueban los estilos implícitos de la aplicación, los estilos explícitos de tarjeta, las invalidaciones de tema, el reemplazo de plantillas, las actualizaciones por clave, los controladores de acción y descarte, el comportamiento del teclado, la ubicación, los iconos, las opciones de material, la agrupación en pila y el historial en vivo. La suite Native AOT rechaza también un proceso que cargue CoreCLR. Las comprobaciones manuales con Narrador y Alto contraste siguen formando parte de la validación de versión. Las compilaciones se ejecutan en el host; el inicio y la entrada se ejecutan dentro de Sandbox.
