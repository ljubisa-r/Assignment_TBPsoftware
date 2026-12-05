using System.Runtime.InteropServices;

namespace Assignment.Tests.UI.Infrastructure
{
    /// <summary>
    /// Test proces mora biti DPI-aware. Inače, kad je skaliranje ekrana veće od 100%, koordinate iz UI Automation-a
    /// (fizički pikseli) i snimak ekrana (logički pikseli) se ne poklapaju, pa snimak elementa pokazuje pogrešan deo ekrana.
    /// </summary>
    internal static class DpiAwareness
    {
        private static bool _isSet;

        public static void EnsureProcessIsDpiAware()
        {
            if (_isSet)
            {
                return;
            }

            SetProcessDPIAware();
            _isSet = true;
        }

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetProcessDPIAware();
    }
}
