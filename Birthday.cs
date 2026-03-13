using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace zadacha2
{
    public partial class Birthday : Form
    {
        int birthYear = 0;
        int currentYear = 0;
        public void CalculateAge()
        {
            birthYear = int.Parse(textBox1.Text);
            currentYear = int.Parse(textBox3.Text);
            int Age = currentYear - birthYear;
            textBox2.Text = Age.ToString();
        }

        public Birthday()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CalculateAge();
        }
    }
}
