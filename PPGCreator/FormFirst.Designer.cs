namespace PPGCreator
{
    partial class FormFirst
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.button_createmod = new System.Windows.Forms.Button();
            this.button_openmod = new System.Windows.Forms.Button();
            this.button_account = new System.Windows.Forms.Button();
            this.button_settings = new System.Windows.Forms.Button();
            this.button_about = new System.Windows.Forms.Button();
            this.program_title = new System.Windows.Forms.Label();
            this.program_creator = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button_createmod
            // 
            this.button_createmod.Location = new System.Drawing.Point(43, 173);
            this.button_createmod.Name = "button_createmod";
            this.button_createmod.Size = new System.Drawing.Size(178, 42);
            this.button_createmod.TabIndex = 0;
            this.button_createmod.Text = "Create Modification";
            this.button_createmod.UseVisualStyleBackColor = true;
            this.button_createmod.Click += new System.EventHandler(this.button_createmod_Click);
            // 
            // button_openmod
            // 
            this.button_openmod.Location = new System.Drawing.Point(43, 221);
            this.button_openmod.Name = "button_openmod";
            this.button_openmod.Size = new System.Drawing.Size(178, 42);
            this.button_openmod.TabIndex = 1;
            this.button_openmod.Text = "Open Modification";
            this.button_openmod.UseVisualStyleBackColor = true;
            this.button_openmod.Click += new System.EventHandler(this.button_openmod_Click);
            // 
            // button_account
            // 
            this.button_account.Location = new System.Drawing.Point(43, 269);
            this.button_account.Name = "button_account";
            this.button_account.Size = new System.Drawing.Size(178, 42);
            this.button_account.TabIndex = 2;
            this.button_account.Text = "Account";
            this.button_account.UseVisualStyleBackColor = true;
            this.button_account.Click += new System.EventHandler(this.button_account_Click);
            // 
            // button_settings
            // 
            this.button_settings.Location = new System.Drawing.Point(43, 317);
            this.button_settings.Name = "button_settings";
            this.button_settings.Size = new System.Drawing.Size(178, 42);
            this.button_settings.TabIndex = 3;
            this.button_settings.Text = "Settings";
            this.button_settings.UseVisualStyleBackColor = true;
            this.button_settings.Click += new System.EventHandler(this.button_settings_Click);
            // 
            // button_about
            // 
            this.button_about.Location = new System.Drawing.Point(43, 365);
            this.button_about.Name = "button_about";
            this.button_about.Size = new System.Drawing.Size(178, 42);
            this.button_about.TabIndex = 4;
            this.button_about.Text = "About";
            this.button_about.UseVisualStyleBackColor = true;
            this.button_about.Click += new System.EventHandler(this.button_about_Click);
            // 
            // program_title
            // 
            this.program_title.AutoSize = true;
            this.program_title.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.program_title.Location = new System.Drawing.Point(50, 60);
            this.program_title.Name = "program_title";
            this.program_title.Size = new System.Drawing.Size(162, 31);
            this.program_title.TabIndex = 5;
            this.program_title.Text = "PPGCreator";
            this.program_title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // program_creator
            // 
            this.program_creator.AutoSize = true;
            this.program_creator.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.program_creator.Location = new System.Drawing.Point(84, 489);
            this.program_creator.Name = "program_creator";
            this.program_creator.Size = new System.Drawing.Size(89, 17);
            this.program_creator.TabIndex = 6;
            this.program_creator.Text = "By Woowz11";
            this.program_creator.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(66, 461);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(146, 17);
            this.label1.TabIndex = 7;
            this.label1.Text = "Game Version: 1.27.3";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormFirst
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(266, 515);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.program_creator);
            this.Controls.Add(this.program_title);
            this.Controls.Add(this.button_about);
            this.Controls.Add(this.button_settings);
            this.Controls.Add(this.button_account);
            this.Controls.Add(this.button_openmod);
            this.Controls.Add(this.button_createmod);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormFirst";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PPGCreator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_createmod;
        private System.Windows.Forms.Button button_openmod;
        private System.Windows.Forms.Button button_account;
        private System.Windows.Forms.Button button_settings;
        private System.Windows.Forms.Button button_about;
        private System.Windows.Forms.Label program_title;
        private System.Windows.Forms.Label program_creator;
        private System.Windows.Forms.Label label1;
    }
}

