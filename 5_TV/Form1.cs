namespace _5_TV
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label2.Text = "Телевізор вимкнено. Оберіть канал.";
            pictureBox1.Image = null;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                label2.Text = "Зараз ви на каналі: УТ 1";
                pictureBox1.Image = Properties.Resources.ut1;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                label2.Text = "Зараз ви на каналі: Інтер";
                pictureBox1.Image = Properties.Resources.inter;
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                label2.Text = "Зараз ви на каналі: 1+1";
                pictureBox1.Image = Properties.Resources.one_plus_one;
            }
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
                       if (radioButton4.Checked)
            {
                label2.Text = "Зараз ви на каналі: СТБ";
                pictureBox1.Image = Properties.Resources.stb;
            }
        }
    }
}
