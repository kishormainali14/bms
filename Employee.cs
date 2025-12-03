using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace BMS
{
    public partial class Employee : Form

    {
        private sqlCommand con;
        public Employee()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();

                // Step 1: Check if the EID already exists
                using (System.Data.SqlClient.SqlCommand checkCmd = new System.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM Employee WHERE EID = @eid", con))
                {
                    checkCmd.Parameters.AddWithValue("@eid", Convert.ToInt32(textBox1.Text));
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Employee ID already exists. Please use a different ID.");
                        return;
                    }
                }

                // Step 2: Insert the new employee
                using (System.Data.SqlClient.SqlCommand insertCmd = new System.Data.SqlClient.SqlCommand("INSERT INTO Employee (EID, Name, Position, Salary) VALUES (@eid, @name, @position, @salary)", con))
                {
                    insertCmd.Parameters.AddWithValue("@eid", Convert.ToInt32(textBox1.Text));
                    insertCmd.Parameters.AddWithValue("@name", textBox2.Text);
                    insertCmd.Parameters.AddWithValue("@position", textBox3.Text);
                    insertCmd.Parameters.AddWithValue("@salary", Convert.ToDecimal(textBox5.Text)); // Convert salary properly

                    insertCmd.ExecuteNonQuery();
                    MessageBox.Show("Record Saved Successfully!");
                }
            }
            RefreshData();


        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();

                using (System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("update Employee set eid=@eid, name=@name, position=@position,salary=@salary where eid=@eid ", con))
                {
                    cnn.Parameters.AddWithValue("@EID", Convert.ToInt32(textBox1.Text));
                    cnn.Parameters.AddWithValue("@Name", textBox2.Text);
                    cnn.Parameters.AddWithValue("@Position", textBox3.Text);
                    cnn.Parameters.AddWithValue("@salary", textBox5.Text);
                    cnn.ExecuteNonQuery();
                    cnn.Clone();
                    MessageBox.Show("Record updated Successfully!");
                }
            }
            RefreshData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using (System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("select * from employee", con))
                {
                    System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(cnn);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;
                }
            }
        }

        private void Employee_Load(object sender, EventArgs e)
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using (System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("select * from employee", con))
                {
                    System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(cnn);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;
                }
            }
        }
        private void RefreshData()
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using (System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("select * from employee", con))
                {
                    System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(cnn);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;
                }
            }
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore header row or invalid row
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Example: Fill TextBoxes with values from selected row
                textBox1.Text = row.Cells["EID"].Value?.ToString();
                textBox2.Text = row.Cells["Name"].Value?.ToString();
                textBox3.Text = row.Cells["Position"].Value?.ToString();
                textBox5.Text = row.Cells["Salary"].Value?.ToString();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            //using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            //{
            //    con.Open();

            //    using (System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("delete empllyee where eid=@eid", con))
            //    {
            //        cnn.Parameters.AddWithValue("@EID", Convert.ToInt32(textBox1.Text));
            //        cnn.ExecuteNonQuery();
            //        cnn.Clone();
            //        MessageBox.Show("Record deleted Successfully!");
            //    }
            //}
            //RefreshData();
        }

        private void Employee_Load_1(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();

                using (System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("delete employee where eid=@eid", con))
                {
                    cnn.Parameters.AddWithValue("@EID", Convert.ToInt32(textBox1.Text));
                    cnn.ExecuteNonQuery();
                    cnn.Clone();
                    MessageBox.Show("Record deleted Successfully!");
                }
            }
            RefreshData();
        }
    }


}
