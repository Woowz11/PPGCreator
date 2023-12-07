using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PPGCreator
{
    public partial class FormFirst : Form
    {
        public FormFirst()
        {
            InitializeComponent();
        }
        private void button_about_Click(object sender, EventArgs e)
        {
            PPGCreator.FFButtons.FormFirstButtons.About();
        }

        private void button_settings_Click(object sender, EventArgs e)
        {
            PPGCreator.FFButtons.FormFirstButtons.Settings();
        }

        private void button_account_Click(object sender, EventArgs e)
        {
            PPGCreator.FFButtons.FormFirstButtons.Account();
        }

        private void button_openmod_Click(object sender, EventArgs e)
        {
            PPGCreator.FFButtons.FormFirstButtons.OpenModification();
        }

        private void button_createmod_Click(object sender, EventArgs e)
        {
            PPGCreator.FFButtons.FormFirstButtons.CreateModification();
        }
    }
}
