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
    public partial class Statistika_zanrova : Form
    {
        public Statistika_zanrova()
        {
            InitializeComponent();
        }

        private void btnZatvori_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnUcitaj_Click(object sender, EventArgs e)
        {
            lstStats.DataSource = Admin.GetCountByGenre();
        }

        private void lstStats_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
