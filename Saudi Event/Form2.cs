using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Saudi_Event
{
    public partial class Form2 : Form
    {

        public Form2()
        {
            InitializeComponent();
        }

        Guest editingGuest;

        public Form2(Guest g)
        {
            InitializeComponent();
            editingGuest = g;

           
            textBox4.Text = g.Id;
            textBox1.Text = g.Name;
            textBox2.Text = g.Number;
            textBox3.Text = g.Email;
          

            if (g.Gender == "Male") radioButton1.Checked = true;
            else radioButton2.Checked = true;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            cmbEventType.Items.Clear();
            foreach (var ev in Form5.eventList) 
            {
                cmbEventType.Items.Add(ev.Name);

            }
            if (cmbEventType.Items.Count > 0)
                cmbEventType.SelectedIndex = 0;


        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (editingGuest != null)
            {
                editingGuest.Id = textBox4.Text;
                editingGuest.Name = textBox1.Text;
                editingGuest.Number = textBox2.Text;
                editingGuest.Email = textBox3.Text;
                editingGuest.Gender = radioButton1.Checked ? "Male" : "Female";

                MessageBox.Show("Updated successfully!");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox4.Text) || string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text) || cmbEventType.SelectedIndex == -1)
            {
                MessageBox.Show("please fill in all the required fields, and select an Event type", "Input eror ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string idInput = textBox4.Text.Replace(" ", "");
            string phoneInput = textBox2.Text.Replace(" ", "");
            string nameInput = textBox1.Text;
            string emailInput = textBox3.Text;


            string remite = "!@#$%^&*()+=<>/?;:\\|[]{}";
            foreach (var c in nameInput)
            {
                if (remite.Contains(c))
                {
                    MessageBox.Show("Error, the name cannot contain special symbols like ($%#!*^).\n " + " you can add : letters, numbers , spaces, and the symbols: (._-)", "Name Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox1.Focus();
                    return;
                }
            }
            long tempId;
            if (!long.TryParse(idInput, out tempId))
            {
                MessageBox.Show("Error, the ID number must consist of numbers (0-9) only." + "please enter 10 numbers only ", "ID Number Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox4.Focus();
                return;
            }
            if (idInput.Length != 10)
            {
                MessageBox.Show("Error, the ID number be exactly 10 digit long.\n" + "please enter 10 numbers only ", "ID Number Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox4.Focus();
                return;
            }
            long tempPhone;
            if (!long.TryParse(phoneInput, out tempPhone))
            {
                MessageBox.Show("Error, the phone number must consist of numbers (0-9) only. ", "Phone Number Error ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Focus();
                return;

            }
            if (!phoneInput.StartsWith("05"))
            {
                MessageBox.Show("Error, the phone number must start with '05'. ", "Phone Number Error ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Focus();
                return;
            }
            if (phoneInput.Length != 9)
            {
                MessageBox.Show("Error, the phone number must consist of exactly 9 digit .", "Phone Number Error ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Focus();
                return;
            }

            if (!emailInput.Contains("@") || !emailInput.Contains("."))
            {
                MessageBox.Show("Error, the email must contain the '@' symbol and a dot(.). ", "Email Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox3.Focus();
                return;
            }

            string gender = " ";
            if (radioButton2.Checked)
                gender = "Female";
            else if (radioButton1.Checked)
                gender = "Male";
            Guest newGuest = new Guest(textBox4.Text, textBox1.Text, textBox2.Text, textBox3.Text, cmbEventType.Text, gender);

            Data.attendances.Add(newGuest);
            MessageBox.Show("The Guest add successfully");
            textBox4.Clear();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            radioButton2.Checked = false;
            radioButton1.Checked = false;




        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbEventType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void Form2_Load_1(object sender, EventArgs e)
        {

        }
    }
}
