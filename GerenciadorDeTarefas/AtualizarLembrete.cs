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
    public partial class AtualizarLembrete : Form
    {
        DAOLembrete dao;
        public AtualizarLembrete()
        {
            InitializeComponent();
            dao = new DAOLembrete();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int codigo = Convert.ToInt32(textBox1.Text); // pega o código digitado
                textBox6.Text = dao.ConsultarCodigo(codigo); // busca a descrição pelo código
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar lembrete: " + ex.Message);
            }

        }// botão buscar

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                int codigo = Convert.ToInt32(textBox1.Text);
                string descricao = textBox6.Text;

                dao.Atualizar(codigo, "descricao", descricao);

                MessageBox.Show("Lembrete atualizado com sucesso!");

                textBox1.Text = "";
                textBox6.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar lembrete: " + ex.Message);
            }

        }// botão Atualizar

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }//botão voltar

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }// codigo

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }// descrição
    }
}
