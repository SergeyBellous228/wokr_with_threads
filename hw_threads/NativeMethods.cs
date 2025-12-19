using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace hw_threads
{
    public class NativeMethods
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]

        internal static extern int MessageBox(IntPtr hwnd, string text, string caption, uint type);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]

        public static extern IntPtr SendMessage(IntPtr hwnd, uint Msg, IntPtr wParam, string lParam);
    }
}
