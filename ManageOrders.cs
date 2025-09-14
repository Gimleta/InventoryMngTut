using System;
using System.CodeDom;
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
    public partial class ManageOrders : Form
    {
        DataTable table = new DataTable();
        public ManageOrders()
        {
            InitializeComponent();
            table.Columns.Add("Num", typeof(int));
            table.Columns.Add("Product", typeof(string));
            table.Columns.Add("Qty", typeof(int));
            table.Columns.Add("Uprice", typeof(int));
            table.Columns.Add("TotalPrice", typeof(int));
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Sergej\Documents\Inventorydb.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True");

        bool flag = false;
        //table.Rows.Add(num, product, qty, uprice, totprice);
        int num = 0;
        int qty, uprice, totprice, stock;
        int totalAmount = 0;
        string product;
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
                categoryCombo.ValueMember = "CategoriesName";
                categoryCombo.DataSource = dt;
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
                string myquery = "select * from ProductTable where ProductCategory = '" + categoryCombo.SelectedValue.ToString() + "'";
                SqlDataAdapter da = new SqlDataAdapter(myquery, Con);
                SqlCommandBuilder builder = new SqlCommandBuilder(da);
                DataSet ds = new DataSet();
                da.Fill(ds);
                datagridProducts.DataSource = ds.Tables[0];
                Con.Close();
            }
            catch
            {

            }
        }

        void populateProducts()
        {
            try
            {
                Con.Open();
                string myquery = "select * from ProductTable";
                SqlDataAdapter da = new SqlDataAdapter(myquery, Con);

                SqlCommandBuilder builder = new SqlCommandBuilder(da);
                DataSet ds = new DataSet();
                da.Fill(ds);
                datagridProducts.DataSource = ds.Tables[0];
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
                string myquery = "select * from CustomerTable";
                SqlDataAdapter da = new SqlDataAdapter(myquery, Con);
                SqlCommandBuilder builder = new SqlCommandBuilder(da);
                DataSet ds = new DataSet();
                da.Fill(ds);
                datagridCustomerList.DataSource = ds.Tables[0];
                Con.Close();
            }
            catch
            {

            }
        }
        private void ManageOrders_Load(object sender, EventArgs e)
        {
            populate();
            populateProducts();
            fillCategory();
            totalValueLabel.Text = totalAmount.ToString();
        }

        private void datagridCustomerList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = datagridCustomerList.Rows[e.RowIndex];
                customerIdTb.Text = row.Cells[0].Value.ToString();
                customerNameTb.Text = row.Cells[1].Value.ToString();
            }
        }
        private void xClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void productNameTb_TextChanged(object sender, EventArgs e)
        {

        }

        private void categoryCombo_RightToLeftChanged(object sender, EventArgs e)
        {

        }

        private void categoryCombo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            filterByCategory();
        }

        private void datagridProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            flag = true;
            if (e.RowIndex >= 0)
            {
                var row = datagridProducts.Rows[e.RowIndex];
                product = row.Cells[1].Value.ToString();
                uprice = Convert.ToInt32(row.Cells[3].Value.ToString());
                stock = Convert.ToInt32(row.Cells[2].Value.ToString());
            }

        }

        private void addOrderButton_Click(object sender, EventArgs e)
        {

            if (quantityTb.Text == "")
                MessageBox.Show("Enter the quantity!");
            else if (!flag)
                MessageBox.Show("Select a product!");
            else
            {
                Con.Open();
                int currentStock = stock - Convert.ToInt32(quantityTb.Text);
                string myquery = "update ProductTable set ProductQuantity =  " + currentStock + " where ProductId = " + datagridProducts.CurrentRow.Cells[0].Value.ToString();
                SqlCommand cmd = new SqlCommand(myquery, Con);
                cmd.ExecuteNonQuery();
                Con.Close();
                populateProducts();
                flag = false;
                qty = Convert.ToInt32(quantityTb.Text);
                totprice = qty * uprice;
                totalAmount += totprice;
                totalValueLabel.Text = totalAmount.ToString();
                num++;
                table.Rows.Add(num, product, qty, uprice, totprice);
                datagridQuantity.DataSource = table;
            }
        }

        private void categoryCombo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void insertOrderButton_Click(object sender, EventArgs e)
        {
            try
            {
                Con.Open();
                string myquery = "insert into OrderTable values(" + orderIdTb.Text + ", " + customerIdTb.Text + ", '"
                    + customerNameTb.Text + "', '" + datetimeOrder.Value + "', " + totalValueLabel.Text + ")";
                SqlCommand cmd = new SqlCommand(myquery, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Order Added Successfully!");
                Con.Close();
            }
            catch
            {

            }
        }

        private void viewOrdersButton_Click(object sender, EventArgs e)
        {
            ViewOrders viewOrders = new ViewOrders();
            viewOrders.Show();
        }

        private void homeButton_Click(object sender, EventArgs e)
        {
            HomeScreen home = new HomeScreen();
            home.Show();
            this.Hide();
        }
    }
}
