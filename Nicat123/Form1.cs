namespace Nicat123
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            String haradan = comboBox1.SelectedItem.ToString();
            String haraya = comboBox2.SelectedItem.ToString();
            String Tarix = maskedTextBox1.Text;
            String saat = maskedTextBox2.Text;
            String yer = textBox1.Text;
            String ad_soyad = textBox2.Text;
            String ZipCode = maskedTextBox3.Text;
            String telefon = maskedTextBox4.Text;
            String email = textBox3.Text;
            String ticket = "From: " + haradan +
                            "\n To: " + haraya +
                            "\n Date: " + Tarix +
                            "\n Time: " + saat + "" +
                            "\n Seat No: " + yer +
                            "\n Name: " + ad_soyad +
                            "\n Zip Code: " + ZipCode +
                            "\n Phone: " + telefon +
                            "\n Email: " + email;
            listBox1.Items.Add(ticket);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string swap = comboBox1.SelectedItem.ToString();
            comboBox1.Text = comboBox2.SelectedItem.ToString();
            comboBox2.Text = swap;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox1.Items.Remove(listBox1.SelectedItem);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

    }
}
        