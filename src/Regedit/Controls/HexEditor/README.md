# Editor hexadecimal de WinUI

`JPSoftworks.Controls.HexEditor` muestra y edita una secuencia buscable mediante un `HexDocument`. El control, el documento de bytes y los recursos de tema están en esta carpeta. El host independiente en `tests/HexEditor.Sample` compila estos archivos sin hacer referencia a la aplicación Regedit.

## Alojamiento

Combina `Controls/HexEditor/HexEditorResources.xaml` después de `XamlControlsResources` en el diccionario de recursos de la aplicación. Dale al control un área de visualización limitada, por ejemplo la fila restante de una cuadrícula.

```xml
<hex:HexEditor
    x:Name="Editor"
    xmlns:hex="using:JPSoftworks.Controls"
    AutomationProperties.Name="Contenido del archivo" />
```

```csharp
// Mantén la secuencia abierta mientras su documento esté en uso.
var document = new HexDocument(inputStream);
Editor.Document = document;
Editor.Highlight(0x1_4000_0000L, 16);
```

Quien llama es propietario del origen legible y buscable y mantiene su contenido estable. Las ediciones forman un borrador. Controla `Edited` para registrar los cambios, usa `Read(long, Span<byte>)` para un rango y llama a `CopyTo(destination, cancellationToken)` para transmitir el resultado a una salida independiente. Serializa el acceso al documento y a la secuencia subyacente, también durante la exportación.

El área de visualización usa desplazamientos de bytes con signo de 64 bits, una caché de origen de 8 KiB y un elemento visual por fila visible. La memoria de las ediciones crece con los bytes modificados y sus rangos. Abrir un archivo, navegar, seleccionar todo o eliminar un rango grande no carga el origen completo. Una copia de texto al portapapeles acepta hasta 1 MiB de bytes seleccionados.

### Modos de edición

| Configuración del host | Comportamiento |
| --- | --- |
| Predeterminado | Sobrescribe bytes, anexa al final, elimina o reemplaza una selección con cualquier número de bytes. |
| `IsFixedLength="True"` | Sobrescribe los bytes existentes. Pegar comienza en el primer byte seleccionado y sobrescribe tantos bytes como contenga el portapapeles. Un pegado que rebase el final se rechaza por completo. Suprimir y Retroceso dejan el borrador intacto. |
| `IsReadOnly="True"` | Permite examinar, seleccionar, pasar el cursor, navegar y copiar. El cursor de edición y el comando Pegar se ocultan, y el proveedor de UI Automation informa de un valor de solo lectura. |

Elige `new HexDocument(inputStream, isFixedLength: true)` cuando todas las vistas deban conservar la longitud del origen. Un host también puede establecer `IsFixedLength` en un editor individual. Una vista de solo lectura puede compartir un documento con una vista editable.

Las vistas comparten el historial de Deshacer del documento. Ctrl+Z deshace una edición y Ctrl+Y o Ctrl+Mayús+Z la rehace. Escribir los dos dígitos de un byte normalmente ocupa un solo paso de Deshacer. Deshacer y Rehacer respetan el modo de edición y el límite de longitud de la vista activa. Cada dirección del historial conserva hasta 128 ediciones dentro de un presupuesto de 4 MiB. Los rangos de origen usan desplazamientos, así que eliminar varios GiB de datos originales todavía puede deshacerse. Eliminar más datos editados de los que caben en el presupuesto borra esa dirección del historial.

Establece `MaxLength="4096"` para limitar la entrada del usuario a 4.096 bytes. Esta propiedad de 64 bits vale cero por defecto, lo que significa entrada ilimitada. En un editor redimensionable, un pegado usa el espacio liberado por la selección e inserta tantos bytes completos como quepan. El estado informa de un pegado parcial. Cargar un documento mayor o reducir el límite conserva los bytes existentes y permite sobrescribir y eliminar. La edición de longitud fija y la visualización de solo lectura mantienen sus restricciones respectivas.

## Apariencia

