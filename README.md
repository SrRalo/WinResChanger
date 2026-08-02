# CambiarResolucion

Mini app de Windows para cambiar la resolución de pantalla al instante con un clic, sin abrir Configuración.

![Estado](https://img.shields.io/badge/Windows-WinForms-blue)

## Qué hace

Un `.exe` con una ventana de 2 botones:

- **1440x900 @80Hz**
- **1920x1080 @80Hz (principal)**

Al hacer clic, cambia la resolución al instante usando la API nativa de Windows (`ChangeDisplaySettings`), sin tocar la app de Configuración.

## Requisitos

- Windows 10/11 (o cualquier Windows con .NET Framework 4.0+)
- No requiere instalación ni permisos de administrador

## Uso

1. Copia `CambiarResolucion.exe` donde quieras (es portable).
2. Ejecútalo y haz clic en el botón de la resolución deseada.

## Compilar desde el código fuente

Con el compilador que trae Windows (.NET Framework):

```
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /out:CambiarResolucion.exe /reference:System.Windows.Forms.dll CambiarResolucion.cs
```

### Verificar modos soportados

El archivo `enummode.cs` lista todas las resoluciones/Hz que acepta el monitor:

```
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /out:enummode.exe enummode.cs
enummode.exe
```

Si un modo da "No se pudo aplicar", el monitor no lo soporta: ajusta el Hz (por ejemplo 60) en `CambiarResolucion.cs` y recompila.

## Editar resoluciones de los botones

En `CambiarResolucion.cs`, por cada botón hay 2 líneas:

- Texto del botón: `Text = "1440x900 @80Hz"`
- Valores: `DisplayHelper.SetResolution(1440, 900, 32, 80)` → `(ancho, alto, bits, Hz)`

Recompila y sustituye el `.exe`.

## Cómo funciona

Usa P/Invoke a `user32.dll` (`ChangeDisplaySettings` / `EnumDisplaySettings`), nativo de Windows. No automatiza clics en Configuración, por lo que es rápido, silencioso y confiable entre versiones e idiomas de Windows.

## Archivos

| Archivo | Descripción |
| --- | --- |
| `CambiarResolucion.cs` | Código fuente de la app (WinForms + P/Invoke) |
| `enummode.cs` | Utilidad para listar modos de video soportados |
| `plan-cambio-resolucion.md` | Plan y justificación técnica original |

## Autor

Proyecto personal de utilidad para cambiar la resolución de pantalla rápidamente.
