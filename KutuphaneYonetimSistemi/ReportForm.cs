using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Kutuphane.BLL;



namespace KutuphaneYonetimSistemi
{
    public partial class ReportForm : Form
    {
        ReportService reportService = new ReportService();
        LateReportService lateReportService = new LateReportService();


        public ReportForm()
        {
            InitializeComponent();
            LoadReports();
        }

        void LoadReports()
        {
            // En çok okunan kitaplar
            dataGridViewBooks.AutoGenerateColumns = true;
            dataGridViewBooks.DataSource = reportService.GetMostBorrowedBooks();

            // En aktif üyeler
            dataGridViewMembers.AutoGenerateColumns = true;
            dataGridViewMembers.DataSource = reportService.GetMostActiveMembers();

            // Toplam ödünç sayısı
            label1.Text =
                "Toplam ödünç sayısı: " + reportService.GetTotalBorrowCount();

            // Geciken kitaplar
            dataGridViewLate.AutoGenerateColumns = true;
            dataGridViewLate.DataSource = lateReportService.GetLateBorrows();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ReportForm_Load(object sender, EventArgs e)
        {

        }
    }
}
