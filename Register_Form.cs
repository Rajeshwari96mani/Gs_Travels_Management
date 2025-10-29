using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gs_Travels
{
    public partial class Register_Form : Form
    {
        public Register_Form()
        {
            InitializeComponent();
        }
        public bool IsEmailValid(string email)
        {
            String Pattern = "^[a-zA-Z0-9+_.-]+@[a-zA-Z0-9.-]+$";
            Regex r = new Regex(Pattern);
            return r.IsMatch(email);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (reg_uname.Text.Trim() != "" && reg_password.Text.Trim() != "" && reg_mblnum.Text.Trim() != "" && reg_email.Text.Trim() != "")
                {
                    String emailAddress = reg_email.Text;
                    bool isValid = IsEmailValid(emailAddress);
                    if (isValid)
                    {
                        if (reg_password.Text.Trim().Length >= 8)
                        {
                         
                            
                                SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog= Gstravels_Project;Integrated Security=True");
                                Con.Open();

                                SqlCommand cmd = new SqlCommand("sp_reg_table", Con);
                                cmd.CommandType = CommandType.StoredProcedure;

                                SqlParameter p1 = new SqlParameter("@username", SqlDbType.VarChar);
                                cmd.Parameters.Add(p1).Value = reg_uname.Text.Trim();

                                SqlParameter p2 = new SqlParameter("@password", SqlDbType.VarChar);
                                cmd.Parameters.Add(p2).Value = reg_password.Text.Trim();

                                SqlParameter p3 = new SqlParameter("@mblnum", SqlDbType.VarChar);
                                cmd.Parameters.Add(p3).Value = reg_mblnum.Text.Trim();

                                SqlParameter p4 = new SqlParameter("@email", SqlDbType.VarChar);
                                cmd.Parameters.Add(p4).Value = reg_email.Text.Trim();

                               
                                int a = cmd.ExecuteNonQuery();
                                if (a > 0)
                                {
                                    MessageBox.Show("Register Successfully");
                                Booking_Page pg = new Booking_Page();
                                pg.Show();
                                this.Hide();
                                }
                                else
                                {
                                    MessageBox.Show("Register Failed");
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
                        MessageBox.Show("enter correct email format");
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

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {
            reg_uname.Clear();
            reg_password.Clear();
            reg_mblnum.Clear();
            reg_email.Clear();
          
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Login_Form lg = new Login_Form();
            lg.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            DialogResult Check = MessageBox.Show("Are you want to logout?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (Check == DialogResult.Yes)
            {
                Application.Exit();

            }
        }
    }
}
