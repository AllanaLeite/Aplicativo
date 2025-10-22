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
    public partial class AtualizarCategoria : Form
    {
        DAOCategoria dao;
        public AtualizarCategoria()
        {
            InitializeComponent();
            dao = new DAOCategoria();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();

        }// botão voltar 

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                
                int codigo = Convert.ToInt32(textBox1.Text);
                string descricao = textBox6.Text;

                dao.Atualizar(codigo, "descricao", descricao);

                MessageBox.Show("Categoria atualizada com sucesso!");
                textBox1.Text = "";
                textBox6.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar categoria: " + ex.Message);
            }

        }// botão Atualizar

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
               
                int codigo = Convert.ToInt32(textBox1.Text); // pega o código digitado
                textBox6.Text = dao.ConsultarDescricao(codigo); // busca a descrição pelo código
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar categoria: " + ex.Message);
            }
        }// botão buscar 

        private void textBox1_TextChanged(object sender, EventArgs e)
        {


        }// codigo

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }// descrição
    }
}
