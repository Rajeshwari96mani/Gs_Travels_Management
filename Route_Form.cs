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
    public partial class Route_Form : Form
    {
        public Route_Form()
        {
            InitializeComponent();
        }

        private void veh_grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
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
                if(route_id.Text.Trim() !="" && routecust_name.Text.Trim() != "" && route_driver.Text.Trim() != "" && route_source.Text.Trim() != "" && route_destintion.Text.Trim() != "" && route_distance.Text.Trim() != "" && route_duration.Text.Trim() != "")
                {
                    SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog=Gstravels_Project;Integrated Security=True");
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("sp_routeadd", Con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter p1 = new SqlParameter("@route_id", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = route_id.Text.Trim();

                    SqlParameter p2 = new SqlParameter("@customer_name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p2).Value = routecust_name.Text.Trim();

                    SqlParameter p3 = new SqlParameter("@driver_name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p3).Value = route_driver.SelectedItem.ToString();

                    SqlParameter p4 = new SqlParameter("@source", SqlDbType.VarChar);
                    cmd.Parameters.Add(p4).Value = route_source.Text.ToString();

                    SqlParameter p5 = new SqlParameter("@destination", SqlDbType.VarChar);
                    cmd.Parameters.Add(p5).Value = route_destintion.Text.ToString();

                    SqlParameter p6 = new SqlParameter("@distance", SqlDbType.VarChar);
                    cmd.Parameters.Add(p6).Value = route_distance.Text.ToString();

                    SqlParameter p7 = new SqlParameter("@duration", SqlDbType.VarChar);
                    cmd.Parameters.Add(p7).Value = route_duration.Text.ToString();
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
                SqlCommand cmd = new SqlCommand("sp_routeview", Con);

                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sd.Fill(ds);
                route_grid.DataSource = ds.Tables[0];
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
                SqlCommand cmd = new SqlCommand("sp_updateroute", Con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter p1 = new SqlParameter("@route_id", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = route_id.Text.Trim();

                SqlParameter p2 = new SqlParameter("@customer_name", SqlDbType.VarChar);
                cmd.Parameters.Add(p2).Value = routecust_name.Text.Trim();

                SqlParameter p3 = new SqlParameter("@driver_name", SqlDbType.VarChar);
                cmd.Parameters.Add(p3).Value = route_driver.SelectedItem.ToString();

                SqlParameter p4 = new SqlParameter("@source", SqlDbType.VarChar);
                cmd.Parameters.Add(p4).Value = route_source.Text.ToString();

                SqlParameter p5 = new SqlParameter("@destination", SqlDbType.VarChar);
                cmd.Parameters.Add(p5).Value = route_destintion.Text.ToString();

                SqlParameter p6 = new SqlParameter("@distance", SqlDbType.VarChar);
                cmd.Parameters.Add(p6).Value = route_distance.Text.ToString();

                SqlParameter p7 = new SqlParameter("@duration", SqlDbType.VarChar);
                cmd.Parameters.Add(p7).Value = route_duration.Text.ToString();

                int a = cmd.ExecuteNonQuery();
                if (a > 0)
                {
                    MessageBox.Show("Data's updated  Successfully");
                }
                else
                {
                    MessageBox.Show("Data's updated  Failed");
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
                DialogResult Chech = MessageBox.Show("Are you want to delete Route?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (Chech == DialogResult.Yes)
                {
                    SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog=Gstravels_Project;Integrated Security=True");
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("sp_routedelete", Con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter p1 = new SqlParameter("@route_id", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = route_id.Text.Trim();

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

        private void button5_Click(object sender, EventArgs e)
        {

            try
            {
                SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog=Gstravels_Project;Integrated Security=True");
                Con.Open();
                SqlCommand cmd = new SqlCommand("sp_searchroute", Con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter p1 = new SqlParameter("@searchdata", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = route_search.Text.Trim();

                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sd.Fill(ds);
                route_grid.DataSource = ds.Tables[0];
                Con.Close();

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
                Bitmap B = new Bitmap(route_grid.Width, route_grid.Height);
                route_grid.DrawToBitmap(B, new Rectangle(0, 0, route_grid.Width, route_grid.Height));
                e.Graphics.DrawImage(B, 200, 200);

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

        private void label8_Click(object sender, EventArgs e)
        {
            route_id.Clear();
            routecust_name.Clear();
            route_source.Clear();
            route_destintion.Clear();
            route_distance.Clear();
            route_duration.Clear();
        }

        private void route_grid_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                route_id.Text = route_grid.SelectedRows[0].Cells[0].Value.ToString().Trim();

                routecust_name.Text = route_grid.SelectedRows[0].Cells[1].Value.ToString().Trim();

                route_driver.Text = route_grid.SelectedRows[0].Cells[2].Value.ToString().Trim();

                route_source.Text = route_grid.SelectedRows[0].Cells[3].Value.ToString().Trim();

                route_destintion.Text = route_grid.SelectedRows[0].Cells[4].Value.ToString().Trim();

                route_distance.Text = route_grid.SelectedRows[0].Cells[5].Value.ToString().Trim();

                route_duration.Text = route_grid.SelectedRows[0].Cells[6].Value.ToString().Trim();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void route_grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
    
}
