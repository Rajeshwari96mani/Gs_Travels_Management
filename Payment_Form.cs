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
    public partial class Payment_Form : Form
    {
        public Payment_Form()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {

            try
            {
                Bitmap B = new Bitmap(payment_grid.Width, payment_grid.Height);
                payment_grid.DrawToBitmap(B, new Rectangle(0, 0, payment_grid.Width, payment_grid.Height));
                e.Graphics.DrawImage(B, 120, 120);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (pay_id.Text.Trim() !="" && pay_date.Text.Trim() != "" && pay_customername.Text.Trim() != "" && pay_price.Text.Trim() != "" && pay_totalamonut.Text.Trim() != "" )
                {
                    SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog= Gstravels_Project;Integrated Security=True");
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("sp_addpayment", Con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter p1 = new SqlParameter("@payment_id", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = pay_id.Text.Trim().ToString();

                    SqlParameter p2 = new SqlParameter("@payment_date", SqlDbType.Date);
                    cmd.Parameters.Add(p2).Value = pay_date.Text.Trim().ToString();

                    SqlParameter p3 = new SqlParameter("@customer_name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p3).Value = pay_customername.Text.Trim().ToString();

                    SqlParameter p4 = new SqlParameter("@price", SqlDbType.Float);
                    cmd.Parameters.Add(p4).Value = pay_price.Text.Trim().ToString();

                    SqlParameter p5 = new SqlParameter("@total_amount", SqlDbType.Float);
                    cmd.Parameters.Add(p5).Value = pay_totalamonut.Text.Trim().ToString();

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
                SqlCommand cmd = new SqlCommand("sp_viewpayment", Con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sd.Fill(ds);
                payment_grid.DataSource = ds.Tables[0];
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
                DialogResult Chech = MessageBox.Show("Are you want to delete payment?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (Chech == DialogResult.Yes)
                {
                    SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog= Gstravels_Project;Integrated Security=True");
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("sp_deletepayment", Con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter p1 = new SqlParameter("@payment_id", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = pay_id.Text.Trim();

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
                SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog= Gstravels_Project;Integrated Security=True");
                Con.Open();
                SqlCommand cmd = new SqlCommand("sp_updatepayment", Con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter p1 = new SqlParameter("@payment_id", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = pay_id.Text.Trim().ToString();

                SqlParameter p2 = new SqlParameter("@payment_date", SqlDbType.Date);
                cmd.Parameters.Add(p2).Value = pay_date.Text.Trim().ToString();

                SqlParameter p3 = new SqlParameter("@customer_name", SqlDbType.VarChar);
                cmd.Parameters.Add(p3).Value = pay_customername.Text.Trim().ToString();

                SqlParameter p4 = new SqlParameter("@price", SqlDbType.Float);
                cmd.Parameters.Add(p4).Value = pay_price.Text.Trim().ToString();

                SqlParameter p5 = new SqlParameter("@total_amount", SqlDbType.Float);
                cmd.Parameters.Add(p5).Value = pay_totalamonut.Text.Trim().ToString(); ;

                int a = cmd.ExecuteNonQuery();
                if (a > 0)
                {
                    MessageBox.Show("Data's update  Successfully");
                }
                else
                {
                    MessageBox.Show("Data's update  Failed");
                    Con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DashBoard db = new DashBoard();
            db.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            pay_id.Clear();
            pay_customername.Clear();
            pay_price.Clear();
            pay_totalamonut.Clear();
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

        private void payment_grid_DoubleClick(object sender, EventArgs e)
        {
            pay_id.Text = payment_grid.SelectedRows[0].Cells[0].Value.ToString().Trim();

            pay_date.Text= payment_grid.SelectedRows[0].Cells[1].Value.ToString().Trim();

            pay_customername.Text= payment_grid.SelectedRows[0].Cells[2].Value.ToString().Trim();

            pay_price.Text= payment_grid.SelectedRows[0].Cells[3].Value.ToString().Trim();

            pay_totalamonut.Text= payment_grid.SelectedRows[0].Cells[4].Value.ToString().Trim();
        }

        private void payment_grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }


}


