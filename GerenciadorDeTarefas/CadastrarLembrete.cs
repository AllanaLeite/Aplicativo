using aplicativo;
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

namespace aplicativo
{
    public partial class CadastrarLembrete : Form
    {
        public CadastrarLembrete()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }// titulo

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }// hora data

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }// mensagem

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }// botão voltar

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // coletar dados dos campos
                string mensagem = textBox1.Text;
                string horaData = textBox2.Text;
                int codigoTarefa = Convert.ToInt32(textBox4.Text);

                // cadastrar no banco de dados
                ControlLembrete controleLembrete = new ControlLembrete( mensagem, horaData, codigoTarefa);

                // confirmar
                MessageBox.Show("Lembrete cadastrado com sucesso!");

                // limpar campos
                textBox1.Text = "";
                textBox2.Text = "";
                textBox4.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Algo deu errado!\n\n{ex.Message}");
            }

        }// botão Cadastrar

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }// codigo tarefa

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
