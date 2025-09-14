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
    public partial class ViewOrders : Form
    {
        public ViewOrders()
        {
            InitializeComponent();
        }

        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Sergej\Documents\Inventorydb.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True");
        string printOutOrderId = "Order ID - null";
        string printOutCustomerId = "Customer ID - null";
        string printOutCustomerName = "Customer Name - null";
        string printOutOrderDate = "Order Date - null";
        string printOutTotalAmount = "Total Amount - null";
        void populate()
        {
            try
            {
                string myquery = "select * from OrderTable";
                SqlDataAdapter da = new SqlDataAdapter(myquery, Con);
                SqlCommandBuilder builder = new SqlCommandBuilder(da);
                DataSet ds = new DataSet();
                da.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];
            }
            catch
            {

            }
        }
        private void ViewOrders_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void xClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString("Order Summary", new Font("Century", 25, FontStyle.Bold), Brushes.Red, new Point(290));
            e.Graphics.DrawString("Order ID: " + printOutOrderId, new Font("Century", 20, FontStyle.Bold), Brushes.Black, new Point(60, 150));
            e.Graphics.DrawString("Customer ID: " + printOutCustomerId, new Font("Century", 20, FontStyle.Bold), Brushes.Black, new Point(60, 185));
            e.Graphics.DrawString("Customer Name: " + printOutCustomerName, new Font("Century", 20, FontStyle.Bold), Brushes.Black, new Point(60, 220));
            e.Graphics.DrawString("Order Date: " + printOutOrderDate, new Font("Century", 20, FontStyle.Bold), Brushes.Black, new Point(60, 255));
            e.Graphics.DrawString("Total Amount: " + printOutTotalAmount, new Font("Century", 20, FontStyle.Bold), Brushes.Black, new Point(60, 290));
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dataGridView1.Rows[e.RowIndex];
                printOutOrderId = row.Cells[0].Value.ToString();
                printOutCustomerId = row.Cells[1].Value.ToString();
                printOutCustomerName = row.Cells[2].Value.ToString();
                printOutOrderDate = row.Cells[3].Value.ToString();
                printOutTotalAmount = row.Cells[4].Value.ToString();
            }
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
                printDocument1.Print();
        }
    }
}
