using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace biblioteka2
{
    public partial class Prikaz_knjige : Form
    {
        public Prikaz_knjige()
        {
            InitializeComponent();
        }

        private void lblPretraga_Click(object sender, EventArgs e)
        {

        }

        private void btnOsvjezi_Click(object sender, EventArgs e)
        {
            lstKnjige.DataSource = Admin.GetAllAsStrings();
        }

        private void txtPretraga_TextChanged(object sender, EventArgs e)
        {

        }

        private void lstKnjige_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstKnjige.SelectedItem != null)
                MessageBox.Show(lstKnjige.SelectedItem.ToString(), "Detalji knjige");
        }

        private void btnZatvori_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPretraga_Click(object sender, EventArgs e)
        {
            string upit = txtPretraga.Text.Trim();
            lstKnjige.DataSource = Admin.SearchByTitleOrAuthor(upit);
        }
    }
}
