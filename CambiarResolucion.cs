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
