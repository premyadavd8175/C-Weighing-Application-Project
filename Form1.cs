using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Weighing_Application
{
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection(
     "Data Source=DESKTOP-BIQDDVS;Initial Catalog=Weighing Application;Integrated Security=True;TrustServerCertificate=True;");

        private object splitcontainer1;

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3();
            f3.TopLevel = false;    
            f3.FormBorderStyle = FormBorderStyle.None;
            f3.Dock = DockStyle.Fill;                  
            panel6.Controls.Clear();
            panel6.Controls.Add(f3);
            f3.Show();

        }

        private void Brandnamebtn_Click_1(object sender, EventArgs e)
        {
            con.Open();
            string Query = "SELECT * FROM Brand";
            SqlDataAdapter sda = new SqlDataAdapter(Query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            Form2 f2 = new Form2();
            // 2. Form2 ko Form1 ke panel6 me embed karne ke liye
            f2.TopLevel = false;                        // Form2 ko child banado
            f2.FormBorderStyle = FormBorderStyle.None;  // Border hata do
            f2.Dock = DockStyle.Fill;     
            // Panel me fit karo
            f2.LoadData();

            // 3. Panel6 ka purana content clear karo
            panel6.Controls.Clear();

            // 4. Form2 ko panel6 me add karo
            panel6.Controls.Add(f2);

            // 5. Form2 ko show karo
            f2.Show();
            con.Close();
        }
    }
}
