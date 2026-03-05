using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AppToko
{
    public partial class Penjualan : Form
    {
       // public koneksi koneksi = new koneksi();
        public string ConString = "Data Source=LAB-PDA-97\\SQLEXPRESS; Initial Catalog=AppToko; uid=sa; pwd=pplg";
        public Penjualan()
        {
            InitializeComponent();
        }

        void loadBarang() 
        {
            SqlConnection conn = new SqlConnection(ConString);
            try 
            {
                conn.Open();

                SqlDataAdapter barang = new SqlDataAdapter("SELECT IdBarang,NamaBarang, HargaJual FROM Barang", conn);

                DataTable dt = new DataTable();
                barang.Fill(dt);

                cmbBarang.DataSource = dt;
                cmbBarang.DisplayMember = "NamaBarang";
                cmbBarang.ValueMember = "IdBarang";

                conn.Close();
            }catch(Exception ex)
            {
                MessageBox.Show("Terjadi Kesalahan " + ex.Message);
            }
        }

        private void TampilData() 
        {
            string query = "SELECT * FROM Penjualan";
            try
            {
                SqlConnection conn = new SqlConnection(ConString);
                conn.Open();

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);
                dgvPenjualan.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


        private void savePenjualan()
        {

            SqlConnection conn = new SqlConnection(ConString);
            conn.Open();

            SqlCommand cmd = new SqlCommand("INSERT INTO Penjualan (TanggalPenjualan, IdBarang, JumlahJual, JumlahHarga) " +
           "VALUES (@TanggalPenjualan, @IdBarang, @JumlahJual, @JumlahHarga)", conn);

            cmd.Parameters.AddWithValue("@TanggalPenjualan", dtpPenjualan.Value);
            cmd.Parameters.AddWithValue("@IdBarang", cmbBarang.SelectedValue);
            cmd.Parameters.AddWithValue("@JumlahJual", int.Parse(txtJumlahJual.Text));   
            cmd.Parameters.AddWithValue("@JumlahHarga", decimal.Parse(txtJumlahHarga.Text));

            cmd.ExecuteNonQuery();

            conn.Close();
           
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBarang.SelectedIndex >= 0)
            {
                DataRowView row = (DataRowView)cmbBarang.SelectedItem;
                txtHargaJual.Text = row["HargaJual"].ToString();
            }
        }

        private void Penjualan_Load(object sender, EventArgs e)
        {
            loadBarang();
            TampilData();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            TampilData();
            savePenjualan();
        }

        private void txtJumlahJual_TextChanged(object sender, EventArgs e)
        {
              int jumlah;
              decimal harga;

            if (int.TryParse(txtJumlahJual.Text, out jumlah) &&
                decimal.TryParse(txtHargaJual.Text, out harga))
            {
                txtJumlahHarga.Text = (jumlah * harga).ToString();
            }
            else
            {
                txtJumlahHarga.Text = "";
            }
        }

        private void dgvPenjualan_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dgvPenjualan.CurrentRow != null)
            {
                var barisData = dgvPenjualan.CurrentRow;
                txtId.Text = barisData.Cells["IdPenjualan"].Value.ToString();
                //cmbBarang.Text = barisData.Cells["NamaBarang"].Value.ToString();
                txtJumlahHarga.Text = barisData.Cells["JumlahHarga"].Value.ToString();
               // txtHargaJual.Text = barisData.Cells["HargaJual"].Value.ToString();
                txtJumlahJual.Text = barisData.Cells["JumlahJual"].Value.ToString();
            }
            else
            {
                MessageBox.Show("Pilih data terlebih dahulu!");
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Pilih data terlebih dahulu!!");
                return;
            }
            else
            {
                SqlConnection conn = new SqlConnection(ConString);
                conn.Open();

                string query = "DELETE FROM Penjualan WHERE IdPenjualan = @IdPenjualan";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdPenjualan", txtId.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Berhasil menghapus data Penjualan");
                TampilData();
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            txtId.Text = "";
            cmbBarang.Text = "";
            txtJumlahHarga.Text = "";
            txtHargaJual.Text = "";
            txtJumlahJual.Text = "";
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string error = "";
            if (cmbBarang.Text == "")
            {
                error += "Nama Barang harus diisi. \n";
            }
            if (txtHargaJual.Text == "")
            {
                error += "Harga Beli harus diisi. \n";
            }
            if (txtJumlahJual.Text == "")
            {
                error += "Jumlah Jual harus diisi. \n";
            }

            if (error == "")
            {
                SqlConnection conn = new SqlConnection(ConString);
                conn.Open();

                string query = "UPDATE Penjualan SET " +
                    "TanggalPenjualan = @TanggalPenjualan, " +
                    "JumlahJual = @JumlahJual, " +
                    "JumlahHarga = @JumlahHarga WHERE IdPenjualan = @IdPenjualan";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TanggalPenjualan", dtpPenjualan.Value);
                cmd.Parameters.AddWithValue("@JumlahJual", txtJumlahJual.Text);
                cmd.Parameters.AddWithValue("@JumlahHarga", txtJumlahHarga.Text);
                cmd.Parameters.AddWithValue("@IdPenjualan", txtId.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Berhasil mengupdate data Admin");
                TampilData();
            }
            else
            {
                MessageBox.Show(error);
            }
        }

        private void btnTutup_Click(object sender, EventArgs e)
        {
            new Menu().Show();
            this.Hide();
        }
    }
}
