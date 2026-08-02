# Plan: Ejecutable para cambiar resolución de pantalla en Windows

## Por qué NO conviene automatizar clics en el menú de Configuración

Simular clics a través de Configuración → Sistema → Pantalla → Pantalla avanzada → "Mostrar propiedades del adaptador" → "Mostrar todos los modos" es **muy frágil**:

- Cambia entre versiones de Windows 11 (builds distintas mueven o renombran opciones).
- Depende del idioma del sistema (los textos "Mostrar todos los modos" no existen si el sistema está en inglés).
- Depende de animaciones/tiempos de carga de la ventana (UI Automation puede fallar por timing).
- Requiere simular teclado/ratón (frágil, lento, visible en pantalla).

**La alternativa correcta**: usar directamente la API de Windows para cambiar la resolución (`ChangeDisplaySettingsEx`), sin tocar ninguna ventana. Es instantáneo, silencioso y 100% confiable. Este es el enfoque que le debes indicar a tu agente.

---

## Objetivo final

Un `.exe` en el escritorio con una pequeña ventana con **2 botones**:
- **Modo 1**: 1440x900, 32 bits, 80Hz
- **Modo 2 (principal)**: 1920x1080, 32 bits, 80Hz

Al hacer clic, cambia la resolución al instante (sin abrir Configuración).

---

## Plan paso a paso para el agente

### Paso 1 — Verificar que el modo 80Hz existe en ambas resoluciones
Antes de programar nada, el agente debe confirmar que el monitor soporta realmente 1440x900@80Hz y 1920x1080@80Hz (no todos los monitores lo hacen). Esto se puede listar con `EnumDisplaySettings` en un script rápido de prueba, o revisando en el propio Configuración avanzada de pantalla qué modos aparecen.

### Paso 2 — Crear el código fuente en C#
Usar P/Invoke a `user32.dll` (`ChangeDisplaySettingsEx` y `EnumDisplaySettings`), que es nativo de Windows, no requiere instalar nada extra.

Guardar como `CambiarResolucion.cs`:

```csharp
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

class DisplayHelper
{
    [DllImport("user32.dll")]
    static extern int EnumDisplaySettings(string deviceName, int modeNum, ref DEVMODE devMode);

    [DllImport("user32.dll")]
    static extern int ChangeDisplaySettings(ref DEVMODE devMode, int flags);

    const int ENUM_CURRENT_SETTINGS = -1;
    const int DM_PELSWIDTH = 0x80000;
    const int DM_PELSHEIGHT = 0x100000;
    const int DM_BITSPERPEL = 0x40000;
    const int DM_DISPLAYFREQUENCY = 0x400000;

    [StructLayout(LayoutKind.Sequential)]
    public struct DEVMODE
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string dmDeviceName;
        public short dmSpecVersion, dmDriverVersion, dmSize, dmDriverExtra;
        public int dmFields;
        public int dmPositionX, dmPositionY;
        public int dmDisplayOrientation, dmDisplayFixedOutput;
        public short dmColor, dmDuplex, dmYResolution, dmTTOption, dmCollate;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string dmFormName;
        public short dmLogPixels;
        public int dmBitsPerPel, dmPelsWidth, dmPelsHeight, dmDisplayFlags,
                    dmDisplayFrequency, dmICMMethod, dmICMIntent, dmMediaType,
                    dmDitherType, dmReserved1, dmReserved2, dmPanningWidth, dmPanningHeight;
    }

    public static bool SetResolution(int width, int height, int bpp, int hz)
    {
        DEVMODE dm = new DEVMODE();
        dm.dmDeviceName = new string(new char[32]);
        dm.dmFormName = new string(new char[32]);
        dm.dmSize = (short)Marshal.SizeOf(dm);

        dm.dmPelsWidth = width;
        dm.dmPelsHeight = height;
        dm.dmBitsPerPel = bpp;
        dm.dmDisplayFrequency = hz;
        dm.dmFields = DM_PELSWIDTH | DM_PELSHEIGHT | DM_BITSPERPEL | DM_DISPLAYFREQUENCY;

        int result = ChangeDisplaySettings(ref dm, 0);
        return result == 0; // 0 = DISP_CHANGE_SUCCESSFUL
    }
}

public class MainForm : Form
{
    public MainForm()
    {
        this.Text = "Cambiar resolución";
        this.Width = 260;
        this.Height = 140;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;

        Button btn1 = new Button() { Text = "1440x900 @80Hz", Left = 20, Top = 20, Width = 200 };
        btn1.Click += (s, e) =>
        {
            bool ok = DisplayHelper.SetResolution(1440, 900, 32, 80);
            MessageBox.Show(ok ? "Resolución aplicada." : "No se pudo aplicar (modo no soportado).");
        };

        Button btn2 = new Button() { Text = "1920x1080 @80Hz (principal)", Left = 20, Top = 60, Width = 200 };
        btn2.Click += (s, e) =>
        {
            bool ok = DisplayHelper.SetResolution(1920, 1080, 32, 80);
            MessageBox.Show(ok ? "Resolución aplicada." : "No se pudo aplicar (modo no soportado).");
        };

        this.Controls.Add(btn1);
        this.Controls.Add(btn2);
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new MainForm());
    }
}
```

### Paso 3 — Compilar el .exe (sin instalar nada, usando el compilador que ya trae Windows)

El agente debe ejecutar esto en `cmd` o PowerShell:

```
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /out:CambiarResolucion.exe /reference:System.Windows.Forms.dll CambiarResolucion.cs
```

(Si esa ruta no existe en el sistema, usar `where csc.exe` para localizar el compilador correcto, o usar `dotnet build` si el usuario ya tiene .NET SDK instalado — el agente debe probar cuál está disponible.)

### Paso 4 — Mover el ejecutable al escritorio

```
move CambiarResolucion.exe %USERPROFILE%\Desktop\CambiarResolucion.exe
```

### Paso 5 — Prueba funcional
El agente debe:
1. Ejecutar el .exe.
2. Hacer clic en cada botón y confirmar que la pantalla cambia de resolución sin abrir Configuración.
3. Confirmar que ambos modos (1440x900@80Hz y 1920x1080@80Hz) son aceptados por el driver (si `ChangeDisplaySettings` devuelve error, ese modo específico no está soportado por el monitor/driver y habrá que ajustar el Hz, por ejemplo probar 75 o 60).

### Paso 6 (opcional) — Icono personalizado
Si se quiere un ícono propio, agregar `/win32icon:icono.ico` al comando de compilación del Paso 3.

---

## Resumen para pegar directamente a tu agente de terminal

> Crea un archivo `CambiarResolucion.cs` con el código C# de arriba (WinForms + P/Invoke a `ChangeDisplaySettings` de user32.dll), dos botones: uno para 1440x900x32bpp@80Hz y otro para 1920x1080x32bpp@80Hz. Compílalo con `csc.exe /target:winexe /out:CambiarResolucion.exe /reference:System.Windows.Forms.dll CambiarResolucion.cs`, muévelo al escritorio del usuario, y pruébalo haciendo clic en ambos botones para confirmar que la resolución cambia correctamente sin abrir la app de Configuración.
