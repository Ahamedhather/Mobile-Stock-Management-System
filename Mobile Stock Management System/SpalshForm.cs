using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mobile_Stock_Management_System
{
    public partial class SpalshForm : Form
    {
        public SpalshForm()
        {
            InitializeComponent();
        }
        int startPoint = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            startPoint += 2;
            myProgressBar.Value = startPoint;
            guna2ProgressBar2.Value = startPoint;
            guna2ProgressBar3.Value = startPoint;
            guna2ProgressBar4.Value = startPoint;
            guna2ProgressBar1.Value = startPoint;
            guna2ProgressBar5.Value = startPoint;
            if (myProgressBar.Value == 100)
            {
                myProgressBar.Value = 0;
                guna2ProgressBar2.Value = 0;
                timer1.Stop();
                loginform loginForm = new loginform();
                this.Hide();
                loginForm.Show();
            }
        }

        private void SpalshForm_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }
    }
}
