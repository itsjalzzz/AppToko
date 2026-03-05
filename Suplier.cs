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
    
    public partial class Suplier : Form
    {
        public koneksi koneksi = new koneksi();
        public Suplier()
        {
            InitializeComponent();
        }

        private void TampilData()
        {
            string query = "SELECT * FROM Suplierr";

            try
            {
                SqlCommand cmd = new SqlCommand(query, koneksi.conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvSuplier.Columns.Clear();   
                dgvSuplier.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void clearData()
        {
            txtId.Text = "";
            txtAlamat.Text = "";
            txtContact.Text = "";
            txtEmail.Text = "";
            txtNo.Text = "";
            txtEmail.Text = "";
            txtAlamat.Text = "";
        }

        private void Suplier_Load(object sender, EventArgs e)
        {
            koneksi.Open();
            TampilData();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string error = "";
            if (txtNama.Text == "")
            {
                error += "Nama harus diisi. \n";
            }
            if (txtContact.Text == "")
            {
                error += "Contact Person harus diisi. \n";
            }

            if (txtNo.Text == "")
            {
                error += "No Telepon harus diisi. \n";
            }
            if (txtEmail.Text == "")
            {
                error += "Email harus diisi. \n";
            }
            if (txtAlamat.Text == "")
            {
                error += "Alamat harus diisi. \n";
            }

            if (error == "")
            {
                string query = "INSERT INTO Suplierr (NamaSuplier, ContactPerson, NoTelepon, Email, Alamat)" +
                            " VALUES (@NamaSuplier, @ContactPerson, @NoTelepon, @Email, @Alamat)";
                SqlCommand cmd = new SqlCommand(query, koneksi.conn);
                cmd.Parameters.AddWithValue("@NamaSuplier", txtNama.Text);
                cmd.Parameters.AddWithValue("@ContactPerson", txtContact.Text);
                cmd.Parameters.AddWithValue("@NoTelepon", txtNo.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@Alamat", txtAlamat.Text);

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

        private void dgvSuplier_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int baris = dgvSuplier.SelectedRows[0].Index;
            var barisData = dgvSuplier.Rows[baris];
            txtId.Text = barisData.Cells[0].Value.ToString();
            txtNama.Text = barisData.Cells[1].Value.ToString();
            txtContact.Text = barisData.Cells[2].Value.ToString();
            txtNo.Text = barisData.Cells[3].Value.ToString();
            txtEmail.Text = barisData.Cells[4].Value.ToString();
            txtAlamat.Text = barisData.Cells[5].Value.ToString();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (txtNama.Text == "")
            {
                MessageBox.Show("Pilih data terlebih dahulu!!");
                return;
            }
            else
            {
                string query = "DELETE FROM Suplierr WHERE IdSuplier = @IdSuplier";
                SqlCommand cmd = new SqlCommand(query, koneksi.conn);
                cmd.Parameters.AddWithValue("@IdSuplier", txtId.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Berhasil menghapus data Suplier");
                TampilData();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string error = "";
            if (txtNama.Text == "")
            {
                error += "Nama harus diisi. \n";
            }
            if (txtContact.Text == "")
            {
                error += "Contact harus diisi. \n";
            }
            if (txtNo.Text == "")
            {
                error += "No Telepon harus diisi. \n";
            }
            if (txtEmail.Text == "")
            {
                error += "Email harus diisi. \n";
            }
            if (txtAlamat.Text == "")
            {
                error += "Alamat harus diisi. \n";
            }

            if (error == "")
            {
                string query = "UPDATE Suplierr SET " +
                    "NamaSuplier = @NamaSuplier, " +
                    "ContactPerson = @ContactPerson, " +
                    "NoTelepon = @NoTelepon, " +
                    "Email = @Email, " +
                    "Alamat = @Alamat WHERE IdSuplier = @IdSuplier";
                SqlCommand cmd = new SqlCommand(query, koneksi.conn);
                cmd.Parameters.AddWithValue("@NamaSuplier", txtNama.Text);
                cmd.Parameters.AddWithValue("@ContactPerson", txtContact.Text);
                cmd.Parameters.AddWithValue("@NoTelepon", txtNo.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@Alamat", txtAlamat.Text);
               cmd.Parameters.AddWithValue("@IdSuplier", txtId.Text);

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
            txtAlamat.Text = "";
            txtContact.Text = "";
            txtEmail.Text = "";
            txtNo.Text = "";
            txtEmail.Text = "";
            txtAlamat.Text = "";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            new Menu().Show();
            this.Hide();
        }

        private void dgvSuplier_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
