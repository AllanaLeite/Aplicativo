using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aplicativo
{
    public partial class CadastrarCategoria : Form
    {
        public CadastrarCategoria()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void CadastrarCategoria_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // coletar dados
                string descricao = textBox2.Text;

                // cadastrar no banco de dados
                ControlCategoria controleCategoria = new ControlCategoria(descricao);

                // confirmar
                MessageBox.Show("Categoria cadastrada com sucesso!");

                // limpar campos
                textBox2.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Algo deu errado!\n\n{ex.Message}");
            }
        }// Cadastrar

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }//inserir categoria

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();

        }// Voltar

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
