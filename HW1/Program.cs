using System;
using System.Runtime.InteropServices;

class Program
{
    // Импорт функции из dll
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    public static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);
    static void Main()
    {
        // Вызов с текстом
        MessageBox(IntPtr.Zero, "это P/Invoke!", "чёта", 0);
    }
}
