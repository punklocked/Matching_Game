using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MatchingGame
{
    public partial class recordForm : Form
    {
        List<string[]> record = new List<string[]>();

        public recordForm()
        {
            InitializeComponent();
        }

        private void recordForm_Load(object sender, EventArgs e)
        {
            using (StreamReader sr = File.OpenText("record.txt"))
            {
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    string[] str = line.Split('.');
                    record.Add(str);
                }
            }

            dataGridView1.RowCount = record.Count;
            dataGridView1.ColumnCount = 3;
            dataGridView1.Columns[0].HeaderCell.Value = "Размер";
            dataGridView1.Columns[1].HeaderCell.Value = "Имя";
            dataGridView1.Columns[2].HeaderCell.Value = "Кол-во ходов";

            for (int i = 0; i < record.Count; i++)
            {
                dataGridView1.Rows[i].HeaderCell.Value = (i + 1).ToString();
                for (int j = 0; j < 3; j++)
                {
                    dataGridView1[j, i].Value = record[i][j];
                }
            }
        }
    }
}
