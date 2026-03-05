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
    public partial class Pembelian : Form
    {
        public koneksi koneksi = new koneksi();
        public string ConString = "Data Source=LAB-PDA-97\\SQLEXPRESS; Initial Catalog=AppToko; uid=sa; pwd=pplg";
        public Pembelian()
        {
            InitializeComponent();
        }

        private void btnTutup_Click(object sender, EventArgs e)
        {
            new Menu().Show();
            this.Hide();
        }

        void loadPembelian()
        {
            SqlConnection conn = new SqlConnection(ConString);
            conn.Open();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Pembelian", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvPembelian.DataSource = dt;

            conn.Close();
        }


        void HitungTotal()
        {
            int jumlah;
            decimal harga;

            if (int.TryParse(txtJumlahBeli.Text, out jumlah) &&
                decimal.TryParse(txtJumlahBeli.Text, out harga))
            {
                txtJumlahHarga.Text = (jumlah * harga).ToString();
            }
            else
            {
                txtJumlahHarga.Text = "";
            }
        }

        private void txtJumlahBeli_TextChanged(object sender, EventArgs e)
        {
            HitungTotal();
        }

        void savePembelian()
        {
            SqlConnection conn = new SqlConnection(ConString);
            conn.Open();

            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Pembelian (TanggalPembelian, IdBarang, HargaBeli, JumlahBeli, TotalHarga) " +
            "VALUES (@TanggalPembelian, @IdBarang, @HargaBeli, @JumlahBeli, @TotalHarga)", conn);

            cmd.Parameters.AddWithValue("@TanggalPembelian", dtpPembelian.Value);
            cmd.Parameters.AddWithValue("@IdBarang", cbBarang.SelectedValue);
            cmd.Parameters.AddWithValue("@HargaBeli", decimal.Parse(txtHarga.Text));
            cmd.Parameters.AddWithValue("@JumlahBeli", int.Parse(txtJumlahBeli.Text));
            cmd.Parameters.AddWithValue("@TotalHarga", decimal.Parse(txtJumlahHarga.Text));

            cmd.ExecuteNonQuery();
            conn.Close();
        }


        void loadBarang()
        {
            SqlConnection conn = new SqlConnection(ConString);
            conn.Open();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT IdBarang, NamaBarang, HargaBeli FROM Barang", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cbBarang.DataSource = dt;
            cbBarang.DisplayMember = "NamaBarang";
            cbBarang.ValueMember = "IdBarang";

            conn.Close();
        }


        private void Pembelian_Load(object sender, EventArgs e)
        {
            loadBarang();
            loadPembelian();
        }

        private void cbBarang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbBarang.SelectedIndex >= 0)
            {
                DataRowView row = (DataRowView)cbBarang.SelectedItem;
                txtJumlahBeli.Text = row["JumlahBeli"].ToString();
            }
        }

        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            savePembelian();
            loadPembelian();
            MessageBox.Show("Data pembelian berhasil disimpan");
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {

        }
    }
}
