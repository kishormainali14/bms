using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BMS
{
    public partial class dashboaed : Form
    {
        public object Comm { get; private set; }

        public dashboaed()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void dashboaed_Load(object sender, EventArgs e)
        {
            display();
            display1();
            display2();
        }
        private void display()
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
               
                using (System.Data.SqlClient.SqlCommand comm = new System.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM customers ", con))
                {
                    
                    int count = Convert.ToInt32(comm.ExecuteScalar());
                    if (count > 0)
                    {
                        lblcount1.Text = count.ToString(count.ToString());
                    }
                    else {
                        lblcount1.Text = "0";
                    }
                    con.Close();
                }
            }
        }
        private void display1()
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();

                using (System.Data.SqlClient.SqlCommand comm = new System.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM loans", con))
                {

                    int count = Convert.ToInt32(comm.ExecuteScalar());
                    if (count > 0)
                    {
                        lblcount2.Text = count.ToString(count.ToString());
                    }
                    else
                    {
                        lblcount2.Text = "0";
                    }
                    con.Close();
                }
            }
        }
        private void display2()
        {
            using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();

                using (System.Data.SqlClient.SqlCommand comm = new System.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM Employee", con))
                {

                    int count = Convert.ToInt32(comm.ExecuteScalar());
                    if (count > 0)
                    {
                        lblcount3.Text = count.ToString(count.ToString());
                    }
                    else
                    {
                        lblcount3.Text = "0";
                    }
                    con.Close();
                }
            }
        }
    }
}
