using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantManagement
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            /* this.Visible=false;
            *//* Form2 f2 = new Form2();
             f2.Visible = true;*/
            

            string sql = "select * from UserInfo where UserID = '" + this.txtUserId.Text + "' and Password = '" + this.txtPassword.Text + "';";
            SqlConnection sqlcon = new SqlConnection(@"Data Source=DESKTOP-ETN7DU7;Initial Catalog=RestaurantManagementDB; Persist Security Info=True;User ID=sa;Password=Shihab1238@@@@;Encrypt=False");
            sqlcon.Open();
            SqlCommand sqlcom = new SqlCommand(sql, sqlcon);
            SqlDataAdapter sda = new SqlDataAdapter(sqlcom);
            DataSet ds = new DataSet();
            sda.Fill(ds);

            if (ds.Tables[0].Rows.Count == 1)
            {
                var UserID = ds.Tables[0].Rows[0][1].ToString().ToUpper();
                var Role = ds.Tables[0].Rows[0][3].ToString().ToUpper();
                MessageBox.Show("Valid:" + UserID.ToUpper());

                if (Role == "Manager")
                {
                    this.Hide();
                    new Form2(UserID, this).Show();

                }
                else if (Role == "Employee")
                {
                    this.Hide();
                    new Form3(UserID, this).Show();

                }


            }
            else
            {

            }


            sqlcon.Close();
        }
    

        
    }
}
