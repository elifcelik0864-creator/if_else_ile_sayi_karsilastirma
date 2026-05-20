using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hafta14_13._05._26_uyg2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int sayi1, sayi2;

            sayi1 = Convert.ToInt32(textBox1.Text);
            sayi2 = Convert.ToInt32(textBox2.Text);

            if (sayi1 > sayi2)
            {
                //MessageBox.Show("İlk sayı daha büyüktür.");
                MessageBox.Show($"İlk sayı daha büyüktür ({sayi1} > {sayi2})");
            }
            else if (sayi1 == sayi2)
            {
                //MessageBox.Show("İlk sayı daha büyüktür.");
                MessageBox.Show($"sayılar birbirine eşittir ({sayi1} = {sayi2})");
            }
            else
            {
                MessageBox.Show($"ikinci sayı daha büyüktür ({sayi1} < {sayi2})");

            }
        }
    }
}
