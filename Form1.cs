using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MatchingGame
{
    public partial class Form1 : Form
    {
        int count = 0;
        string name = "";
        int columns, rows;

        TableLayoutPanel table;
        Random random = new Random();
        List<string> iconsAll = new List<string>()
        {
            "!", "!", "N", "N", ",", ",", "k", "k",
            "b", "b", "v", "v", "w", "w", "z", "z",
            "f","f","p","p","e","e","g","g","u","u",

            "(", "(", "$", "$", "@", "@", "q", "q",
            "r", "r", "t", "t", "y", "y", "i", "i",
            "o","o","[","[","]","]","a","a","s","s",
            "d","d","h","h","j","j","l","l",";",";",
            "'","'"
        };
        List<string> icons = new List<string>();
        string[] get;

        Label firstClicked = null;
        Label secondClicked = null;

        public Form1(string difficulty, string n)
        {
            InitializeComponent();
            name = n;
            string[] get = difficulty.Split('*');
            columns = int.Parse(get[0]);
            rows = int.Parse(get[1]);
            int zone = columns * rows;
            for (int i = 0; i < zone; i++)
            {
                icons.Add(iconsAll[i]);
            }
            CreateTable(columns, rows);
            AssignIconsToSquares();
        }

        private void AssignIconsToSquares()
        {
            foreach (Control control in table.Controls)
            {
                Label iconLabel = control as Label;
                if (iconLabel != null)
                {
                    int randomNumber = random.Next(icons.Count);
                    iconLabel.Text = icons[randomNumber];
                    iconLabel.ForeColor = iconLabel.BackColor;
                    icons.RemoveAt(randomNumber);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            count++;

            if (timer1.Enabled) return;

            Label clickedLabel = sender as Label;

            if (clickedLabel != null)
            {
                if (clickedLabel.ForeColor == Color.Black) return;

                if (firstClicked == null)
                {
                    firstClicked = clickedLabel;
                    firstClicked.ForeColor = Color.Black;

                    return;
                }

                secondClicked = clickedLabel;
                secondClicked.ForeColor = Color.Black;

                CheckForWinner();

                if (firstClicked.Text == secondClicked.Text)
                {
                    firstClicked = null;
                    secondClicked = null;

                    return;
                }

                timer1.Start();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();

            firstClicked.ForeColor = firstClicked.BackColor;
            secondClicked.ForeColor = secondClicked.BackColor;

            firstClicked = null;
            secondClicked = null;
        }

        private void CheckForWinner()
        {
            foreach (Control control in table.Controls)
            {
                Label iconLabel = control as Label;

                if (iconLabel != null)
                {
                    if (iconLabel.ForeColor == iconLabel.BackColor) return;
                }
            }
            MessageBox.Show("Ты выиграл", "Красава");
            StreamWriter sw = File.AppendText("record.txt");
            sw.WriteLine(columns + "*" + rows + "." + name + "." + count / 2);
            sw.Close();
            Close();
        }

        private void CreateTable(int columns, int rows)
        {
            table = new TableLayoutPanel();
            table.Dock = DockStyle.Fill;
            table.BackColor = Color.CornflowerBlue;
            Width = Convert.ToInt32(this.Width);
            Height = Convert.ToInt32(this.Height);
            //границы
            table.CellBorderStyle = TableLayoutPanelCellBorderStyle.Inset;
            table.Location = new System.Drawing.Point(0, 0);
            table.Visible = true;
            table.ColumnCount = columns;
            table.RowCount = rows;
            //расчитываем размеры  в процентах
            int width = 100 / table.ColumnCount;
            int height = 100 / table.RowCount;
            // добавляем колонки и строки
            int count = 0;
            for (int i = 0; i < table.ColumnCount; i++)
            {
                // добавляем колонку
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
                for (int j = 0; j < table.RowCount; j++)
                {
                    // добавляем строку
                    if (i == 0)
                    {
                        table.RowStyles.Add(new RowStyle(SizeType.Percent, height));
                    }
                    var label = new Label();
                    label.AutoSize = false;
                    int size = 20;
                    label.Font = new Font("Webdings", size);
                    label.Name = ("label" + j + i).ToString();
                    label.Click += label1_Click;
                    label.Dock = DockStyle.Fill;
                    label.TextAlign = ContentAlignment.MiddleCenter;
                    label.Text = icons[count].ToString();
                    table.Controls.Add(label, i, j);
                    count++;
                }
            }
            Controls.Add(table);
        }
    }
}
