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
    public partial class ManageCategories : Form
    {
        public ManageCategories()
        {
            InitializeComponent();
        }

        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Sergej\Documents\Inventorydb.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True");

        void populate()
        {
            try
            {
                Con.Open();
                string myquery = "select * from CategoriesTable";
                SqlDataAdapter da = new SqlDataAdapter(myquery, Con);
                SqlCommandBuilder builder = new SqlCommandBuilder(da);
                DataSet ds = new DataSet();
                da.Fill(ds);
                datagridMngCategories.DataSource = ds.Tables[0];
                Con.Close();
            }
            catch
            {

            }
        }

        private void ManageCategories_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            try
            {
                Con.Open();
                string myquery = "insert into CategoriesTable values(" 
                    + categoriesIdTb.Text + ", '" + categoriesNameTb.Text + "')";
                SqlCommand cmd = new SqlCommand(myquery, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Category added successfully!");
                Con.Close();
                populate();
            }
            catch
            {

            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            try
            {
                Con.Open();
                string myquery = "delete from CategoriesTable where CategoriesId = '" 
                    + categoriesIdTb.Text + "'";
                SqlCommand cmd = new SqlCommand(myquery, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Category deleted successfully!");
                Con.Close();
                populate();
            }
            catch
            {

            }
            
        }

        private void editButton_Click(object sender, EventArgs e)
        {
            try
            {
                Con.Open();
                string myquery = "update CategoriesTable set CategoriesName = '" + categoriesNameTb.Text + "' where CategoriesId = '" + categoriesIdTb.Text + "'";
                SqlCommand cmd = new SqlCommand(myquery, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Category updated successfully!");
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

        private void datagridMngCategories_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = datagridMngCategories.Rows[e.RowIndex];
                categoriesIdTb.Text = row.Cells[0].Value.ToString();
                categoriesNameTb.Text = row.Cells[1].Value.ToString();
            }
        }

        private void xClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
