namespace KutuphaneYonetimSistemi
{
    partial class RequestAdminForm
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
            dataGridView1 = new DataGridView();
            btnApprove = new Button();
            btnReject = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(145, 56);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(502, 243);
            dataGridView1.TabIndex = 0;
            // 
            // btnApprove
            // 
            btnApprove.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnApprove.Location = new Point(261, 342);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(107, 43);
            btnApprove.TabIndex = 1;
            btnApprove.Text = "Onayla";
            btnApprove.UseVisualStyleBackColor = true;
            btnApprove.Click += btnApprove_Click_1;
            // 
            // btnReject
            // 
            btnReject.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnReject.Location = new Point(439, 342);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(116, 43);
            btnReject.TabIndex = 2;
            btnReject.Text = "Reddet";
            btnReject.UseVisualStyleBackColor = true;
            btnReject.Click += btnReject_Click_1;
            // 
            // RequestAdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(800, 450);
            Controls.Add(btnReject);
            Controls.Add(btnApprove);
            Controls.Add(dataGridView1);
            Name = "RequestAdminForm";
            Text = "RequestAdminForm";
            Load += RequestAdminForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnApprove;
        private Button btnReject;
    }
}