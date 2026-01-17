namespace QuanLyCafe
{
    partial class CashierMainForm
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
            this.cashierLogin_closeBtn = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.closeBtn = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cashierLogin_orderBtn = new System.Windows.Forms.Button();
            this.cashierLogin_customersBtn = new System.Windows.Forms.Button();
            this.cashierLogin_profileBtn = new System.Windows.Forms.Button();
            this.cashier_logoutBtn = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.orderForm1 = new QuanLyCafe.OrderForm();
            this.allCustomersForm1 = new QuanLyCafe.AllCustomersForm();
            this.profileCashierUC2 = new QuanLyCafe.GUI.ProfileCashierUC();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // cashierLogin_closeBtn
            // 
            this.cashierLogin_closeBtn.AutoSize = true;
            this.cashierLogin_closeBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cashierLogin_closeBtn.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cashierLogin_closeBtn.Location = new System.Drawing.Point(1070, 9);
            this.cashierLogin_closeBtn.Name = "cashierLogin_closeBtn";
            this.cashierLogin_closeBtn.Size = new System.Drawing.Size(18, 18);
            this.cashierLogin_closeBtn.TabIndex = 2;
            this.cashierLogin_closeBtn.Text = "X";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(5, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(237, 17);
            this.label1.TabIndex = 3;
            this.label1.Text = "Cafe Shop Management System";
            // 
            // closeBtn
            // 
            this.closeBtn.AutoSize = true;
            this.closeBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.closeBtn.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.closeBtn.Location = new System.Drawing.Point(854, 9);
            this.closeBtn.Name = "closeBtn";
            this.closeBtn.Size = new System.Drawing.Size(18, 18);
            this.closeBtn.TabIndex = 4;
            this.closeBtn.Text = "X";
            this.closeBtn.Click += new System.EventHandler(this.closeBtn_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.closeBtn);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.cashierLogin_closeBtn);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(216, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(884, 46);
            this.panel1.TabIndex = 4;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::QuanLyCafe.Properties.Resources.Cafe_2;
            this.pictureBox1.Location = new System.Drawing.Point(50, 13);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 100);
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(27, 116);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(165, 23);
            this.label2.TabIndex = 10;
            this.label2.Text = "Cashier\'s Portal";
            // 
            // cashierLogin_orderBtn
            // 
            this.cashierLogin_orderBtn.AllowDrop = true;
            this.cashierLogin_orderBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cashierLogin_orderBtn.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cashierLogin_orderBtn.ForeColor = System.Drawing.Color.White;
            this.cashierLogin_orderBtn.Location = new System.Drawing.Point(18, 207);
            this.cashierLogin_orderBtn.Name = "cashierLogin_orderBtn";
            this.cashierLogin_orderBtn.Size = new System.Drawing.Size(176, 38);
            this.cashierLogin_orderBtn.TabIndex = 13;
            this.cashierLogin_orderBtn.Text = "Order";
            this.cashierLogin_orderBtn.UseVisualStyleBackColor = true;
            this.cashierLogin_orderBtn.Click += new System.EventHandler(this.cashierLogin_orderBtn_Click);
            // 
            // cashierLogin_customersBtn
            // 
            this.cashierLogin_customersBtn.AllowDrop = true;
            this.cashierLogin_customersBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cashierLogin_customersBtn.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cashierLogin_customersBtn.ForeColor = System.Drawing.Color.White;
            this.cashierLogin_customersBtn.Location = new System.Drawing.Point(18, 261);
            this.cashierLogin_customersBtn.Name = "cashierLogin_customersBtn";
            this.cashierLogin_customersBtn.Size = new System.Drawing.Size(176, 38);
            this.cashierLogin_customersBtn.TabIndex = 14;
            this.cashierLogin_customersBtn.Text = "Customers";
            this.cashierLogin_customersBtn.UseVisualStyleBackColor = true;
            this.cashierLogin_customersBtn.Click += new System.EventHandler(this.cashierLogin_customersBtn_Click);
            // 
            // cashierLogin_profileBtn
            // 
            this.cashierLogin_profileBtn.AllowDrop = true;
            this.cashierLogin_profileBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cashierLogin_profileBtn.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cashierLogin_profileBtn.ForeColor = System.Drawing.Color.White;
            this.cashierLogin_profileBtn.Location = new System.Drawing.Point(18, 314);
            this.cashierLogin_profileBtn.Name = "cashierLogin_profileBtn";
            this.cashierLogin_profileBtn.Size = new System.Drawing.Size(176, 38);
            this.cashierLogin_profileBtn.TabIndex = 14;
            this.cashierLogin_profileBtn.Text = "Profile";
            this.cashierLogin_profileBtn.UseVisualStyleBackColor = true;
            this.cashierLogin_profileBtn.Click += new System.EventHandler(this.cashierLogin_profileBtn_Click);
            // 
            // cashier_logoutBtn
            // 
            this.cashier_logoutBtn.AllowDrop = true;
            this.cashier_logoutBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cashier_logoutBtn.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cashier_logoutBtn.ForeColor = System.Drawing.Color.White;
            this.cashier_logoutBtn.Location = new System.Drawing.Point(18, 550);
            this.cashier_logoutBtn.Name = "cashier_logoutBtn";
            this.cashier_logoutBtn.Size = new System.Drawing.Size(176, 38);
            this.cashier_logoutBtn.TabIndex = 15;
            this.cashier_logoutBtn.Text = "Logout";
            this.cashier_logoutBtn.UseVisualStyleBackColor = true;
            this.cashier_logoutBtn.Click += new System.EventHandler(this.cashier_logoutBtn_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.panel2.Controls.Add(this.cashier_logoutBtn);
            this.panel2.Controls.Add(this.cashierLogin_profileBtn);
            this.panel2.Controls.Add(this.cashierLogin_customersBtn);
            this.panel2.Controls.Add(this.cashierLogin_orderBtn);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(216, 600);
            this.panel2.TabIndex = 5;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.orderForm1);
            this.panel3.Controls.Add(this.allCustomersForm1);
            this.panel3.Controls.Add(this.profileCashierUC2);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(216, 46);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(884, 554);
            this.panel3.TabIndex = 6;
            // 
            // orderForm1
            // 
            this.orderForm1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.orderForm1.Location = new System.Drawing.Point(0, 0);
            this.orderForm1.Name = "orderForm1";
            this.orderForm1.Size = new System.Drawing.Size(884, 554);
            this.orderForm1.TabIndex = 2;
            // 
            // allCustomersForm1
            // 
            this.allCustomersForm1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.allCustomersForm1.Location = new System.Drawing.Point(0, 0);
            this.allCustomersForm1.Name = "allCustomersForm1";
            this.allCustomersForm1.Size = new System.Drawing.Size(884, 554);
            this.allCustomersForm1.TabIndex = 1;
            // 
            // profileCashierUC2
            // 
            this.profileCashierUC2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.profileCashierUC2.Location = new System.Drawing.Point(0, 0);
            this.profileCashierUC2.Name = "profileCashierUC2";
            this.profileCashierUC2.Size = new System.Drawing.Size(884, 554);
            this.profileCashierUC2.TabIndex = 0;
            // 
            // CashierMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CashierMainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CashierMainForm";
            this.Load += new System.EventHandler(this.CashierMainForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label cashierLogin_closeBtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label closeBtn;
        private System.Windows.Forms.Panel panel1;
        //private GUI.ProfileCashierUC profileCashierUC1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button cashierLogin_orderBtn;
        private System.Windows.Forms.Button cashierLogin_customersBtn;
        private System.Windows.Forms.Button cashierLogin_profileBtn;
        private System.Windows.Forms.Button cashier_logoutBtn;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private OrderForm orderForm1;
        private AllCustomersForm allCustomersForm1;
        private GUI.ProfileCashierUC profileCashierUC2;
    }
}