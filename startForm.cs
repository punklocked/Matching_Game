using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace MatchingGame
{
    public partial class startForm : Form
    {
        Form1 form1;
        recordForm recordForm1;
        public startForm()
        {
            InitializeComponent();
            string[] difficulty = { "3*4", "4*6", "5*6", "6*6", "8*8" };
            listBox1.Items.AddRange(difficulty);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int check = listBox1.SelectedIndex;
            if (textBox1.Text != "" && textBox1.Text != " " && check != -1)
            {
                string name = textBox1.Text;
                string difficulty = listBox1.Text;
                form1 = new Form1(difficulty, name);
                form1.ShowDialog();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (File.Exists("record.txt")) {
                recordForm1 = new recordForm();
                recordForm1.ShowDialog();
            }
            else
            {
                MessageBox.Show("Файл отсутствует");
            }
        }
    }
}
