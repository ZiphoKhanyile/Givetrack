using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GiveTrack.Controls
{
    /// <summary>
    /// TextBox.PlaceholderText isn't available until .NET Framework 4.8 — this project targets
    /// 4.7.2, so placeholder text is set via the native Win32 "cue banner" message instead.
    /// This never touches the control's real Text property, so it's safe to use alongside
    /// TextChanged handlers (e.g. live search filters) without extra guard logic.
    /// </summary>
    internal static class TextBoxExtensions
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);

        public static void SetPlaceholder(this TextBox textBox, string placeholder)
        {
            if (textBox.IsHandleCreated)
                SendMessage(textBox.Handle, EM_SETCUEBANNER, 0, placeholder);
            else
                textBox.HandleCreated += (s, e) => SendMessage(textBox.Handle, EM_SETCUEBANNER, 0, placeholder);
        }
    }
}