El editor predeterminado usa el fondo y el borde de TextBox de WinUI para los estados normal, con el cursor encima, enfocado y deshabilitado. Usa `Style="{StaticResource PlainHexEditorStyle}"` cuando el host proporcione su propio marco. Ambos estilos usan el mismo control y el mismo par de automatización. El estilo simple usa el indicador de foco de teclado del sistema.

El encabezado y el divisor de estado abarcan todo el campo. `Padding` establece el margen interior de sus textos y de las filas de bytes. Establece `CharacterSpacing="0"` para datos compactos o auméntalo para dar más espacio. El valor predeterminado de `60` añade unos 2,5 píxeles efectivos entre los inicios de bytes hexadecimales consecutivos con la fuente predeterminada de 14 píxeles. WinUI mide el espaciado de caracteres en milésimas de em. El texto del encabezado y del estado conserva su espaciado habitual.

La etiqueta de encabezado de tipo lista nombra el desplazamiento, las posiciones hexadecimales de bytes (`00` a `0F`) y ASCII. Establece `ShowColumnHeaders="False"` para dar ese espacio a las filas de datos. Establece `ColumnBandSize="4"` para teñir grupos alternos de cuatro bytes en ambos paneles, o usa `1` para alternar bytes individuales. El texto de las franjas usa el color de texto secundario neutro del tema. El tamaño de grupo predeterminado `0` desactiva las franjas. Establece `ColumnBandForeground` y `ColumnBandBrush` por separado en un estilo o en una instancia para personalizar el texto y el fondo. Asigna `{x:Null}` a cualquiera de ellos para omitir esa parte de la franja.

La columna de entrada muestra una selección rellena. Un contorno rodea los bytes correspondientes en la otra columna. Mientras el editor tiene el foco, un cursor marca el dígito hexadecimal o el carácter ASCII que sobrescribirá al escribir. Al final de los datos aparece un cursor de inserción en el panel activo y el estado indica «escriba para anexar» cuando se permite el crecimiento. Ambos paneles muestran solo bytes reales. El cursor sigue la configuración de ancho y parpadeo de Windows. Las vistas de solo lectura muestran únicamente la selección.

Al pasar el cursor sobre cualquiera de las dos representaciones se subraya el mismo byte en ambos paneles. En la selección rellena, el subrayado usa el color de primer plano de la selección. La información sobre herramientas muestra el desplazamiento basado en cero en hexadecimal y decimal. Haz clic derecho en un byte de cualquier panel y elige **Copiar desplazamiento** para copiar su dirección hexadecimal completa, incluido el prefijo `0x`. **Ctrl+Mayús+C** copia el desplazamiento del cursor.

El diccionario de recursos predeterminado sigue los temas claro, oscuro y de contraste de Windows. Las aplicaciones pueden invalidar estas claves en sus propios diccionarios de tema.

| Área | Claves de recursos |
| --- | --- |
| Superficie y texto | `HexEditorBackgroundBrush`, `HexEditorForegroundBrush`, `HexEditorOffsetBrush` |
| Selección activa | `HexEditorSelectionBackgroundBrush`, `HexEditorSelectionForegroundBrush` |
| Contorno y texto del otro panel | `HexEditorInactiveSelectionBorderBrush`, `HexEditorInactiveSelectionForegroundBrush` |
| Marco | Recursos `TextControlBackground` y `TextControlBorderBrush` de WinUI y sus variantes `PointerOver`, `Focused` y `Disabled` |
| Foco de teclado del estilo simple | `HexEditorFocusBrush` |
| Encabezado | `HexEditorHeaderBackgroundBrush`, `HexEditorHeaderForegroundBrush`, `HexEditorHeaderDividerBrush` |
| Franjas de columnas | `HexEditorColumnBandBrush`, `HexEditorColumnBandForegroundBrush` |
| Cursor sobre byte | `HexEditorHoverBackgroundBrush`, `HexEditorHoverStrokeBrush` |
| Métricas | `HexEditorFontFamily`, `HexEditorFontSize`, `HexEditorPadding` |

