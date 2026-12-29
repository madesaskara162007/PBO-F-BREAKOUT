using System;
using System.Windows.Forms;

namespace PemecahBalok;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormPermainan());
    }
}
