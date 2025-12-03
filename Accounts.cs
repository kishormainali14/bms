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
    public partial class Accounts : Form
    {
        private SqlCommand con;

        public Accounts()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("insert into account values(@account_id,@account_type,@balance,@date_opened,@customer_name)", con);
                {
                    cnn.Parameters.AddWithValue("@account_id", Convert.ToInt32(textBox5.Text));
                    cnn.Parameters.AddWithValue("@account_type", textBox2.Text);
                    cnn.Parameters.AddWithValue("@balance", textBox3.Text);
                    cnn.Parameters.AddWithValue("@date_opened", dateTimePicker1.Value);
                    cnn.Parameters.AddWithValue("@customer_name", textBox4.Text);
                    cnn.ExecuteNonQuery();
                    cnn.Clone();
                    MessageBox.Show("Record Saved Successfully!");
                }
            }
            RefreshData();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
        }

        private void dateTimePicker1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                dateTimePicker1.CustomFormat = "";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            { 
                con.Open();
                using (System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("update account set account_id=@account_id,account_type=@account_type,balance=@balance,date_opened=@date_opened ,customer_name=@customer_name where account_id=@account_id", con))
                {

                    cnn.Parameters.AddWithValue("@account_id", int.Parse(textBox5.Text));
                    cnn.Parameters.AddWithValue("@account_type", textBox2.Text);
                    cnn.Parameters.AddWithValue("@balance", textBox3.Text);
                    cnn.Parameters.AddWithValue("@date_opened", dateTimePicker1.Value);
                    cnn.Parameters.AddWithValue("@customer_name", textBox4.Text);
                    cnn.ExecuteNonQuery();
                    cnn.Clone();
                    MessageBox.Show("Record updated Successfully!");
                }
            }
            RefreshData();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {

            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("delete [account] where account_id=@account_id", con);
                {
                    cnn.Parameters.AddWithValue("@account_id", int.Parse(textBox5.Text));
                    cnn.ExecuteNonQuery();
                    cnn.Clone();
                    MessageBox.Show("Record deleted Successfully!");
                }
            }
            RefreshData();
        }

        private void Accounts_Load(object sender, EventArgs e)
        {
            RefreshData();
        }
        private void RefreshData()
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using (System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("select * from Account", con))
                {
                    System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(cnn);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;

                    dataGridView1.CellClick += dataGridView1_CellClick;
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                using (System.Data.SqlClient.SqlCommand cnn = new System.Data.SqlClient.SqlCommand("select * from account where customer_name = @customer_name", con))
                {
                    cnn.Parameters.AddWithValue("@customer_name", textBox5.Text);
                    System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(cnn);
                    DataTable table = new DataTable();
                    da.Fill(table);
                    dataGridView1.DataSource = table;
                }
                con.Close();
            }

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore header row or invalid row
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Example: Fill TextBoxes with values from selected row
                textBox5.Text = row.Cells["Account_ID"].Value?.ToString();
                textBox4.Text = row.Cells["Customer_Name"].Value?.ToString();
                textBox3.Text = row.Cells["Balance"].Value?.ToString();
                textBox2.Text = row.Cells["Account_Type"].Value?.ToString();
            }
        }

    }
}
 