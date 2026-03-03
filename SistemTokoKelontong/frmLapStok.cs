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
    public partial class frmLapStok : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemTokoKelontong.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public frmLapStok()
        {
            koneksi.Close();
            InitializeComponent();
            tampilkan();
            bersih();
        }

        private void tampilkan()
        {
            SqlDataAdapter da = new SqlDataAdapter("select jumlah_stok as [Jumlah Stok],id_barang as [ID Barang],nama_barang as [Nama Barang],stok_masuk as [Stok Masuk],stok_keluar as [Stok Keluar],tanggal as [Tanggal] from t_stok", koneksi);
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
            comboBox1.SelectedIndex = 0;
        }

        private void filterTanggalM()
        {
            SqlDataAdapter da = new SqlDataAdapter("select jumlah_stok as [Jumlah Stok],id_barang as [ID Barang],nama_barang as [Nama Barang],stok_masuk as [Stok Masuk],tanggal as [Tanggal] from t_stok where tanggal between" +
                                                   " '" + dc1.Value.ToString("yyyy-MM-dd") + "' and '" + dc2.Value.ToString("yyyy-MM-dd") + "' and stok_masuk is not null", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void filterBulanM()
        {
            String t = dc3.Value.ToString("yyyy");
            String b = dc3.Value.ToString("MM");
            SqlDataAdapter da = new SqlDataAdapter("select jumlah_stok as [Jumlah Stok],id_barang as [ID Barang],nama_barang as [Nama Barang],stok_masuk as [Stok Masuk],tanggal as [Tanggal] from t_stok where month(tanggal) ='" +
                                                   b + "' and year(tanggal) = '" + t + "' and stok_masuk is not null", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void filterTahunM()
        {
            String t = dc5.Value.ToString("yyyy");
            SqlDataAdapter da = new SqlDataAdapter("select jumlah_stok as [Jumlah Stok],id_barang as [ID Barang],nama_barang as [Nama Barang],stok_masuk as [Stok Masuk],tanggal as [Tanggal] from t_stok where year(tanggal) " +
                                                    "= '" + t + "' and stok_masuk is not null", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void filterTanggalK()
        {
            SqlDataAdapter da = new SqlDataAdapter("select jumlah_stok as [Jumlah Stok],id_barang as [ID Barang],nama_barang as [Nama Barang],stok_keluar as [Stok Keluar],tanggal as [Tanggal] from t_stok where tanggal between" +
                                                   " '" + dc1.Value.ToString("yyyy-MM-dd") + "' and '" + dc2.Value.ToString("yyyy-MM-dd") + "' and stok_keluar is not null", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void filterBulanK()
        {
            String t = dc3.Value.ToString("yyyy");
            String b = dc3.Value.ToString("MM");
            SqlDataAdapter da = new SqlDataAdapter("select jumlah_stok as [Jumlah Stok],id_barang as [ID Barang],nama_barang as [Nama Barang],stok_keluar as [Stok Keluar],tanggal as [Tanggal] from t_stok where month(tanggal) ='" +
                                                   b + "' and year(tanggal) = '" + t + "' and stok_keluar is not null", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void filterTahunK()
        { 
            String t = dc5.Value.ToString("yyyy");
            SqlDataAdapter da = new SqlDataAdapter("select jumlah_stok as [Jumlah Stok],id_barang as [ID Barang],nama_barang as [Nama Barang],stok_keluar as [Stok Keluar],tanggal as [Tanggal] from t_stok where year(tanggal) " +
                                                    "= '" + t + "' and stok_keluar is not null", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if(comboBox1.Text == "Masuk")
            {
                if (radioButton1.Checked)
                {
                    filterTanggalM();
                }
                else if (radioButton2.Checked)
                {
                    filterBulanM();
                }
                else if (radioButton3.Checked)
                {
                    filterTahunM();
                }
            }
            else
            {
                if (radioButton1.Checked)
                {
                    filterTanggalK();
                }
                else if (radioButton2.Checked)
                {
                    filterBulanK();
                }
                else if (radioButton3.Checked)
                {
                    filterTahunK();
                }
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            bersih();
            tampilkan();
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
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

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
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

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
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
    }
}
