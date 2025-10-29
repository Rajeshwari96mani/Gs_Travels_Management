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
    public partial class Login_Form : Form
    {
        public Login_Form()
        {
            InitializeComponent();
        }

        private void Login_Form_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {


        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {


            try

            {
                if (lg_uname.Text.Trim() != "" && lg_password.Text.Trim() != "")

                {
                    if (lg_password.Text.Trim().Length >= 8)
                    {
                        SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog= Gstravels_Project;Integrated Security=True");
                        Con.Open();
                        SqlCommand cmd = new SqlCommand("sp_login_table", Con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlParameter p1 = new SqlParameter("@username", SqlDbType.VarChar);
                        cmd.Parameters.Add(p1).Value = lg_uname.Text.Trim();
                        SqlParameter p2 = new SqlParameter("@password", SqlDbType.VarChar);
                        cmd.Parameters.Add(p2).Value = lg_password.Text.Trim();
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataSet ds = new DataSet();
                        adapter.Fill(ds);

                        int a = Convert.ToInt32(ds.Tables[0].Rows.Count);
                        if (a >= 0)
                        {
                            MessageBox.Show("Welcome Back" + lg_uname.Text);
                            Booking_Page bg = new Booking_Page();
                            this.Hide();
                            bg.Show();
                        }
                        else if(lg_uname.Text.Trim()=="admin" || lg_password.Text.Trim()=="hiikaashiv")
                        {
                            MessageBox.Show("Welcome Back admin");
                            DashBoard ED = new DashBoard();
                            this.Hide();
                            ED.Show();

                        }

                        else
                        {
                            MessageBox.Show("Invalid User");
                            Con.Close();


                        }

                    }
                    else
                    {
                        MessageBox.Show("Password Must have 8 digits");
                    }
                }

                else
                {
                    MessageBox.Show(" enter the all data's");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            lg_password.PasswordChar = lg_showpassword.Checked ? '\0' : '*';
        }

        private void label5_Click(object sender, EventArgs e)
        {
            lg_uname.Clear();
            lg_password.Clear();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Register_Form regform =new Register_Form();
            regform.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            DialogResult Check = MessageBox.Show("Are you want to logout?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (Check == DialogResult.Yes)
            {
                Application.Exit();

            }

        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Forgot_Password fp = new Forgot_Password();
            fp.Show();
            this.Hide();
        }
    }
    
}
