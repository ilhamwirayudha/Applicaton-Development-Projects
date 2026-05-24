using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TakeHomeW08
{
    internal static class Program
    {
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Form1 form1 = new Form1(null);

            Form2 form2 = new Form2(form1.dt, form1.tbsubtotal(), form1.tbtotal());

            Application.Run(form1);
        }
    }
}
