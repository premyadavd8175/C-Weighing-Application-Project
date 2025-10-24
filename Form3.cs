using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Weighing_Application
{
    public partial class Form3 : Form
    {
        SqlConnection con = new SqlConnection(
  "Data Source=DESKTOP-BIQDDVS;Initial Catalog=Weighing Application;Integrated Security=True;TrustServerCertificate=True;");

        public Form3()
        {
            InitializeComponent();
        }
                
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string query = @"INSERT INTO QRCODE
        ([Brand Name], [Line Name], [Date of Packing], [Consume Before], [GROSS WT.], [TARE WT.], [NET WT.])
        VALUES (@BrandName, @LineName, @DateOfPacking, @ConsumeBefore, @GrossWT, @TareWT, @NetWT);";


            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@BrandName", Brandnametxtbox.Text);
                cmd.Parameters.AddWithValue("@LineName", Linenametxtbox.Text);
                cmd.Parameters.AddWithValue("@DateOfPacking", DateofPackingtxtbox.Text);
                cmd.Parameters.AddWithValue("@ConsumeBefore", Consumebeforetxtbox.Text);
                cmd.Parameters.AddWithValue("@GrossWT", GROSSwaittxtbox.Text);
                cmd.Parameters.AddWithValue("@TareWT", TAREwaittxtbox.Text);
                cmd.Parameters.AddWithValue("@NetWT", NETwaittxtbox.Text);
                try
                {
                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show("Data Saved Successfully");

                    string Query = "SELECT * FROM QRCODE";
                    SqlDataAdapter sda = new SqlDataAdapter(Query, con);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    dataGridView2.DataSource = dt;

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
        private void Form3_Load(object sender, EventArgs e)
        {
        }
    }
}

