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
    public partial class frmSupplier : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemTokoKelontong.Properties.Resources.koneksi.ToString());
        public SqlDataReader rs;
        public SqlCommand cmd;
        public frmSupplier()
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
            btnBatal.Parent = pictureBox1;

        }

        private void tampilkan()
        {
            SqlDataAdapter da = new SqlDataAdapter("select id_supplier as [ID Supplier],nama_supplier as [Nama Supplier],telepon as [Nomor Telepon]," +
                                                   "alamat as [Alamat] from t_supplier", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void kosong()
        {
            txtID.Clear();
            txtNama.Clear();
            txtAlamat.Clear();
            txtNo.Clear();

            cmbCari.SelectedIndex = 0;
        }

        private void cari()
        {
            String sql;
            if (cmbCari.Text == "ID Supplier")
            {
                sql = "select id_supplier as [ID Supplier],nama_supplier as [Nama Supplier],telepon as [Nomor Telepon]," +
                      "alamat as [Alamat] from t_supplier where id_supplier like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Nama Supplier")
            {
                sql = "select id_supplier as [ID Supplier],nama_supplier as [Nama Supplier],telepon as [Nomor Telepon]," +
                      "alamat as [Alamat] from t_supplier where nama_supplier like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Nomor Telepon")
            {
                sql = "select id_supplier as [ID Supplier],nama_supplier as [Nama Supplier],telepon as [Nomor Telepon]," +
                      "alamat as [Alamat] from t_supplier where telepon like '%" + txtCari.Text + "%'";
            }
            else
            {
                sql = "select id_supplier as [ID Supplier],nama_supplier as [Nama Supplier],telepon as [Nomor Telepon]," +
                      "alamat as [Alamat] from t_supplier where alamat like '%" + txtCari.Text + "%'";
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
            txtAlamat.Text = dgvTampil.Rows[row].Cells[3].Value.ToString();
            txtNo.Text = dgvTampil.Rows[row].Cells[2].Value.ToString();
        }

        private void kodeotomatis()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from t_supplier order by id_supplier desc", koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();

            if (rs.HasRows)
            {
                String kode = rs["id_supplier"].ToString();
                int valkode = int.Parse(kode.Substring(2, 3));
                String kodef = (valkode + 1).ToString();

                if (kodef.Length == 1)
                {
                    txtID.Text = "SP00" + kodef;
                }
                else if (kodef.Length == 2)
                {
                    txtID.Text = "SP0" + kodef;
                }
                else if (kodef.Length == 3)
                {
                    txtID.Text = "SP" + kodef;
                }
            }
            else
            {
                txtID.Text = "SP001";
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
            txtAlamat.Enabled = false;
            txtNo.Enabled = false;

            btnTambah.Enabled = true;
            btnSimpan.Enabled = false;
            btnUbah.Enabled = false;
            btnHapus.Enabled = false;
            btnBatal.Enabled = false;
        }

        private void aktif()
        {
            txtNama.Enabled = true;
            txtAlamat.Enabled = true;
            txtNo.Enabled = true;

            btnTambah.Enabled = false;
            btnSimpan.Enabled = true;
            btnUbah.Enabled = true;
            btnHapus.Enabled = true;
            btnBatal.Enabled = true;
        }

        private void simpan()
        {
            koneksi.Open();
            cmd = new SqlCommand("insert into t_supplier values ('" + txtID.Text + "','" +
                                 txtNama.Text + "','" +
                                 txtNo.Text + "','" +
                                 txtAlamat.Text + "')", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data berhasil disimpan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            koneksi.Close();
        }

        private void ubah()
        {
            koneksi.Open();
            cmd = new SqlCommand("update t_supplier set nama_supplier = '" + txtNama.Text +
                                 "', telepon = '" + txtNo.Text +
                                 "', alamat = '" + txtAlamat.Text +
                                 "' where id_supplier = '" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data berhasil diubah", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            koneksi.Close();
        }

        private void hapus()
        {
            koneksi.Open();
            cmd = new SqlCommand("delete t_supplier where id_supplier = '" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data berhasil dihapus", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            koneksi.Close();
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

        private void dgvTampil_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void txtNama_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtNama_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void txtNama_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnTambah_Click_1(object sender, EventArgs e)
        {
            aktif();
            kodeotomatis();
            btnUbah.Enabled = false;
            btnHapus.Enabled = false;
        }

        private void dgvTampil_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            aktif();
            ambilData();
            btnSimpan.Enabled = false;
        }

        private void btnSimpan_Click_1(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Silahkan klik tombol tambah terlebih dahulu", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtNama.Text == "")
            {
                MessageBox.Show("Nama Supplier mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtAlamat.Text == "")
            {
                MessageBox.Show("Alamat Supplier mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtNo.Text == "")
            {
                MessageBox.Show("Nomor Telepon Supplier mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult ask = MessageBox.Show("Yakin data akan disimpan ?", "Simpan Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (ask == DialogResult.Yes)
                {
                    simpan();
                    kosong();
                    nonaktif();
                }
                tampilkan();
            }
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            cari();
        }

        private void btnUbah_Click_1(object sender, EventArgs e)
        {
            DialogResult ask = MessageBox.Show("Yakin data akan diubah ?", "Simpan Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ask == DialogResult.Yes)
            {
                ubah();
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

        private void btnKeluar_Click_1(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
