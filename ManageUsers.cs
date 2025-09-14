using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace InventoryMngTut
{
    public partial class ManageUsers : Form
    {
        public ManageUsers()
        {
            InitializeComponent();
        }

        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Sergej\Documents\Inventorydb.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True");

        void populate()
        {
            try
            {
                Con.Open();
                string Myquery = "select * from UserTbl";
                SqlDataAdapter dataAdapter = new SqlDataAdapter(Myquery, Con);
                SqlCommandBuilder builder = new SqlCommandBuilder(dataAdapter);
                DataSet dataSet = new DataSet();
                dataAdapter.Fill(dataSet);
                datagridMngUsers.DataSource = dataSet.Tables[0];
                Con.Close();
            }
            catch
            {

            }
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            try
            {
                Con.Open();
                SqlCommand cmd = new SqlCommand("insert into UserTbl values ('" + userTb.Text + "', '" + fullnameTb.Text + "', '" + passwordTb.Text + "', '" + phoneTb.Text + "')", Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("User added successfully!");
                Con.Close();
                populate();
            }
            catch
            {

            }

        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (phoneTb.Text == "")
            {
                MessageBox.Show("Enter the users phone number!");
            }
            else
            {
                Con.Open();
                string myquery = "delete from UserTbl where Uphone = '" + phoneTb.Text + "'";
                SqlCommand command = new SqlCommand(myquery, Con);
                command.ExecuteNonQuery();
                MessageBox.Show("User successfully deleted");
                Con.Close();
                populate();
            }
        }

        private void editButton_Click(object sender, EventArgs e)
        {
            try
            {
                Con.Open();
                string myquery = "update UserTbl set Uname = '" + userTb.Text + "', Ufullname = '" 
                    + fullnameTb.Text + "', Upassword = '" + passwordTb.Text + "', Uphone = '" + phoneTb.Text 
                    + "' where Uphone = '" + phoneTb.Text + "'";
                SqlCommand cmd = new SqlCommand(myquery, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("User updated successfully!");
                Con.Close();
                populate();
            }
            catch
            {

            }
        }

        private void homeButton_Click(object sender, EventArgs e)
        {
            HomeScreen home = new HomeScreen();
            home.Show();
            this.Hide();
        }

        private void xClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ManageUsers_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void datagridMngUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = datagridMngUsers.Rows[e.RowIndex];
                userTb.Text = row.Cells[0].Value.ToString();
                fullnameTb.Text = row.Cells[1].Value.ToString();
                passwordTb.Text = row.Cells[2].Value.ToString();
                phoneTb.Text = row.Cells[3].Value.ToString();
            }
            
        }
    }
}
