using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryMngTut
{
    public partial class ManageCustomers : Form
    {
        public ManageCustomers()
        {
            InitializeComponent();
        }

        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Sergej\Documents\Inventorydb.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True");

        void populate()
        {
            try
            {
                Con.Open();
                string myquery = "select * from CustomerTable";
                SqlDataAdapter da = new SqlDataAdapter(myquery, Con);
                SqlCommandBuilder builder = new SqlCommandBuilder(da);
                DataSet ds = new DataSet();
                da.Fill(ds);
                datagridMngCustomers.DataSource = ds.Tables[0];
                Con.Close();
            }
            catch
            {

            }
        }

        private void datagridMngCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = datagridMngCustomers.Rows[e.RowIndex];
                customerIdTb.Text = row.Cells[0].Value.ToString();
                customerNameTb.Text = row.Cells[1].Value.ToString();
                customerPhoneTb.Text = row.Cells[2].Value.ToString();
            }
            Con.Open();
            string countQuery = "select count(*) from OrderTable where CustomerId = " + customerIdTb.Text;
            SqlDataAdapter countDataAdapter = new SqlDataAdapter(countQuery, Con);
            DataTable countDataTable = new DataTable();
            countDataAdapter.Fill(countDataTable);
            countLabel.Text = countDataTable.Rows[0][0].ToString();

            string amountQuery = "select sum(TotalAmount) from OrderTable where CustomerId = " + customerIdTb.Text;
            SqlDataAdapter amountDataAdapter = new SqlDataAdapter(amountQuery, Con);
            DataTable amountDataTable = new DataTable();
            amountDataAdapter.Fill(amountDataTable);
            amountLabel.Text = amountDataTable.Rows[0][0].ToString();

            string dateQuery = "select max(OrderDate) from OrderTable where CustomerId = " + customerIdTb.Text;
            SqlDataAdapter dateDataAdapter = new SqlDataAdapter(dateQuery, Con);
            DataTable dateDataTable = new DataTable();
            dateDataAdapter.Fill(dateDataTable);
            dateLabel.Text = dateDataTable.Rows[0][0].ToString();
            Con.Close();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            try
            {
                Con.Open();
                string myquery = "insert into CustomerTable values('" + customerIdTb.Text + "', '" + customerNameTb.Text + "', '" + customerPhoneTb.Text + "')";
                SqlCommand cmd = new SqlCommand(myquery, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Customer added successfully!");
                Con.Close();
                populate();
            }
            catch
            {

            }
            
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (customerIdTb.Text == "")
            {
                MessageBox.Show("Enter the Customer ID!");
            }
            else
            {
                Con.Open();
                string myquery = "delete from CustomerTable where Cid = '" + customerIdTb.Text + "'";
                SqlCommand cmd = new SqlCommand(myquery, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Customer deleted successfully!");
                Con.Close();
                populate();
            }
        }

        private void editButton_Click(object sender, EventArgs e)
        {
            try
            {
                Con.Open();
                string myquery = "update CustomerTable set Cid = '" + customerIdTb.Text + "', Cname = '" + customerNameTb.Text + "', Cphone = '" + customerPhoneTb.Text + "'";
                SqlCommand cmd = new SqlCommand(myquery, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Customer updated successfully!");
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

        private void ManageCustomers_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void xClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
