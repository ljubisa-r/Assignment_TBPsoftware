using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace Assignment.Tests.UI.Infrastructure
{
    /// <summary>
    /// Slika sadržaja prozora preko <c>PrintWindow</c>: prozor iscrtava sam sebe u bitmapu, pa slika ne zavisi
    /// od toga da li ga neki drugi prozor prekriva (snimak ekrana bi u tom slučaju sadržao tuđi prozor).
    /// </summary>
    internal static class WindowCapture
    {
        // Iscrtava i sadržaj koji koristi DirectX (WPF), ne samo GDI.
        private const uint PwRenderFullContent = 0x2;

        /// <summary>Vraća sliku prozora i njegov položaj na ekranu (fizički pikseli).</summary>
        public static Bitmap Capture(IntPtr windowHandle, out Rectangle windowBounds)
        {
            if (!GetWindowRect(windowHandle, out NativeRect rect))
            {
                throw new InvalidOperationException("GetWindowRect nije uspeo.");
            }

            windowBounds = Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, rect.Bottom);
            var bitmap = new Bitmap(windowBounds.Width, windowBounds.Height);
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                IntPtr hdc = graphics.GetHdc();
                try
                {
                    if (!PrintWindow(windowHandle, hdc, PwRenderFullContent))
                    {
                        throw new InvalidOperationException("PrintWindow nije uspeo.");
                    }
                }
                finally
                {
                    graphics.ReleaseHdc(hdc);
                }
            }

            return bitmap;
        }

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool PrintWindow(IntPtr hwnd, IntPtr hdcBlt, uint flags);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetWindowRect(IntPtr hwnd, out NativeRect rect);

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRect
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }
    }
}
