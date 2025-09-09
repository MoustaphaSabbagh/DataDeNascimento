namespace Exercicio05Hudson0809
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //ENTRADA DE DADOS:
            int ano = int.Parse(textBox1.Text);
            int mes = int.Parse(textBox2.Text);
            int dia = int.Parse(textBox3.Text);

            //PEGA A DATA DE NASCIMENTO:
            DateTime nascimento = new DateTime(ano, mes, dia);
            //PEGA A DATA DE HOJE:
            DateTime hoje = DateTime.Now;

            //PROCESSAMENTO DE DADOS:
            TimeSpan diferenca = hoje - nascimento;

            //SAIDA DE DADOS:
            textBox4.Text = (diferenca.Days / 365).ToString();
            textBox5.Text = (diferenca.Days / 30).ToString();
            textBox6.Text = diferenca.Days.ToString();
        }
    }
}
