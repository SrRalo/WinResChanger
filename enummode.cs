using System;
using System.Runtime.InteropServices;

class EnumModes
{
    [DllImport("user32.dll")]
    static extern int EnumDisplaySettings(string deviceName, int modeNum, ref DEVMODE devMode);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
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

    [STAThread]
    static void Main()
    {
        for (int i = 0; ; i++)
        {
            DEVMODE dm = new DEVMODE();
            dm.dmSize = (short)Marshal.SizeOf(dm);
            if (EnumDisplaySettings(null, i, ref dm) == 0) break;
            if (dm.dmBitsPerPel == 32 && (dm.dmPelsWidth == 1440 || dm.dmPelsWidth == 1920))
            {
                Console.WriteLine("{0}x{1} @{2}Hz bpp={3}",
                    dm.dmPelsWidth, dm.dmPelsHeight, dm.dmDisplayFrequency, dm.dmBitsPerPel);
            }
        }
    }
}
