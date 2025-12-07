using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SequorFrontend
{
    internal class Generic
    {
        public static void ShowErrorBox(string message, string? title = "Erro!")
        {
            MessageBox.Show(
                message,
                title,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        public static void ShowSuccessBox(string message, string? title = "Sucesso!")
        {
            MessageBox.Show(
                message,
                title,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
