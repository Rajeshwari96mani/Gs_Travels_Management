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
    public partial class Booking_Page : Form
    {
        public Booking_Page()
        {
            InitializeComponent();
        }

        private void veh_grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          


        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog=Gstravels_Project;Integrated Security=True");
                Con.Open();
                SqlCommand cmd = new SqlCommand("sp_searchbooking", Con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter p1 = new SqlParameter("@searchdata", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = book_search.Text.Trim();

                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sd.Fill(ds);
                booking_grid.DataSource = ds.Tables[0];
                Con.Close();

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

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (booking_id.Text.Trim() != "" && customer_name.Text.Trim() != "" && bookveh_driver.Text.Trim() != "" && bookveh_name.Text.Trim() != "" && bookveh_num.Text.Trim() != "" && book_source.Text.Trim() != "" && book_destination.Text.Trim() != "" && book_pickup.Text.Trim() != "" && book_return.Text.Trim() != "" && book_price.Text.Trim() != "")
                {
                    SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog=Gstravels_Project;Integrated Security=True");
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("sp_bookingadd", Con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter p1 = new SqlParameter("@booking_id", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = booking_id.Text.Trim().ToString();

                    SqlParameter p2 = new SqlParameter("@customer_name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p2).Value = customer_name.Text.Trim().ToString();

                    SqlParameter p3 = new SqlParameter("@driver_name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p3).Value = bookveh_driver.SelectedItem.ToString();

                    SqlParameter p4 = new SqlParameter("@vehicle_name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p4).Value = bookveh_name.SelectedItem.ToString();

                    SqlParameter p5 = new SqlParameter("@vehicle_number", SqlDbType.VarChar);
                    cmd.Parameters.Add(p5).Value = bookveh_num.Text.Trim().ToString();

                    SqlParameter p6 = new SqlParameter("@source", SqlDbType.VarChar);
                    cmd.Parameters.Add(p6).Value = book_source.Text.Trim().ToString();

                    SqlParameter p7 = new SqlParameter("@destination", SqlDbType.VarChar);
                    cmd.Parameters.Add(p7).Value = book_destination.Text.Trim().ToString();

                    SqlParameter p8 = new SqlParameter("@Pickup_date", SqlDbType.Date);
                    cmd.Parameters.Add(p8).Value = book_pickup.Text.Trim().ToString();

                    SqlParameter p9 = new SqlParameter("@return_date", SqlDbType.Date);
                    cmd.Parameters.Add(p9).Value = book_return.Text.Trim().ToString();

                    SqlParameter p10 = new SqlParameter("@price", SqlDbType.Float);
                    cmd.Parameters.Add(p10).Value = book_price.Text.Trim().ToString();

                    int a = cmd.ExecuteNonQuery();
                    if (a > 0)
                    {
                        MessageBox.Show(" booking Successfully");
                    }
                    else
                    {
                        MessageBox.Show("booking Failed");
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
                SqlCommand cmd = new SqlCommand("sp_bookingview", Con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sd.Fill(ds);
                booking_grid.DataSource = ds.Tables[0];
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
                    SqlCommand cmd = new SqlCommand("sp_updatebooking", Con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter p1 = new SqlParameter("@booking_id", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = booking_id.Text.Trim().ToString();

                    SqlParameter p2 = new SqlParameter("@customer_name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p2).Value = customer_name.Text.Trim().ToString();

                    SqlParameter p3 = new SqlParameter("@driver_name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p3).Value = bookveh_driver.SelectedItem.ToString();

                    SqlParameter p4 = new SqlParameter("@vehicle_name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p4).Value = bookveh_name.SelectedItem.ToString();

                    SqlParameter p5 = new SqlParameter("@vehicle_number", SqlDbType.VarChar);
                    cmd.Parameters.Add(p5).Value = bookveh_num.Text.Trim().ToString();

                    SqlParameter p6 = new SqlParameter("@source", SqlDbType.VarChar);
                    cmd.Parameters.Add(p6).Value = book_source.Text.Trim().ToString();

                    SqlParameter p7 = new SqlParameter("@destination", SqlDbType.VarChar);
                    cmd.Parameters.Add(p7).Value = book_destination.Text.Trim().ToString();

                    SqlParameter p8 = new SqlParameter("@Pickup_date", SqlDbType.Date);
                    cmd.Parameters.Add(p8).Value = book_pickup.Text.Trim().ToString();

                    SqlParameter p9 = new SqlParameter("@return_date", SqlDbType.Date);
                    cmd.Parameters.Add(p9).Value = book_return.Text.Trim().ToString();

                    SqlParameter p10 = new SqlParameter("@price", SqlDbType.Float);
                    cmd.Parameters.Add(p10).Value = book_price.Text.Trim().ToString();

                    int a = cmd.ExecuteNonQuery();


                    if (a > 0)
                    {
                        MessageBox.Show(" booking updated Successfully");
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

        private void button3_Click(object sender, EventArgs e)
        {

            try
            {
                DialogResult Chech = MessageBox.Show("Are you want to Cancel Booking?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (Chech == DialogResult.Yes)
                {
                    SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog=Gstravels_Project;Integrated Security=True");
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("sp_cancel_booking", Con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter p1 = new SqlParameter("@booking_id", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = booking_id.Text.Trim();

                    int a = cmd.ExecuteNonQuery();
                    if (a > 0)
                    {
                        MessageBox.Show("booking cancel Successfully");
                    }
                    Con.Close();

                }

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

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {
                Bitmap B = new Bitmap(booking_grid.Width, booking_grid.Height);
                booking_grid.DrawToBitmap(B, new Rectangle(0, 0, booking_grid.Width, booking_grid.Height));
                e.Graphics.DrawImage(B, 120, 120);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label13_Click(object sender, EventArgs e)
        {
            booking_id.Clear();
            
            bookveh_num.Clear();
            book_source.Clear();
            book_destination.Clear();
            book_price.Clear();
        }

        private void route_driver_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Booking_Page_Load(object sender, EventArgs e)
        {

        }

        private void booking_grid_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                booking_id.Text = booking_grid.SelectedRows[0].Cells[0].Value.ToString();

                customer_name.Text = booking_grid.SelectedRows[0].Cells[1].Value.ToString();

                bookveh_driver.Text = booking_grid.SelectedRows[0].Cells[2].Value.ToString();

                bookveh_name.Text = booking_grid.SelectedRows[0].Cells[3].Value.ToString();

                bookveh_num.Text = booking_grid.SelectedRows[0].Cells[4].Value.ToString();

                book_source.Text = booking_grid.SelectedRows[0].Cells[5].Value.ToString();

                book_destination.Text = booking_grid.SelectedRows[0].Cells[6].Value.ToString();

                book_pickup.Text = booking_grid.SelectedRows[0].Cells[7].Value.ToString();

                book_return.Text = booking_grid.SelectedRows[0].Cells[8].Value.ToString();

                book_price.Text = booking_grid.SelectedRows[0].Cells[9].Value.ToString();






            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void booking_grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
