using System;
using System.Windows.Forms;
using Persistencia; 

namespace SegundoProjeto
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            
            using (var context = new EFContext())
            {
                
                context.Database.EnsureCreated();
            }

            Application.Run(new DisciplinaForm());
        }
    }
}