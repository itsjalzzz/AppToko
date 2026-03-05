using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppToko
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void btnBarang_Click(object sender, EventArgs e)
        {
            new Barang().Show();
            this.Hide();
        }

        private void btnPenjualan_Click(object sender, EventArgs e)
        {
            new Penjualan().Show();
            this.Hide();
        }

        private void btnSuplier_Click(object sender, EventArgs e)
        {
            new Suplier().Show();
            this.Hide();
        }

        private void btnPembelian_Click(object sender, EventArgs e)
        {
            new Pembelian().Show();
            this.Hide();
        }
    }
}
