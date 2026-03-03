using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemTokoKelontong
{
    public partial class frmUser : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemTokoKelontong.Properties.Resources.koneksi.ToString());
        public SqlDataReader rs;
        public SqlCommand cmd;
        public frmUser()
        {
            koneksi.Close();
            InitializeComponent();
            kosong();
            nonaktif();
            tampilkan();
        }

        private void tampilkan()
        {
            SqlDataAdapter da = new SqlDataAdapter("select id_user as [ID User],nama_user as [Nama User],sandi as Sandi,akses as Akses from t_user", koneksi);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvTampil.DataSource = ds.Tables[0];
        }

        private void kosong()
        {
            txtID.Clear();
            txtNama.Clear();
            txtSandi.Clear();
            cmbAkses.SelectedIndex = 0;
            cmbCari.SelectedIndex = 0;
        }

        private void cari()
        {
            String sql;
            if (cmbCari.Text == "ID User")
            {
                sql = "select id_user as [ID User],nama_user as [Nama User],sandi as Sandi,akses as Akses from t_user where id_user like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Nama User")
            {
                sql = "select id_user as [ID User],nama_user as [Nama User],sandi as Sandi,akses as Akses from t_user where nama_user like '%" + txtCari.Text + "%'";
            }
            else
            {
                sql = "select id_user as [ID User],nama_user as [Nama User],sandi as Sandi,akses as Akses from t_user where akses like '%" + txtCari.Text + "%'";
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
            txtSandi.Text = dgvTampil.Rows[row].Cells[2].Value.ToString();
            cmbAkses.Text = dgvTampil.Rows[row].Cells[3].Value.ToString();
        }

        private void kodeotomatis()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from t_user order by id_user desc", koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();

            if (rs.HasRows)
            {
                String kode = rs["id_user"].ToString();
                int valkode = int.Parse(kode.Substring(2, 3));
                String kodef = (valkode + 1).ToString();

                if (kodef.Length == 1)
                {
                    txtID.Text = "US00" + kodef;
                }
                else if (kodef.Length == 2)
                {
                    txtID.Text = "US0" + kodef;
                }
                else if (kodef.Length == 3)
                {
                    txtID.Text = "US" + kodef;
                }
            }
            else
            {
                txtID.Text = "US001";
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
            txtSandi.Enabled = false;
            cmbAkses.Enabled = false;

            btnTambah.Enabled = true;
            btnSimpan.Enabled = false;
            btnUbah.Enabled = false;
            btnBatal.Enabled = false;
            btnHapus.Enabled = false;
        }

        private void aktif()
        {
            txtNama.Enabled = true;
            txtSandi.Enabled = true;
            cmbAkses.Enabled = true;

            btnTambah.Enabled = false;
            btnSimpan.Enabled = true;
            btnUbah.Enabled = true;
            btnBatal.Enabled = true;
            btnHapus.Enabled = true;
        }

        private void simpan()
        {
            koneksi.Open();
            String sandi = GetMD5(txtSandi.Text);
            cmd = new SqlCommand("insert into t_user values ('" + txtID.Text + "','" +
                                 txtNama.Text + "','" +
                                 sandi + "','" +
                                 cmbAkses.SelectedItem + "')", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data berhasil disimpan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            koneksi.Close();
        }

        private void ubah()
        {
            koneksi.Open();
            String sandi = GetMD5(txtSandi.Text);
            cmd = new SqlCommand("update t_user set nama_user = '" + txtNama.Text +
                                 "', sandi = '" + sandi +
                                 "', akses = '" + cmbAkses.SelectedItem +
                                 "' where id_user = '" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data berhasil diubah", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            koneksi.Close();
        }

        private void hapus()
        {
            koneksi.Open();
            cmd = new SqlCommand("delete t_user where id_user = '" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data berhasil dihapus", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            koneksi.Close();
        }


        private string GetMD5(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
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

        private void btnBatal_Click(object sender, EventArgs e)
        {
            
        }

        private void btnBatal_Click_1(object sender, EventArgs e)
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

        private void txtNama_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void frmUser_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtHB_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtNama_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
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
                MessageBox.Show("Nama User mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtSandi.Text == "")
            {
                MessageBox.Show("Sandi mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnHapus_Click(object sender, EventArgs e)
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

        private void btnBatal_Click_2(object sender, EventArgs e)
        {
            kosong();
            nonaktif();
            tampilkan();
        }

        private void txtNama_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            e.Handled = (e.KeyChar == (char)Keys.Space);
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

        private void btnKeluar_Click_1(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
