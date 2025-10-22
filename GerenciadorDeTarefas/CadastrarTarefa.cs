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
    public partial class CadastrarTarefa : Form
    {
        public CadastrarTarefa()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // coletar dados do campo de texto
                string descricao = textBox2.Text;

                // verificar se o campo está vazio
                if (string.IsNullOrWhiteSpace(descricao))
                {
                    MessageBox.Show("Por favor, insira uma descrição para a tarefa.");
                    return;
                }

                // cadastrar tarefa através do controle
                ControlTarefa controle = new ControlTarefa(descricao);

                // confirmar cadastro
                MessageBox.Show("Tarefa cadastrada com sucesso!");

                // limpar campo
                textBox2.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Algo deu errado!\n\n{ex.Message}");
            }

        }// botão cadstrar

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }// botão voltar

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }// descrição
    }
}
