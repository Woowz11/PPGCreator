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
        public Account_Form()
        {
            InitializeComponent();
            PPGCreator.Base.SetFormBorderMoveble(this);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PPGCreator.MAIN.Account_MAIN.Test();
        }
    }
}
