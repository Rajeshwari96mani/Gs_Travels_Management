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
    public partial class Vehicle_Form : Form
    {
        public Vehicle_Form()
        {
            InitializeComponent();
        }

        private void Vehicle_Form_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
               {
                if (veh_number.Text.Trim() != "" && veh_name.Text.Trim() != "" && veh_driver.Text.Trim() != "" && veh_model.Text.Trim() != "" && veh_engine.Text.Trim() !="" && veh_year.Text.Trim() != "" && veh_book.Text.Trim() != "")
                 {
                    SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog= Gstravels_project;Integrated Security=True");
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("sp_vehicleadd", Con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter p1 = new SqlParameter("@vehicle_number", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = veh_number.Text.Trim();

                    SqlParameter p2 = new SqlParameter("@vehicle_name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p2).Value = veh_name.SelectedItem.ToString();

                    SqlParameter p3 = new SqlParameter("@vehicle_driver", SqlDbType.VarChar);
                    cmd.Parameters.Add(p3).Value = veh_driver.SelectedItem.ToString();

                    SqlParameter p4 = new SqlParameter("@vehicle_model", SqlDbType.VarChar);
                    cmd.Parameters.Add(p4).Value = veh_model.SelectedItem.ToString();

                    SqlParameter p5 = new SqlParameter("@vehicle_engine", SqlDbType.VarChar);
                    cmd.Parameters.Add(p5).Value = veh_engine.SelectedItem.ToString();

                    SqlParameter p6 = new SqlParameter("@vehicle_year", SqlDbType.VarChar);
                    cmd.Parameters.Add(p6).Value = veh_year.SelectedItem.ToString();

                    SqlParameter p7 = new SqlParameter("@vehicle_booking", SqlDbType.VarChar);
                    cmd.Parameters.Add(p7).Value = veh_book.SelectedItem.ToString();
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

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DashBoard db = new DashBoard();
            db.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {

            try
            {
                SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog=Gstravels_Project;Integrated Security=True");
                Con.Open();
                SqlCommand cmd = new SqlCommand("sp_viewvehicle", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sd.Fill(ds);
                VehicleGrid.DataSource = ds.Tables[0];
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
                SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog= Gstravels_Project;Integrated Security=True");
                Con.Open();
                SqlCommand cmd = new SqlCommand("sp_vehicleupdate", Con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter p1 = new SqlParameter("@vehicle_number", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = veh_number.Text.Trim();

                SqlParameter p2 = new SqlParameter("@vehicle_name", SqlDbType.VarChar);
                cmd.Parameters.Add(p2).Value = veh_name.SelectedItem.ToString();

                SqlParameter p3 = new SqlParameter("@vehicle_driver", SqlDbType.VarChar);
                cmd.Parameters.Add(p3).Value = veh_driver.SelectedItem.ToString();

                SqlParameter p4 = new SqlParameter("@vehicle_model", SqlDbType.VarChar);
                cmd.Parameters.Add(p4).Value = veh_model.SelectedItem.ToString();

                SqlParameter p5 = new SqlParameter("@vehicle_engine", SqlDbType.VarChar);
                cmd.Parameters.Add(p5).Value = veh_engine.SelectedItem.ToString();

                SqlParameter p6 = new SqlParameter("@vehicle_year", SqlDbType.VarChar);
                cmd.Parameters.Add(p6).Value = veh_year.SelectedItem.ToString();

                SqlParameter p7 = new SqlParameter("@vehicle_booking", SqlDbType.VarChar);
                cmd.Parameters.Add(p7).Value = veh_book.SelectedItem.ToString();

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
                DialogResult Chech = MessageBox.Show("Are you want to delete Vehicle?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (Chech == DialogResult.Yes)
                {
                    SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog=Gstravels_Project;Integrated Security=True");
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("sp_vehicledelete", Con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter p1 = new SqlParameter("@vehicle_number", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = veh_number.Text.Trim();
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

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {
                Bitmap B = new Bitmap(VehicleGrid.Width, VehicleGrid.Height);
                VehicleGrid.DrawToBitmap(B, new Rectangle(0, 0, VehicleGrid.Width, VehicleGrid.Height));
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
                SqlCommand cmd = new SqlCommand("sp_vehiclesearch", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p1 = new SqlParameter("@searchdata", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = veh_search.Text.Trim();
                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sd.Fill(ds);
                VehicleGrid.DataSource = ds.Tables[0];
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

        private void VehicleGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          



        }

        private void VehicleGrid_DoubleClick(object sender, EventArgs e)
        {
           
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {
            veh_number.Clear();
        }

        private void VehicleGrid_DoubleClick_1(object sender, EventArgs e)
        {
            try
            {

                veh_number.Text = VehicleGrid.SelectedRows[0].Cells[0].Value.ToString().Trim();

                veh_name.Text = VehicleGrid.SelectedRows[0].Cells[1].Value.ToString().Trim();

                veh_driver.Text = VehicleGrid.SelectedRows[0].Cells[2].Value.ToString().Trim();

                veh_model.Text = VehicleGrid.SelectedRows[0].Cells[3].Value.ToString().Trim();

                veh_engine.Text = VehicleGrid.SelectedRows[0].Cells[4].Value.ToString().Trim();

                veh_year.Text = VehicleGrid.SelectedRows[0].Cells[5].Value.ToString().Trim();

                veh_book.Text = VehicleGrid.SelectedRows[0].Cells[6].Value.ToString().Trim();





            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
