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
    public partial class Sheduling_Form : Form
    {
        public Sheduling_Form()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void veh_search_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DashBoard db = new DashBoard();
            db.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if(shedule_id.Text.Trim()!="" && vehicle_number.Text.Trim() != "" && shedulingveh_name.Text.Trim() != "" && customer_name.Text.Trim() != "" && Vehicle_driver.Text.Trim() != "" && Cust_source.Text.Trim() != "" && cust_destination.Text.Trim() != "" && pickup_date.Text.Trim() != "" && Return_date.Text.Trim() != "")
                {
                    SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog=Gstravels_Project;Integrated Security=True");
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("sp_addsheduling", Con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter p1 = new SqlParameter("@sheduling_id", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = shedule_id.Text.Trim().ToString();

                    SqlParameter p2 = new SqlParameter("@vehicle_number", SqlDbType.VarChar);
                    cmd.Parameters.Add(p2).Value = vehicle_number.Text.Trim().ToString();

                    SqlParameter p3 = new SqlParameter("@vehicle_name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p3).Value = shedulingveh_name.Text.Trim().ToString();

                    SqlParameter p4 = new SqlParameter("@customer_name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p4).Value = customer_name.Text.Trim().ToString();

                    SqlParameter p5 = new SqlParameter("@driver_name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p5).Value = Vehicle_driver.SelectedItem.ToString();

                    SqlParameter p6 = new SqlParameter("@source", SqlDbType.VarChar);
                    cmd.Parameters.Add(p6).Value = Cust_source.Text.Trim().ToString();

                    SqlParameter p7 = new SqlParameter("@destination", SqlDbType.VarChar);
                    cmd.Parameters.Add(p7).Value = cust_destination.Text.Trim().ToString();

                    SqlParameter p8 = new SqlParameter("@Pickup_date", SqlDbType.VarChar);
                    cmd.Parameters.Add(p8).Value = pickup_date.Text.Trim().ToString();

                    SqlParameter p9 = new SqlParameter("@return_date", SqlDbType.VarChar);
                    cmd.Parameters.Add(p9).Value = Return_date.Text.Trim().ToString();
                    int a = cmd.ExecuteNonQuery();

                    if (a > 0)
                    {
                        MessageBox.Show("Data's added Successfully");
                    }
                    else
                    {
                        MessageBox.Show("added Failed");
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
                SqlCommand cmd = new SqlCommand("sp_viewsheduling", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sd.Fill(ds);
                Shedule_grid.DataSource = ds.Tables[0];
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
                DialogResult Chech = MessageBox.Show("Are you want to delete Shedule?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (Chech == DialogResult.Yes)
                {
                    SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog=Gstravels_Project;Integrated Security=True");
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("sp_deleteshedule", Con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter p1 = new SqlParameter("@sheduling_id", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = shedule_id.Text.Trim();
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
                SqlCommand cmd = new SqlCommand("sp_updatesheduling", Con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter p1 = new SqlParameter("@sheduling_id", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = shedule_id.Text.Trim().ToString();

                SqlParameter p2 = new SqlParameter("@vehicle_number", SqlDbType.VarChar);
                cmd.Parameters.Add(p2).Value = vehicle_number.Text.Trim().ToString();

                SqlParameter p3 = new SqlParameter("@vehicle_name", SqlDbType.VarChar);
                cmd.Parameters.Add(p3).Value = shedulingveh_name.Text.Trim().ToString();

                SqlParameter p4 = new SqlParameter("@customer_name", SqlDbType.VarChar);
                cmd.Parameters.Add(p4).Value = customer_name.Text.Trim().ToString();

                SqlParameter p5 = new SqlParameter("@driver_name", SqlDbType.VarChar);
                cmd.Parameters.Add(p5).Value = Vehicle_driver.SelectedItem.ToString();

                SqlParameter p6 = new SqlParameter("@source", SqlDbType.VarChar);
                cmd.Parameters.Add(p6).Value = Cust_source.Text.Trim().ToString();

                SqlParameter p7 = new SqlParameter("@destination", SqlDbType.VarChar);
                cmd.Parameters.Add(p7).Value = cust_destination.Text.Trim().ToString();

                SqlParameter p8 = new SqlParameter("@Pickup_date", SqlDbType.VarChar);
                cmd.Parameters.Add(p8).Value = pickup_date.Text.Trim().ToString();

                SqlParameter p9 = new SqlParameter("@return_date", SqlDbType.VarChar);
                cmd.Parameters.Add(p9).Value = Return_date.Text.Trim().ToString();

                int a = cmd.ExecuteNonQuery();
                if (a > 0)
                {
                    MessageBox.Show("Data's update Successfully");
                }
                else
                {
                    MessageBox.Show("update Failed");
                    Con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {
                Bitmap B = new Bitmap(Shedule_grid.Width, Shedule_grid.Height);
                Shedule_grid.DrawToBitmap(B, new Rectangle(0, 0, Shedule_grid.Width, Shedule_grid.Height));
                e.Graphics.DrawImage(B, 120, 120);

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
                SqlCommand cmd = new SqlCommand("sp_shedulesearch", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p1 = new SqlParameter("@searchdata", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = Shedule_search.Text.Trim();
                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sd.Fill(ds);
                Shedule_grid.DataSource = ds.Tables[0];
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

        private void shedule_grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          

            

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label12_Click(object sender, EventArgs e)
        {
            shedule_id.Clear();
            vehicle_number.Clear();
           
            customer_name.Clear();
            Cust_source.Clear();
            cust_destination.Clear();

        }

        private void Shedule_grid_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                shedule_id.Text = Shedule_grid.SelectedRows[0].Cells[0].Value.ToString().Trim();

                vehicle_number.Text = Shedule_grid.SelectedRows[0].Cells[1].Value.ToString().Trim();

                shedulingveh_name.Text = Shedule_grid.SelectedRows[0].Cells[2].Value.ToString().Trim();

                customer_name.Text = Shedule_grid.SelectedRows[0].Cells[3].Value.ToString().Trim();

                Vehicle_driver.Text = Shedule_grid.SelectedRows[0].Cells[4].Value.ToString().Trim();

                Cust_source.Text = Shedule_grid.SelectedRows[0].Cells[5].Value.ToString().Trim();

                cust_destination.Text = Shedule_grid.SelectedRows[0].Cells[6].Value.ToString().Trim();

                pickup_date.Text = Shedule_grid.SelectedRows[0].Cells[7].Value.ToString().Trim();

                Return_date.Text = Shedule_grid.SelectedRows[0].Cells[8].Value.ToString().Trim();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            

        }

        private void Shedule_grid_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

