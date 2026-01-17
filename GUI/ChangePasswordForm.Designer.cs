namespace QuanLyCafe
{
    partial class ChangePasswordForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.changPass_newPass = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.changPass_oldPass = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.changPass_confirmPass = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_savePass = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.D = new System.Windows.Forms.Label();
            this.btn_exitPass = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // changPass_newPass
            // 
            this.changPass_newPass.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.changPass_newPass.Location = new System.Drawing.Point(198, 163);
            this.changPass_newPass.Name = "changPass_newPass";
            this.changPass_newPass.PasswordChar = '*';
            this.changPass_newPass.Size = new System.Drawing.Size(256, 30);
            this.changPass_newPass.TabIndex = 52;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(36, 172);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(156, 22);
            this.label3.TabIndex = 51;
            this.label3.Text = " New Password:";
            // 
            // changPass_oldPass
            // 
            this.changPass_oldPass.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.changPass_oldPass.Location = new System.Drawing.Point(198, 115);
            this.changPass_oldPass.Name = "changPass_oldPass";
            this.changPass_oldPass.PasswordChar = '*';
            this.changPass_oldPass.Size = new System.Drawing.Size(256, 30);
            this.changPass_oldPass.TabIndex = 50;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(86, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 22);
            this.label2.TabIndex = 49;
            this.label2.Text = "Password:";
            // 
            // changPass_confirmPass
            // 
            this.changPass_confirmPass.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.changPass_confirmPass.Location = new System.Drawing.Point(198, 215);
            this.changPass_confirmPass.Name = "changPass_confirmPass";
            this.changPass_confirmPass.PasswordChar = '*';
            this.changPass_confirmPass.Size = new System.Drawing.Size(256, 30);
            this.changPass_confirmPass.TabIndex = 54;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(4, 224);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(188, 22);
            this.label1.TabIndex = 53;
            this.label1.Text = " Confirm Password:";
            // 
            // btn_savePass
            // 
            this.btn_savePass.AutoSize = true;
            this.btn_savePass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.btn_savePass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_savePass.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_savePass.ForeColor = System.Drawing.Color.White;
            this.btn_savePass.Location = new System.Drawing.Point(57, 330);
            this.btn_savePass.Name = "btn_savePass";
            this.btn_savePass.Size = new System.Drawing.Size(135, 34);
            this.btn_savePass.TabIndex = 55;
            this.btn_savePass.Text = "Save";
            this.btn_savePass.UseVisualStyleBackColor = false;
            this.btn_savePass.Click += new System.EventHandler(this.btn_savePass_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.panel2.Controls.Add(this.D);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(473, 64);
            this.panel2.TabIndex = 56;
            // 
            // D
            // 
            this.D.AutoSize = true;
            this.D.BackColor = System.Drawing.Color.Transparent;
            this.D.Font = new System.Drawing.Font("Arial Rounded MT Bold", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.D.ForeColor = System.Drawing.Color.Transparent;
            this.D.Location = new System.Drawing.Point(60, 12);
            this.D.Name = "D";
            this.D.Size = new System.Drawing.Size(333, 40);
            this.D.TabIndex = 34;
            this.D.Text = "Password Settings";
            // 
            // btn_exitPass
            // 
            this.btn_exitPass.AutoSize = true;
            this.btn_exitPass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.btn_exitPass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_exitPass.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_exitPass.ForeColor = System.Drawing.Color.White;
            this.btn_exitPass.Location = new System.Drawing.Point(272, 330);
            this.btn_exitPass.Name = "btn_exitPass";
            this.btn_exitPass.Size = new System.Drawing.Size(135, 34);
            this.btn_exitPass.TabIndex = 57;
            this.btn_exitPass.Text = "Exit";
            this.btn_exitPass.UseVisualStyleBackColor = false;
            this.btn_exitPass.Click += new System.EventHandler(this.btn_exitPass_Click);
            // 
            // ChangePasswordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(473, 427);
            this.Controls.Add(this.btn_exitPass);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btn_savePass);
            this.Controls.Add(this.changPass_confirmPass);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.changPass_newPass);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.changPass_oldPass);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ChangePasswordForm";
            this.Text = "ChangePasswordForm";
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox changPass_newPass;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox changPass_oldPass;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox changPass_confirmPass;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_savePass;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label D;
        private System.Windows.Forms.Button btn_exitPass;
    }
}