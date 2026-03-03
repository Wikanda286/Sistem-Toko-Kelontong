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
    public partial class frmLogin : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemTokoKelontong.Properties.Resources.koneksi.ToString());
        public SqlDataReader rs;
        public SqlCommand cmd;
        public static string id;
        public static string akses;
        public static string username;
        public frmLogin()
        {
            koneksi.Close();
            InitializeComponent();
            label1.Parent = pictureBox1;
            label2.Parent = pictureBox1;
            label3.Parent = pictureBox1;
            label4.Parent = pictureBox1;
            btnBatal.Parent = pictureBox1;
        }

        private void bersih()
        {
            txtNama.Clear();
            txtSandi.Clear();
            txtNama.Focus();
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

        private void masuk()
        {
            koneksi.Open();

            String sandi = GetMD5(txtSandi.Text);

            SqlDataAdapter da = new SqlDataAdapter("select * from t_user where nama_user = '" + txtNama.Text + "' and sandi = '" + sandi + "'", koneksi);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                this.Hide();
                frmMenu frm = new frmMenu();
                frm.ShowDialog();
                koneksi.Close();
            }
            else
            {
                MessageBox.Show("Kombinasi nama pengguna dan sandi salah silahkan coba lagi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                bersih();
            }
            koneksi.Close();
        }

        private void getAkses()
        {
            koneksi.Open();

            String sandi = GetMD5(txtSandi.Text);

            cmd = new SqlCommand("select * from t_user where nama_user = '" + txtNama.Text + "' and sandi = '" + sandi + "'", koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();

            if (rs.HasRows)
            {
                id = rs["id_user"].ToString();
                akses = rs["akses"].ToString();
                username = rs["nama_user"].ToString();
            }

            rs.Close();
            cmd.Dispose();
            koneksi.Close();
        }


        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnMasuk_Click(object sender, EventArgs e)
        {
            if (txtNama.Text == "")
            {
                MessageBox.Show("Nama Pengguna mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtSandi.Text == "")
            {
                MessageBox.Show("Sandi mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                getAkses();
                masuk();
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            bersih();
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void txtNama_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = (e.KeyChar == (char)Keys.Space);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtNama_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvTampil_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
