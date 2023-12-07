using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PPGCreator
{
    internal class Base
    {
        static private bool mouseDown;
        static private Point lastLocation;

        static public void SetFormBorderMoveble(Form form)
        {
            form.MouseUp += new MouseEventHandler((object sender, MouseEventArgs e) => { mouseDown = false; });
            form.MouseDown += new MouseEventHandler((object sender, MouseEventArgs e) => { mouseDown = true; lastLocation = e.Location; });
            form.MouseMove += new MouseEventHandler((object sender, MouseEventArgs e) =>
            {
                if (mouseDown)
                {
                    form.Location = new Point(
                        (form.Location.X - lastLocation.X) + e.X, (form.Location.Y - lastLocation.Y) + e.Y);

                    form.Update();
                }
            });
        }
    }
}
