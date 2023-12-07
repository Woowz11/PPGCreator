using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PPGCreator.FFButtons
{
    internal class FormFirstButtons
    {
        static public void CloseForms()
        {
            for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
            {
                if (Application.OpenForms[i].Name == "FormFirst")
                {
                    Application.OpenForms[i].Hide();
                }
                else
                {
                    Application.OpenForms[i].Close();
                }
            }
        }

        static public void ApplyEveryForm(Form form)
        {
            form.Show();
            int x = Cursor.Position.X; int y = Cursor.Position.Y;
            int x_ = form.Size.Width; int y_ = form.Size.Height;
            form.Location = new Point(x - (int)Math.Round((double)(x_ / 2)), y - (int)Math.Round((double)(y_ / 2)));
            form.BringToFront();
        }

        static public void ReturnToMainMenu(object sender, FormClosedEventArgs e)
        {
            foreach (Form form in Application.OpenForms)
            {
                if (form.Name == "FormFirst")
                {
                    form.Show();
                    break;
                }
            }
        }

        static public void CreateModification()
        {
            CloseForms();
        }

        static public void OpenModification()
        {
            CloseForms();
        }

        static public void Account()
        {
            CloseForms();
            var form = new Account_Form();
            form.FormClosed += new FormClosedEventHandler(ReturnToMainMenu);
            ApplyEveryForm(form);
        }

        static public void Settings()
        {
            CloseForms();
        }

        static public void About()
        {
            CloseForms();
            var form = new About_Form();
            form.FormClosed += new FormClosedEventHandler(ReturnToMainMenu);
            ApplyEveryForm(form);
        }
    }
}
