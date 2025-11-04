using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using zad_1.Controller;

namespace zad_1
{
    public partial class Form1 : Form
    {
        AnimalControler controller = new AnimalControler();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            int age = int.Parse(textBox2.Text);
            string result;

            if (radioButton1.Checked)
                result = controller.AddDog(name, age);
            else if (radioButton2.Checked)
                result = controller.AddCat(name, age);
            else
                result = "Choose type of animal";
            textBox1.Clear();
            textBox2.Clear();
            listBox1.Items.Clear();

            listBox1.Items.Add(result);
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            foreach (var item in controller.ListAnimals())
                listBox1.Items.Add(item);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            foreach (var item in controller.MakeAllSounds())
                listBox1.Items.Add(item);
        }
    }
}
