namespace KutuphaneYonetimSistemi
{
    partial class BookRequestForm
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
            btnRequest = new Button();
            dataGridViewRequests = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            dataGridViewBooks = new DataGridView();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRequests).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks).BeginInit();
            SuspendLayout();
            // 
            // txtBookName
            // 
            txtBookName.Location = new Point(119, 43);
            txtBookName.Name = "txtBookName";
            txtBookName.Size = new Size(125, 27);
            txtBookName.TabIndex = 0;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(119, 94);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(125, 27);
            txtAuthor.TabIndex = 1;
            // 
            // btnRequest
            // 
            btnRequest.BackColor = Color.White;
            btnRequest.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnRequest.ForeColor = SystemColors.ActiveCaptionText;
            btnRequest.Location = new Point(318, 63);
            btnRequest.Name = "btnRequest";
            btnRequest.Size = new Size(94, 54);
            btnRequest.TabIndex = 2;
            btnRequest.Text = "Kaydet";
            btnRequest.UseVisualStyleBackColor = false;
            // 
            // dataGridViewRequests
            // 
            dataGridViewRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRequests.Location = new Point(12, 193);
            dataGridViewRequests.Name = "dataGridViewRequests";
            dataGridViewRequests.RowHeadersWidth = 51;
            dataGridViewRequests.Size = new Size(542, 233);
            dataGridViewRequests.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 46);
            label1.Name = "label1";
            label1.Size = new Size(74, 20);
            label1.TabIndex = 4;
            label1.Text = "Kitap Adı:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 97);
            label2.Name = "label2";
            label2.Size = new Size(74, 20);
            label2.TabIndex = 5;
            label2.Text = "Yazar Adı:";
            // 
            // dataGridViewBooks
            // 
            dataGridViewBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBooks.Location = new Point(598, 193);
            dataGridViewBooks.Name = "dataGridViewBooks";
            dataGridViewBooks.RowHeadersWidth = 51;
            dataGridViewBooks.Size = new Size(318, 233);
            dataGridViewBooks.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(194, 165);
            label3.Name = "label3";
            label3.Size = new Size(177, 25);
            label3.TabIndex = 7;
            label3.Text = "Kitap Talep Durumu";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(690, 165);
            label4.Name = "label4";
            label4.Size = new Size(152, 25);
            label4.TabIndex = 8;
            label4.Text = "Var Olan Kitaplar";
            // 
            // BookRequestForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(951, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(dataGridViewBooks);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridViewRequests);
            Controls.Add(btnRequest);
            Controls.Add(txtAuthor);
            Controls.Add(txtBookName);
            Name = "BookRequestForm";
            Text = "BookRequestForm";
            Load += BookRequestForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewRequests).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBookName;
        private TextBox txtAuthor;
        private Button btnRequest;
        private DataGridView dataGridViewRequests;
        private Label label1;
        private Label label2;
        private DataGridView dataGridViewBooks;
        private Label label3;
        private Label label4;
    }
}