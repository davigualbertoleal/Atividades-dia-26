using System;
using System.Windows.Forms;
using MiniSistemaCadastro.UI; // Isso aqui é vital para ele achar sua pasta UI

namespace MiniSistemaCadastro
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            // Aqui ele tenta abrir o Form1 que está dentro da sua pasta UI
            Application.Run(new Form1());
        }
    }
}