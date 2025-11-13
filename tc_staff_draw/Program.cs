using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tc_staff_draw
{
    internal static class Program
    {
        /// <summary>
        /// アプリケーションのメイン エントリ ポイントです。
        /// </summary>
        [STAThread]
        static void Main()
        {

            DigitalStaff form = new DigitalStaff();
            form.LoadStaff("1019A");
            form.ShowDialog();

        }
    }
}
