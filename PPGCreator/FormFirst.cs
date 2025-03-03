using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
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
            Start();
        }

        public async void Start()
        {
            await Task.Delay(10);
            int x = Cursor.Position.X; int y = Cursor.Position.Y;
            int x_ = this.Size.Width; int y_ = this.Size.Height;
            this.Location = new Point(x-(int)Math.Round((double)(x_/2)),y-(int)Math.Round((double)(y_/2)));
            this.BringToFront();
            PPGCreator.Base.SetFormBorderMoveble(this);

            Version version = Assembly.GetExecutingAssembly().GetName().Version;
            this.Text = this.Text + " (" + version.Major + "." + version.Minor + "." + version.Build + ")";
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
