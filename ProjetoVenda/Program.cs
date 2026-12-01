using ProjetoVenda.view;
using ProjetoVenda.controle;
using QuestPDF.Infrastructure;
using ProjetoVenda.controller;
using ProjetoVenda.model;
using ProjetoVenda.formulario;
namespace ProjetoVenda
{
    internal static class Program
    {

        [STAThread]
        static void Main()
        {
            QuestPDF.Settings.License = LicenseType.Community;
            ApplicationConfiguration.Initialize();
            //Application.Run(new frmRelatorio());
            //Application.Run(new frmVenda());

            while (true)
            {
                using (frmLogin login = new frmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                    {
                        break;
                    }
                }
                using frmPrincipal principal = new frmPrincipal();
                {

                    Application.Run(principal);
                    if (principal.DialogResult != DialogResult.Retry)
                    {
                        break;
                    }
                }

            }

        }
    }
    
}
    
