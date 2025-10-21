using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1: Form
    {
        float number1, number2;
        int count;
        bool operations = true;
        public Form1()
        {
            InitializeComponent();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            number1 = float.Parse(textBox1.Text);
            textBox1.Clear();
            count = 1;
            label1.Text = number1.ToString() + "*";
            operations = true;
        }

        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {

        }

        private void button17_Click(object sender, EventArgs e)
        {

        }

        private void button0_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "0";
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click_1(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            number1 = float.Parse(textBox1.Text);
            textBox1.Clear();
            count = 1;
            label1.Text = number1.ToString() + "+";
            operations = true;
        }

        private void buttonSub_Click(object sender, EventArgs e)
        {
            number1 = float.Parse(textBox1.Text);
            textBox1.Clear();
            count = 1;
            label1.Text = number1.ToString() + "-";
            operations = true;
        }

        private void buttonDiv_Click(object sender, EventArgs e)
        {
            number1 = float.Parse(textBox1.Text);
            textBox1.Clear();
            count = 1;
            label1.Text = number1.ToString() + "/";
            operations = true;
        }

        private void buttonDot_Click(object sender, EventArgs e)
        {
            textBox1.Text += textBox1.Text + ",";
        }
        private void Calculate() {
           
            }
        }
    }

