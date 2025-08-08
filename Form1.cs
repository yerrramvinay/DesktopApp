namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //textBox1.Name = "loc_tb1";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // MessageBox.Show("hI");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("hI");

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

            string a = textBox1.Text;

            textBox2.Text = a;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
