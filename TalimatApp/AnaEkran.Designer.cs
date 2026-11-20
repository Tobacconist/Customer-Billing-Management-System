namespace TalimatApp
{
    partial class AnaEkran
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnAdmin = new Button();
            btnTalimatEkle = new Button();
            btnTalimatKaldır = new Button();
            btnSorgu = new Button();
            lblAboneNo = new Label();
            tbxAboneNo = new TextBox();
            SuspendLayout();
            // 
            // btnAdmin
            // 
            btnAdmin.Location = new Point(67, 40);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(274, 149);
            btnAdmin.TabIndex = 0;
            btnAdmin.Text = "Admin Panel";
            btnAdmin.UseVisualStyleBackColor = true;
            btnAdmin.Click += btnAdmin_Click;
            // 
            // btnTalimatEkle
            // 
            btnTalimatEkle.Location = new Point(67, 256);
            btnTalimatEkle.Name = "btnTalimatEkle";
            btnTalimatEkle.Size = new Size(274, 136);
            btnTalimatEkle.TabIndex = 1;
            btnTalimatEkle.Text = "Talimat Ekle";
            btnTalimatEkle.UseVisualStyleBackColor = true;
            btnTalimatEkle.Click += btnTalimatEkle_Click;
            // 
            // btnTalimatKaldır
            // 
            btnTalimatKaldır.Location = new Point(464, 256);
            btnTalimatKaldır.Name = "btnTalimatKaldır";
            btnTalimatKaldır.Size = new Size(274, 136);
            btnTalimatKaldır.TabIndex = 2;
            btnTalimatKaldır.Text = "Talimat Kaldır";
            btnTalimatKaldır.UseVisualStyleBackColor = true;
            btnTalimatKaldır.Click += btnTalimatKaldır_Click;
            // 
            // btnSorgu
            // 
            btnSorgu.Location = new Point(464, 40);
            btnSorgu.Name = "btnSorgu";
            btnSorgu.Size = new Size(274, 149);
            btnSorgu.TabIndex = 3;
            btnSorgu.Text = "Sorgu";
            btnSorgu.UseVisualStyleBackColor = true;
            btnSorgu.Click += btnSorgu_Click;
            // 
            // lblAboneNo
            // 
            lblAboneNo.AutoSize = true;
            lblAboneNo.Location = new Point(67, 205);
            lblAboneNo.Name = "lblAboneNo";
            lblAboneNo.Size = new Size(61, 15);
            lblAboneNo.TabIndex = 4;
            lblAboneNo.Text = "Abone No";
            // 
            // tbxAboneNo
            // 
            tbxAboneNo.Location = new Point(67, 223);
            tbxAboneNo.Name = "tbxAboneNo";
            tbxAboneNo.Size = new Size(671, 23);
            tbxAboneNo.TabIndex = 5;
            // 
            // AnaEkran
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(786, 450);
            Controls.Add(tbxAboneNo);
            Controls.Add(lblAboneNo);
            Controls.Add(btnSorgu);
            Controls.Add(btnTalimatKaldır);
            Controls.Add(btnTalimatEkle);
            Controls.Add(btnAdmin);
            Name = "AnaEkran";
            Text = "Talimat";
            ResumeLayout(false);
        }

        #endregion

        private Button btnAdmin;
        private Button btnTalimatEkle;
        private Button btnTalimatKaldır;
        private Button btnSorgu;
        private Label lblAboneNo;
        private TextBox tbxAboneNo;
    }
}
