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
    public partial class Glavna : Form
    {
        public Glavna()
        {
            InitializeComponent();
        }

        private void btnUnos_Click(object sender, EventArgs e)
        {
            new Unos_Knjige().ShowDialog();
        }

        private void btnPrikaz_Click(object sender, EventArgs e)
        {
            new Prikaz_knjige().ShowDialog();
        }

        private void btnStat_Click(object sender, EventArgs e)
        {
            new Statistika_zanrova().ShowDialog();
        }

        private void btnIzlaz_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
