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
    public partial class Unos_Knjige : Form
    {
        public Unos_Knjige()
        {
            InitializeComponent();
        }

        private void txtAutor_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtp1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtNaslov_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbZanr_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void nm1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void chb1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnSpremi_Click(object sender, EventArgs e)
        {
            string zapis = $"{txtNaslov.Text}|{txtAutor.Text}|{dtp1.Value.Year}|{cbZanr.Text}|{nm1.Value}|{(chb1.Checked ? "Da" : "Ne")}";
            Admin.SaveBook(zapis);

            MessageBox.Show("Knjiga je uspješno spremljena!");
            this.Close();
        }

        

        private void btnOdustani_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
