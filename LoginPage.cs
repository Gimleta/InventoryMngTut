using System.Data;
using Microsoft.Data.SqlClient;

namespace InventoryMngTut
{
    public partial class LoginPage : Form
    {
        public LoginPage()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Sergej\Documents\Inventorydb.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True");
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textUser_TextChanged(object sender, EventArgs e)
        {

        }

        private void textPass_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkboxShowP_CheckedChanged(object sender, EventArgs e)
        {
            if (checkboxShowP.Checked)
                textPass.UseSystemPasswordChar = false;
            else
                textPass.UseSystemPasswordChar = true;
        }

        private void labelClear_Click(object sender, EventArgs e)
        {
            textPass.Clear();
            textUser.Clear();
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            Con.Open();
            string myquery = "select Count(*) from UserTbl where Uname = '" + textUser.Text + "' and Upassword = '" + textPass.Text + "'";
            SqlDataAdapter sda = new SqlDataAdapter(myquery, Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows[0][0].ToString() == "1")
            {
                HomeScreen home = new HomeScreen();
                home.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Wrong Username or Password");
            }
            Con.Close();
        }

        private void xClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
