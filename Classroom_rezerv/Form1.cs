namespace Classroom_rezerv
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        int count1, count2, count3, count4;
        private void button1_Click(object sender, EventArgs e)
        {

            if (maskedTextBox1.Text == "" &&
                textBox1.Text == "")
            {
                MessageBox.Show("Xaiş edirik bütün xanaları doldurunuz", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                count1 = Convert.ToInt32(maskedTextBox1.Text);
                timer1.Start();
                groupBox1.BackColor = Color.DarkRed;
                button1.Enabled = false;
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            count1--;
            if (count1 == 0)
            {
                timer1.Stop();
                groupBox1.BackColor = Color.Teal;
                MessageBox.Show("Müvəffəqiyyətlə qeydiyyat tamamlandı", "Qeydiyyat", MessageBoxButtons.OK, MessageBoxIcon.Information);
               button1.Enabled = true;
                maskedTextBox1.Clear();
                textBox1.Clear();
            }
            textBox2.Text = count1.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (maskedTextBox2.Text == "" &&
                 textBox4.Text == "")
            {
                MessageBox.Show("Xaiş edirik bütün xanaları doldurunuz", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                count2 = Convert.ToInt32(maskedTextBox2.Text);
                timer2.Start();
                groupBox2.BackColor = Color.DarkRed;
                button2.Enabled = false;
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            count2--;
            if (count2 == 0)
            {
                timer2.Stop();
                groupBox2.BackColor = Color.Teal;
                MessageBox.Show("Müvəffəqiyyətlə qeydiyyat tamamlandı", "Qeydiyyat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                button2.Enabled = true;
                maskedTextBox2.Clear();
                textBox4.Clear();
            }
            textBox3.Text = count2.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (maskedTextBox3.Text == "" &&
                textBox6.Text == "")
            {
                MessageBox.Show("Xaiş edirik bütün xanaları doldurunuz", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                count3 = Convert.ToInt32(maskedTextBox3.Text);
                timer3.Start();
                groupBox3.BackColor = Color.DarkRed;
                button3.Enabled = false;
            }
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            count3--;
            if (count3 == 0)
            {
                timer3.Stop();
                groupBox3.BackColor = Color.Teal;
                MessageBox.Show("Müvəffəqiyyətlə qeydiyyat tamamlandı", "Qeydiyyat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                button3.Enabled = true;
                maskedTextBox3.Clear();
                textBox6.Clear();
            }
            textBox5.Text = count3.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (maskedTextBox4.Text == "" &&
                textBox8.Text == "")
            {
                MessageBox.Show("Xaiş edirik bütün xanaları doldurunuz", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                count4 = Convert.ToInt32(maskedTextBox4.Text);
                timer4.Start();
                groupBox4.BackColor = Color.DarkRed;
                button4.Enabled = false;
            }
        }

        private void timer4_Tick(object sender, EventArgs e)
        {
            count4--;
            if (count4 == 0)
            {
                timer4.Stop();
                groupBox4.BackColor = Color.Teal;
                MessageBox.Show("Müvəffəqiyyətlə qeydiyyat tamamlandı", "Qeydiyyat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                button4.Enabled = true;
                maskedTextBox4.Clear();
                textBox8.Clear();
            }
            textBox7.Text = count4.ToString();
        }
    }
}
