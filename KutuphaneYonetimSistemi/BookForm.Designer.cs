namespace KutuphaneYonetimSistemi
{
    partial class BookForm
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
            txtBookName = new TextBox();
            txtAuthor = new TextBox();
            numStock = new NumericUpDown();
            btnAdd = new Button();
            dataGridView1 = new DataGridView();
            btnMember = new Button();
            btnBorrow = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnReport = new Button();
            ((System.ComponentModel.ISupportInitialize)numStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtBookName
            // 
            txtBookName.Location = new Point(96, 62);
            txtBookName.Name = "txtBookName";
            txtBookName.Size = new Size(125, 27);
            txtBookName.TabIndex = 0;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(96, 126);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(125, 27);
            txtAuthor.TabIndex = 1;
            txtAuthor.TextChanged += txtAuthor_TextChanged;
            // 
            // numStock
            // 
            numStock.Location = new Point(307, 69);
            numStock.Name = "numStock";
            numStock.Size = new Size(150, 27);
            numStock.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(326, 127);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Kitap Ekle";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(22, 192);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(481, 216);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnMember
            // 
            btnMember.Location = new Point(591, 147);
            btnMember.Name = "btnMember";
            btnMember.Size = new Size(94, 29);
            btnMember.TabIndex = 5;
            btnMember.Text = "Üyeler";
            btnMember.UseVisualStyleBackColor = true;
            btnMember.Click += btnMember_Click;
            // 
            // btnBorrow
            // 
            btnBorrow.Location = new Point(591, 222);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(94, 54);
            btnBorrow.TabIndex = 6;
            btnBorrow.Text = "Ödünç İşlemleri";
            btnBorrow.UseVisualStyleBackColor = true;
            btnBorrow.Click += btnBorrow_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 69);
            label1.Name = "label1";
            label1.Size = new Size(73, 20);
            label1.TabIndex = 7;
            label1.Text = "kitap ismi";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 127);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 8;
            label2.Text = "yazar ismi";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(307, 46);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 9;
            label3.Text = "stok sayısı";
            // 
            // btnReport
            // 
            btnReport.Location = new Point(591, 312);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(92, 52);
            btnReport.TabIndex = 10;
            btnReport.Text = "Rapor Ekranı";
            btnReport.UseVisualStyleBackColor = true;
            btnReport.Click += btnReport_Click;
            // 
            // BookForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(787, 450);
            Controls.Add(btnReport);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnBorrow);
            Controls.Add(btnMember);
            Controls.Add(dataGridView1);
            Controls.Add(btnAdd);
            Controls.Add(numStock);
            Controls.Add(txtAuthor);
            Controls.Add(txtBookName);
            Name = "BookForm";
            Text = "BookForm";
            Load += BookForm_Load;
            ((System.ComponentModel.ISupportInitialize)numStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBookName;
        private TextBox txtAuthor;
        private NumericUpDown numStock;
        private Button btnAdd;
        private DataGridView dataGridView1;
        private Button btnMember;
        private Button btnBorrow;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnReport;
    }
}