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
    public partial class Driver_Form : Form
    {
        public Driver_Form()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Driver_Form_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DashBoard db = new DashBoard();
            db.Show();
            this.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {

            try
            {
                if (driver_id.Text.Trim()!= "" && driver_name.Text.Trim() != "" && driver_mblnum.Text.Trim() != "" && driver_address.Text.Trim() != "" && driver_DOB.Text.Trim() != "" && driver_JOD.Text.Trim() != "" && driver_gender.Text.Trim() != "" && driver_rating.Text.Trim() != "")
                {
                    SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog=Gstravels_Project;Integrated Security=True");
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("sp_driver_add", Con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter p1 = new SqlParameter("@driver_id", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = driver_id.Text.Trim().ToString();

                    SqlParameter p2 = new SqlParameter("@driver_name", SqlDbType.VarChar);
                    cmd.Parameters.Add(p2).Value = driver_name.Text.Trim().ToString();

                    SqlParameter p3 = new SqlParameter("@driver_mblnum", SqlDbType.VarChar);
                    cmd.Parameters.Add(p3).Value = driver_mblnum.Text.Trim().ToString();

                    SqlParameter p4 = new SqlParameter("@driver_address", SqlDbType.VarChar);
                    cmd.Parameters.Add(p4).Value = driver_address.Text.Trim().ToString();

                    SqlParameter p5 = new SqlParameter("@driver_DateOfBirth", SqlDbType.VarChar);
                    cmd.Parameters.Add(p5).Value = driver_DOB.Text.Trim().ToString();

                    SqlParameter p6 = new SqlParameter("@driver_DateOfJoin", SqlDbType.VarChar);
                    cmd.Parameters.Add(p6).Value = driver_JOD.Text.Trim().ToString();

                    SqlParameter p7 = new SqlParameter("@driver_gender", SqlDbType.VarChar);
                    cmd.Parameters.Add(p7).Value = driver_gender.SelectedItem.ToString();

                    SqlParameter p8 = new SqlParameter("@driver_rating", SqlDbType.VarChar);
                    cmd.Parameters.Add(p8).Value = driver_rating.SelectedItem.ToString();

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
                SqlCommand cmd = new SqlCommand("sp_driver_view", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sd.Fill(ds);
                Driver_grid.DataSource = ds.Tables[0];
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
                SqlCommand cmd = new SqlCommand("sp_update_driver", Con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter p1 = new SqlParameter("@driver_id", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = driver_id.Text.Trim().ToString();

                SqlParameter p2 = new SqlParameter("@driver_name", SqlDbType.VarChar);
                cmd.Parameters.Add(p2).Value = driver_name.Text.Trim().ToString();

                SqlParameter p3 = new SqlParameter("@driver_mblnum", SqlDbType.VarChar);
                cmd.Parameters.Add(p3).Value = driver_mblnum.Text.Trim().ToString();

                SqlParameter p4 = new SqlParameter("@driver_address", SqlDbType.VarChar);
                cmd.Parameters.Add(p4).Value = driver_address.Text.Trim().ToString();

                SqlParameter p5 = new SqlParameter("@driver_DateOfBirth", SqlDbType.VarChar);
                cmd.Parameters.Add(p5).Value = driver_DOB.Text.Trim().ToString();

                SqlParameter p6 = new SqlParameter("@driver_DateOfjoin", SqlDbType.VarChar);
                cmd.Parameters.Add(p6).Value = driver_JOD.Text.Trim().ToString();

                SqlParameter p7 = new SqlParameter("@driver_gender", SqlDbType.VarChar);
                cmd.Parameters.Add(p7).Value = driver_gender.SelectedItem.ToString();

                SqlParameter p8 = new SqlParameter("@driver_rating", SqlDbType.VarChar);
                cmd.Parameters.Add(p8).Value = driver_rating.SelectedItem.ToString();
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

        private void button3_Click(object sender, EventArgs e)
        {

            try
            {
                DialogResult Chech = MessageBox.Show("Are you want to delete Driver?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (Chech == DialogResult.Yes)
                {
                    SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog=Gstravels_Project;Integrated Security=True");
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("sp_delete_driver", Con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter p1 = new SqlParameter("@driver_id", SqlDbType.VarChar);
                    cmd.Parameters.Add(p1).Value = driver_id.Text.Trim();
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
                Bitmap B = new Bitmap(Driver_grid.Width, Driver_grid.Height);
                Driver_grid.DrawToBitmap(B, new Rectangle(0, 0, Driver_grid.Width, Driver_grid.Height));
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
                SqlCommand cmd = new SqlCommand("sp_search_driver", Con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter p1 = new SqlParameter("@searchdata", SqlDbType.VarChar);
                cmd.Parameters.Add(p1).Value = Driver_search.Text.Trim();
                SqlDataAdapter sd = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                sd.Fill(ds);
                Driver_grid.DataSource = ds.Tables[0];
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

        private void label8_Click(object sender, EventArgs e)
        {
            driver_id.Clear();
           
            driver_mblnum.Clear();
            driver_address.Clear();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Driver_grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DashBoard db = new DashBoard();
            db.Show();
            this.Hide();
        }

        private void Driver_grid_DoubleClick(object sender, EventArgs e)
        {
            driver_id.Text = Driver_grid.SelectedRows[0].Cells[0].Value.ToString().Trim();

            driver_name.Text = Driver_grid.SelectedRows[0].Cells[1].Value.ToString().Trim();

            driver_mblnum.Text = Driver_grid.SelectedRows[0].Cells[2].Value.ToString().Trim();

            driver_address.Text = Driver_grid.SelectedRows[0].Cells[3].Value.ToString().Trim();

            driver_DOB.Text = Driver_grid.SelectedRows[0].Cells[4].Value.ToString().Trim();

            driver_JOD.Text = Driver_grid.SelectedRows[0].Cells[5].Value.ToString().Trim();

            driver_gender.Text = Driver_grid.SelectedRows[0].Cells[6].Value.ToString().Trim();

            driver_rating.Text = Driver_grid.SelectedRows[0].Cells[7].Value.ToString().Trim();


        }
    }
}
