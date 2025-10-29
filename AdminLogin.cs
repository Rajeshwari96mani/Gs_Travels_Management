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
    public partial class AdminLogin : Form
    {
        public AdminLogin()
        {
            InitializeComponent();
        }

        private void AdminLogin_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try

            {
                if (admin_name.Text.Trim() != "" && admin_password.Text.Trim() != "")

                {
                    if (admin_password.Text.Trim().Length >= 8)
                    {
                        SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-7APVEPA;Initial Catalog= Gstravels_Project;Integrated Security=True");
                        Con.Open();
                        SqlCommand cmd = new SqlCommand("sp_login_table", Con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlParameter p1 = new SqlParameter("@username", SqlDbType.VarChar);
                        cmd.Parameters.Add(p1).Value = admin_name.Text.Trim();
                        SqlParameter p2 = new SqlParameter("@password", SqlDbType.VarChar);
                        cmd.Parameters.Add(p2).Value = admin_password.Text.Trim();
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataSet ds = new DataSet();
                        adapter.Fill(ds);

                        int a = Convert.ToInt32(ds.Tables[0].Rows.Count);
                        if (a >= 0)
                        {
                            MessageBox.Show("Welcome Back" + admin_name.Text);
                            Booking_Page bg = new Booking_Page();
                            this.Hide();
                            bg.Show();
                        }
                        else if (admin_name.Text.Trim() == "admin" || admin_password.Text.Trim() == "hiikaashiv")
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
    }
}
