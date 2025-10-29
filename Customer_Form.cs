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

namespace Gs_Travels
{
    public partial class Customer_Form : Form
    {
        public Customer_Form()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (cust_id.Text.Trim() != "" && cust_name.Text.Trim() != "" && cust_mblnum.Text.Trim() != "" && cust_address.Text.Trim() != "" && cust_gender.Text.Trim() != "")
                {
                    SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog= Gstravels_Project;Integrated Security=True");
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("sp_addcustomer", Con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter p1 = new SqlParameter("@customer_id", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = cust_id.Text.Trim();
                    SqlParameter p2 = new SqlParameter("@customer_name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p2).Value = cust_name.Text.Trim();
                    SqlParameter p3 = new SqlParameter("@customer_mblnum", SqlDbType.VarChar);
                    cmd.Parameters.Add(p3).Value = cust_mblnum.Text.Trim();
                    SqlParameter p4 = new SqlParameter("@customer_address", SqlDbType.VarChar);
                    cmd.Parameters.Add(p4).Value = cust_address.Text.Trim();
                    SqlParameter p5 = new SqlParameter("@customer_gender", SqlDbType.VarChar);
                    cmd.Parameters.Add(p5).Value = cust_gender.SelectedItem.ToString(); ;

                    int a = cmd.ExecuteNonQuery();
                    if (a > 0)
                    {
                        MessageBox.Show("Data's added  Successfully");
                    }
                    else
                    {
                        MessageBox.Show("Data's added  Failed");
                        Con.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Enter the all data's");
                }
                    
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog= Gstravels_Project;Integrated Security=True");
                Con.Open();
                SqlCommand cmd = new SqlCommand("sp_viewcustomer", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sd.Fill(ds);
                cust_grid.DataSource = ds.Tables[0];
                Con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void button3_Click(object sender, EventArgs e)
        {

            try
            {
                DialogResult Chech = MessageBox.Show("Are you want to delete Customer?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (Chech == DialogResult.Yes)
                {
                    SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog= Gstravels_Project;Integrated Security=True");
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("sp_customerdelete", Con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter p1 = new SqlParameter("@customer_id", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = cust_id.Text.Trim();
                    int a = cmd.ExecuteNonQuery();
                    if (a > 0)
                    {
                        MessageBox.Show("Data's Deleted Successfully");
                    }
                    Con.Close();

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {

            try
            {
                SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog=Gstravels_Project;Integrated Security=True");
                Con.Open();
                SqlCommand cmd = new SqlCommand("sp_updatecustomer", Con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter p1 = new SqlParameter("@customer_id", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = cust_id.Text.Trim();

                SqlParameter p2 = new SqlParameter("@customer_name", SqlDbType.VarChar);
                cmd.Parameters.Add(p2).Value = cust_name.Text.Trim();

                SqlParameter p3 = new SqlParameter("@customer_mblnum", SqlDbType.VarChar);
                cmd.Parameters.Add(p3).Value = cust_mblnum.Text.Trim();

                SqlParameter p4 = new SqlParameter("@customer_address", SqlDbType.VarChar);
                cmd.Parameters.Add(p4).Value = cust_address.Text.Trim() ;

                SqlParameter p5 = new SqlParameter("@customer_gender", SqlDbType.VarChar);
                cmd.Parameters.Add(p5).Value = cust_gender.SelectedItem.ToString();

                int a = cmd.ExecuteNonQuery();
                if (a > 0)
                {
                    MessageBox.Show("Data's updated  Successfully");
                }
                else
                {
                    MessageBox.Show("updation Failed");
                    Con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog=Gstravels_Project;Integrated Security=True");
                Con.Open();
                SqlCommand cmd = new SqlCommand("sp_customersearch", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p1 = new SqlParameter("@searchdata", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = cust_search.Text.Trim();
                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sd.Fill(ds);
                cust_grid.DataSource = ds.Tables[0];
                Con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
                {
                    printDocument1.Print();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {
                Bitmap B = new Bitmap(cust_grid.Width, cust_grid.Height);
                cust_grid.DrawToBitmap(B, new Rectangle(0, 0, cust_grid.Width, cust_grid.Height));
                e.Graphics.DrawImage(B, 120, 120);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void cust_name_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void cust_gender_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cust_search_TextChanged(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DashBoard db = new DashBoard();
            db.Show();
            this.Hide();
        }

        private void Customer_Form_Load(object sender, EventArgs e)
        {

        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cust_grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           

        }

        private void cust_grid_DoubleClick(object sender, EventArgs e)
        {
           
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            cust_id.Clear();
            cust_name.Clear();
            cust_mblnum.Clear();
            cust_address.Clear();
           
        }

        private void cust_grid_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void cust_grid_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
           

        }

        private void cust_grid_DoubleClick_1(object sender, EventArgs e)
        {
            try
            {

                cust_id.Text = cust_grid.SelectedRows[0].Cells[0].Value.ToString();

                cust_name.Text = cust_grid.SelectedRows[0].Cells[1].Value.ToString();

                cust_mblnum.Text = cust_grid.SelectedRows[0].Cells[2].Value.ToString();

                cust_address.Text = cust_grid.SelectedRows[0].Cells[3].Value.ToString();

                cust_gender.Text = cust_grid.SelectedRows[0].Cells[4].Value.ToString();







            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
    
}
