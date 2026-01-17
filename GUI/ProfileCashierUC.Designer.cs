namespace QuanLyCafe.GUI
{
    partial class ProfileCashierUC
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.D = new System.Windows.Forms.Label();
            this.btn_Import = new System.Windows.Forms.Button();
            this.btn_updateIn4 = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.profile_imgView = new System.Windows.Forms.PictureBox();
            this.btn_changePass = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.profile_fullname = new System.Windows.Forms.TextBox();
            this.profile_pass = new System.Windows.Forms.TextBox();
            this.profile_email = new System.Windows.Forms.TextBox();
            this.BirthDay = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.profile_username = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel4.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.profile_imgView)).BeginInit();
            this.SuspendLayout();
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.Controls.Add(this.panel2);
            this.panel4.Controls.Add(this.btn_Import);
            this.panel4.Controls.Add(this.btn_updateIn4);
            this.panel4.Controls.Add(this.panel3);
            this.panel4.Controls.Add(this.btn_changePass);
            this.panel4.Controls.Add(this.dateTimePicker1);
            this.panel4.Controls.Add(this.profile_fullname);
            this.panel4.Controls.Add(this.profile_pass);
            this.panel4.Controls.Add(this.profile_email);
            this.panel4.Controls.Add(this.BirthDay);
            this.panel4.Controls.Add(this.label1);
            this.panel4.Controls.Add(this.label7);
            this.panel4.Controls.Add(this.label6);
            this.panel4.Controls.Add(this.profile_username);
            this.panel4.Controls.Add(this.label2);
            this.panel4.Location = new System.Drawing.Point(24, 15);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(840, 522);
            this.panel4.TabIndex = 19;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.panel2.Controls.Add(this.D);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(840, 64);
            this.panel2.TabIndex = 54;
            // 
            // D
            // 
            this.D.AutoSize = true;
            this.D.BackColor = System.Drawing.Color.Transparent;
            this.D.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.D.ForeColor = System.Drawing.Color.Transparent;
            this.D.Location = new System.Drawing.Point(60, 12);
            this.D.Name = "D";
            this.D.Size = new System.Drawing.Size(251, 39);
            this.D.TabIndex = 34;
            this.D.Text = "Profile Settings";
            // 
            // btn_Import
            // 
            this.btn_Import.AutoSize = true;
            this.btn_Import.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.btn_Import.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Import.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Import.ForeColor = System.Drawing.Color.White;
            this.btn_Import.Location = new System.Drawing.Point(85, 280);
            this.btn_Import.Name = "btn_Import";
            this.btn_Import.Size = new System.Drawing.Size(111, 41);
            this.btn_Import.TabIndex = 37;
            this.btn_Import.Text = "Import";
            this.btn_Import.UseVisualStyleBackColor = false;
            this.btn_Import.Click += new System.EventHandler(this.btn_Import_Click);
            // 
            // btn_updateIn4
            // 
            this.btn_updateIn4.AutoSize = true;
            this.btn_updateIn4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.btn_updateIn4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_updateIn4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_updateIn4.ForeColor = System.Drawing.Color.White;
            this.btn_updateIn4.Location = new System.Drawing.Point(467, 450);
            this.btn_updateIn4.Name = "btn_updateIn4";
            this.btn_updateIn4.Size = new System.Drawing.Size(228, 41);
            this.btn_updateIn4.TabIndex = 53;
            this.btn_updateIn4.Text = "Update Information";
            this.btn_updateIn4.UseVisualStyleBackColor = false;
            this.btn_updateIn4.Click += new System.EventHandler(this.btn_updateIn4_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Silver;
            this.panel3.Controls.Add(this.profile_imgView);
            this.panel3.Location = new System.Drawing.Point(67, 110);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(150, 150);
            this.panel3.TabIndex = 36;
            // 
            // profile_imgView
            // 
            this.profile_imgView.Location = new System.Drawing.Point(0, 0);
            this.profile_imgView.Name = "profile_imgView";
            this.profile_imgView.Size = new System.Drawing.Size(150, 150);
            this.profile_imgView.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.profile_imgView.TabIndex = 0;
            this.profile_imgView.TabStop = false;
            // 
            // btn_changePass
            // 
            this.btn_changePass.AutoSize = true;
            this.btn_changePass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.btn_changePass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_changePass.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_changePass.ForeColor = System.Drawing.Color.White;
            this.btn_changePass.Location = new System.Drawing.Point(187, 450);
            this.btn_changePass.Name = "btn_changePass";
            this.btn_changePass.Size = new System.Drawing.Size(222, 41);
            this.btn_changePass.TabIndex = 52;
            this.btn_changePass.Text = "Change Password";
            this.btn_changePass.UseVisualStyleBackColor = false;
            this.btn_changePass.Click += new System.EventHandler(this.btn_changePass_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CustomFormat = "";
            this.dateTimePicker1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker1.Location = new System.Drawing.Point(450, 301);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(256, 30);
            this.dateTimePicker1.TabIndex = 51;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // profile_fullname
            // 
            this.profile_fullname.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.profile_fullname.Location = new System.Drawing.Point(450, 253);
            this.profile_fullname.Name = "profile_fullname";
            this.profile_fullname.Size = new System.Drawing.Size(256, 30);
            this.profile_fullname.TabIndex = 46;
            // 
            // profile_pass
            // 
            this.profile_pass.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.profile_pass.Location = new System.Drawing.Point(450, 156);
            this.profile_pass.Name = "profile_pass";
            this.profile_pass.PasswordChar = '*';
            this.profile_pass.Size = new System.Drawing.Size(256, 30);
            this.profile_pass.TabIndex = 47;
            // 
            // profile_email
            // 
            this.profile_email.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.profile_email.Location = new System.Drawing.Point(450, 204);
            this.profile_email.Name = "profile_email";
            this.profile_email.Size = new System.Drawing.Size(256, 30);
            this.profile_email.TabIndex = 47;
            // 
            // BirthDay
            // 
            this.BirthDay.AutoSize = true;
            this.BirthDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BirthDay.Location = new System.Drawing.Point(360, 307);
            this.BirthDay.Name = "BirthDay";
            this.BirthDay.Size = new System.Drawing.Size(84, 24);
            this.BirthDay.TabIndex = 40;
            this.BirthDay.Text = "BirthDay:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(347, 160);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 24);
            this.label1.TabIndex = 42;
            this.label1.Text = "Password:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(347, 257);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 24);
            this.label7.TabIndex = 41;
            this.label7.Text = "FullName:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(382, 208);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(62, 24);
            this.label6.TabIndex = 42;
            this.label6.Text = "Email:";
            // 
            // profile_username
            // 
            this.profile_username.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.profile_username.Location = new System.Drawing.Point(450, 108);
            this.profile_username.Name = "profile_username";
            this.profile_username.Size = new System.Drawing.Size(256, 30);
            this.profile_username.TabIndex = 39;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(342, 112);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 24);
            this.label2.TabIndex = 38;
            this.label2.Text = "Username:";
            // 
            // ProfileCashierUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel4);
            this.Name = "ProfileCashierUC";
            this.Size = new System.Drawing.Size(892, 540);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.profile_imgView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label D;
        private System.Windows.Forms.Button btn_Import;
        private System.Windows.Forms.Button btn_updateIn4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox profile_imgView;
        private System.Windows.Forms.Button btn_changePass;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.TextBox profile_fullname;
        private System.Windows.Forms.TextBox profile_email;
        private System.Windows.Forms.Label BirthDay;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox profile_pass;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox profile_username;
        private System.Windows.Forms.Label label2;
    }
}
