namespace TestWinForms
{
    public partial class Form1 : Form
    {
        List<Temperatura> List = new List<Temperatura>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnTemperatura_Click(object sender, EventArgs e)
        {
            Temperatura temp = new Temperatura(Convert.ToDouble(txtTemperatura.Text));
            List.Add(temp);
            lblTemperatura.Text = "";

            foreach (Temperatura t in List)
            {
                lblTemperatura.Text += t.Celsius.ToString() + " °C - " + t.DataHora.ToString() + Environment.NewLine;
            }
        }
        private void btnMenu_Click(object sender, EventArgs e)
        {
            Form1 menuForm = new Form1();
            menuForm.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
