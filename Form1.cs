using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace _68859_t2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Product p1 = new Product(txtName.Text, Convert.ToInt32(txtQuantity.Text),
             Convert.ToDouble(txtPrice.Text), Convert.ToInt32(txtProfit.Text));
            string id = p1.GetId();
            label8.Text = $"{id}";
            double totalvalue = p1.sumofall();
            label9.Text = totalvalue.ToString();
            double tv2 = p1.sumofallprofit();
            label10.Text = tv2.ToString();
        }
    }
}
