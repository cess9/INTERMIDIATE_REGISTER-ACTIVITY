namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

        }

        private void txtFirstNumber_TextChanged(object sender, EventArgs e)
        {
            int num1 = int.Parse(txtFirstNumber.Text);
            int num2 = int.Parse(txtSecondNumber.Text); 

            int total = num1 + num2;
        }
    }
}