Un host también puede establecer pinceles de selección por control o en un estilo de WinUI. Establece `InactiveSelectionBorderBrush` para personalizar el contorno. Los establecedores existentes de `InactiveSelectionBackground` aportan su color de reserva. Usa una fuente monoespaciada para alinear las columnas. Combina los colores de primer plano y fondo de selección en todos los temas compatibles.

```xml
<Style x:Key="FileEditorStyle" BasedOn="{StaticResource DefaultHexEditorStyle}" TargetType="hex:HexEditor">
    <Setter Property="SelectionBackground" Value="{ThemeResource FileSelectionBackgroundBrush}" />
    <Setter Property="SelectionForeground" Value="{ThemeResource FileSelectionForegroundBrush}" />
</Style>
```

## Teclado y automatización

Las flechas mueven el cursor. Mayús extiende la selección. Al escribir se edita el byte en el extremo móvil de la selección. Inicio y Fin se mueven dentro de una fila, Ctrl+Inicio y Ctrl+Fin lo hacen por todo el documento, y Ctrl+G acepta un desplazamiento hexadecimal. Escribir al final anexa datos. Suprimir elimina los bytes resaltados. Ctrl+C copia la columna activa. Ctrl+V inserta antes del byte actual o reemplaza un rango seleccionado explícitamente.

**Pegar sobrescribiendo** (Ctrl+Mayús+V) escribe desde el primer byte seleccionado y conserva la longitud del documento. Un pegado más corto deja el resto de la selección intacto. Uno más largo continúa con los bytes siguientes. Si los bytes rebasaran el final, el pegado completo se rechaza. Ambos comandos de pegado interpretan el portapapeles en el panel activo. Los hosts pueden invocar cualquiera de ellos con `await Editor.PasteAsync()` o `await Editor.PasteAsync(overwrite: true)`.

El editor es una sola parada de tabulación. Su patrón Value de UI Automation lee o establece el byte del cursor como un valor hexadecimal de dos dígitos. `IsReadOnly` se aplica a ediciones por teclado, portapapeles y automatización. La barra de estado usa la fuente de interfaz de la aplicación e informa del panel de entrada, el desplazamiento, el byte y la longitud de la selección. Establece `ShowStatusBar="False"` para dar ese espacio a las filas de datos. UI Automation sigue exponiendo el estado del elemento y anuncia los cambios mientras el editor tiene el foco.

Los hosts que acepten formatos de portapapeles adicionales pueden establecer `PrepareHexPasteAsync`. Recibe el texto del portapapeles para cualquiera de los dos comandos de pegado hexadecimal y devuelve el texto aceptado, o `null` para cancelar. El control aplica el resultado solo si el documento original y el destino del pegado siguen siendo los actuales. Para descodificar un formato personalizado, establece `ReadCustomHexPaste`. El lector valida toda la cadena y devuelve su número de bytes, o -1 si la entrada no es válida. El editor entrega primero un destino vacío para medir el pegado y después un intervalo dimensionado para los bytes que quepan.

**Ir al desplazamiento** se abre desde el menú contextual, con **Ctrl+G** o mediante `await Editor.GoToOffsetAsync()`. Escribe una dirección hexadecimal y haz clic en **Ir** o pulsa Intro. El botón de cerrar y Escape descartan la entrada y restauran el foco. Para usar un diálogo del host, asigna una devolución de llamada que reciba el desplazamiento actual y el máximo inclusivo y devuelva el destino, o `null` para cancelar.

```csharp
Editor.OffsetPromptAsync = (current, maximum) => ShowAddressDialogAsync(current, maximum);
```

## Comprobación independiente

Compila `tests/HexEditor.Sample/HexEditor.Sample.csproj` para x64 o ARM64. Inicia el ejecutable con la ruta de un archivo para abrir un borrador. Cambia los modos de edición o alterna las franjas de columnas en la barra de herramientas del ejemplo. Agrega `--self-test <report-file>` para comprobar el diseño, la navegación, los modos de edición, el proveedor de UI Automation y los temas del host.
