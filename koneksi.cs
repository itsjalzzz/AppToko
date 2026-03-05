using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AppToko
{
    public class koneksi
    {
        public string ConString = "Data Source=LAB-PDA-97\\SQLEXPRESS; Initial Catalog=AppToko; uid=sa; pwd=pplg";
        public SqlConnection conn = null;
        public void Open()
        {
            try
            {
                conn = new SqlConnection(ConString);

                if (conn.State != System.Data.ConnectionState.Open
                    )
                {
                    conn.Open();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        public void Close()
        {
            try
            {
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
