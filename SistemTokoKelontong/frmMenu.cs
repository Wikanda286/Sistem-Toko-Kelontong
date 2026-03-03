using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemTokoKelontong
{
    public partial class frmMenu : Form
    {
        private int childFormNumber = 0;

        public frmMenu()
        {
            InitializeComponent();
        }

        private void ShowNewForm(object sender, EventArgs e)
        {
            Form childForm = new Form();
            childForm.MdiParent = this;
            childForm.Text = "Window " + childFormNumber++;
            childForm.Show();
        }

        private void OpenFile(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
            }
        }

        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void ToolBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }

        private void bARANGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBarang frm = new frmBarang();
            frm.ShowDialog();
        }

        private void sUPPLIERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSupplier frm = new frmSupplier();
            frm.ShowDialog();
        }

        private void pENGGUNAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUser frm = new frmUser();
            frm.ShowDialog();
        }

        private void pEMBELIANToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBeli frm = new frmBeli();
            frm.ShowDialog();
        }

        private void pENJUALANToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmJual frm = new frmJual();
            frm.ShowDialog();
        }

        private void lAPORANPEMBELIANToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLapBeli frm = new frmLapBeli();
            frm.ShowDialog();
        }

        private void lAPORANPENJUALANToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLapJual frm = new frmLapJual();
            frm.ShowDialog();
        }

        private void kELUARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Dispose();
            frmLogin frm = new frmLogin();
            frm.ShowDialog();
        }

        

        private void frmMenu_Load(object sender, EventArgs e)
        {
            if (frmLogin.akses == "Kasir")
            {
                mASTERToolStripMenuItem.Visible = false;
            }

            MessageBox.Show("Selamat datang " + frmLogin.username.ToString() + " \n Terima kasih sudah menggunakan program kami :)", "Welcome ", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void menuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void mASTERToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void lAPORANSTOKToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLapStok frm = new frmLapStok();
            frm.ShowDialog();
        }
    }
}
