using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace AppToko
{
    public partial class Barang : Form
    {
        public koneksi koneksi = new koneksi();
        public Barang()
        {
            InitializeComponent();
        }

        private void TampilData()
        {
            string query = "SELECT * FROM Barang";
            try
            {

                SqlCommand cmd = new SqlCommand(query, koneksi.conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);
                dgvBarang.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void clearData()
        {
            txtId.Text = "";
            txtNamaBarang.Text = "";
            txtHargaBeli.Text = "";
            txtHargaJual.Text = "";
            txtStok.Text = "";
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string error = "";
            if (txtNamaBarang.Text == "")
            {
                error += "Nama Barang harus diisi. \n";
            }
            if (txtHargaBeli.Text == "")
            {
                error += "Harga Beli harus diisi. \n";
            }

            if (txtHargaJual.Text == "")
            {
                error += "Harga Jual harus diisi. \n";
            }
            if (txtStok.Text == "")
            {
                error += "Stok harus diisi. \n";
            }


            if (error == "")
            {
                string query = "INSERT INTO Barang (NamaBarang, HargaBeli, HargaJual, Stok)" +
                            " VALUES (@NamaBarang, @HargaBeli, @HargaJual, @Stok)";
                SqlCommand cmd = new SqlCommand(query, koneksi.conn);
                cmd.Parameters.AddWithValue("@NamaBarang", txtNamaBarang.Text);
                cmd.Parameters.AddWithValue("@HargaBeli", txtHargaBeli.Text);
                cmd.Parameters.AddWithValue("@HargaJual", txtHargaJual.Text);
                cmd.Parameters.AddWithValue("@Stok", txtStok.Text);
                cmd.Parameters.AddWithValue("@IdBarang", txtId.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Berhasil menyimpan data Admin");
                TampilData();
                clearData();
            }


            else
            {
                MessageBox.Show(error);
            }
        }

        private void dgvBarang_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dgvBarang.CurrentRow != null)
            {
                var barisData = dgvBarang.CurrentRow;
                txtId.Text = barisData.Cells["IdBarang"].Value.ToString();
                txtNamaBarang.Text = barisData.Cells["NamaBarang"].Value.ToString();
                txtHargaBeli.Text = barisData.Cells["HargaBeli"].Value.ToString();
                txtHargaJual.Text = barisData.Cells["HargaJual"].Value.ToString();
                txtStok.Text = barisData.Cells["Stok"].Value.ToString();
            }
            else
            {
                MessageBox.Show("Pilih data terlebih dahulu!");
            }

        }

        private void Barang_Load(object sender, EventArgs e)
        {
            koneksi.Open();
            TampilData();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (txtNamaBarang.Text == "")
            {
                MessageBox.Show("Pilih data terlebih dahulu!!");
                return;
            }
            else
            {
                string query = "DELETE FROM Barang WHERE IdBarang = @IdBarang";
                SqlCommand cmd = new SqlCommand(query, koneksi.conn);
                cmd.Parameters.AddWithValue("@IdBarang", txtId.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Berhasil menghapus data Barang");
                TampilData();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string error = "";
            if (txtNamaBarang.Text == "")
            {
                error += "Nama Barang harus diisi. \n";
            }
            if (txtHargaBeli.Text == "")
            {
                error += "Harga Beli harus diisi. \n";
            }
            if (txtHargaJual.Text == "")
            {
                error += "Harga Jual harus diisi. \n";
            }
            if (txtStok.Text == "")
            {
                error += "Stok harus diisi. \n";
            }

            if (error == "")
            {
                string query = "UPDATE Barang SET " +
                    "NamaBarang = @NamaBarang, " +
                    "HargaBeli = @HargaBeli, " +
                    "HargaJual = @HargaJual, " +
                    "Stok = @Stok WHERE IdBarang = @IdBarang";
                SqlCommand cmd = new SqlCommand(query, koneksi.conn);
                cmd.Parameters.AddWithValue("@NamaBarang", txtNamaBarang.Text);
                cmd.Parameters.AddWithValue("@HargaBeli", txtHargaBeli.Text);
                cmd.Parameters.AddWithValue("@HargaJual", txtHargaJual.Text);
                cmd.Parameters.AddWithValue("@Stok", txtStok.Text);
                cmd.Parameters.AddWithValue("@IdBarang", txtId.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Berhasil mengupdate data Admin");
                TampilData();
            }
            else
            {
                MessageBox.Show(error);
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            txtId.Text = "";
            txtNamaBarang.Text = "";
            txtHargaBeli.Text = "";
            txtHargaJual.Text = "";
            txtStok.Text = "";
        }

        private void btnTutup_Click(object sender, EventArgs e)
        {
            new Menu().Show();
            this.Hide();
        }

        private void dgvBarang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
