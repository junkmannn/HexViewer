using System;
using System.Runtime.InteropServices;

namespace HexViewerNS
{

internal static class Win32
{
    [DllImport("user32.dll")]
    public static extern bool CreateCaret(IntPtr hWnd, IntPtr hBitmap, int nWidth, int nHeight);

    [DllImport("user32.dll")]
    public static extern bool DestroyCaret();

    [DllImport("user32.dll")]
    public static extern bool ShowCaret(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern bool HideCaret(IntPtr hWnd);

	[DllImport("user32.dll")]
	public static extern bool SetCaretPos(int X, int Y);
}

}
