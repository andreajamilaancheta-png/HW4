using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HW4
{
    public partial class Form2 : Form
    {
        public Form2(Image picture, string maskedText, string text2, string text3, bool radio1Checked, bool radio2Checked, string comboValue, DateTime dateValue,  string text1)
        {
            InitializeComponent();
            pictureBox1.Image = picture;
            maskedTextBox1.Text = maskedText;
            textBox2.Text = text2;
            textBox3.Text = text3;
            radioButton1.Checked = radio1Checked;
            radioButton2.Checked = radio2Checked;
            comboBox1.Text = comboValue;
            dateTimePicker1.Value = dateValue;
            textBox1.Text = text1;

        }

        private void Form2_Load(object sender, EventArgs e)
        {

            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "yyyy-MM-dd";

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
