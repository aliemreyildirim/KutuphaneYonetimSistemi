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
            btnUserAdd = new Button();
            btnRequests = new Button();
            btnBookRequest = new Button();
            btnUpdateStock = new Button();
            ((System.ComponentModel.ISupportInitialize)numStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtBookName
            // 
            txtBookName.Location = new Point(510, 83);
            txtBookName.Name = "txtBookName";
            txtBookName.Size = new Size(125, 27);
            txtBookName.TabIndex = 0;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(510, 138);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(125, 27);
            txtAuthor.TabIndex = 1;
            txtAuthor.TextChanged += txtAuthor_TextChanged;
            // 
            // numStock
            // 
            numStock.Location = new Point(743, 81);
            numStock.Name = "numStock";
            numStock.Size = new Size(150, 27);
            numStock.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(722, 141);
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
            dataGridView1.Location = new Point(402, 203);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(580, 244);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnMember
            // 
            btnMember.BackColor = Color.Peru;
            btnMember.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnMember.Location = new Point(34, 138);
            btnMember.Name = "btnMember";
            btnMember.Size = new Size(137, 61);
            btnMember.TabIndex = 5;
            btnMember.Text = "Üye Ekleme";
            btnMember.UseVisualStyleBackColor = false;
            btnMember.Click += btnMember_Click;
            // 
            // btnBorrow
            // 
            btnBorrow.BackColor = Color.Peru;
            btnBorrow.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnBorrow.Location = new Point(34, 48);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(137, 70);
            btnBorrow.TabIndex = 6;
            btnBorrow.Text = "Ödünç İşlemleri";
            btnBorrow.UseMnemonic = false;
            btnBorrow.UseVisualStyleBackColor = false;
            btnBorrow.Click += btnBorrow_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(402, 86);
            label1.Name = "label1";
            label1.Size = new Size(78, 20);
            label1.TabIndex = 7;
            label1.Text = "Kitap İsmi:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(402, 145);
            label2.Name = "label2";
            label2.Size = new Size(78, 20);
            label2.TabIndex = 8;
            label2.Text = "Yazar İsmi:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(775, 58);
            label3.Name = "label3";
            label3.Size = new Size(79, 20);
            label3.TabIndex = 9;
            label3.Text = "Stok Sayısı";
            // 
            // btnReport
            // 
            btnReport.BackColor = Color.Peru;
            btnReport.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnReport.Location = new Point(34, 314);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(137, 58);
            btnReport.TabIndex = 10;
            btnReport.Text = "Rapor Ekranı";
            btnReport.UseVisualStyleBackColor = false;
            btnReport.Click += btnReport_Click;
            // 
            // btnUserAdd
            // 
            btnUserAdd.BackColor = Color.Peru;
            btnUserAdd.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnUserAdd.Location = new Point(188, 400);
            btnUserAdd.Name = "btnUserAdd";
            btnUserAdd.Size = new Size(137, 58);
            btnUserAdd.TabIndex = 11;
            btnUserAdd.Text = "Kullanıcı Ekle";
            btnUserAdd.UseVisualStyleBackColor = false;
            btnUserAdd.Click += btnUserAdd_Click;
            // 
            // btnRequests
            // 
            btnRequests.BackColor = Color.Peru;
            btnRequests.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnRequests.Location = new Point(34, 400);
            btnRequests.Name = "btnRequests";
            btnRequests.Size = new Size(137, 58);
            btnRequests.TabIndex = 12;
            btnRequests.Text = "Kitap Talep Onayları";
            btnRequests.UseVisualStyleBackColor = false;
            btnRequests.Click += btnRequests_Click;
            // 
            // btnBookRequest
            // 
            btnBookRequest.BackColor = Color.Peru;
            btnBookRequest.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnBookRequest.Location = new Point(34, 223);
            btnBookRequest.Name = "btnBookRequest";
            btnBookRequest.Size = new Size(137, 61);
            btnBookRequest.TabIndex = 13;
            btnBookRequest.Text = "Kitap Talep Et";
            btnBookRequest.UseVisualStyleBackColor = false;
            btnBookRequest.Click += btnBookRequest_Click;
            // 
            // btnUpdateStock
            // 
            btnUpdateStock.Location = new Point(839, 141);
            btnUpdateStock.Name = "btnUpdateStock";
            btnUpdateStock.Size = new Size(118, 29);
            btnUpdateStock.TabIndex = 14;
            btnUpdateStock.Text = "Stok Güncelle";
            btnUpdateStock.UseVisualStyleBackColor = true;
            btnUpdateStock.Click += btnUpdateStock_Click;
            // 
            // BookForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(1033, 542);
            Controls.Add(btnUpdateStock);
            Controls.Add(btnBookRequest);
            Controls.Add(btnRequests);
            Controls.Add(btnUserAdd);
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
        private Button btnUserAdd;
        private Button btnRequests;
        private Button btnBookRequest;
        private Button btnUpdateStock;
    }
}