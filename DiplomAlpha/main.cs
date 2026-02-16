using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DiplomAlpha
{
    public partial class main : Form
    {
        public main()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            status newform = new status();
            {
                newform.Show();
                this.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            amountForm newfor = new amountForm();
            {
                newfor.Show();
            }
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            this.Close();
            OrderForm newfo = new OrderForm();
            {
                newfo.Show();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
            customers newform = new customers();
            {
                newform.Show();
            }
        }
    }
}
