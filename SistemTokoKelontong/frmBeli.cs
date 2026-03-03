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
    public partial class frmBeli : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemTokoKelontong.Properties.Resources.koneksi.ToString());
        public SqlDataReader rs;
        public SqlCommand cmd;
        public frmBeli()
        {
            koneksi.Close();
            InitializeComponent();
            nonaktif();
            kodeOtomatis();
            getIdUser();
            getIdSup();
            getBarang();
            getHarga();
            groupBox1.Parent = pictureBox1;
            groupBox2.Parent = pictureBox1;
        }
        private void nonaktif()
        {
            txtId.Enabled = false;
            txtIDTD.Enabled = false;
            txtTHarga.Enabled = false;
            txtJumHarga.Enabled = false;
            dcTgl.Value = DateTime.Now;
        }

        private void kodeOtomatis()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from t_transaksi order by id_transaksi desc",koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();

            if(rs.HasRows)
            {
                string kode = rs["id_transaksi"].ToString();
                int valkode = int.Parse(kode.Substring(9,3));
                string kodef = (valkode + 1).ToString();

                if (kodef.Length == 1)
                {
                    txtId.Text = "TRS" + dcTgl.Value.ToString("MMyy") + ".000" + kodef;
                    txtIDTD.Text = "TRS" + dcTgl.Value.ToString("MMyy") + ".000" + kodef;
                }
                else if (kodef.Length == 2)
                {
                    txtId.Text = "TRS" + dcTgl.Value.ToString("MMyy") + ".00" + kodef;
                    txtIDTD.Text = "TRS" + dcTgl.Value.ToString("MMyy") + ".00" + kodef;
                }
                else if (kodef.Length == 3)
                {
                    txtId.Text = "TRS" + dcTgl.Value.ToString("MMyy") + ".0" + kodef;
                    txtIDTD.Text = "TRS" + dcTgl.Value.ToString("MMyy") + ".0" + kodef;
                }
            }
            else
            {
                txtId.Text = "TRS" + dcTgl.Value.ToString("MMyy") + ".0001";
                txtIDTD.Text = "TRS" + dcTgl.Value.ToString("MMyy") + ".0001";
            }

            rs.Close();
            cmd.Dispose();
            koneksi.Close();
        }

        private void getIdUser()
        {
            txtIdUser.Text = frmLogin.id.ToString();
        }

        private void getIdSup()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from t_supplier", koneksi);
            rs = cmd.ExecuteReader();

            if (rs.HasRows)
            {
                while (rs.Read())
                {
                    cmbIdSup.Items.Add(rs["id_supplier"] + " - " + rs["nama_supplier"]);
                }
            }
            rs.Close();
            cmd.Dispose();
            cmbIdSup.SelectedIndex = 0;
            koneksi.Close();
        }

        private void getBarang()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from t_barang",koneksi);
            rs = cmd.ExecuteReader();

            if(rs.HasRows) 
            {
                while (rs.Read())
                {
                    cmbBarang.Items.Add(rs["id_barang"] + " - " + rs["nama_barang"]);
                }
            }
            rs.Close();
            cmd.Dispose();
            cmbBarang.SelectedIndex = 0;
            koneksi.Close();
        }

        private void getHarga()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from t_barang where id_barang = '" + cmbBarang.Text.Substring(0,5) + "'",koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();

            if (rs.HasRows)
            {
                txtHB.Text = string.Format("{0:n0}", double.Parse(rs["harga_pokok_penjualan"].ToString()));
                txtHJ.Text = string.Format("{0:n0}", double.Parse(rs["harga_penjualan"].ToString()));
            }
            
            rs.Close();
            cmd.Dispose();
            koneksi.Close();
        }

        float total;
        int stok;

        private void tambah()
        {
            int row = dgvTampil.Rows.Add();
            dgvTampil.Rows[row].Cells[0].Value = txtId.Text;
            dgvTampil.Rows[row].Cells[1].Value = cmbIdSup.Text.Substring(0, 5);
            dgvTampil.Rows[row].Cells[2].Value = cmbBarang.Text.Substring(0,5);
            dgvTampil.Rows[row].Cells[3].Value = cmbBarang.Text.Substring(8);
            dgvTampil.Rows[row].Cells[4].Value = txtHB.Text.Replace(",","");
            dgvTampil.Rows[row].Cells[5].Value = txtHJ.Text.Replace(",", "");
            dgvTampil.Rows[row].Cells[6].Value = txtQTY.Text.Replace(",", "");
            dgvTampil.Rows[row].Cells[7].Value = txtJumHarga.Text.Replace(",", "");

            float totalH = float.Parse(txtJumHarga.Text);
            total += totalH;
            txtTHarga.Text = string.Format("{0:n0}", double.Parse(total.ToString()));
        }

        int s;
        private void proses()
        {
            koneksi.Open();
            SqlTransaction transaksi = koneksi.BeginTransaction();
            try
            {
                cmd = new SqlCommand("insert into t_transaksi(id_transaksi,tgl_transaksi,id_user,status,total_bayar) values ('" + txtId.Text + "','" +
                                     dcTgl.Value.ToString("yyyy-MM-dd") + "','" +
                                     txtIdUser.Text + "','" +
                                     "Beli" + "','" +
                                     txtTHarga.Text.Replace(",", "") + "')", koneksi, transaksi);
                cmd.ExecuteNonQuery();

                for (int i = 0; i < dgvTampil.Rows.Count; i++)
                {

                    cmd = new SqlCommand("update t_barang set stok = stok + '" + dgvTampil.Rows[i].Cells[6].Value.ToString().Replace(",", "") + "' where id_barang = '" + dgvTampil.Rows[i].Cells[2].Value.ToString().Substring(0, 5) + "'", koneksi, transaksi);
                    cmd.ExecuteNonQuery();

                    cmd = new SqlCommand("select * from t_stok where id_barang = '" + dgvTampil.Rows[i].Cells[2].Value.ToString().Substring(0, 5) + "' order by id_stok desc", koneksi, transaksi);
                    rs = cmd.ExecuteReader();
                    rs.Read();
                    if (rs.HasRows)
                    {
                        s = int.Parse(rs["jumlah_stok"].ToString());
                    }
                    rs.Close();
                    cmd.Dispose();


                    int stok = s + int.Parse(dgvTampil.Rows[i].Cells[6].Value.ToString().Replace(",", ""));

                    cmd = new SqlCommand("insert into t_stok(jumlah_stok,id_barang,nama_barang,stok_masuk,tanggal) values ('" + stok.ToString() + "','" +
                                         dgvTampil.Rows[i].Cells[2].Value.ToString() + "','" +
                                         dgvTampil.Rows[i].Cells[3].Value.ToString() + "','" +
                                         dgvTampil.Rows[i].Cells[6].Value.ToString().Replace(",","") + "','" +
                                         dcTgl.Value.ToString("yyyy-MM-dd") + "')" , koneksi, transaksi);
                    cmd.ExecuteNonQuery();

                    cmd = new SqlCommand("insert into t_dtransaksi(id_transaksi,id_supplier,id_barang,nama_barang,harga_pokok_penjualan,harga_penjualan,jml_beli,jml_harga) values ('" +
                                         dgvTampil.Rows[i].Cells[0].Value + "','" +
                                         dgvTampil.Rows[i].Cells[1].Value.ToString() + "','" +
                                         dgvTampil.Rows[i].Cells[2].Value.ToString() + "','" +
                                         dgvTampil.Rows[i].Cells[3].Value.ToString() + "','" +
                                         dgvTampil.Rows[i].Cells[4].Value.ToString().Replace(",", "") + "','" +
                                         dgvTampil.Rows[i].Cells[5].Value.ToString().Replace(",", "") + "','" +
                                         dgvTampil.Rows[i].Cells[6].Value.ToString().Replace(",", "") + "','" +
                                         dgvTampil.Rows[i].Cells[7].Value.ToString().Replace(",", "") + "')", koneksi, transaksi);
                    cmd.ExecuteNonQuery();
                }

                transaksi.Commit();
                transaksi.Dispose();    
                koneksi.Close();
                MessageBox.Show("Data berhasil diproses", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvTampil.Rows.Clear();
                dgvTampil.DataSource = null;
                txtTHarga.Clear();
                txtHB.Clear();
                txtHJ.Clear();
                txtQTY.Clear();
                txtJumHarga.Clear();

            }
            catch (Exception e)
            {
                transaksi.Rollback();
                MessageBox.Show(e.Message);
                koneksi.Close();
            }
        }

        private void hapus()
        {
            float totalH = float.Parse(dgvTampil.CurrentRow.Cells[7].Value.ToString());
            total -= totalH;
            txtTHarga.Text = string.Format("{0:n0}",double.Parse(total.ToString()));
            dgvTampil.Rows.Remove(dgvTampil.CurrentRow);
        }

        private void setJumHarga()
        {
            try
            {
                float jumlah = float.Parse(txtQTY.Text);
                float harga = float.Parse(txtHB.Text);
                float tb = jumlah * harga;
                txtJumHarga.Text = string.Format("{0:n0}", double.Parse(tb.ToString()));
            }
            catch
            {

            }
        }

        private void bersih()
        {
            txtTHarga.Clear();
            txtHB.Clear();
            txtHJ.Clear();
            txtQTY.Clear();
            txtJumHarga.Clear();
            getHarga();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {

        }

        private void txtHB_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtHJ_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtQTY_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtJumHarga_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtHB_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void txtHJ_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void txtQTY_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void txtJumHarga_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            
        }

        private void cmbBarang_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbBarang_SelectionChangeCommitted(object sender, EventArgs e)
        {
            
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void txtTLaba_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void dgvTampil_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnTambah_Click_1(object sender, EventArgs e)
        {
            if (txtQTY.Text == "")
            {
                MessageBox.Show("Jumlah Beli mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtJumHarga.Text == "")
            {
                MessageBox.Show("Jumlah Barang mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                tambah();
            }
        }

        private void btnHapus_Click_1(object sender, EventArgs e)
        {
            if (dgvTampil.Rows.Count < 1)
            {
                MessageBox.Show("Silahkan tambah data terlebih dahulu", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnTambah.Focus();
            }
            else
            {
                hapus();
            }
        }

        private void cmbBarang_SelectionChangeCommitted_1(object sender, EventArgs e)
        {
            getHarga();
            setJumHarga();
        }

        private void txtQTY_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }

        private void txtJumHarga_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
                txtJumHarga.Text = string.Format("{0:n0}", double.Parse(txtJumHarga.Text));
                txtJumHarga.SelectionStart = txtJumHarga.Text.Length;
            }
            catch (Exception ex)
            {

            }
        }

        private void txtQTY_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
                txtQTY.Text = string.Format("{0:n0}", double.Parse(txtQTY.Text));
                txtQTY.SelectionStart = txtQTY.Text.Length;
            }
            catch (Exception ex)
            {

            }

            try
            {
                float jumlah = float.Parse(txtQTY.Text);
                float harga = float.Parse(txtHB.Text);
                float tb = jumlah * harga;
                txtJumHarga.Text = string.Format("{0:n0}", double.Parse(tb.ToString()));
            }
            catch
            {

            }
        }

        private void txtHJ_TextChanged_1(object sender, EventArgs e)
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

        private void txtHB_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
                txtHB.Text = string.Format("{0:n0}", double.Parse(txtHB.Text));
                txtHB.SelectionStart = txtHB.Text.Length;
            }
            catch (Exception ex)
            {

            }

            try
            {
                float jumlah = float.Parse(txtQTY.Text);
                float harga = float.Parse(txtHB.Text);
                float tb = jumlah * harga;
                txtJumHarga.Text = string.Format("{0:n0}", double.Parse(tb.ToString()));
            }
            catch
            {

            }
        }

        private void btnProses_Click(object sender, EventArgs e)
        {
            if (txtTHarga.Text == "")
            {
                MessageBox.Show("Silahkan tambah data terlebih dahulu", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnTambah.Focus();
            }
            else
            {
                proses();
                bersih();
                kodeOtomatis();
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
