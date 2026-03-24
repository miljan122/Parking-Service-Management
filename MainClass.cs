using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParkingProba
{
    internal class MainClass
    {
        public static void BlurBackground(Form Model)
        {
            using (Form b = new Form())
            {
                b.StartPosition = FormStartPosition.Manual;
                b.FormBorderStyle = FormBorderStyle.None;
                b.Opacity = 0.5d;
                b.BackColor = Color.Black;

                // popuni ceo ekran
                b.Bounds = Screen.PrimaryScreen.Bounds;

                b.ShowInTaskbar = false;
                b.TopMost = true; // da bude iznad ostalih prozora
                b.Show();

                Model.Owner = b;
                Model.StartPosition = FormStartPosition.CenterScreen; // opcionalno
                Model.ShowDialog(b);
            }
        }
    }
}
