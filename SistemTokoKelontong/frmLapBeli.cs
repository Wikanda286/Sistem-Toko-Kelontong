using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemTokoKelontong
{
    public partial class frmLapBeli : Form
    {
        private SqlConnection koneksi = new SqlConnection(SistemTokoKelontong.Properties.Resources.koneksi.ToString());
        private SqlCommand cmd;
        private SqlDataReader rs;
        public static string id; 
        public frmLapBeli()
        {
            koneksi.Close();
            InitializeComponent();
            tampilkan();
            bersih();
            groupBox1.Parent = pictureBox1;
            label1.Parent = pictureBox1;
            label5.Parent = pictureBox1;
            label6.Parent = pictureBox1;
            label7.Parent = pictureBox1;
            label8.Parent = pictureBox1;
        }

        private void tampilkan()
        {
            SqlDataAdapter da = new SqlDataAdapter("select id_transaksi as [ID Transaksi],id_user as [ID User],tgl_transaksi as [Tanggal Transaksi],total_bayar as [Total Bayar] from t_transaksi where status = 'Beli' ", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void bersih()
        {
            radioButton1.Checked = true;
            dc1.Value = DateTime.Now;
            dc2.Value = DateTime.Now;
            dc3.Value = DateTime.Now;
            dc5.Value = DateTime.Now;
            dc1.Enabled = true;
            dc2.Enabled = true;
            dc3.Enabled = false;
            dc5.Enabled = false;
        }

        private void filterTanggal()
        {
            SqlDataAdapter da = new SqlDataAdapter("select id_transaksi as [ID Transaksi],id_user as [ID User],tgl_transaksi as [Tanggal Transaksi],total_bayar as [Total Bayar] from t_transaksi where status =" +
                                                    " 'Beli' and tgl_transaksi between '" + dc1.Value.ToString("yyyy-MM-dd") +
                                                    "' and '" + dc2.Value.ToString("yyyy-MM-dd") + "'", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void filterBulan()
        {
            String t = dc3.Value.ToString("yyyy");
            String b = dc3.Value.ToString("MM");
            SqlDataAdapter da = new SqlDataAdapter("select id_transaksi as [ID Transaksi],id_user as [ID User],tgl_transaksi as [Tanggal Transaksi],total_bayar as [Total Bayar] from t_transaksi where status = 'Beli' and month(tgl_transaksi) = '" +
                                                    b + "' and year(tgl_transaksi) = '" + t + "'", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void filterTahun()
        {
            String t = dc5.Value.ToString("yyyy");
            SqlDataAdapter da = new SqlDataAdapter("select id_transaksi as [ID Transaksi],id_user as [ID User],tgl_transaksi as [Tanggal Transaksi],total_bayar as [Total Bayar] from t_transaksi where status = 'Beli' and year(tgl_transaksi) = '" +
                                                    t + "'", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void dgvTampil_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {

        }

        private void btnFilter_Click(object sender, EventArgs e)
        {

            
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnBatal_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dc5_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dc3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dc2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dc1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dgvTampil_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgvTampil_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void btnFilter_Click_1(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                filterTanggal();
            }
            else if (radioButton2.Checked)
            {
                filterBulan();
            }
            else if (radioButton3.Checked)
            {
                filterTahun();
            }
        }

        private void btnBatal_Click_1(object sender, EventArgs e)
        {
            bersih();
            tampilkan();
        }

        private void btnKeluar_Click_1(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void dgvTampil_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            int row = dgvTampil.CurrentCell.RowIndex;
            id = dgvTampil.Rows[row].Cells[0].Value.ToString();
            this.Hide();
            frmLapDetailBeli frm = new frmLapDetailBeli();
            frm.ShowDialog();
        }

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            if(radioButton1.Checked)
            {
                dc1.Enabled = true;
                dc2.Enabled = true;
            }
            else
            {
                dc1.Enabled = false;
                dc2.Enabled = false;
            }
        }

        private void radioButton2_CheckedChanged_1(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                dc3.Enabled = true;
            }
            else
            {
                dc3.Enabled = false;
            }
        }

        private void groupBox1_Enter_1(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged_1(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                dc5.Enabled = true;
            }
            else
            {
                dc5.Enabled = false;
            }
        }

        private void dgvTampil_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            int row = dgvTampil.CurrentCell.RowIndex;
            if (e.ColumnIndex == 3 && e.RowIndex >= row)
            {
                if (e.Value != null && double.TryParse(e.Value.ToString(), out double cellValue))
                {
                    e.Value = "Rp " + cellValue.ToString("N0");
                    e.FormattingApplied = true;
                }
            }
        }

        private void frmLapBeli_Load(object sender, EventArgs e)
        {

        }
    }
}
