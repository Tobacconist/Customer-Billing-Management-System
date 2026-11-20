namespace TalimatApp
{
    partial class AdminEkran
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
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgwAbones = new DataGridView();
            tbxName = new TextBox();
            tbxKurumKodu = new TextBox();
            cbFatura = new CheckBox();
            cbTalimat = new CheckBox();
            tbxAboneNo = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgwAbones).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(524, 371);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 55);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Ekle";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(738, 371);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(141, 55);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Güncelle";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(632, 442);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(146, 55);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Sil";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgwAbones
            // 
            dgwAbones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgwAbones.Location = new Point(28, 28);
            dgwAbones.Name = "dgwAbones";
            dgwAbones.Size = new Size(918, 321);
            dgwAbones.TabIndex = 3;
            dgwAbones.CurrentCellChanged += dgwAbones_CurrentCellChanged;
            // 
            // tbxName
            // 
            tbxName.Location = new Point(27, 371);
            tbxName.Name = "tbxName";
            tbxName.Size = new Size(426, 23);
            tbxName.TabIndex = 4;
            // 
            // tbxKurumKodu
            // 
            tbxKurumKodu.Location = new Point(27, 412);
            tbxKurumKodu.Name = "tbxKurumKodu";
            tbxKurumKodu.Size = new Size(426, 23);
            tbxKurumKodu.TabIndex = 5;
            // 
            // cbFatura
            // 
            cbFatura.AutoSize = true;
            cbFatura.Location = new Point(27, 497);
            cbFatura.Name = "cbFatura";
            cbFatura.Size = new Size(100, 19);
            cbFatura.TabIndex = 6;
            cbFatura.Text = "Fatura var mı?";
            cbFatura.UseVisualStyleBackColor = true;
            // 
            // cbTalimat
            // 
            cbTalimat.AutoSize = true;
            cbTalimat.Location = new Point(157, 497);
            cbTalimat.Name = "cbTalimat";
            cbTalimat.Size = new Size(106, 19);
            cbTalimat.TabIndex = 7;
            cbTalimat.Text = "Talimat var mı?";
            cbTalimat.UseVisualStyleBackColor = true;
            // 
            // tbxAboneNo
            // 
            tbxAboneNo.Location = new Point(27, 459);
            tbxAboneNo.Name = "tbxAboneNo";
            tbxAboneNo.ReadOnly = true;
            tbxAboneNo.Size = new Size(426, 23);
            tbxAboneNo.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 351);
            label1.Name = "label1";
            label1.Size = new Size(29, 15);
            label1.TabIndex = 9;
            label1.Text = "İsim";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 395);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 10;
            label2.Text = "Kurum Kodu";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 443);
            label3.Name = "label3";
            label3.Size = new Size(61, 15);
            label3.TabIndex = 11;
            label3.Text = "Abone No";
            // 
            // AdminEkran
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(961, 564);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(tbxAboneNo);
            Controls.Add(cbTalimat);
            Controls.Add(cbFatura);
            Controls.Add(tbxKurumKodu);
            Controls.Add(tbxName);
            Controls.Add(dgwAbones);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Name = "AdminEkran";
            Text = "AdminEkran";
            Load += AdminEkran_Load;
            ((System.ComponentModel.ISupportInitialize)dgwAbones).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgwAbones;
        private TextBox tbxName;
        private TextBox tbxKurumKodu;
        private CheckBox cbFatura;
        private CheckBox cbTalimat;
        private TextBox tbxAboneNo;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}