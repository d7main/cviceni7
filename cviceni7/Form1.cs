using System;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace cviceni7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        
        List<Osoba> osoby = new List<Osoba>();



        public void button1_Click(object sender, EventArgs e)
        {


            //Validace pro Typ (Povinne )
            string type = "";

            if (radioButton1.Checked == true)
            {
                type = "Osoba";
            }
            else if (radioButton2.Checked == true)
            {
                type = "Zamestnanec";
            }
            else
            {
                label2.Text = "Vyberte Osobu nebo Zamestnanca";
                return;
            }



            Osoba osoba = new Osoba()
            {
                Jmeno = textBox1.Text,
                mzda = radioButton2.Checked ? (double)numericUpDown1.Value : 0,
                Typ = type,
                DatumPridani = DateTime.Now
            };


            osoby.Add(osoba);
            MessageBox.Show("Osoba pridana");




            listBox1.Items.Clear();

            foreach (Osoba o in osoby)
            {
                listBox1.Items.Add($"{o.Jmeno} - {o.mzda} - {o.Typ} - {o.DatumPridani }" );
            }
        }

        public void textBox1_TextChanged(object sender, EventArgs e)
        {

            string jmenoTextbox = textBox1.Text;
          
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
