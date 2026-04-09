using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Page2 : UserControl
    {
        public Page2()
        {
            InitializeComponent();

            button1.Click += ClickButton;
        }

        private void ClickButton(object sender, EventArgs e)
        {
            double.TryParse(textBox1.Text, out double a);
            double.TryParse(textBox2.Text, out double b);
            double.TryParse(textBox3.Text, out double t);

            double res = Function(a, b, t);

            textBox4.Text = res.ToString();
        }

        private double Function(double a, double b, double t)
        {
            return (Math.Exp(-b * t) * Math.Sin(a * t + b)) - Math.Sqrt(Math.Abs(b * t + a));
        }
    }
}
