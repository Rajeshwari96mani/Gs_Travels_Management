using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gs_Travels
{
    public partial class Billing_Form : Form
    {
        public Billing_Form()
        {
            InitializeComponent();
        }

        private void veh_grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DashBoard db = new DashBoard();
            db.Show();
            this.Hide();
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

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if(bill_number.Text.Trim() !="" && billbook_id.Text.Trim() !="" && bill_custname.Text.Trim() !="" && billveh_name.Text.Trim() != "" && bill_vehdriver.Text.Trim() != "" && bill_source.Text.Trim() != "" && bill_destination.Text.Trim() != "" && bill_pickup.Text.Trim() != "" && bill_return.Text.Trim() != "" && bill_price.Text.Trim()!="")
                {
                    SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog=Gstravels_Project;Integrated Security=True");
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("sp_addbilling", Con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter p1 = new SqlParameter("@billing_number", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = bill_number.Text.Trim().ToString();

                    SqlParameter p2 = new SqlParameter("@booking_id", SqlDbType.VarChar);
                    cmd.Parameters.Add(p2).Value = billbook_id.Text.Trim().ToString();

                    SqlParameter p3 = new SqlParameter("@customer_name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p3).Value = bill_custname.Text.Trim().ToString();

                    SqlParameter p4 = new SqlParameter("@vehicle_name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p4).Value = billveh_name.SelectedItem.ToString();

                    SqlParameter p5 = new SqlParameter("@driver_name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p5).Value = bill_vehdriver.SelectedItem.ToString();

                    SqlParameter p6 = new SqlParameter("@source", SqlDbType.VarChar);
                    cmd.Parameters.Add(p6).Value = bill_source.Text.ToString();

                    SqlParameter p7 = new SqlParameter("@destination", SqlDbType.VarChar);
                    cmd.Parameters.Add(p7).Value = bill_destination.Text.ToString();

                    SqlParameter p8 = new SqlParameter("@pickup_date", SqlDbType.Date);
                    cmd.Parameters.Add(p8).Value = bill_pickup.Text.ToString();

                    SqlParameter p9 = new SqlParameter("@return_date", SqlDbType.Date);
                    cmd.Parameters.Add(p9).Value = bill_return.Text.ToString();

                    SqlParameter p10 = new SqlParameter("@price", SqlDbType.Float);
                    cmd.Parameters.Add(p10).Value = bill_price.Text.Trim().ToString();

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
                SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog=Gstravels_Project;Integrated Security=True");
                Con.Open();
                SqlCommand cmd = new SqlCommand("sp_viewbilling", Con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sd.Fill(ds);
                Billing_grid.DataSource = ds.Tables[0];
                Con.Close();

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
                SqlCommand cmd = new SqlCommand("sp_billingupdate", Con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter p1 = new SqlParameter("@billing_number", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = bill_number.Text.Trim();

                SqlParameter p2 = new SqlParameter("@booking_id", SqlDbType.VarChar);
                cmd.Parameters.Add(p2).Value = billbook_id.Text.Trim().ToString();

                SqlParameter p3 = new SqlParameter("@customer_name", SqlDbType.VarChar);
                cmd.Parameters.Add(p3).Value = bill_custname.Text.Trim().ToString();

                SqlParameter p4 = new SqlParameter("@vehicle_name", SqlDbType.VarChar);
                cmd.Parameters.Add(p4).Value = billveh_name.SelectedItem.ToString();

                SqlParameter p5 = new SqlParameter("@driver_name", SqlDbType.VarChar);
                cmd.Parameters.Add(p5).Value = bill_vehdriver.SelectedItem.ToString();

                SqlParameter p6 = new SqlParameter("@source", SqlDbType.VarChar);
                cmd.Parameters.Add(p6).Value = bill_source.Text.ToString();

                SqlParameter p7 = new SqlParameter("@destination", SqlDbType.VarChar);
                cmd.Parameters.Add(p7).Value = bill_destination.Text.ToString();

                SqlParameter p8 = new SqlParameter("@pickup_date", SqlDbType.Date);
                cmd.Parameters.Add(p8).Value = bill_pickup.Text.ToString();

                SqlParameter p9 = new SqlParameter("@return_date", SqlDbType.Date);
                cmd.Parameters.Add(p9).Value = bill_return.Text.ToString();

                SqlParameter p10 = new SqlParameter("@price", SqlDbType.Float);
                cmd.Parameters.Add(p10).Value = bill_price.Text.Trim().ToString();

                int a = cmd.ExecuteNonQuery();
                if (a > 0)
                {
                    MessageBox.Show("Data's updated Successfully");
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

        private void button3_Click(object sender, EventArgs e)
        {

            try
            {
                DialogResult Chech = MessageBox.Show("Are you want to delete Billing?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (Chech == DialogResult.Yes)
                {
                    SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog=Gstravels_Project;Integrated Security=True");
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("sp_deletebilling", Con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter p1 = new SqlParameter("@billing_number", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = bill_number.Text.ToString();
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

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            try
            {
                Bitmap B = new Bitmap(Billing_grid.Width, Billing_grid.Height);
                Billing_grid.DrawToBitmap(B, new Rectangle(0, 0, Billing_grid.Width, Billing_grid.Height));
                e.Graphics.DrawImage(B, 120, 120);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Billing_Form_Load(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {
            bill_number.Clear();
            billbook_id.Clear();
            bill_custname.Clear();
           
            bill_source.Clear();
            bill_destination.Clear();
            bill_price.Clear();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Billing_grid_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                bill_number.Text = Billing_grid.SelectedRows[0].Cells[0].Value.ToString().Trim();

                billbook_id.Text = Billing_grid.SelectedRows[0].Cells[1].Value.ToString().Trim();

                bill_custname.Text = Billing_grid.SelectedRows[0].Cells[2].Value.ToString().Trim();

                billveh_name.Text = Billing_grid.SelectedRows[0].Cells[3].Value.ToString().Trim();

                bill_vehdriver.Text = Billing_grid.SelectedRows[0].Cells[4].Value.ToString().Trim();

                bill_source.Text = Billing_grid.SelectedRows[0].Cells[5].Value.ToString().Trim();


                bill_destination.Text = Billing_grid.SelectedRows[0].Cells[6].Value.ToString().Trim();

                bill_pickup.Text = Billing_grid.SelectedRows[0].Cells[7].Value.ToString().Trim();


                bill_return.Text = Billing_grid.SelectedRows[0].Cells[8].Value.ToString().Trim();

                bill_price.Text = Billing_grid.SelectedRows[0].Cells[9].Value.ToString().Trim();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        }

        private void Billing_grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
