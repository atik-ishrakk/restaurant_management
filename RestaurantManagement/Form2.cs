using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantManagement
{
    public partial class Form2 : Form
    {
        private Form1 F1{get; set;}
        public Form2()
        {
            InitializeComponent();
        }

        public Form2(string text, Form1 f1) : this()
        {
            this.lblHeading.Text += text;
            this.F1 = f1;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            MessageBox.Show("bye bye");
            this.F1.Show();
            
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
