using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gs_Travels
{
    public partial class Forgot_Password : Form
    {
        public Forgot_Password()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try

            {
                if(forgotpass_name.Text.Trim() != "" && forgotpass_setpass.Text.Trim() != "" && forgotpass_confirmpass.Text.Trim() != "")

                {
                    if (forgotpass_setpass.Text.Trim().Length >= 8)
                    {
                        if (forgotpass_setpass.Text.Trim() == forgotpass_confirmpass.Text.Trim())
                        {
                            SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog= Gstravels_Project;Integrated Security=True");
                            Con.Open();
                            SqlCommand cmd = new SqlCommand("sp_forgot", Con);
                            cmd.CommandType = CommandType.StoredProcedure;
                            SqlParameter p1 = new SqlParameter("@username", SqlDbType.VarChar);
                            cmd.Parameters.Add(p1).Value = forgotpass_name.Text.Trim();
                            SqlParameter p2 = new SqlParameter("@Setpassword", SqlDbType.VarChar);
                            cmd.Parameters.Add(p2).Value = forgotpass_setpass.Text.Trim();
                            SqlParameter p3 = new SqlParameter("@Confirmpassword", SqlDbType.VarChar);
                            cmd.Parameters.Add(p3).Value = forgotpass_confirmpass.Text.Trim();
                            

                            int a = cmd.ExecuteNonQuery();
                            if (a > 0)
                            {
                                MessageBox.Show("Password updation is Successfully");
                                Login_Form lg = new Login_Form();
                                lg.Show();
                                this.Hide();

                            }

                            else
                            {
                                MessageBox.Show("Password updation is failed ");
                                forgotpass_name.Clear();
                                forgotpass_setpass.Clear();
                                forgotpass_confirmpass.Clear();
                                Con.Close();


                            }
                            

                        }
                        else
                        {
                            MessageBox.Show("Put the same password");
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

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            forgotpass_name.Clear();
            forgotpass_setpass.Clear();
            forgotpass_confirmpass.Clear();
        }
    }
    
}
