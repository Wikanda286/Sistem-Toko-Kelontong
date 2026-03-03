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
    public partial class frmBarang : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemTokoKelontong.Properties.Resources.koneksi.ToString());
        public SqlDataReader rs;
        public SqlCommand cmd;
        public frmBarang()
        {
            koneksi.Close();
            InitializeComponent();
            kosong();
            nonaktif();
            tampilkan();

            label1.Parent = pictureBox1;
            label2.Parent = pictureBox1;
            label3.Parent = pictureBox1;
            label4.Parent = pictureBox1;
            label5.Parent = pictureBox1;
            label6.Parent = pictureBox1;
            label7.Parent = pictureBox1;
            btnBatal.Parent = pictureBox1;
        }

        private void tampilkan()
        {
            SqlDataAdapter da = new SqlDataAdapter("select id_barang as [ID Barang],nama_barang as [Nama Barang],kategori as Kategori,harga_pokok_penjualan as [Harga Beli]," +
                                                   "harga_penjualan as [Harga Jual],stok as Stok from t_barang", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void kosong()
        {
            txtID.Clear();
            txtNama.Clear();
            txtStok.Clear();
            txtHB.Clear();
            txtHJ.Clear();

            cmbKategori.SelectedIndex = 0;
            cmbCari.SelectedIndex = 0;
        }

        private void cari()
        {
            String sql;
            if (cmbCari.Text == "ID Barang")
            {
                sql = "select id_barang as [ID Barang],nama_barang as [Nama Barang],kategori as Kategori,harga_pokok_penjualan as [Harga Beli]," +
                      "harga_penjualan as [Harga Jual],stok as Stok from t_barang where id_barang like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Nama Barang")
            {
                sql = "select id_barang as [ID Barang],nama_barang as [Nama Barang],kategori as Kategori,harga_pokok_penjualan as [Harga Beli]," +
                      "harga_penjualan as [Harga Jual],stok as Stok from t_barang where nama_barang like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Kategori")
            {
                sql = "select id_barang as [ID Barang],nama_barang as [Nama Barang],kategori as Kategori,harga_pokok_penjualan as [Harga Beli]," +
                      "harga_penjualan as [Harga Jual],stok as Stok from t_barang where kategori like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Stok")
            {
                sql = "select id_barang as [ID Barang],nama_barang as [Nama Barang],kategori as Kategori,harga_pokok_penjualan as [Harga Beli]," +
                      "harga_penjualan as [Harga Jual],stok as Stok from t_barang where stok like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Harga Jual")
            {
                sql = "select id_barang as [ID Barang],nama_barang as [Nama Barang],kategori as Kategori,harga_pokok_penjualan as [Harga Beli]," +
                      "harga_penjualan as [Harga Jual],stok as Stok from t_barang where harga_penjualan like '%" + txtCari.Text + "%'";
            }
            else
            {
                sql = "select id_barang as [ID Barang],nama_barang as [Nama Barang],kategori as Kategori,harga_pokok_penjualan as [Harga Beli]," +
                      "harga_penjualan as [Harga Jual],stok as Stok from t_barang where harga_pokok_penjualan like '%" + txtCari.Text + "%'";
            }

            SqlDataAdapter da = new SqlDataAdapter(sql, koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void ambilData()
        {
            int row = dgvTampil.CurrentCell.RowIndex;
            txtID.Text = dgvTampil.Rows[row].Cells[0].Value.ToString();
            txtNama.Text = dgvTampil.Rows[row].Cells[1].Value.ToString();
            cmbKategori.Text = dgvTampil.Rows[row].Cells[2].Value.ToString();
            txtStok.Text = dgvTampil.Rows[row].Cells[5].Value.ToString();
            txtHB.Text = dgvTampil.Rows[row].Cells[3].Value.ToString();
            txtHJ.Text = dgvTampil.Rows[row].Cells[4].Value.ToString();
        }

        private void kodeotomatis()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from t_barang order by id_barang desc", koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();

            if (rs.HasRows)
            {
                String kode = rs["id_barang"].ToString();
                int valkode = int.Parse(kode.Substring(2, 3));
                String kodef = (valkode + 1).ToString();

                if (kodef.Length == 1)
                {
                    txtID.Text = "BR00" + kodef;
                }
                else if (kodef.Length == 2)
                {
                    txtID.Text = "BR0" + kodef;
                }
                else if (kodef.Length == 3)
                {
                    txtID.Text = "BR" + kodef;
                }
            }
            else
            {
                txtID.Text = "BR001";
            }

            rs.Close();
            cmd.Dispose();
            txtNama.Focus();
            koneksi.Close();
        }

        private void nonaktif()
        {
            txtID.Enabled = false;
            txtNama.Enabled = false;
            txtStok.Enabled = false;
            txtHB.Enabled = false;
            txtHB.Enabled = false;
            cmbKategori.Enabled = false;

            btnTambah.Enabled = true;
            btnSimpan.Enabled = false;
            btnUbah.Enabled = false;
            btnHapus.Enabled = false;
            btnBatal.Enabled = false;
        }

        private void aktif()
        {
            txtNama.Enabled = true;
            txtStok.Enabled = true;
            txtHB.Enabled = true;
            txtHB.Enabled = true;
            cmbKategori.Enabled = true;

            btnTambah.Enabled = false;
            btnSimpan.Enabled = true;
            btnUbah.Enabled = true;
            btnHapus.Enabled = true;
            btnBatal.Enabled = true;
        }

        private void simpan()
        {
            koneksi.Open();
            cmd = new SqlCommand("insert into t_barang values ('" + txtID.Text + "','" +
                                 txtNama.Text + "','" +
                                 cmbKategori.SelectedItem.ToString() + "','" +
                                 txtStok.Text.Replace(",", "") + "','" +
                                 txtHB.Text.Replace(",", "") + "','" +
                                 txtHJ.Text.Replace(",", "") + "')", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
        }

        private void simpanStok()
        {
            koneksi.Open();
            DateTime now = DateTime.Now;
            cmd = new SqlCommand("insert into t_stok(jumlah_stok,id_barang,nama_barang,stok_masuk,tanggal) values ('" + txtStok.Text.Replace(",", "") + "','" +
                                 txtID.Text + "','" +
                                 txtNama.Text + "','" +
                                 txtStok.Text.Replace(",", "") + "','" +
                                 now.ToString("yyyy-MM-dd") + "')", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data berhasil disimpan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            koneksi.Close();
        }

        private void ubah()
        {
            koneksi.Open();
            cmd = new SqlCommand("update t_barang set nama_barang = '" + txtNama.Text +
                                 "', kategori = '" + cmbKategori.SelectedItem.ToString() +
                                 "', stok = '" + txtStok.Text.Replace(",", "") +
                                 "', harga_penjualan = '" + txtHJ.Text.Replace(",", "") +
                                 "', harga_pokok_penjualan = '" + txtHB.Text.Replace(",", "") +
                                 "' where id_barang = '" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
        }
        private void ubahStok()
        {
            koneksi.Open();
            cmd = new SqlCommand("update t_stok set jumlah_stok = '" + txtStok.Text.Replace(",", "") +
                                 "', nama_barang = '" + txtNama.Text +
                                 "', stok_masuk = '" + txtStok.Text.Replace(",", "") +
                                 "' where id_barang = '" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data berhasil diubah", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            koneksi.Close();
        }

        private void hapus()
        {
            koneksi.Open();
            cmd = new SqlCommand("delete t_stok where id_barang = '" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();

            cmd = new SqlCommand("delete t_barang where id_barang = '" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Data berhasil dihapus", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            koneksi.Close();
        }

        private void txtSandi_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
           
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
           
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            
        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void dgvTampil_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvTampil_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgvTampil_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            
        }

        private void txtHB_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtHJ_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtHJ_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void txtHB_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void txtStok_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void txtStok_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtHB_TextChanged_1(object sender, EventArgs e)
        {
            
        }

        private void txtHJ_TextChanged_1(object sender, EventArgs e)
        {
            
        }

        private void txtHB_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            
        }

        private void txtHJ_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            
        }

        private void txtStok_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnTambah_Click_1(object sender, EventArgs e)
        {
            aktif();
            kodeotomatis();
            btnUbah.Enabled = false;
            btnHapus.Enabled = false;
        }

        private void btnSimpan_Click_1(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Silahkan klik tombol tambah terlebih dahulu", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtNama.Text == "")
            {
                MessageBox.Show("Nama Barang mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtStok.Text == "")
            {
                MessageBox.Show("Stok Barang mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtHB.Text == "")
            {
                MessageBox.Show("Harga Beli Barang mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtHB.Text == "")
            {
                MessageBox.Show("Harga Jual Barang mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                 DialogResult ask = MessageBox.Show("Yakin data akan disimpan ?", "Simpan Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (ask == DialogResult.Yes)
                {
                    simpan();
                    simpanStok();
                    kosong();
                    nonaktif();
                }
                tampilkan();
            }
        }

        private void btnUbah_Click_1(object sender, EventArgs e)
        {
            DialogResult ask = MessageBox.Show("Yakin data akan diubah ?", "Simpan Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ask == DialogResult.Yes)
            {
                ubah();
                ubahStok();
                kosong();
                nonaktif();
            }
            tampilkan();
        }

        private void btnHapus_Click_1(object sender, EventArgs e)
        {
            DialogResult ask = MessageBox.Show("Yakin data akan dihapus ?", "Simpan Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ask == DialogResult.Yes)
            {
                hapus();
                kosong();
                nonaktif();
            }
            tampilkan();
        }

        private void btnBatal_Click_1(object sender, EventArgs e)
        {
            kosong();
            nonaktif();
            tampilkan();
        }

        private void btnKeluar_Click_1(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void dgvTampil_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            aktif();
            ambilData();
            btnSimpan.Enabled = false;
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            cari();
        }

        private void dgvTampil_CellFormatting_1(object sender, DataGridViewCellFormattingEventArgs e)
        {
            int row = dgvTampil.CurrentCell.RowIndex;
            if (e.ColumnIndex == 4 || e.ColumnIndex == 3 && e.RowIndex >= row)
            {
                if (e.Value != null && double.TryParse(e.Value.ToString(), out double cellValue))
                {
                    e.Value = "Rp " + cellValue.ToString("N0");
                    e.FormattingApplied = true;
                }
            }

            if (e.ColumnIndex == 5 && e.RowIndex >= row)
            {
                if (e.Value != null && double.TryParse(e.Value.ToString(), out double cellValue))
                {
                    e.Value = cellValue.ToString("N0");
                    e.FormattingApplied = true;
                }
            }
        }

        private void txtHB_KeyPress_2(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }

        private void txtHJ_KeyPress_2(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }

        private void txtStok_KeyPress_2(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }

        private void txtHB_TextChanged_2(object sender, EventArgs e)
        {
            try
            {
                txtHB.Text = string.Format("{0:n0}", double.Parse(txtHB.Text));
                txtHB.SelectionStart = txtHB.Text.Length;
            }
            catch (Exception ex)
            {

            }
        }

        private void txtHJ_TextChanged_2(object sender, EventArgs e)
        {
            try
            {
                txtHJ.Text = string.Format("{0:n0}", double.Parse(txtHJ.Text));
                txtHJ.SelectionStart = txtHJ.Text.Length;
            }
            catch (Exception ex)
            {

            }
        }

        private void txtStok_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
                txtStok.Text = string.Format("{0:n0}", double.Parse(txtStok.Text));
                txtStok.SelectionStart = txtStok.Text.Length;
            }
            catch (Exception ex)
            {

            }
        }
    }
}
