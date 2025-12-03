using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace BMS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(@"Server=KISHORS-PC;Database=BMS;Trusted_Connection=True;TrustServerCertificate=True"))
            {
                con.Open();
                string query = "SELECT Username, password FROM Users WHERE Username = @username AND password = @password";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@username", txtusername.Text);
                cmd.Parameters.AddWithValue("@password", txtpassword.Text);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    // Login success
                    MessageBox.Show("Login successful");

                    // Hide the login form
                    this.Hide();

                    // Show the home page
                    home homePage = new home();
                    homePage.Show();

                }
                else
                {
                    // Login failed
                    MessageBox.Show("Login failed");
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
