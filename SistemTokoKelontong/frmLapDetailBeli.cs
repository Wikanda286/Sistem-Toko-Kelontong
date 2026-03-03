using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemTokoKelontong
{
    public partial class frmLapDetailBeli : Form
    {
        private SqlConnection koneksi = new SqlConnection(SistemTokoKelontong.Properties.Resources.koneksi.ToString());
        private SqlCommand cmd;
        private SqlDataReader rs;
        public frmLapDetailBeli()
        {
            koneksi.Close();
            InitializeComponent();
            tampilkan();
            tampilkanD();
            label1.Parent = pictureBox1;
            label7.Parent = pictureBox1;
        }

        private void tampilkan()
        {
            DataAdapter da = new SqlDataAdapter("select id_transaksi as [ID Transaksi],id_user as [ID User],tgl_transaksi as [Tanggal Transaksi],total_bayar as [Total Bayar] from t_transaksi where id_transaksi = '" + frmLapBeli.id + "'",koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void tampilkanD()
        {
            DataAdapter da = new SqlDataAdapter("select id_transaksi as [ID Transaksi],id_barang as [ID Barang],nama_barang as [Nama Barang],id_supplier as [ID Supplier]," +
                                                "harga_pokok_penjualan as [Harga Beli],harga_penjualan as [Harga Jual],jml_beli as [Jumlah Beli],jml_harga as [Total Harga] from t_dtransaksi where id_transaksi = '" + frmLapBeli.id + "'", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampilD.DataSource = ds.Tables[0];
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            
        }

        private void dgvTampilD_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            
        }

        private void dgvTampil_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            
        }

        private void btnKembali_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmLapBeli frm = new frmLapBeli();
            frm.ShowDialog();
        }

        private void dgvTampil_CellFormatting_1(object sender, DataGridViewCellFormattingEventArgs e)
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

        private void dgvTampilD_CellFormatting_1(object sender, DataGridViewCellFormattingEventArgs e)
        {
            int row = dgvTampil.CurrentCell.RowIndex;
            if (e.ColumnIndex == 4 || e.ColumnIndex == 5 || e.ColumnIndex == 7  && e.RowIndex >= row)
            {
                if (e.Value != null && double.TryParse(e.Value.ToString(), out double cellValue))
                {
                    e.Value = "Rp " + cellValue.ToString("N0");
                    e.FormattingApplied = true;
                }
            }
        }
    }
}
