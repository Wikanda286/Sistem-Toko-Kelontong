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
    public partial class frmStok : Form
    {
        private SqlConnection koneksi = new SqlConnection(SistemTokoKelontong.Properties.Resources.koneksi.ToString());
        private SqlCommand cmd;
        private SqlDataReader rs;
        public frmStok()
        {
            koneksi.Close();
            InitializeComponent();
            tampilkan();
            bersih();
        }

        private void tampilkan()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from t_stok", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void bersih()
        {
            radioButton1.Checked = true;
            cmbStatus.SelectedIndex = 0;
            dc1.Value = DateTime.Now;
            dc2.Value = DateTime.Now;
            dc3.Value = DateTime.Now;
            dc5.Value = DateTime.Now;
            dc1.Enabled = true;
            dc2.Enabled = true;
            dc3.Enabled = false;
            dc5.Enabled = false;
        }

        private void filterTanggalB()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from t_stok where stok_masuk is not null and tanggal between '" + dc1.Value.ToString("yyyy-MM-dd") + "' and '" + dc2.Value.ToString("yyyy-MM-dd") + "'", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void filterBulanB()
        {
            String t = dc3.Value.ToString("yyyy");
            String b = dc3.Value.ToString("MM");
            SqlDataAdapter da = new SqlDataAdapter("select * from t_stok where stok_masuk is not null and month(tanggal) = '" + b + "' and year(tanggal) = '" + t + "'", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void filterTahunB()
        {
            String t = dc5.Value.ToString("yyyy");
            SqlDataAdapter da = new SqlDataAdapter("select * from t_stok where stok_masuk is not null and year(tanggal) = '" + t + "'", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void filterTanggalJ()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from t_stok where stok_keluar is not null and tanggal between '" + dc1.Value.ToString("yyyy-MM-dd") + "' and '" + dc2.Value.ToString("yyyy-MM-dd") + "'", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void filterBulanJ()
        {
            String t = dc3.Value.ToString("yyyy");
            String b = dc3.Value.ToString("MM");
            SqlDataAdapter da = new SqlDataAdapter("select * from t_stok where stok_keluar is not null and month(tanggal) = '" + b + "' and year(tanggal) = '" + t + "'", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void filterTahunJ()
        {
            String t = dc5.Value.ToString("yyyy");
            SqlDataAdapter da = new SqlDataAdapter("select * from t_stok where stok_keluar is not null and year(tanggal) = '" + t + "'", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                dc1.Enabled = true;
                dc2.Enabled = true;
                dc3.Enabled = false;
                dc5.Enabled = false;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                dc1.Enabled = false;
                dc2.Enabled = false;
                dc3.Enabled = true;
                dc5.Enabled = false;
            }
        }

        private void dateTimePicker4_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker6_ValueChanged(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                dc1.Enabled = false;
                dc2.Enabled = false;
                dc3.Enabled = false;
                dc5.Enabled = true;
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if(cmbStatus.Text == "Masuk")
            {
                if (radioButton1.Checked)
                {
                    filterTanggalB();
                }
                else if (radioButton2.Checked)
                {
                    filterBulanB();
                }
                else if (radioButton3.Checked)
                {
                    filterTahunB();
                }
            }
            else
            {
                if (radioButton1.Checked)
                {
                    filterTanggalJ();
                }
                else if (radioButton2.Checked)
                {
                    filterBulanJ();
                }
                else if (radioButton3.Checked)
                {
                    filterTahunJ();
                }
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {
            
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            tampilkan();
            bersih();
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
