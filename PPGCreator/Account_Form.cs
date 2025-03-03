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
    public partial class Account_Form : Form
    {
        public string nickname = "";
        public string steamid = "";
        public Account_Form()
        {
            InitializeComponent();
            PPGCreator.Base.SetFormBorderMoveble(this);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PPGCreator.MAIN.Account_MAIN.Test();
        }

        private void textBox_nickname_TextChanged(object sender, EventArgs e)
        {
            TextBox textbox = (TextBox)sender;
            nickname = textbox.Text;
        }

        private void textBox_steamid_TextChanged(object sender, EventArgs e)
        {
            TextBox textbox = (TextBox)sender;
            steamid = textbox.Text;
        }
    }
}
