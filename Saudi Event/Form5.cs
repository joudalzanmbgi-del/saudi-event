using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Saudi_Event
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }
        public static List<Guest> eventList = new List<Guest>();

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Select a row first.");
                return;
            }

            string id = dataGridView1.CurrentRow.Cells[0].Value.ToString();

            var guest = Data.attendances.FirstOrDefault(x => x.Id == id);

            if (guest == null)
            {
                MessageBox.Show("Guest not found.");
                return;
            }


            Form2 form2 = new Form2(guest);
            form2.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string searchId = textBox1.Text.Trim();

            dataGridView1.Rows.Clear();

            foreach (var g in Data.attendances)
            {
                if (g.Id == searchId)
                {
                    dataGridView1.Rows.Add(g.Id, g.Name, g.Email, g.Number, g.Gender);
                    return;
                }
            }

            MessageBox.Show("ID not found");

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }

}
