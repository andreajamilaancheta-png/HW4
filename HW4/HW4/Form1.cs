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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "yyyy-MM-dd";

            maskedTextBox1.Mask = "0000-000-0000";
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 frm2 = new Form2(
                    pictureBox1.Image,         
                    maskedTextBox1.Text,
                    textBox2.Text,
                    textBox3.Text,
                    radioButton1.Checked,
                    radioButton2.Checked,
                    comboBox1.SelectedItem?.ToString(),
                    dateTimePicker1.Value,
                    textBox1.Text
                );
                frm2.Show();

            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Open an Image File";
            dialog.Filter = "Image Files | *.jpg;*.jpeg;*.png";
            DialogResult dr = dialog.ShowDialog();
            if (dr == DialogResult.OK)
            {

                pictureBox1.Image = Image.FromFile(dialog.FileName);
            }
        }
    }
}
