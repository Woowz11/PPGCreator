using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PPGCreator.FFButtons
{
    internal class FormFirstButtons
    {
        static public About_Form about_form;

        static public void CloseForms()
        {
            for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
            {
                Console.WriteLine(Application.OpenForms[i].Name);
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

        static public void CreateModification()
        {
            Console.WriteLine("create mod");
            CloseForms();
        }

        static public void OpenModification()
        {
            Console.WriteLine("open mod");
            CloseForms();
        }

        static public void Account()
        {
            Console.WriteLine("account");
            CloseForms();
        }

        static public void Settings()
        {
            Console.WriteLine("settings");
            CloseForms();
        }

        static public void About()
        {
            Console.WriteLine("about");
            CloseForms();
            about_form = new About_Form();
            about_form.Show();
        }
    }
}
