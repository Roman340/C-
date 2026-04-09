using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Page1 : UserControl
    {
        public Page1()
        {
            InitializeComponent();
        }

        private void ClickButton(object sender, EventArgs e)
        {
            double.TryParse(textBox1.Text, out double a);
            double.TryParse(textBox2.Text, out double c);

            textBox3.Text = Square(a, c).ToString();
            textBox4.Text = A(a, c).ToString();
        }

        private double Square(double a, double c)
        {
            double S = ((c * c) / 4) * Math.Tan(a);
            return S;
        }

        private double A(double a, double c)
        {
            double a_res = c / (2 * Math.Cos(a));
            return a_res;
        }
    }
}
