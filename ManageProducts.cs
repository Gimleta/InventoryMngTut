using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace InventoryMngTut
{
    public partial class ManageProducts : Form
    {
        public ManageProducts()
        {
            InitializeComponent();
        }

        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Sergej\Documents\Inventorydb.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True");
        void fillCategory()
        {
            string myquery = "select * from CategoriesTable";
            SqlCommand cmd = new SqlCommand(myquery, Con);
            SqlDataReader rdr;
            try
            {
                Con.Open();
                DataTable dt = new DataTable();
                dt.Columns.Add("CategoriesName", typeof(string));
                rdr = cmd.ExecuteReader();
                dt.Load(rdr);
                productCategoryCombo.ValueMember = "CategoriesName";
                productCategoryCombo.DataSource = dt;
                productSearchCombo.ValueMember = "CategoriesName";
                productSearchCombo.DataSource = dt;
                Con.Close();
            }
            catch
            {

            }
        }
        void populate()
        {
            try
            {
                Con.Open();
                string myquery = "select * from ProductTable";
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
        void filterByCategory()
        {
            try
            {
                Con.Open();
                string myquery = "select * from ProductTable where ProductCategory = '" + productSearchCombo.SelectedValue.ToString() + "'";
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
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void productNameTb_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ManageProducts_Load(object sender, EventArgs e)
        {
            fillCategory();
            populate();
        }

        private void xClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            try
            {
                Con.Open();
                string myquery = "insert into ProductTable values('" + productIdTb.Text + "', '"
                    + productNameTb.Text + "', " + productQtyTb.Text + ", " + productPriceTb.Text + ", '"
                    + productDescTb.Text + "', '" + productCategoryCombo.SelectedValue.ToString() + "')";
                SqlCommand cmd = new SqlCommand(myquery, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Product added successfully!");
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
                string myquery = "delete from ProductTable where ProductId = '" + productIdTb.Text + "'";
                SqlCommand cmd = new SqlCommand(myquery, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Product deleted successfully!");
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
                string myquery = "update ProductTable set ProductName = '" + productNameTb.Text + "', ProductQuality = " + productQtyTb.Text
                    + ", ProductPrice = " + productPriceTb.Text + ", ProductDescription = '" + productDescTb.Text + "', ProductCategory = '"
                    + productCategoryCombo.SelectedValue.ToString() + "' where ProductId = '" + productIdTb.Text + "'";
                SqlCommand cmd = new SqlCommand(myquery, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Product updated successfully!");
                Con.Close();
                populate();
            }
            catch
            {

            }
        }

        private void datagridMngCategories_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = datagridMngCategories.Rows[e.RowIndex];
                productIdTb.Text = row.Cells[0].Value.ToString();
                productNameTb.Text = row.Cells[1].Value.ToString();
                productQtyTb.Text = row.Cells[2].Value.ToString();
                productPriceTb.Text = row.Cells[3].Value.ToString();
                productDescTb.Text = row.Cells[4].Value.ToString();
                productCategoryCombo.SelectedValue = row.Cells[5].Value.ToString();
            }
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            filterByCategory();
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            populate();
        }

        private void productSearchCombo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void homeButton_Click(object sender, EventArgs e)
        {
            HomeScreen home = new HomeScreen();
            home.Show();
            this.Hide();
        }
    }
}
