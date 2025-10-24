using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Weighing_Application
{
    public partial class Form2 : Form
    {
        SqlConnection con = new SqlConnection(
     "Data Source=DESKTOP-BIQDDVS;Initial Catalog=Weighing Application;Integrated Security=True;TrustServerCertificate=True;");

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void Addbutton_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO Brand(BrandName, DateTime) VALUES(@BrandName, @DateTime)";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@BrandName", Brandnametxtbox.Text);
                cmd.Parameters.AddWithValue("@Datetime", dateTimePicker1.Value);  // ✅ Fixed name
                                                                                  // Removed @UniqueID because it's not in the INSERT query
                try
                {
                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show("Data Saved Successfully");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error, Data Not Saved: " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }
        private void Refreshbutton_Click(object sender, EventArgs e)
        {
            con.Open();
            string Query = "SELECT * FROM Brand";
            SqlDataAdapter sda = new SqlDataAdapter(Query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
        }

        internal void LoadData()
        {
            throw new NotImplementedException();
        }
    }
}
