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
using Microsoft.Data.SqlClient;

namespace BMS
{
    public partial class Customer : Form
    {
        private readonly System.Data.SqlClient.SqlCommand con;

        public Customer()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Customer_Load(object sender, EventArgs e)
        {

        }

        

        private void btnSave_Click(object sender, EventArgs e)
        {

            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True")) { 
            con.Open();
                using (System.Data.SqlClient.SqlCommand checkCmd = new System.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM customers WHERE customer_id = @customer_id", con))
                {
                    checkCmd.Parameters.AddWithValue("@customer_id", Convert.ToInt32(textBox1.Text));
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Customer ID already exists. Please use a different ID.");
                        return;
                    }
                }
                using (System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("INSERT INTO Customers (customer_id, customer_name, phone, email, address) VALUES (@customer_id, @customer_name, @phone, @email, @address)", con))
            {
                cnn.Parameters.AddWithValue("@customer_id", Convert.ToInt32(textBox1.Text));
                cnn.Parameters.AddWithValue("@customer_Name", textBox2.Text);
                cnn.Parameters.AddWithValue("@Phone", textBox3.Text);
                cnn.Parameters.AddWithValue("@Email", textBox4.Text);
                cnn.Parameters.AddWithValue("@Address", textBox5.Text);
                cnn.ExecuteNonQuery();
                cnn.Clone();
                MessageBox.Show("Record Saved Successfully!");
            }
        }
          
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using (System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("select * from customers", con))
                {
                    System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(cnn);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using (System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("update customers set customer_name=@customer_name,phone=@phone,email=@email,address=@address where customer_id=@customer_id",con))
                {


                    cnn.Parameters.AddWithValue("@customer_id", Convert.ToInt32(textBox1.Text));
                    cnn.Parameters.AddWithValue("@customer_Name", textBox2.Text);
                    cnn.Parameters.AddWithValue("@Phone", textBox3.Text);
                    cnn.Parameters.AddWithValue("@Email", textBox4.Text);
                    cnn.Parameters.AddWithValue("@Address", textBox5.Text);
                    cnn.ExecuteNonQuery();
                    cnn.Clone();
                    MessageBox.Show("Record update Successfully!");
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("delete [customers] where customer_id=@customer_id", con);
                {
                    cnn.Parameters.AddWithValue("@customer_id", Convert.ToInt32(textBox1.Text));
                    cnn.ExecuteNonQuery();
                    cnn.Clone();
                    MessageBox.Show("Record deleted Successfully!");
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using (System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("select * from customers", con))
                {
                    System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(cnn);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Match these names exactly to your DataTable column names
                textBox1.Text = row.Cells["customer_id"].Value?.ToString();
                textBox2.Text = row.Cells["customer_name"].Value?.ToString();
                textBox3.Text = row.Cells["phone"].Value?.ToString();
                textBox4.Text = row.Cells["email"].Value?.ToString();
                textBox5.Text = row.Cells["address"].Value?.ToString(); // Fixed this line
            }
        }
    }
}
