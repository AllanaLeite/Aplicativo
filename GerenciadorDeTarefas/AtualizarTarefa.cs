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

namespace GerenciadorDeTarefas
{
    public partial class AtualizarTarefa : Form
    {
        DAOTarefa dao;
        public AtualizarTarefa()
        {
            InitializeComponent();
            dao = new DAOTarefa();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }// voltar

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                // coletar dados dos campos
                int codigo = Convert.ToInt32(textBox1.Text);
                string descricao = textBox6.Text;

                // atualizar no "banco"
                dao.Atualizar(codigo, "descricao", descricao);

                MessageBox.Show("Tarefa atualizada com sucesso!");
                textBox1.Text = "";
                textBox6.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar tarefa: " + ex.Message);
            }
        }// Atualizar

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int codigo = Convert.ToInt32(textBox1.Text); // pega o código digitado
                textBox6.Text = dao.ConsultarDescricao(codigo); // busca a descrição pelo código
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar tarefa: " + ex.Message);
            }

        }// buscar

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }// codigo

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }// descrição
    }
}
